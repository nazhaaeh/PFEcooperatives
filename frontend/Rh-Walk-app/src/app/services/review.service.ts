import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class ReviewService {
  private apiUrl = 'https://localhost:44376/api/Reviews';

  constructor(private http: HttpClient) {}

  // Avis d'une cible (coopérative ou produit)
  getReviews(targetType: string, targetId: string): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}?targetType=${targetType}&targetId=${targetId}`);
  }

  // Note moyenne d'une cible
  getAverage(targetType: string, targetId: string): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/average?targetType=${targetType}&targetId=${targetId}`);
  }

  addReview(data: any): Observable<any> {
    return this.http.post<any>(this.apiUrl, data);
  }
}