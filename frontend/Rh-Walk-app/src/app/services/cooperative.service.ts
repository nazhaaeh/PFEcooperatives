import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class CooperativeService {
  private apiUrl = 'https://localhost:44376/api/Cooperatives';

  constructor(private http: HttpClient) {}

  getAllCooperatives(filterOn?: string, filterQuery?: string): Observable<any[]> {
    let url = this.apiUrl;
    if (filterOn && filterQuery) {
      url += `?filterOn=${filterOn}&filterQuery=${filterQuery}`;
    }
    return this.http.get<any[]>(url);
  }

  getCooperativeById(id: string): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/${id}`);
  }

  addCooperative(data: any): Observable<any> {
    return this.http.post<any>(this.apiUrl, data);
  }

  updateCooperative(id: string, data: any): Observable<any> {
    return this.http.put<any>(`${this.apiUrl}/${id}`, data);
  }

  deleteCooperative(id: string): Observable<any> {
    return this.http.delete<any>(`${this.apiUrl}/${id}`);
  }
  validateCooperative(id: string, value: boolean): Observable<any> {
    return this.http.patch<any>(`${this.apiUrl}/${id}/validate?value=${value}`, {});
  }
}