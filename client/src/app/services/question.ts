import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';
import { QuestionCreateRequest, QuestionUpdateRequest } from '../models/question';

@Injectable({
  providedIn: 'root'
})
export class QuestionService {
  private baseUrl = 'https://localhost:7063/api/question';

  constructor(private http: HttpClient) {}

  private authHeaders(): HttpHeaders {
    const token = localStorage.getItem('token')!;
    return new HttpHeaders({ Authorization: `Bearer ${token}` });
  }

  /** POST create new question */
  create(dto: QuestionCreateRequest): Observable<{ id: string }> {
    return this.http.post<{ id: string }>(this.baseUrl, dto, {
      headers: this.authHeaders()
    });
  }

  /** PUT update question */
  update(id: string, dto: QuestionUpdateRequest): Observable<any> {
    return this.http.put(`${this.baseUrl}/${id}`, dto, {
      headers: this.authHeaders()
    });
  }

  /** DELETE question */
  delete(id: string): Observable<any> {
    return this.http.delete(`${this.baseUrl}/${id}`, {
      headers: this.authHeaders()
    });
  }
}
