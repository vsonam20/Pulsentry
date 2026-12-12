
import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import { environment } from '../../environments/environment';
import { AnalyticsSummary } from '../models/analytics.model';

@Injectable({
  providedIn: 'root'
})
export class AnalyticsService {
  private readonly http = inject(HttpClient);

  private readonly baseUrl = `${environment.apiBaseUrl}/analytics`;

  getAnalytics(
    fromUtc?: string,
    toUtc?: string,
    websiteId?: number
  ): Observable<AnalyticsSummary> {

    let params = new HttpParams();

    if (fromUtc) {
      params = params.set('fromUtc', fromUtc);
    }

    if (toUtc) {
      params = params.set('toUtc', toUtc);
    }

    if (websiteId !== undefined) {
      params = params.set('websiteId', websiteId.toString());
    }

    return this.http.get<AnalyticsSummary>(this.baseUrl, { params });
  }
}
