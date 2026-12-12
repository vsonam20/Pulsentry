import { CommonModule } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { LucideArrowLeft } from '@lucide/angular';
import { WebsiteService } from '../../services/website.service';

@Component({
  selector: 'app-admin-website-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink, LucideArrowLeft],
  templateUrl: './admin-website-form.component.html',
  styleUrl: './admin-website-form.component.css'
})
export class AdminWebsiteFormComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly websiteService = inject(WebsiteService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);

  protected readonly websiteId = signal<number | null>(null);
  protected readonly isEditMode = signal(false);
  protected readonly isLoading = signal(false);
  protected readonly isSubmitting = signal(false);
  protected readonly errorMessage = signal<string | null>(null);

  protected readonly form = this.fb.nonNullable.group({
    name: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(150)]],
    url: ['', [Validators.required, Validators.pattern(/^https?:\/\/.+/i), Validators.maxLength(500)]],
    description: ['', [Validators.maxLength(500)]],
    monitoringIntervalMinutes: [5, [Validators.required, Validators.min(1), Validators.max(1440)]],
    slowResponseThresholdMs: [2000, [Validators.required, Validators.min(100), Validators.max(60000)]],
    expectedStatusPolicy: ['2xx', [Validators.required, Validators.maxLength(100)]],
    isMonitoringEnabled: [true]
  });

  ngOnInit(): void {
    const idParam = this.route.snapshot.paramMap.get('id');
    if (idParam) {
      const parsedId = Number(idParam);
      if (!Number.isNaN(parsedId)) {
        this.websiteId.set(parsedId);
        this.isEditMode.set(true);
        this.loadWebsite(parsedId);
      }
    }
  }

  private loadWebsite(id: number): void {
    this.isLoading.set(true);
    this.websiteService.getById(id).subscribe({
      next: (site) => {
        this.form.patchValue({
          name: site.name,
          url: site.url,
          description: site.description ?? '',
          monitoringIntervalMinutes: site.monitoringIntervalMinutes,
          slowResponseThresholdMs: site.slowResponseThresholdMs,
          expectedStatusPolicy: site.expectedStatusPolicy,
          isMonitoringEnabled: site.isMonitoringEnabled
        });
        this.isLoading.set(false);
      },
      error: () => {
        this.errorMessage.set('Could not load the requested website.');
        this.isLoading.set(false);
      }
    });
  }

  onSubmit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.isSubmitting.set(true);
    this.errorMessage.set(null);

    const raw = this.form.getRawValue();
    const payload = {
      name: raw.name.trim(),
      url: raw.url.trim(),
      description: raw.description.trim() ? raw.description.trim() : null,
      monitoringIntervalMinutes: Number(raw.monitoringIntervalMinutes),
      slowResponseThresholdMs: Number(raw.slowResponseThresholdMs),
      expectedStatusPolicy: raw.expectedStatusPolicy.trim(),
      isMonitoringEnabled: raw.isMonitoringEnabled
    };

    const request$ = this.isEditMode() && this.websiteId() !== null
      ? this.websiteService.update(this.websiteId()!, payload)
      : this.websiteService.create(payload);

    request$.subscribe({
      next: (saved) => {
        this.isSubmitting.set(false);
        this.router.navigate(['/admin/websites', saved.id]);
      },
      error: (err) => {
        this.isSubmitting.set(false);
        this.errorMessage.set(err?.error?.error ?? 'Failed to save website configuration.');
      }
    });
  }
}
