import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';
import {
  UserListDto,
  UserCreateRequest,
  UserUpdateRequest,
  ChangePasswordRequest,
  UserDropdownDto
} from '../models/user';

@Injectable({
  providedIn: 'root'
})
export class UserService {
  private baseUrl = 'https://localhost:7063/api/users';

  constructor(private http: HttpClient) {}

  private getAuthHeaders(): HttpHeaders {
    const token = localStorage.getItem('token');
    return new HttpHeaders({
      Authorization: `Bearer ${token}`
    });
  }

getUsers(pageNumber: number = 1, pageSize: number = 10, searchTerm: string = ''): Observable<{
  items: UserListDto[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
}> {
  const params = {
    pageNumber: pageNumber.toString(),
    pageSize: pageSize.toString(),
    searchTerm: searchTerm
  };

  return this.http.get<{
    items: UserListDto[];
    totalCount: number;
    pageNumber: number;
    pageSize: number;
  }>(this.baseUrl, {
    headers: this.getAuthHeaders(),
    params
  });
}


  createUser(dto: UserCreateRequest) {
    return this.http.post(this.baseUrl, dto, {
      headers: this.getAuthHeaders()
    });
  }

  updateUser(id: string, dto: UserUpdateRequest) {
    return this.http.put(`${this.baseUrl}/${id}`, dto, {
      headers: this.getAuthHeaders()
    });
  }

  deleteUser(id: string) {
    return this.http.delete(`${this.baseUrl}/${id}`, {
      headers: this.getAuthHeaders()
    });
  }
// Get list of users for AssignedTo dropdown (userId + fullName only)
getUsersForDropdown(): Observable<UserDropdownDto[]> {
  return this.http.get<UserDropdownDto[]>(`${this.baseUrl}/dropdown`, {
    headers: this.getAuthHeaders()
  });
}


  changePassword(id: string, dto: ChangePasswordRequest) {
    return this.http.put(`${this.baseUrl}/${id}/change-password`, dto, {
      headers: this.getAuthHeaders()
    });
  }
    getDashboardStats(): Observable<{
    totalUsers: number;
    activeResources: number;
    roles: { [key: string]: number };
  }> {
    return this.http.get<{
      totalUsers: number;
      activeResources: number;
      roles: { [key: string]: number };
    }>(`${this.baseUrl}/dashboard-stats`, {
      headers: this.getAuthHeaders()
    });
  }
}
