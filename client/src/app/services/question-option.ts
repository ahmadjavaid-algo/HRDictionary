import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';
import { QuestionOptionCreateRequest, QuestionOptionUpdateRequest } from '../models/questionoption';
import { QuestionOptionDto } from '../models/questionoption'; // if you have a full DTO shape

@Injectable({
  providedIn: 'root'
})
export class QuestionOptionService {
  private baseUrl = 'https://localhost:7063/api/QuestionOption';

  constructor(private http: HttpClient) {}

  private authHeaders(): HttpHeaders {
    const token = localStorage.getItem('token')!;
    return new HttpHeaders({ Authorization: `Bearer ${token}` });
  }

  /** GET option by ID */
  getById(id: string): Observable<QuestionOptionDto> {
    return this.http.get<QuestionOptionDto>(`${this.baseUrl}/${id}`, {
      headers: this.authHeaders()
    });
  }

  /** POST add new option */
  addOption(questionId: string, dto: QuestionOptionCreateRequest): Observable<{ optionId: string }> {
    return this.http.post<{ optionId: string }>(`${this.baseUrl}/${questionId}`, dto, {
      headers: this.authHeaders()
    });
  }

  /** PUT update option */
  updateOption(id: string, dto: QuestionOptionUpdateRequest): Observable<any> {
    return this.http.put(`${this.baseUrl}/${id}`, dto, {
      headers: this.authHeaders()
    });
  }

  /** DELETE option */
  deleteOption(id: string): Observable<any> {
    return this.http.delete(`${this.baseUrl}/${id}`, {
      headers: this.authHeaders()
    });
  }
}
