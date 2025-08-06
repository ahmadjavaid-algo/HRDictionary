import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import {
  ResourceListDto,
  ResourceCreateRequest,
  ResourceUpdateRequest,
  PagedResponseDto,
  InterviewDto,
  InterviewCreateRequest,
  InterviewUpdateRequest
} from '../models/resource';
import { QuestionnaireDto } from '../models/questionnaire';
import { ChartSegmentDto } from '../models/resource';


@Injectable({
  providedIn: 'root'
})
export class ResourceService {
  private baseUrl = 'https://localhost:7063/api/resources';

  constructor(private http: HttpClient) {}

  private authHeaders(): HttpHeaders {
    const token = localStorage.getItem('token')!;
    return new HttpHeaders({ Authorization: `Bearer ${token}` });
  }

  /** GET paged (+ optional searchTerm) */
  getResources(
    pageNumber: number,
    pageSize: number,
    searchTerm?: string
  ): Observable<PagedResponseDto<ResourceListDto>> {
    let params = new HttpParams()
      .set('pageNumber', pageNumber.toString())
      .set('pageSize', pageSize.toString());
    if (searchTerm) {
      params = params.set('searchTerm', searchTerm);
    }
    return this.http.get<PagedResponseDto<ResourceListDto>>(this.baseUrl, {
      headers: this.authHeaders(),
      params
    });
  }

  /** POST create resource without file */
  createResource(dto: ResourceCreateRequest): Observable<any> {
    return this.http.post(this.baseUrl, dto, {
      headers: this.authHeaders()
    });
  }

  /** POST create resource with file */
createResourceWithFile(formData: FormData): Observable<any> {
  return this.http.post(`${this.baseUrl}`, formData, {
    headers: this.authHeaders()
  });
}


  /** PUT update resource without file */
  updateResource(id: string, dto: ResourceUpdateRequest): Observable<any> {
    return this.http.put(`${this.baseUrl}/${id}`, dto, {
      headers: this.authHeaders(),
      responseType: 'text' as 'json'
    });
  }

  /** PUT update resource with file */
updateResourceWithFile(id: string, formData: FormData): Observable<any> {
  return this.http.put(`${this.baseUrl}/${id}`, formData, {
    headers: this.authHeaders()
  });
}

  /** DELETE soft-delete resource */
  deleteResource(id: string): Observable<any> {
    return this.http.delete(`${this.baseUrl}/${id}`, {
      headers: this.authHeaders(),
      responseType: 'text' as 'json'
    });
  }

  /** 🔍 Get interviews of a resource */
  getInterviewsByResourceId(resourceId: string): Observable<InterviewDto[]> {
    return this.http.get<InterviewDto[]>(`${this.baseUrl}/${resourceId}/interviews`, {
      headers: this.authHeaders()
    });
  }

  /** ➕ Add interview to resource */
  addInterview(resourceId: string, request: InterviewCreateRequest): Observable<{ message: string; interviewId: string }> {
    return this.http.post<{ message: string; interviewId: string }>(
      `${this.baseUrl}/${resourceId}/interviews`,
      request,
      { headers: this.authHeaders() }
    );
  }
getAssignedQuestionnaires(resourceId: string): Observable<QuestionnaireDto[]> {
  return this.http.get<QuestionnaireDto[]>(
    `${this.baseUrl}/${resourceId}/questionnaires`,
    { headers: this.authHeaders() }
  );
}
unassignQuestionnaire(resourceId: string, questionnaireId: string): Observable<void> {
  return this.http.delete<void>(`https://localhost:7063/api/resources/${resourceId}/questionnaires/${questionnaireId}`, {
    headers: this.authHeaders()
  });
}

  /** ✏️ Update interview */
  updateInterview(interviewId: string, request: InterviewUpdateRequest): Observable<string> {
    return this.http.put(`${this.baseUrl}/interviews/${interviewId}`, request, {
      headers: this.authHeaders(),
      responseType: 'text'
    });
  }

  /** 🗑️ Soft-delete interview */
  deleteInterview(interviewId: string): Observable<string> {
    return this.http.delete(`${this.baseUrl}/interviews/${interviewId}`, {
      headers: this.authHeaders(),
      responseType: 'text'
    });
  }
  /** 📊 Get experience chart data */
getExperienceChart(): Observable<ChartSegmentDto[]> {
  return this.http.get<ChartSegmentDto[]>(
    `${this.baseUrl}/chart/experience`,
    { headers: this.authHeaders() }
  );
}

/** 📊 Get top tech stacks chart data */
getTechStackChart(): Observable<ChartSegmentDto[]> {
  return this.http.get<ChartSegmentDto[]>(
    `${this.baseUrl}/chart/techstacks`,
    { headers: this.authHeaders() }
  );
}

}
