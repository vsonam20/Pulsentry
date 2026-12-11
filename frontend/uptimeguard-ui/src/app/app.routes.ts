import { Routes } from '@angular/router';
import { PublicLayoutComponent } from './layouts/public-layout/public-layout.component';
import { AdminLoginComponent } from './pages/admin-login/admin-login.component';
import { LandingComponent } from './pages/landing/landing.component';
import { PublicCheckerComponent } from './pages/public-checker/public-checker.component';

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
  { path: '**', redirectTo: '' }
];
