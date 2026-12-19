import { HttpClient } from '@angular/common/http';
import { Injectable, inject, signal } from '@angular/core';
import { Observable, tap } from 'rxjs';
import { API_ROOT } from '../api/api-root';
import { AuthenticationResponse, LoginCredentials } from './auth.models';

const SESSION_STORAGE_KEY = 'stayflow.auth-session';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly session = signal<AuthenticationResponse | null>(this.readSession());
  readonly currentSession = this.session.asReadonly();

  login(credentials: LoginCredentials): Observable<AuthenticationResponse> {
    return this.http
      .post<AuthenticationResponse>(`${API_ROOT}/auth/login`, credentials)
      .pipe(tap((response) => this.saveSession(response)));
  }

  isAuthenticated(): boolean {
    const session = this.session();
    return session !== null && Date.parse(session.expiresAtUtc) > Date.now();
  }

  hasManagementAccess(): boolean {
    const roles = this.session()?.roles ?? [];
    return this.isAuthenticated() && (roles.includes('Admin') || roles.includes('Manager'));
  }

  getAccessToken(): string | null {
    return this.isAuthenticated() ? (this.session()?.accessToken ?? null) : null;
  }

  logout(): void {
    sessionStorage.removeItem(SESSION_STORAGE_KEY);
    this.session.set(null);
  }

  private saveSession(response: AuthenticationResponse): void {
    sessionStorage.setItem(SESSION_STORAGE_KEY, JSON.stringify(response));
    this.session.set(response);
  }

  private readSession(): AuthenticationResponse | null {
    const serializedSession = sessionStorage.getItem(SESSION_STORAGE_KEY);
    if (!serializedSession) {
      return null;
    }

    let parsedSession: unknown;
    try {
      parsedSession = JSON.parse(serializedSession);
    } catch (error) {
      if (!(error instanceof SyntaxError)) {
        throw error;
      }

      sessionStorage.removeItem(SESSION_STORAGE_KEY);
      return null;
    }

    if (isAuthenticationResponse(parsedSession)) {
      return parsedSession;
    }

    sessionStorage.removeItem(SESSION_STORAGE_KEY);
    return null;
  }
}

function isAuthenticationResponse(value: unknown): value is AuthenticationResponse {
  return (
    typeof value === 'object' &&
    value !== null &&
    'userId' in value &&
    typeof value.userId === 'number' &&
    'email' in value &&
    typeof value.email === 'string' &&
    'displayName' in value &&
    typeof value.displayName === 'string' &&
    'roles' in value &&
    Array.isArray(value.roles) &&
    value.roles.every((role: unknown) => typeof role === 'string') &&
    'accessToken' in value &&
    typeof value.accessToken === 'string' &&
    'expiresAtUtc' in value &&
    typeof value.expiresAtUtc === 'string' &&
    !Number.isNaN(Date.parse(value.expiresAtUtc))
  );
}
