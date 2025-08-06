import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { TechnologyStackDto } from '../models/techstack';

@Injectable({
  providedIn: 'root'
})
export class TechStackService {
  private baseUrl = 'https://localhost:7063/api/technologystack';

  constructor(private http: HttpClient) {}

  private authHeaders(): HttpHeaders {
    const token = localStorage.getItem('token')!;
    return new HttpHeaders({ Authorization: `Bearer ${token}` });
  }

  /** GET paged list (for Tech Stack page) */
  getPaged(
    pageNumber: number,
    pageSize: number
  ): Observable<TechnologyStackDto[]> {
    const params = new HttpParams()
      .set('pageNumber', pageNumber.toString())
      .set('pageSize', pageSize.toString());
    return this.http.get<TechnologyStackDto[]>(`${this.baseUrl}/paged`, {
      headers: this.authHeaders(),
      params
    });
  }

  /** GET all or filtered for dropdown */
  getForDropdown(searchTerm?: string): Observable<TechnologyStackDto[]> {
    let params = new HttpParams();
    if (searchTerm) {
      params = params.set('searchTerm', searchTerm);
    }
    return this.http.get<TechnologyStackDto[]>(`${this.baseUrl}/dropdown`, {
      headers: this.authHeaders(),
      params
    });
  }

  /** POST new tech */
  create(dto: { name: string }): Observable<any> {
    return this.http.post(this.baseUrl, dto, {
      headers: this.authHeaders()
    });
  }

  /** PUT update tech */
  update(id: string, dto: { name: string }): Observable<any> {
    return this.http.put(`${this.baseUrl}/${id}`, dto, {
      headers: this.authHeaders()
    });
  }

  /** DELETE tech */
  delete(id: string): Observable<any> {
    return this.http.delete(`${this.baseUrl}/${id}`, {
      headers: this.authHeaders()
    });
  }
}
