
import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ComparisonService } from '../../services/comparison.service';
import {
  ComparisonResponse,
  WebsiteComparison
} from '../../models/comparison.model';

@Component({
  selector: 'app-admin-comparison',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './admin-comparison.component.html',
  styleUrl: './admin-comparison.component.css'
})
export class AdminComparisonComponent implements OnInit {
  private comparisonService = inject(ComparisonService);

  comparison: WebsiteComparison[] = [];
  totalWebsites = 0;

  fromDate = '';
  toDate = '';

  loading = false;
  errorMessage = '';

  ngOnInit(): void {
    this.setDefaultDates();
    this.loadComparison();
  }

  private setDefaultDates(): void {
    const today = new Date();
    const sevenDaysAgo = new Date();

    sevenDaysAgo.setDate(today.getDate() - 7);

    this.fromDate = this.formatDate(sevenDaysAgo);
    this.toDate = this.formatDate(today);
  }

  private formatDate(date: Date): string {
    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const day = String(date.getDate()).padStart(2, '0');

    return `${year}-${month}-${day}`;
  }

  loadComparison(): void {
    if (!this.fromDate || !this.toDate) {
      this.errorMessage = 'Please select both dates.';
      return;
    }

    const start = new Date(`${this.fromDate}T00:00:00`);
    const end = new Date(`${this.toDate}T23:59:59.999`);

    if (start >= end) {
      this.errorMessage =
        'The start date must be earlier than the end date.';
      return;
    }

    this.loading = true;
    this.errorMessage = '';

    this.comparisonService.getComparison(
      start.toISOString(),
      end.toISOString()
    ).subscribe({
      next: (response: ComparisonResponse) => {
        this.comparison = response.comparison;
        this.totalWebsites = response.totalWebsites;
        this.loading = false;
      },
      error: (error) => {
        console.error('Comparison loading failed:', error);

        this.errorMessage =
          'Unable to load comparison data. Please try again.';

        this.loading = false;
      }
    });
  }

  getAverageUptime(): number | null {
    const values = this.comparison
      .map(item => item.uptimePercentage)
      .filter((value): value is number => value !== null);

    if (values.length === 0) {
      return null;
    }

    return values.reduce((sum, value) => sum + value, 0)
      / values.length;
  }

  getBestUptime(): WebsiteComparison | null {
    const websites = this.comparison
      .filter(item => item.uptimePercentage !== null);

    if (websites.length === 0) {
      return null;
    }

    return [...websites].sort(
      (a, b) =>
        (b.uptimePercentage ?? 0) -
        (a.uptimePercentage ?? 0)
    )[0];
  }

  getFastestWebsite(): WebsiteComparison | null {
    const websites = this.comparison
      .filter(item => item.averageResponseTimeMs !== null);

    if (websites.length === 0) {
      return null;
    }

    return [...websites].sort(
      (a, b) =>
        (a.averageResponseTimeMs ?? Infinity) -
        (b.averageResponseTimeMs ?? Infinity)
    )[0];
  }

  trackByWebsite(
    index: number,
    website: WebsiteComparison
  ): number {
    return website.id;
  }
}
