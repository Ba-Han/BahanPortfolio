import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment.development';
import { ContactRequest } from '../models/contact-request';

export interface ContactResponse {
  message: string;
}

@Injectable({
  providedIn: 'root'
})
export class ContactService {

  private readonly apiUrl = `${environment.apiUrl}/contact`;
  private readonly adminApiUrl = `${environment.apiUrl}/admin/contact`;

  constructor(
    private http: HttpClient
  ) {
  }

  sendMessage(request: ContactRequest): Observable<ContactResponse> {
    return this.http.post<ContactResponse>(this.apiUrl, request);
  }

  getMessages(): Observable<ContactRequest[]>{
    return this.http.get<ContactRequest[]>( this.adminApiUrl );
  }

  getMessage(id: number): Observable<ContactRequest> {

    return this.http.get<ContactRequest>(
      `${this.adminApiUrl}/${id}`
    );
  }

  markAsRead(id: number): Observable<void> {
    return this.http.patch<void>(
      `${this.adminApiUrl}/${id}/read`,
      {}
    );
  }

  deleteMessage(id: number): Observable<void> {
    return this.http.delete<void>(
      `${this.adminApiUrl}/${id}`
    );
  }
}