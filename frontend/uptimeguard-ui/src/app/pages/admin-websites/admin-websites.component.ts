import { CommonModule, DatePipe } from '@angular/common';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { LucideEye, LucidePause, LucidePencil, LucidePlay, LucidePlus, LucideSearch, LucideTrash } from '@lucide/angular';
import { Website } from '../../models/website.model';
import { WebsiteService } from '../../services/website.service';

@Component({
  selector: 'app-admin-websites',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    RouterLink,
    DatePipe,
    LucideEye,
    LucidePause,
    LucidePencil,
    LucidePlay,
    LucidePlus,
    LucideSearch,
    LucideTrash
  ],
  templateUrl: './admin-websites.component.html',
  styleUrl: './admin-websites.component.css'
})
export class AdminWebsitesComponent implements OnInit {
  private readonly websiteService = inject(WebsiteService);

  protected readonly websites = signal<Website[]>([]);
  protected readonly searchTerm = signal('');
  protected readonly isLoading = signal(true);
  protected readonly busyWebsiteId = signal<number | null>(null);
  protected readonly errorMessage = signal<string | null>(null);

  protected readonly filteredWebsites = computed(() => {
    const query = this.searchTerm().trim().toLowerCase();
    if (!query) {
      return this.websites();
    }

    return this.websites().filter(
      (site) =>
        site.name.toLowerCase().includes(query) ||
        site.url.toLowerCase().includes(query)
    );
  });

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
        this.errorMessage.set('Failed to load monitored websites.');
        this.isLoading.set(false);
      }
    });
  }

  toggleMonitoring(site: Website): void {
    this.busyWebsiteId.set(site.id);
    this.errorMessage.set(null);

    this.websiteService.toggleMonitoring(site.id, !site.isMonitoringEnabled).subscribe({
      next: (updated) => {
        this.websites.update((list) => list.map((w) => (w.id === updated.id ? updated : w)));
        this.busyWebsiteId.set(null);
      },
      error: () => {
        this.errorMessage.set(`Failed to update monitoring status for ${site.name}.`);
        this.busyWebsiteId.set(null);
      }
    });
  }

  deleteWebsite(site: Website): void {
    if (!confirm(`Delete "${site.name}" (${site.url}) and all associated monitoring history?`)) {
      return;
    }

    this.busyWebsiteId.set(site.id);
    this.errorMessage.set(null);

    this.websiteService.delete(site.id).subscribe({
      next: () => {
        this.websites.update((list) => list.filter((w) => w.id !== site.id));
        this.busyWebsiteId.set(null);
      },
      error: () => {
        this.errorMessage.set(`Failed to delete ${site.name}.`);
        this.busyWebsiteId.set(null);
      }
    });
  }
}
