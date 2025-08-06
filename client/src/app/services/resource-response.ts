import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';
import {
  ResourceResponseSubmissionDto,
  ResourceResponseViewDto
} from '../models/resource-response';

@Injectable({
  providedIn: 'root'
})
export class ResourceResponseService {
  private baseUrl = 'https://localhost:7063/api/ResourceResponse';

  constructor(private http: HttpClient) {}

  private authHeaders(): HttpHeaders {
    const token = localStorage.getItem('token')!;
    return new HttpHeaders({ Authorization: `Bearer ${token}` });
  }

  /** POST: Submit responses */
  submit(dto: ResourceResponseSubmissionDto): Observable<{ message: string }> {
    return this.http.post<{ message: string }>(`${this.baseUrl}/submit`, dto, {
      headers: this.authHeaders()
    });
  }

  /** PUT: Update responses */
  update(dto: ResourceResponseSubmissionDto): Observable<any> {
    return this.http.put(`${this.baseUrl}/update`, dto, {
      headers: this.authHeaders()
    });
  }

  /** DELETE: Delete a response by its ID */
  delete(responseId: string): Observable<any> {
    return this.http.delete(`${this.baseUrl}/delete?responseId=${responseId}`, {
      headers: this.authHeaders()
    });
  }

  /** GET: Get a specific response */
  getResponse(
    questionnaireId: string,
    questionId: string,
    resourceId: string,
    respondedBy: string
  ): Observable<ResourceResponseViewDto> {
    const url = `${this.baseUrl}/get?questionnaireId=${questionnaireId}&questionId=${questionId}&resourceId=${resourceId}&respondedBy=${respondedBy}`;
    return this.http.get<ResourceResponseViewDto>(url, {
      headers: this.authHeaders()
    });
  }
}
