import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { HealthStatus } from '../models/health-status.model';

@Injectable({
  providedIn: 'root'
})
export class HealthService {
  private readonly http = inject(HttpClient);
  private readonly apiBaseUrl = environment.apiBaseUrl;

  getSystemHealth(): Observable<HealthStatus> {
    return this.http.get<HealthStatus>(`${this.apiBaseUrl}/health`);
  }
}
