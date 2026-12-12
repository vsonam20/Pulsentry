import { HttpClient } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { Observable, catchError, finalize, firstValueFrom, map, of, shareReplay, tap } from 'rxjs';
import { environment } from '../../../environments/environment';
import { AdminProfile, AuthResponse, LoginRequest } from '../../models/auth.model';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly authBaseUrl = `${environment.apiBaseUrl}/auth`;

  // Keep short-lived JWT access tokens in memory only (never localStorage).
  private readonly accessTokenSignal = signal<string | null>(null);
  private readonly adminSignal = signal<AdminProfile | null>(null);
  private initialized = false;
  private inFlightRefresh$: Observable<boolean> | null = null;

  readonly currentAdmin = this.adminSignal.asReadonly();
  readonly isAuthenticated = computed(() => !!this.accessTokenSignal() && !!this.adminSignal());

  getAccessToken(): string | null {
    return this.accessTokenSignal();
  }

  login(request: LoginRequest): Observable<AuthResponse> {
    return this.http
      .post<AuthResponse>(`${this.authBaseUrl}/login`, request, { withCredentials: true })
      .pipe(
        tap((response) => {
          this.accessTokenSignal.set(response.accessToken);
          this.adminSignal.set(response.admin);
          this.initialized = true;
        })
      );
  }

  refreshAccessToken(): Observable<boolean> {
    if (this.inFlightRefresh$) {
      return this.inFlightRefresh$;
    }

    this.inFlightRefresh$ = this.http
      .post<AuthResponse>(`${this.authBaseUrl}/refresh`, {}, { withCredentials: true })
      .pipe(
        tap((response) => {
          this.accessTokenSignal.set(response.accessToken);
          this.adminSignal.set(response.admin);
          this.initialized = true;
        }),
        map(() => true),
        catchError(() => {
          this.clearMemorySession();
          this.initialized = true;
          return of(false);
        }),
        finalize(() => {
          this.inFlightRefresh$ = null;
        }),
        shareReplay(1)
      );

    return this.inFlightRefresh$;
  }

  async ensureSessionRestored(): Promise<boolean> {
    if (this.isAuthenticated()) {
      return true;
    }

    if (this.initialized) {
      return false;
    }

    return firstValueFrom(this.refreshAccessToken());
  }

  logout(): Observable<void> {
    return this.http
      .post<void>(`${this.authBaseUrl}/logout`, {}, { withCredentials: true })
      .pipe(
        catchError(() => of(void 0)),
        tap(() => {
          this.clearMemorySession();
          this.initialized = true;
        })
      );
  }

  clearMemorySession(): void {
    this.accessTokenSignal.set(null);
    this.adminSignal.set(null);
  }
}
