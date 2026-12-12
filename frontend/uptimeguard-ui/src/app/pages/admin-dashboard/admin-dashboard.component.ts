import { CommonModule, DatePipe } from '@angular/common';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { LucideActivity, LucideGlobe, LucidePause, LucidePlus } from '@lucide/angular';
import { Website } from '../../models/website.model';
import { WebsiteService } from '../../services/website.service';

@Component({
  selector: 'app-admin-dashboard',
  standalone: true,
  imports: [CommonModule, RouterLink, DatePipe, LucideActivity, LucideGlobe, LucidePause, LucidePlus],
  templateUrl: './admin-dashboard.component.html',
  styleUrl: './admin-dashboard.component.css'
})
export class AdminDashboardComponent implements OnInit {
  private readonly websiteService = inject(WebsiteService);

  protected readonly websites = signal<Website[]>([]);
  protected readonly isLoading = signal(true);
  protected readonly errorMessage = signal<string | null>(null);

  protected readonly totalWebsites = computed(() => this.websites().length);
  protected readonly enabledCount = computed(
    () => this.websites().filter((w) => w.isMonitoringEnabled).length
  );
  protected readonly pausedCount = computed(
    () => this.websites().filter((w) => !w.isMonitoringEnabled).length
  );
  protected readonly onlineCount = computed(
    () => this.websites().filter((w) => w.latestStatus?.isAvailable === true).length
  );
  protected readonly offlineCount = computed(
    () => this.websites().filter((w) => w.latestStatus?.isAvailable === false).length
  );
  protected readonly slowCount = computed(
    () => this.websites().filter((w) => w.latestStatus?.isSlow === true).length
  );

  ngOnInit(): void {
    this.loadWebsites();
  }

  loadWebsites(): void {
    this.isLoading.set(true);
    this.errorMessage.set(null);
    this.websiteService.getAll().subscribe({
      next: (data) => {
        this.websites.set(data);
        this.isLoading.set(false);
      },
      error: () => {
        this.errorMessage.set('Unable to load monitored websites from the backend API.');
        this.isLoading.set(false);
      }
    });
  }
}
