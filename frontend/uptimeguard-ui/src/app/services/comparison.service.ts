
import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ComparisonResponse } from '../models/comparison.model';

@Injectable({
  providedIn: 'root'
})
export class ComparisonService {
  private http = inject(HttpClient);

  private readonly apiUrl =
    'http://localhost:5296/api/Comparison';

  getComparison(
    fromUtc: string,
    toUtc: string
  ): Observable<ComparisonResponse> {
    const params = new HttpParams()
      .set('fromUtc', fromUtc)
      .set('toUtc', toUtc);

    return this.http.get<ComparisonResponse>(
      this.apiUrl,
      { params }
    );
  }
}
