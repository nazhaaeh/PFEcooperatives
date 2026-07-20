import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class ContactService {
  private apiUrl = 'https://localhost:44376/api/ContactRequests';

  constructor(private http: HttpClient) {}

  sendRequest(data: any): Observable<any> {
    return this.http.post<any>(this.apiUrl, data);
  }

  // Pour plus tard : la coopérative consulte ses demandes reçues
  getByCooperative(cooperativeId: string): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}?cooperativeId=${cooperativeId}`);
  }
}