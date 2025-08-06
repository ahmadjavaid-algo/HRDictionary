import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import {
  OpenPositionDto,
  OpenPositionCreateRequest,
  OpenPositionUpdateRequest
} from '../models/open-position';
import {
  PagedResponseDto
} from '../models/resource';

@Injectable({
  providedIn: 'root'
})
export class OpenPositionService {
  private baseUrl = 'https://localhost:7063/api/OpenPositions';

  constructor(private http: HttpClient) {}

  private authHeaders(): HttpHeaders {
    const token = localStorage.getItem('token')!;
    return new HttpHeaders({ Authorization: `Bearer ${token}` });
  }

  /** 🔍 Get paginated Open Positions with optional search */
  getOpenPositions(
    page: number,
    size: number,
    search?: string
  ): Observable<PagedResponseDto<OpenPositionDto>> {
    let params = new HttpParams()
      .set('pageNumber', page.toString())
      .set('pageSize', size.toString());

    if (search) {
      params = params.set('searchTerm', search);
    }

    return this.http.get<PagedResponseDto<OpenPositionDto>>(this.baseUrl, {
      headers: this.authHeaders(),
      params
    });
  }

  /** 📄 Get Open Position by ID */
  getOpenPositionById(id: string): Observable<OpenPositionDto> {
    return this.http.get<OpenPositionDto>(`${this.baseUrl}/${id}`, {
      headers: this.authHeaders()
    });
  }

  /** ➕ Create new Open Position */
  createOpenPosition(request: OpenPositionCreateRequest): Observable<any> {
    return this.http.post(this.baseUrl, request, {
      headers: this.authHeaders()
    });
  }

  /** ✏️ Update Open Position */
  updateOpenPosition(id: string, request: OpenPositionUpdateRequest): Observable<any> {
    return this.http.put(`${this.baseUrl}/${id}`, request, {
      headers: this.authHeaders(),
      responseType: 'json'
    });
  }

  /** 🗑️ Delete Open Position */
  deleteOpenPosition(id: string): Observable<any> {
    return this.http.delete(`${this.baseUrl}/${id}`, {
      headers: this.authHeaders(),
      responseType: 'json'
    });
  }

  /** 👤 Get Open Positions assigned to the logged-in user */
  getAssignedOpenPositions(): Observable<OpenPositionDto[]> {
    return this.http.get<OpenPositionDto[]>(`${this.baseUrl}/my-assigned`, {
      headers: this.authHeaders()
    });
  }
}
