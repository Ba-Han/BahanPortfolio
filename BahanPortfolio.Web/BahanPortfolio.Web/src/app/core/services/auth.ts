import { Injectable, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';

import { environment } from '../../../environments/environment.development';
import {
  LoginRequest,
  LoginResponse
} from '../models/auth';

@Injectable({
  providedIn: 'root'
})
export class AuthService {

  private readonly apiUrl = `${environment.apiUrl}/auth`;

  private readonly tokenKey = 'portfolio_token';
  private readonly expirationKey = 'portfolio_token_expiration';
  private readonly loggedInSignal = signal(false);

  constructor(
    private http: HttpClient
  ) {
    this.loggedInSignal.set(
      this.checkLoggedIn()
    );
  }


  login(request: LoginRequest): Observable<LoginResponse> {

    return this.http
      .post<LoginResponse>(
        `${this.apiUrl}/login`,
        request
      )
      .pipe(

        tap(response => {

          localStorage.setItem(
            this.tokenKey,
            response.token
          );

          localStorage.setItem(
            this.expirationKey,
            response.expiresAt
          );

          this.loggedInSignal.set(true);

        })

      );
  }


  logout(): void {

    localStorage.removeItem(this.tokenKey);
    localStorage.removeItem(this.expirationKey);
    this.loggedInSignal.set(false);

  }


  getToken(): string | null {

    return localStorage.getItem(this.tokenKey);

  }

  isLoggedIn(): boolean {
    return this.checkLoggedIn();
  }

  get isAuthenticated() {
    return this.loggedInSignal.asReadonly();
  }

  private checkLoggedIn(): boolean {

    const token = this.getToken();

    if (!token) {
      return false;
    }

    const expiration = localStorage.getItem(this.expirationKey);

    if (!expiration) {
      return false;
    }

    const expirationDate = new Date(expiration);

    if (expirationDate <= new Date()) {

      this.removeToken();

      return false;
    }

    return true;
  }

  private removeToken(): void {

    localStorage.removeItem(this.tokenKey);

    localStorage.removeItem(this.expirationKey);
  }

}