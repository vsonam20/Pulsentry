import { Component, inject } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';

@Component({
  selector: 'app-admin-phase-placeholder',
  standalone: true,
  imports: [RouterLink],
  template: `
    <section style="background: var(--color-surface); border: 1px solid var(--color-border); border-radius: var(--radius-md); padding: 1.75rem; max-width: 680px;">
      <span style="display: inline-block; padding: 0.25rem 0.7rem; border-radius: 999px; background: var(--color-butter-yellow); color: var(--color-burgundy); font-size: 0.78rem; font-weight: 700;">
        {{ phase }}
      </span>
      <h1 style="margin: 0.85rem 0 0.4rem; color: var(--color-burgundy); font-size: 1.45rem;">{{ title }}</h1>
      <p style="margin: 0 0 1.25rem; color: var(--color-text-muted);">{{ description }}</p>
      <a class="btn btn-secondary" routerLink="/admin/dashboard">Back to Dashboard</a>
    </section>
  `
})
export class AdminPhasePlaceholderComponent {
  private readonly route = inject(ActivatedRoute);
  protected readonly title = this.route.snapshot.data['title'] ?? 'Module';
  protected readonly phase = this.route.snapshot.data['phase'] ?? 'Upcoming';
  protected readonly description = this.route.snapshot.data['description'] ?? 'This module is scheduled for an upcoming phase.';
}
