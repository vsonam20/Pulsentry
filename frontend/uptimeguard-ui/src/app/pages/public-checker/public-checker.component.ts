
import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { RouterLink } from '@angular/router';

interface PublicCheckResult {
  url: string;
  finalUrl?: string;
  isReachable: boolean;
  httpStatusCode: number | null;
  responseTimeMs: number;
  checkedAt: string;
  errorMessage: string | null;
}

@Component({
  selector: 'app-public-checker',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],

  template: `
    <section class="checker-page">
      <div class="checker-card">

        <span class="badge">FREE WEBSITE CHECK</span>

        <h1>Public Website Checker</h1>

        <p class="subtitle">
          Check whether a website is reachable and measure its response time.
          No account or login required.
        </p>

        <form (ngSubmit)="checkWebsite()" class="checker-form">

          <label for="websiteUrl">Website URL</label>

          <div class="input-row">
            <input
              id="websiteUrl"
              type="url"
              name="websiteUrl"
              [(ngModel)]="websiteUrl"
              placeholder="https://example.com"
              [disabled]="loading"
              required
            />

            <button
              type="submit"
              [disabled]="loading || !websiteUrl.trim()">
              {{ loading ? 'Checking...' : 'Check Website' }}
            </button>
          </div>

          <p class="hint">
            Enter a complete HTTP or HTTPS website URL.
          </p>

        </form>

        <div *ngIf="loading" class="loading-box">
          <div class="spinner"></div>
          <p>Checking website availability...</p>
        </div>

        <div *ngIf="errorMessage" class="error-box">
          {{ errorMessage }}
        </div>

        <section *ngIf="result" class="result-section">

          <div class="result-heading">
            <div>
              <span
                class="result-status"
                [class.online]="result.isReachable"
                [class.offline]="!result.isReachable">
                {{ result.isReachable ? 'Website Reachable' : 'Website Unavailable' }}
              </span>

              <h2>{{ result.url }}</h2>
            </div>
          </div>

          <div class="metrics-grid">

            <div class="metric">
              <span>HTTP Status</span>
              <strong>
                {{ result.httpStatusCode ?? 'N/A' }}
              </strong>
            </div>

            <div class="metric">
              <span>Response Time</span>
              <strong>{{ result.responseTimeMs }} ms</strong>
            </div>

            <div class="metric">
              <span>Availability</span>
              <strong [class.online-text]="result.isReachable"
                      [class.offline-text]="!result.isReachable">
                {{ result.isReachable ? 'Online' : 'Offline' }}
              </strong>
            </div>

          </div>

          <div class="result-details">

            <p *ngIf="result.finalUrl">
              <strong>Final URL:</strong>
              {{ result.finalUrl }}
            </p>

            <p>
              <strong>Checked At:</strong>
              {{ result.checkedAt | date:'dd MMM yyyy, hh:mm:ss a' }}
            </p>

            <p *ngIf="result.errorMessage" class="error-text">
              <strong>Details:</strong>
              {{ result.errorMessage }}
            </p>

          </div>

          <p class="disclaimer">
            This is a one-time check. It does not add the website
            to scheduled monitoring.
          </p>

        </section>

        <div class="bottom-link">
          <a routerLink="/">Back to Overview</a>
        </div>

      </div>
    </section>
  `,

  styles: [`
    .checker-page {
      min-height: 75vh;
      padding: 55px 20px;
      display: flex;
      justify-content: center;
      align-items: flex-start;
      background: #faf9f6;
    }

    .checker-card {
      width: 100%;
      max-width: 760px;
      padding: 36px;
      background: #fff;
      border: 1px solid #eae5e2;
      border-radius: 18px;
      box-shadow: 0 5px 20px rgba(40, 20, 30, 0.05);
    }

    .badge {
      display: inline-block;
      padding: 7px 13px;
      border-radius: 20px;
      background: #fcea9c;
      color: #590a1c;
      font-size: 12px;
      font-weight: 700;
    }

    h1 {
      margin: 20px 0 10px;
      color: #590a1c;
      font-size: 30px;
    }

    .subtitle {
      color: #77717a;
      line-height: 1.7;
      margin-bottom: 28px;
    }

    .checker-form label {
      display: block;
      margin-bottom: 9px;
      font-weight: 600;
      color: #393239;
    }

    .input-row {
      display: flex;
      gap: 10px;
    }

    .input-row input {
      flex: 1;
      min-width: 0;
      padding: 14px;
      border: 1px solid #ddd4d8;
      border-radius: 9px;
      font-size: 14px;
    }

    .input-row input:focus {
      outline: 2px solid #f5dce4;
      border-color: #590a1c;
    }

    .input-row button {
      padding: 13px 20px;
      border: none;
      border-radius: 9px;
      background: #590a1c;
      color: white;
      font-weight: 600;
      cursor: pointer;
    }

    .input-row button:disabled {
      opacity: 0.55;
      cursor: not-allowed;
    }

    .hint {
      margin-top: 9px;
      color: #88818a;
      font-size: 12px;
    }

    .loading-box {
      margin-top: 24px;
      padding: 20px;
      text-align: center;
      background: #f7f9fc;
      border-radius: 10px;
      color: #666;
    }

    .spinner {
      width: 25px;
      height: 25px;
      margin: 0 auto;
      border: 3px solid #e7dce1;
      border-top-color: #590a1c;
      border-radius: 50%;
      animation: spin 0.8s linear infinite;
    }

    @keyframes spin {
      to { transform: rotate(360deg); }
    }

    .error-box {
      margin-top: 20px;
      padding: 14px;
      border-radius: 9px;
      background: #fde9e9;
      color: #a52d38;
      font-size: 14px;
    }

    .result-section {
      margin-top: 28px;
      padding: 22px;
      border: 1px solid #eee5e9;
      border-radius: 12px;
      background: #fdfcfc;
    }

    .result-status {
      display: inline-block;
      padding: 7px 12px;
      border-radius: 20px;
      font-size: 12px;
      font-weight: 700;
    }

    .online {
      background: #e6f5ed;
      color: #23764c;
    }

    .offline {
      background: #fde9e9;
      color: #a52d38;
    }

    .result-heading h2 {
      margin: 13px 0 20px;
      font-size: 17px;
      color: #393239;
      overflow-wrap: anywhere;
    }

    .metrics-grid {
      display: grid;
      grid-template-columns: repeat(3, 1fr);
      gap: 12px;
    }

    .metric {
      padding: 16px;
      border: 1px solid #eee8eb;
      border-radius: 9px;
      background: #fff;
    }

    .metric span {
      display: block;
      margin-bottom: 9px;
      color: #77717a;
      font-size: 12px;
    }

    .metric strong {
      color: #302932;
      font-size: 20px;
    }

    .online-text {
      color: #23764c !important;
    }

    .offline-text,
    .error-text {
      color: #a52d38 !important;
    }

    .result-details {
      margin-top: 20px;
      font-size: 13px;
      color: #666;
      overflow-wrap: anywhere;
    }

    .disclaimer {
      margin-top: 20px;
      padding-top: 14px;
      border-top: 1px solid #eee8eb;
      color: #77717a;
      font-size: 12px;
      line-height: 1.6;
    }

    .bottom-link {
      margin-top: 26px;
    }

    .bottom-link a {
      color: #590a1c;
      font-weight: 600;
      text-decoration: none;
    }

    .bottom-link a:hover {
      text-decoration: underline;
    }

    @media (max-width: 600px) {
      .checker-page {
        padding: 25px 14px;
      }

      .checker-card {
        padding: 22px;
      }

      h1 {
        font-size: 25px;
      }

      .input-row {
        flex-direction: column;
      }

      .metrics-grid {
        grid-template-columns: 1fr;
      }
    }
  `]
})
export class PublicCheckerComponent {
  private http = inject(HttpClient);

  private readonly apiUrl =
    'http://localhost:5296/api/PublicCheck/check';

  websiteUrl = '';
  loading = false;
  errorMessage = '';

  result: PublicCheckResult | null = null;

  checkWebsite(): void {
    const url = this.websiteUrl.trim();

    this.errorMessage = '';
    this.result = null;

    if (!url) {
      this.errorMessage = 'Please enter a website URL.';
      return;
    }

    this.loading = true;

    this.http.post<PublicCheckResult>(
      this.apiUrl,
      { url }
    ).subscribe({
      next: (response) => {
        this.result = response;
        this.loading = false;
      },
      error: (error) => {
        this.errorMessage =
          error.error?.message ||
          'Unable to complete the website check. Please try again.';

        this.loading = false;
      }
    });
  }
}
