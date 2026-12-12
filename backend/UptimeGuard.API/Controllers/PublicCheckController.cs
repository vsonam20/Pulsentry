
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Net.Http;
using Microsoft.AspNetCore.Mvc;

namespace UptimeGuard.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PublicCheckController : ControllerBase
{
    private const int TimeoutSeconds = 10;
    private const int MaxRedirects = 5;

    // POST: api/PublicCheck/check
    [HttpPost("check")]
    public async Task<IActionResult> CheckWebsite(
        [FromBody] PublicCheckRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Url))
        {
            return BadRequest(new
            {
                message = "Please enter a website URL."
            });
        }

        if (!Uri.TryCreate(
                request.Url.Trim(),
                UriKind.Absolute,
                out var uri))
        {
            return BadRequest(new
            {
                message = "Please enter a valid website URL."
            });
        }

        if (!IsAllowedUri(uri))
        {
            return BadRequest(new
            {
                message = "Only valid public HTTP and HTTPS website URLs on ports 80 and 443 are allowed."
            });
        }

        var stopwatch = Stopwatch.StartNew();

        try
        {
            using var timeoutCts =
                CancellationTokenSource.CreateLinkedTokenSource(
                    cancellationToken);

            timeoutCts.CancelAfter(
                TimeSpan.FromSeconds(TimeoutSeconds));

            for (var redirectCount = 0;
                 redirectCount <= MaxRedirects;
                 redirectCount++)
            {
                var addresses = await ResolvePublicAddressesAsync(
                    uri,
                    timeoutCts.Token);

                using var handler = new SocketsHttpHandler
                {
                    AllowAutoRedirect = false,
                    ConnectTimeout = TimeSpan.FromSeconds(8),

                    ConnectCallback = async (context, token) =>
                    {
                        var host = context.DnsEndPoint.Host;

                        // Connect only to the public IP addresses
                        // validated for this request.
                        var address = addresses.FirstOrDefault();

                        if (address is null)
                            throw new HttpRequestException(
                                "No valid public IP address found.");

                        var socket = new Socket(
                            address.AddressFamily,
                            SocketType.Stream,
                            ProtocolType.Tcp);

                        try
                        {
                            await socket.ConnectAsync(
                                new IPEndPoint(
                                    address,
                                    context.DnsEndPoint.Port),
                                token);

                            return new NetworkStream(
                                socket,
                                ownsSocket: true);
                        }
                        catch
                        {
                            socket.Dispose();
                            throw;
                        }
                    }
                };

                using var client = new HttpClient(handler)
                {
                    Timeout = Timeout.InfiniteTimeSpan
                };

                using var message = new HttpRequestMessage(
                    HttpMethod.Get,
                    uri);

                message.Headers.UserAgent.ParseAdd(
                    "Pulsentry-PublicChecker/1.0");

                using var response = await client.SendAsync(
                    message,
                    HttpCompletionOption.ResponseHeadersRead,
                    timeoutCts.Token);

                if (IsRedirect(response.StatusCode))
                {
                    var location = response.Headers.Location;

                    if (location is null)
                    {
                        return StatusCode(502, new
                        {
                            message = "The website returned an invalid redirect."
                        });
                    }

                    if (redirectCount == MaxRedirects)
                    {
                        return StatusCode(502, new
                        {
                            message = "The website exceeded the maximum redirect limit."
                        });
                    }

                    uri = location.IsAbsoluteUri
                        ? location
                        : new Uri(uri, location);

                    if (!IsAllowedUri(uri))
                    {
                        return BadRequest(new
                        {
                            message = "The website redirected to a URL that is not allowed."
                        });
                    }

                    continue;
                }

                stopwatch.Stop();

                return Ok(new
                {
                    url = request.Url,
                    finalUrl = uri.ToString(),
                    isReachable = true,
                    httpStatusCode = (int)response.StatusCode,
                    responseTimeMs = stopwatch.ElapsedMilliseconds,
                    checkedAt = DateTime.UtcNow,
                    errorMessage = (string?)null
                });
            }

            return StatusCode(502, new
            {
                message = "Unable to complete the website check."
            });
        }
        catch (OperationCanceledException)
            when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (OperationCanceledException)
        {
            stopwatch.Stop();

            return Ok(new
            {
                url = request.Url,
                isReachable = false,
                httpStatusCode = (int?)null,
                responseTimeMs = stopwatch.ElapsedMilliseconds,
                checkedAt = DateTime.UtcNow,
                errorMessage = "The website check timed out."
            });
        }
        catch (Exception)
        {
            stopwatch.Stop();

            return Ok(new
            {
                url = request.Url,
                isReachable = false,
                httpStatusCode = (int?)null,
                responseTimeMs = stopwatch.ElapsedMilliseconds,
                checkedAt = DateTime.UtcNow,
                errorMessage = "Unable to connect to the website."
            });
        }
    }

    private static bool IsAllowedUri(Uri uri)
    {
        return uri.IsAbsoluteUri
            && (uri.Scheme == Uri.UriSchemeHttp ||
                uri.Scheme == Uri.UriSchemeHttps)
            && string.IsNullOrEmpty(uri.UserInfo)
            && !string.IsNullOrWhiteSpace(uri.Host)
            && uri.Port is 80 or 443;
    }

    private static bool IsRedirect(HttpStatusCode statusCode)
    {
        return statusCode is
            HttpStatusCode.MovedPermanently or
            HttpStatusCode.Redirect or
            HttpStatusCode.RedirectMethod or
            HttpStatusCode.TemporaryRedirect or
            HttpStatusCode.PermanentRedirect;
    }

    private static async Task<IPAddress[]> ResolvePublicAddressesAsync(
        Uri uri,
        CancellationToken cancellationToken)
    {
        IPAddress[] addresses;

        if (IPAddress.TryParse(uri.Host, out var literalAddress))
        {
            addresses = new[] { literalAddress };
        }
        else
        {
            addresses = await Dns.GetHostAddressesAsync(
                uri.DnsSafeHost,
                cancellationToken);
        }

        if (addresses.Length == 0 ||
            addresses.Any(address => !IsPublicAddress(address)))
        {
            throw new HttpRequestException(
                "The website resolves to a restricted IP address.");
        }

        return addresses;
    }

    private static bool IsPublicAddress(IPAddress address)
    {
        if (address.IsIPv4MappedToIPv6)
        {
            address = address.MapToIPv4();
        }

        if (IPAddress.IsLoopback(address))
            return false;

        if (address.AddressFamily == AddressFamily.InterNetwork)
        {
            var bytes = address.GetAddressBytes();

            return !(bytes[0] == 0
                || bytes[0] == 10
                || bytes[0] == 127
                || (bytes[0] == 100 &&
                    bytes[1] >= 64 && bytes[1] <= 127)
                || (bytes[0] == 169 && bytes[1] == 254)
                || (bytes[0] == 172 &&
                    bytes[1] >= 16 && bytes[1] <= 31)
                || (bytes[0] == 192 && bytes[1] == 168)
                || (bytes[0] == 192 && bytes[1] == 0)
                || (bytes[0] == 198 &&
                    (bytes[1] == 18 || bytes[1] == 19))
                || (bytes[0] == 198 && bytes[1] == 51)
                || (bytes[0] == 203 && bytes[1] == 0)
                || bytes[0] >= 224);
        }

        if (address.AddressFamily == AddressFamily.InterNetworkV6)
        {
            var bytes = address.GetAddressBytes();

            return (bytes[0] & 0xFE) != 0xFC
                && !(bytes[0] == 0xFE &&
                     (bytes[1] & 0xC0) == 0x80)
                && bytes[0] != 0xFF
                && !address.Equals(IPAddress.IPv6None)
                && !address.Equals(IPAddress.IPv6Any);
        }

        return false;
    }
}

public class PublicCheckRequest
{
    public string Url { get; set; } = string.Empty;
}
