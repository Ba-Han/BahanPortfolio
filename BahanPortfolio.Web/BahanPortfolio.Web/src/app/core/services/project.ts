import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment.development';
import { Project } from '../models/project';
import { ProjectRequest } from '../models/project-request';

@Injectable({
  providedIn: 'root'
})
export class ProjectService {

  private readonly apiUrl = `${environment.apiUrl}/projects`;
  private readonly adminApiUrl = `${environment.apiUrl}/admin/projects`;

  constructor(private http: HttpClient) {
  }

  // PUBLIC API
  getProjects(): Observable<Project[]> {
    return this.http.get<Project[]>(this.apiUrl);
  }

  getProject(id: number): Observable<Project> {
    return this.http.get<Project>(`${this.apiUrl}/${id}`);
  }

  // ADMIN API
  getAdminProjects(): Observable<Project[]> {
    return this.http.get<Project[]>(
      this.adminApiUrl
    );
  }

  getAdminProject(id: number): Observable<Project> {
    return this.http.get<Project>(
      `${this.adminApiUrl}/${id}`
    );
  }

  createProject(project: ProjectRequest): Observable<Project> {
    return this.http.post<Project>(
      this.adminApiUrl,
      project
    );
  }

  updateProject(id: number, project: ProjectRequest): Observable<Project> {
    return this.http.patch<Project>(
      `${this.adminApiUrl}/${id}`,
      project
    );
  }

  deleteProject(id: number): Observable<void> {
    return this.http.delete<void>(
      `${this.adminApiUrl}/${id}`
    );
  }

  uploadProjectImage(file: File): Observable<{ message: string; imageUrl: string }> {

    const formData = new FormData();

    formData.append('File', file);

    return this.http.post<{ message: string; imageUrl: string }> (
      `${this.adminApiUrl}/upload-image`,
      formData
    );
  }

}