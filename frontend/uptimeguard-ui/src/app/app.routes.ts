
import { Routes } from '@angular/router';

import { authGuard } from './guards/auth.guard';

import { AdminLayoutComponent } from './layouts/admin-layout/admin-layout.component';
import { PublicLayoutComponent } from './layouts/public-layout/public-layout.component';

import { AdminDashboardComponent } from './pages/admin-dashboard/admin-dashboard.component';
import { AdminLoginComponent } from './pages/admin-login/admin-login.component';
import { AdminWebsiteDetailsComponent } from './pages/admin-website-details/admin-website-details.component';
import { AdminWebsiteFormComponent } from './pages/admin-website-form/admin-website-form.component';
import { AdminIncidentsComponent } from './pages/admin-incidents/admin-incidents.component';
import { AdminWebsitesComponent } from './pages/admin-websites/admin-websites.component';
import { AdminSslComponent } from './pages/admin-ssl/admin-ssl.component';
import { AdminComparisonComponent } from './pages/admin-comparison/admin-comparison.component';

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
        component: AdminIncidentsComponent
      },

      {
        path: 'analytics',
        loadComponent: () =>
          import('./pages/admin-analytics/admin-analytics.component')
            .then(m => m.AdminAnalyticsComponent)
      },

      {
        path: 'calendar',
        loadComponent: () =>
          import('./pages/admin-calendar/admin-calendar.component')
            .then(m => m.AdminCalendarComponent)
      },

      {
        path: 'ssl',
        component: AdminSslComponent
      },

      {
        path: 'compare',
        component: AdminComparisonComponent
      },

      {
        path: 'notifications',
        component: AdminPhasePlaceholderComponent,
        data: {
          title: 'Notification History',
          phase: 'Phase 7',
          description: 'Email alert logs and delivery status.'
        }
      },

      {
        path: 'settings',
        component: AdminPhasePlaceholderComponent,
        data: {
          title: 'Notification & Admin Settings',
          phase: 'Phase 7',
          description: 'SMTP and monitoring alert configuration.'
        }
      }
    ]
  },

  { path: '**', redirectTo: '' }
];
