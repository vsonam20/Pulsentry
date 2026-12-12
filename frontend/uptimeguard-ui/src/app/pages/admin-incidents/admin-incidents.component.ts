
import { CommonModule, DatePipe } from '@angular/common';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { Incident, IncidentFilter } from '../../models/incident.model';
import { IncidentService } from '../../services/incident.service';

@Component({
  selector: 'app-admin-incidents',
  standalone: true,
  imports: [CommonModule, DatePipe],
  templateUrl: './admin-incidents.component.html',
  styleUrl: './admin-incidents.component.css'
})
export class AdminIncidentsComponent implements OnInit {
  private readonly incidentService = inject(IncidentService);

  protected readonly incidents = signal<Incident[]>([]);
  protected readonly isLoading = signal(true);
  protected readonly errorMessage = signal<string | null>(null);
  protected readonly activeFilter = signal<IncidentFilter>('All');

  protected readonly totalCount = computed(() => this.incidents().length);

  protected readonly openCount = computed(() =>
    this.incidents().filter(i => i.status.toLowerCase() === 'open').length
  );

  protected readonly resolvedCount = computed(() =>
    this.incidents().filter(i => i.status.toLowerCase() === 'resolved').length
  );

  protected readonly filteredIncidents = computed(() => {
    const filter = this.activeFilter();

    if (filter === 'All') {
      return this.incidents();
    }

    return this.incidents().filter(
      i => i.status.toLowerCase() === filter.toLowerCase()
    );
  });

  ngOnInit(): void {
    this.loadIncidents();
  }

  loadIncidents(): void {
    this.isLoading.set(true);
    this.errorMessage.set(null);

    this.incidentService.getAll().subscribe({
      next: (data) => {
        this.incidents.set(data);
        this.isLoading.set(false);
      },
      error: (error) => {
        this.errorMessage.set(
          error.status === 401 || error.status === 403
            ? 'Your admin session has expired. Please sign in again.'
            : 'Unable to load incident history. Please try again.'
        );
        this.isLoading.set(false);
      }
    });
  }

  setFilter(filter: IncidentFilter): void {
    this.activeFilter.set(filter);
  }

  formatDuration(seconds: number | null): string {
    if (seconds === null || seconds === undefined) {
      return 'Not recovered';
    }

    const days = Math.floor(seconds / 86400);
    const hours = Math.floor((seconds % 86400) / 3600);
    const minutes = Math.floor((seconds % 3600) / 60);
    const remainingSeconds = seconds % 60;

    const parts: string[] = [];

    if (days > 0) parts.push(`${days}d`);
    if (hours > 0) parts.push(`${hours}h`);
    if (minutes > 0) parts.push(`${minutes}m`);

    if (remainingSeconds > 0 || parts.length === 0) {
      parts.push(`${remainingSeconds}s`);
    }

    return parts.join(' ');
  }
}
