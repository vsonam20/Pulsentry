import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-admin-login',
  standalone: true,
  imports: [RouterLink],
  template: `
    <section class="container" style="padding: 3.5rem 1.25rem; max-width: 520px;">
      <div style="background: var(--color-surface); border: 1px solid var(--color-border); border-radius: var(--radius-lg); padding: 2rem; box-shadow: var(--shadow-sm);">
        <span style="display: inline-block; padding: 0.25rem 0.7rem; border-radius: 999px; background: var(--color-baby-blue); color: var(--color-burgundy); font-size: 0.78rem; font-weight: 700;">
          Scheduled for Phase 2
        </span>
        <h1 style="color: var(--color-burgundy); margin: 0.85rem 0 0.5rem;">Administrator Sign In</h1>
        <p style="color: var(--color-text-muted); margin: 0 0 1.5rem;">
          Secure administrator authentication, protected admin routes, and website management will be implemented in Phase 2.
        </p>
        <a class="btn btn-secondary" routerLink="/">Back to Overview</a>
      </div>
    </section>
  `
})
export class AdminLoginComponent {}
