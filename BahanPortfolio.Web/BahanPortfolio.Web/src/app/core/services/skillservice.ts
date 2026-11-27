import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment.development';
import { Skill } from '../models/skill';
import { SkillRequest } from '../models/skill-request';

@Injectable({
  providedIn: 'root'
})
export class SkillService {
  private apiUrl = `${environment.apiUrl}/skills`;
  private readonly adminApiUrl = `${environment.apiUrl}/adminskills`;

  constructor(private http: HttpClient) {
  }

  getPublicSkills(): Observable<Skill[]> {
    return this.http.get<Skill[]>(this.apiUrl);
  }

  getAdminSkills(): Observable<Skill[]> {
    return this.http.get<Skill[]>(`${this.adminApiUrl}/admin`);
  }

  createSkill(request: SkillRequest): Observable<Skill> {
    return this.http.post<Skill>(`${this.adminApiUrl}/admin`, request);
  }

  updateSkill(id: number, request: SkillRequest): Observable<void> {
    return this.http.patch<void>(`${this.adminApiUrl}/admin/${id}`, request);
  }

  deleteSkill(id: number): Observable<void> {
    return this.http.delete<void>(`${this.adminApiUrl}/admin/${id}`);
  }
}