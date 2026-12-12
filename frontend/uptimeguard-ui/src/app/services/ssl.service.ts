
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { SslCheck, SslHistory } from '../models/ssl.model';

@Injectable({
  providedIn: 'root'
})
export class SslService {
  private http = inject(HttpClient);

  private readonly apiUrl = 'http://localhost:5296/api/Ssl';

  getLatestChecks(): Observable<SslCheck[]> {
    return this.http.get<SslCheck[]>(this.apiUrl);
  }

  getHistory(websiteId: number): Observable<SslHistory[]> {
    return this.http.get<SslHistory[]>(
      `${this.apiUrl}/history/${websiteId}`
    );
  }
}
