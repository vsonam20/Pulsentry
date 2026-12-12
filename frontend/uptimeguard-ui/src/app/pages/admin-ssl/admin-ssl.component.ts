
import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { SslService } from '../../services/ssl.service';
import { SslCheck, SslHistory } from '../../models/ssl.model';

@Component({
  selector: 'app-admin-ssl',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './admin-ssl.component.html',
  styleUrl: './admin-ssl.component.css'
})
export class AdminSslComponent implements OnInit {
  private sslService = inject(SslService);

  checks: SslCheck[] = [];
  history: SslHistory[] = [];

  loading = false;
  historyLoading = false;
  errorMessage = '';
  historyError = '';

  selectedWebsite: SslCheck | null = null;

  ngOnInit(): void {
    this.loadChecks();
  }

  loadChecks(): void {
    this.loading = true;
    this.errorMessage = '';

    this.sslService.getLatestChecks().subscribe({
      next: (data) => {
        this.checks = data;
        this.loading = false;
      },
      error: (error) => {
        console.error('SSL checks loading failed:', error);
        this.errorMessage =
          'Unable to load SSL certificate information. Please try again.';
        this.loading = false;
      }
    });
  }

  loadHistory(check: SslCheck): void {
    this.selectedWebsite = check;
    this.history = [];
    this.historyLoading = true;
    this.historyError = '';

    this.sslService.getHistory(check.websiteId).subscribe({
      next: (data) => {
        this.history = data;
        this.historyLoading = false;
      },
      error: (error) => {
        console.error('SSL history loading failed:', error);
        this.historyError = 'Unable to load certificate history.';
        this.historyLoading = false;
      }
    });
  }

  closeHistory(): void {
    this.selectedWebsite = null;
    this.history = [];
    this.historyError = '';
  }

  get validCount(): number {
    return this.checks.filter(
      check => check.certificateStatus === 'Valid'
    ).length;
  }

  get expiringCount(): number {
    return this.checks.filter(
      check => check.certificateStatus === 'ExpiringSoon'
    ).length;
  }

  get expiredCount(): number {
    return this.checks.filter(
      check => check.certificateStatus === 'Expired'
    ).length;
  }

  get errorCount(): number {
    return this.checks.filter(
      check => check.certificateStatus === 'Error'
    ).length;
  }

  statusLabel(status: string): string {
    switch (status) {
      case 'Valid':
        return 'Valid';
      case 'ExpiringSoon':
        return 'Expiring Soon';
      case 'Expired':
        return 'Expired';
      default:
        return 'Check Error';
    }
  }
}
