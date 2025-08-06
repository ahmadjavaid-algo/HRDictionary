import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import {
  QuestionnaireDto,
  QuestionnaireDetailDto,
  QuestionnaireCreateDto,
  QuestionnaireUpdateDto
} from '../models/questionnaire';

@Injectable({
  providedIn: 'root'
})
export class QuestionnaireService {
  private baseUrl = 'https://localhost:7063/api/questionnaire';

  constructor(private http: HttpClient) {}

  private authHeaders(): HttpHeaders {
    const token = localStorage.getItem('token')!;
    return new HttpHeaders({ Authorization: `Bearer ${token}` });
  }
  /** GET all questionnaires (for dropdowns etc.) */
getAll(): Observable<QuestionnaireDto[]> {
  return this.http.get<QuestionnaireDto[]>(`${this.baseUrl}/all`, {
    headers: this.authHeaders()
  });
}

  /** GET paged list of questionnaires */
  getPaged(page: number, size: number, search?: string): Observable<{ items: QuestionnaireDto[]; totalCount: number }> {
    let params = new HttpParams()
      .set('page', page.toString())
      .set('size', size.toString());

    if (search) {
      params = params.set('search', search);
    }

    return this.http.get<{ items: QuestionnaireDto[]; totalCount: number }>(this.baseUrl, {
      headers: this.authHeaders(),
      params
    });
  }

  /** GET full detail of a single questionnaire by ID */
  getById(id: string): Observable<QuestionnaireDetailDto> {
    return this.http.get<QuestionnaireDetailDto>(`${this.baseUrl}/${id}`, {
      headers: this.authHeaders()
    });
  }

  /** POST create a new questionnaire */
  create(dto: QuestionnaireCreateDto): Observable<any> {
    return this.http.post(`${this.baseUrl}`, dto, {
      headers: this.authHeaders()
    });
  }

  /** PUT update an existing questionnaire */
  update(id: string, dto: QuestionnaireUpdateDto): Observable<any> {
    return this.http.put(`${this.baseUrl}/${id}`, dto, {
      headers: this.authHeaders()
    });
  }

  /** DELETE a questionnaire */
  delete(id: string): Observable<any> {
    return this.http.delete(`${this.baseUrl}/${id}`, {
      headers: this.authHeaders()
    });
  }
}
