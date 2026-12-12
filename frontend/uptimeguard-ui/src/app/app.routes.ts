import { Routes } from '@angular/router';
import { authGuard } from './guards/auth.guard';
import { AdminLayoutComponent } from './layouts/admin-layout/admin-layout.component';
import { PublicLayoutComponent } from './layouts/public-layout/public-layout.component';
import { AdminDashboardComponent } from './pages/admin-dashboard/admin-dashboard.component';
import { AdminLoginComponent } from './pages/admin-login/admin-login.component';
import { AdminWebsiteDetailsComponent } from './pages/admin-website-details/admin-website-details.component';
import { AdminWebsiteFormComponent } from './pages/admin-website-form/admin-website-form.component';
import { AdminWebsitesComponent } from './pages/admin-websites/admin-websites.component';
import { LandingComponent } from './pages/landing/landing.component';
import { PublicCheckerComponent } from './pages/public-checker/public-checker.component';
import { AdminPhasePlaceholderComponent } from './shared/components/admin-phase-placeholder.component';

export const routes: Routes = [
  {
    path: '',
    component: PublicLayoutComponent,
    children: [
      { path: '', component: LandingComponent },
      { path: 'check', component: PublicCheckerComponent },
      { path: 'admin/login', component: AdminLoginComponent }
    ]
  },
  {
    path: 'admin',
    component: AdminLayoutComponent,
    canActivate: [authGuard],
    children: [
      { path: '', pathMatch: 'full', redirectTo: 'dashboard' },
      { path: 'dashboard', component: AdminDashboardComponent },
      { path: 'websites', component: AdminWebsitesComponent },
      { path: 'websites/new', component: AdminWebsiteFormComponent },
      { path: 'websites/:id', component: AdminWebsiteDetailsComponent },
      { path: 'websites/:id/edit', component: AdminWebsiteFormComponent },
      {
        path: 'incidents',
        component: AdminPhasePlaceholderComponent,
        data: { title: 'Incident Management', phase: 'Phase 5', description: 'Confirmed downtime and recovery tracking.' }
      },
      {
        path: 'analytics',
        component: AdminPhasePlaceholderComponent,
        data: { title: 'Analytics & Reports', phase: 'Phase 6', description: 'Uptime percentages, response-time charts, and slow response tracking.' }
      },
      {
        path: 'calendar',
        component: AdminPhasePlaceholderComponent,
        data: { title: 'Status History Calendar', phase: 'Phase 8', description: 'Daily availability heatmap and drill-down checks.' }
      },
      {
        path: 'ssl',
        component: AdminPhasePlaceholderComponent,
        data: { title: 'SSL Certificate Monitoring', phase: 'Phase 9', description: 'TLS certificate expiration and warning levels.' }
      },
      {
        path: 'compare',
        component: AdminPhasePlaceholderComponent,
        data: { title: 'Website Comparison', phase: 'Phase 10', description: 'Side-by-side reliability comparison across websites.' }
      },
      {
        path: 'notifications',
        component: AdminPhasePlaceholderComponent,
        data: { title: 'Notification History', phase: 'Phase 7', description: 'Email alert logs and delivery status.' }
      },
      {
        path: 'settings',
        component: AdminPhasePlaceholderComponent,
        data: { title: 'Notification & Admin Settings', phase: 'Phase 7', description: 'SMTP and monitoring alert configuration.' }
      }
    ]
  },
  { path: '**', redirectTo: '' }
];
