
import { CommonModule, DecimalPipe } from '@angular/common';
import { Component, OnDestroy, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';

import {
  Chart,
  ChartConfiguration,
  LineController,
  LineElement,
  PointElement,
  LinearScale,
  CategoryScale,
  DoughnutController,
  ArcElement,
  Tooltip,
  Legend
} from 'chart.js';

import { AnalyticsSummary } from '../../models/analytics.model';
import { AnalyticsService } from '../../services/analytics.service';

Chart.register(
  LineController,
  LineElement,
  PointElement,
  LinearScale,
  CategoryScale,
  DoughnutController,
  ArcElement,
  Tooltip,
  Legend
);

type DateRange = '24h' | '7d' | '30d' | 'custom';

@Component({
  selector: 'app-admin-analytics',
  standalone: true,
  imports: [CommonModule, FormsModule, DecimalPipe],
  templateUrl: './admin-analytics.component.html',
  styleUrl: './admin-analytics.component.css'
})
export class AdminAnalyticsComponent implements OnInit, OnDestroy {
  private readonly analyticsService = inject(AnalyticsService);

  protected readonly analytics = signal<AnalyticsSummary | null>(null);
  protected readonly isLoading = signal(true);
  protected readonly errorMessage = signal<string | null>(null);
  protected readonly dateRange = signal<DateRange>('7d');

  protected customFrom = '';
  protected customTo = '';

  private trendChart?: Chart;
  private checksChart?: Chart;

  ngOnInit(): void {
    this.loadAnalytics();
  }

  ngOnDestroy(): void {
    this.trendChart?.destroy();
    this.checksChart?.destroy();
  }

  loadAnalytics(): void {
    const now = new Date();
    let from: Date;
    let to = now;

    if (this.dateRange() === '24h') {
      from = new Date(now.getTime() - 24 * 60 * 60 * 1000);
    } else if (this.dateRange() === '7d') {
      from = new Date(now.getTime() - 7 * 24 * 60 * 60 * 1000);
    } else if (this.dateRange() === '30d') {
      from = new Date(now.getTime() - 30 * 24 * 60 * 60 * 1000);
    } else {
      if (!this.customFrom || !this.customTo) {
        this.errorMessage.set('Please select both custom date values.');
        return;
      }

      from = new Date(`${this.customFrom}T00:00:00.000Z`);
      to = new Date(`${this.customTo}T23:59:59.999Z`);

      if (from > to) {
        this.errorMessage.set('Start date cannot be after end date.');
        return;
      }
    }

    this.isLoading.set(true);
    this.errorMessage.set(null);

    this.analyticsService.getAnalytics(
      from.toISOString(),
      to.toISOString()
    ).subscribe({
      next: (data) => {
        this.analytics.set(data);
        this.isLoading.set(false);

        setTimeout(() => this.renderCharts(), 0);
      },
      error: () => {
        this.errorMessage.set(
          'Unable to load analytics data. Please try again.'
        );
        this.isLoading.set(false);
      }
    });
  }

  changeRange(range: DateRange): void {
    this.dateRange.set(range);

    if (range !== 'custom') {
      this.loadAnalytics();
    }
  }

  applyCustomRange(): void {
    this.dateRange.set('custom');
    this.loadAnalytics();
  }

  protected formatUptime(value: number | null): string {
    return value === null ? '—' : `${value.toFixed(2)}%`;
  }

  private renderCharts(): void {
    const data = this.analytics();

    if (!data) return;

    this.trendChart?.destroy();
    this.checksChart?.destroy();

    const trendCanvas = document.getElementById(
      'responseTrendChart'
    ) as HTMLCanvasElement | null;

    const checksCanvas = document.getElementById(
      'checksDistributionChart'
    ) as HTMLCanvasElement | null;

    if (!trendCanvas || !checksCanvas) return;

    const trendConfig: ChartConfiguration<'line'> = {
      type: 'line',
      data: {
        labels: data.dailyTrend.map(item =>
          new Date(item.date).toLocaleDateString()
        ),
        datasets: [{
          label: 'Average response time (ms)',
          data: data.dailyTrend.map(item => item.averageResponseTimeMs),
          borderColor: '#590A1C',
          backgroundColor: 'rgba(89, 10, 28, 0.10)',
          fill: true,
          tension: 0.35
        }]
      },
      options: {
        responsive: true,
        maintainAspectRatio: false,
        plugins: {
          legend: { display: true }
        },
        scales: {
          y: { beginAtZero: true }
        }
      }
    };

    this.trendChart = new Chart(trendCanvas, trendConfig);

    const checksConfig: ChartConfiguration<'doughnut'> = {
      type: 'doughnut',
      data: {
        labels: ['Successful', 'Failed'],
        datasets: [{
          data: [data.successfulChecks, data.failedChecks],
          backgroundColor: ['#A8D4F9', '#590A1C'],
          borderWidth: 0
        }]
      },
      options: {
        responsive: true,
        maintainAspectRatio: false,
        plugins: {
          legend: { position: 'bottom' }
        }
      }
    };

    this.checksChart = new Chart(checksCanvas, checksConfig);
  }
}
