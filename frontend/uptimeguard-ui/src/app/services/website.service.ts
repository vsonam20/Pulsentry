import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { CreateWebsiteRequest, UpdateWebsiteRequest, Website } from '../models/website.model';

@Injectable({
  providedIn: 'root'
})
export class WebsiteService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiBaseUrl}/websites`;

  getAll(): Observable<Website[]> {
    return this.http.get<Website[]>(this.baseUrl);
  }

  getById(id: number): Observable<Website> {
    return this.http.get<Website>(`${this.baseUrl}/${id}`);
  }

  create(payload: CreateWebsiteRequest): Observable<Website> {
    return this.http.post<Website>(this.baseUrl, payload);
  }

  update(id: number, payload: UpdateWebsiteRequest): Observable<Website> {
    return this.http.put<Website>(`${this.baseUrl}/${id}`, payload);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }

  toggleMonitoring(id: number, isMonitoringEnabled: boolean): Observable<Website> {
    return this.http.patch<Website>(`${this.baseUrl}/${id}/monitoring`, { isMonitoringEnabled });
  }
}
