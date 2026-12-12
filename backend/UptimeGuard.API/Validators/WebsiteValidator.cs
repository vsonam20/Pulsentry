namespace UptimeGuard.API.Validators;

/// <summary>
/// Validates and normalizes monitored website URLs and expected HTTP status policies.
/// </summary>
public static class WebsiteValidator
{
    public static bool TryNormalizeHttpUrl(string rawUrl, out string normalizedUrl, out string? error)
    {
        normalizedUrl = string.Empty;
        error = null;

        if (string.IsNullOrWhiteSpace(rawUrl))
        {
            error = "Website URL is required.";
            return false;
        }

        var trimmed = rawUrl.Trim();
        if (!Uri.TryCreate(trimmed, UriKind.Absolute, out var uri))
        {
            error = "Please enter a valid absolute URL starting with http:// or https://.";
            return false;
        }

        if (!string.Equals(uri.Scheme, Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
        {
            error = "Only HTTP and HTTPS URLs are permitted.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(uri.Host))
        {
            error = "URL must include a valid host name.";
            return false;
        }

        var builder = new UriBuilder(uri)
        {
            Scheme = uri.Scheme.ToLowerInvariant(),
            Host = uri.Host.ToLowerInvariant(),
            Fragment = string.Empty
        };

        if ((uri.Scheme.Equals(Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase) && uri.Port == 80) ||
            (uri.Scheme.Equals(Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase) && uri.Port == 443))
        {
            builder.Port = -1;
        }

        var result = builder.Uri.AbsoluteUri;
        if (builder.Path == "/" && string.IsNullOrEmpty(builder.Query) && result.EndsWith('/'))
        {
            result = result[..^1];
        }

        if (result.Length > 500)
        {
            error = "URL cannot exceed 500 characters.";
            return false;
        }

        normalizedUrl = result;
        return true;
    }

    public static bool TryNormalizeStatusPolicy(string rawPolicy, out string normalizedPolicy, out string? error)
    {
        normalizedPolicy = string.Empty;
        error = null;

        if (string.IsNullOrWhiteSpace(rawPolicy))
        {
            error = "Expected status policy is required (for example: 2xx, 200, or 200,204).";
            return false;
        }

        var tokens = rawPolicy
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(t => t.ToLowerInvariant())
            .Distinct()
            .ToArray();

        if (tokens.Length == 0)
        {
            error = "Expected status policy must include at least one valid status rule.";
            return false;
        }

        foreach (var token in tokens)
        {
            if (token.Length == 3 && token.EndsWith("xx", StringComparison.Ordinal) &&
                token[0] >= '1' && token[0] <= '5')
            {
                continue;
            }

            if (int.TryParse(token, out var code) && code >= 100 && code <= 599)
            {
                continue;
            }

            error = $"Invalid status policy token '{token}'. Use status codes (100-599) or class wildcards (e.g. 2xx, 3xx).";
            return false;
        }

        normalizedPolicy = string.Join(",", tokens);
        return true;
    }

    public static bool IsStatusCodeExpected(int statusCode, string policy)
    {
        if (string.IsNullOrWhiteSpace(policy))
        {
            return statusCode >= 200 && statusCode <= 299;
        }

        var tokens = policy.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        foreach (var token in tokens)
        {
            if (token.Length == 3 && token.EndsWith("xx", StringComparison.OrdinalIgnoreCase) &&
                int.TryParse(token[..1], out var statusClass))
            {
                if (statusCode / 100 == statusClass)
                {
                    return true;
                }
            }
            else if (int.TryParse(token, out var exactCode) && statusCode == exactCode)
            {
                return true;
            }
        }

        return false;
    }
}
