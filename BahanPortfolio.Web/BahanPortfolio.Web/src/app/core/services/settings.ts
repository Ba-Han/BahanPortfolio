import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment.development';
import { Settings } from '../models/setting';
import { SettingsRequest } from '../models/settings-request';

@Injectable({
  providedIn: 'root'
})
export class SettingsService {
  private readonly adminApiUrl = `${environment.apiUrl}/admin/settings`;
  private readonly publicApiUrl = `${environment.apiUrl}/settings`;

  constructor(private http: HttpClient) {}

  getPublicSettings(): Observable<Settings> {
    return this.http.get<Settings>(this.publicApiUrl);
  }

  getAdminSettings(): Observable<Settings[]> {
    return this.http.get<Settings[]>(this.adminApiUrl);
  }

  // Single multipart/form-data POST
  createSettings(
    request: SettingsRequest,
    profileImageFile?: File | null,
    cvFile?: File | null
  ): Observable<Settings> {
    const formData = this.buildFormData(request, profileImageFile, cvFile);
    return this.http.post<Settings>(this.adminApiUrl, formData);
  }

  // Single multipart/form-data PATCH
  updateSettings(
    id: number,
    request: Partial<SettingsRequest>,
    profileImageFile?: File | null,
    cvFile?: File | null
  ): Observable<Settings> {
    const formData = this.buildFormData(request, profileImageFile, cvFile);
    return this.http.patch<Settings>(`${this.adminApiUrl}/${id}`, formData);
  }

  deleteSettings(id: number): Observable<void> {
    return this.http.delete<void>(`${this.adminApiUrl}/delete/${id}`);
  }

  private buildFormData(
    request: Partial<SettingsRequest>,
    profileImageFile?: File | null,
    cvFile?: File | null
  ): FormData {
    const formData = new FormData();

    if (request.eyebrowTitle !== undefined) {
      formData.append('EyebrowTitle', request.eyebrowTitle);
    }
    if (request.fullName !== undefined) {
      formData.append('FullName', request.fullName);
    }
    if (request.heroHeadline !== undefined) {
      formData.append('HeroHeadline', request.heroHeadline);
    }
    if (request.heroDescription !== undefined) {
      formData.append('HeroDescription', request.heroDescription);
    }
    if (request.technicalDisplayList !== undefined) {
      formData.append('TechnicalDisplayList', request.technicalDisplayList);
    }
    if (request.footerCopyrightText !== undefined) {
      formData.append('FooterCopyrightText', request.footerCopyrightText);
    }
    if (request.email !== undefined) {
      formData.append('Email', request.email);
    }
    if (request.isActive !== undefined) {
      formData.append('IsActive', String(request.isActive));
    }

    // Optional URL fields
    if (request.cvUrl?.trim()) {
      formData.append('CvUrl', request.cvUrl.trim());
    }
    if (request.profileImageUrl?.trim()) {
      formData.append('ProfileImageUrl', request.profileImageUrl.trim());
    }
    if (request.githubUrl?.trim()) {
      formData.append('GithubUrl', request.githubUrl.trim());
    }
    if (request.linkedInUrl?.trim()) {
      formData.append('LinkedInUrl', request.linkedInUrl.trim());
    }

    // Binary file fields matching Swagger parameter names
    if (profileImageFile) {
      formData.append('ProfileImageFile', profileImageFile, profileImageFile.name);
    }
    if (cvFile) {
      formData.append('CvFile', cvFile, cvFile.name);
    }

    return formData;
  }
}