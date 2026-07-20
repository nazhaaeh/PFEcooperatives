import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class ProductService {
  private apiUrl = 'https://localhost:44376/api/Products';

  constructor(private http: HttpClient) {}

  getAllProducts(filterOn?: string, filterQuery?: string): Observable<any[]> {
    let url = this.apiUrl;
    if (filterOn && filterQuery) {
      url += `?filterOn=${filterOn}&filterQuery=${filterQuery}`;
    }
    return this.http.get<any[]>(url);
  }

  getProductById(id: string): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/${id}`);
  }

  addProduct(data: any): Observable<any> {
    return this.http.post<any>(this.apiUrl, data);
  }

  updateProduct(id: string, data: any): Observable<any> {
    return this.http.put<any>(`${this.apiUrl}/${id}`, data);
  }

  deleteProduct(id: string): Observable<any> {
    return this.http.delete<any>(`${this.apiUrl}/${id}`);
  }
}