
import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import { environment } from '../../environments/environment';
import {
  CalendarDayDetails,
  CalendarResponse
} from '../models/calendar.model';

@Injectable({
  providedIn: 'root'
})
export class CalendarService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiBaseUrl}/calendar`;

  getCalendar(
    year: number,
    month: number,
    websiteId?: number
  ): Observable<CalendarResponse> {
    let params = new HttpParams()
      .set('year', year.toString())
      .set('month', month.toString());

    if (websiteId !== undefined) {
      params = params.set('websiteId', websiteId.toString());
    }

    return this.http.get<CalendarResponse>(this.baseUrl, { params });
  }

  getDayDetails(
    date: string,
    websiteId?: number
  ): Observable<CalendarDayDetails> {
    let params = new HttpParams()
      .set('date', date);

    if (websiteId !== undefined) {
      params = params.set('websiteId', websiteId.toString());
    }

    return this.http.get<CalendarDayDetails>(
      `${this.baseUrl}/day`,
      { params }
    );
  }
}
