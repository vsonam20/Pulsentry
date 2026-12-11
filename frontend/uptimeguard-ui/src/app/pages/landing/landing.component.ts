import { CommonModule, DatePipe } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import {
  LucideActivity,
  LucideArrowRight,
  LucideBell,
  LucideCalendar,
  LucideChartColumn,
  LucideClock,
  LucideDatabase,
  LucideLock,
  LucideRefreshCw,
  LucideServer
} from '@lucide/angular';
import { HealthStatus } from '../../models/health-status.model';
import { HealthService } from '../../services/health.service';

@Component({
  selector: 'app-landing',
  standalone: true,
  imports: [
    CommonModule,
    RouterLink,
    DatePipe,
    LucideActivity,
    LucideArrowRight,
    LucideBell,
    LucideCalendar,
    LucideChartColumn,
    LucideClock,
    LucideDatabase,
    LucideLock,
    LucideRefreshCw,
    LucideServer
  ],
  templateUrl: './landing.component.html',
  styleUrl: './landing.component.css'
})
export class LandingComponent implements OnInit {
  private readonly healthService = inject(HealthService);

  protected readonly health = signal<HealthStatus | null>(null);
  protected readonly isLoading = signal<boolean>(true);
  protected readonly errorMessage = signal<string | null>(null);

  ngOnInit(): void {
    this.loadSystemHealth();
  }

  loadSystemHealth(): void {
    this.isLoading.set(true);
    this.errorMessage.set(null);

    this.healthService.getSystemHealth().subscribe({
      next: (status) => {
        this.health.set(status);
        this.isLoading.set(false);
      },
      error: (err) => {
        const apiError = err?.error;
        if (apiError && typeof apiError === 'object' && 'status' in apiError && 'databaseStatus' in apiError) {
          this.health.set(apiError as HealthStatus);
          this.errorMessage.set('Backend responded, but SQL Server connectivity is currently degraded.');
        } else {
          this.health.set(null);
          this.errorMessage.set('Unable to reach the UptimeGuard backend API. Ensure the API server is running.');
        }
        this.isLoading.set(false);
      }
    });
  }
}
