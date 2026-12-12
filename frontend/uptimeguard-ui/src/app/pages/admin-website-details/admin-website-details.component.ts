import { CommonModule, DatePipe } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { LucideArrowLeft, LucideExternalLink, LucidePause, LucidePencil, LucidePlay, LucideTrash } from '@lucide/angular';
import { Website } from '../../models/website.model';
import { WebsiteService } from '../../services/website.service';

@Component({
  selector: 'app-admin-website-details',
  standalone: true,
  imports: [
    CommonModule,
    RouterLink,
    DatePipe,
    LucideArrowLeft,
    LucideExternalLink,
    LucidePause,
    LucidePencil,
    LucidePlay,
    LucideTrash
  ],
  templateUrl: './admin-website-details.component.html',
  styleUrl: './admin-website-details.component.css'
})
export class AdminWebsiteDetailsComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly websiteService = inject(WebsiteService);

  protected readonly website = signal<Website | null>(null);
  protected readonly isLoading = signal(true);
  protected readonly isBusy = signal(false);
  protected readonly errorMessage = signal<string | null>(null);

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    if (Number.isNaN(id)) {
      this.errorMessage.set('Invalid website identifier.');
      this.isLoading.set(false);
      return;
    }

    this.websiteService.getById(id).subscribe({
      next: (site) => {
        this.website.set(site);
        this.isLoading.set(false);
      },
      error: () => {
        this.errorMessage.set('Website not found.');
        this.isLoading.set(false);
      }
    });
  }

  toggleMonitoring(): void {
    const site = this.website();
    if (!site) {
      return;
    }

    this.isBusy.set(true);
    this.websiteService.toggleMonitoring(site.id, !site.isMonitoringEnabled).subscribe({
      next: (updated) => {
        this.website.set(updated);
        this.isBusy.set(false);
      },
      error: () => {
        this.errorMessage.set('Failed to update monitoring status.');
        this.isBusy.set(false);
      }
    });
  }

  deleteWebsite(): void {
    const site = this.website();
    if (!site || !confirm(`Delete "${site.name}" (${site.url})?`)) {
      return;
    }

    this.isBusy.set(true);
    this.websiteService.delete(site.id).subscribe({
      next: () => {
        this.router.navigate(['/admin/websites']);
      },
      error: () => {
        this.errorMessage.set('Failed to delete website.');
        this.isBusy.set(false);
      }
    });
  }
}
