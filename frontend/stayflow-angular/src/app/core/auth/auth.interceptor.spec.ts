import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { afterEach, beforeEach, describe, expect, it } from 'vitest';
import { authInterceptor } from './auth.interceptor';
import { AuthService } from './auth.service';
import { AuthenticationResponse } from './auth.models';

describe('authInterceptor', () => {
  let auth: AuthService;
  let http: HttpClient;
  let httpTesting: HttpTestingController;

  beforeEach(() => {
    sessionStorage.clear();
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(withInterceptors([authInterceptor])),
        provideHttpClientTesting(),
      ],
    });
    auth = TestBed.inject(AuthService);
    http = TestBed.inject(HttpClient);
    httpTesting = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpTesting.verify();
    sessionStorage.clear();
  });

  it('attaches the bearer token only to StayFlow API requests', () => {
    auth.login({ email: 'manager@stayflow.local', password: 'Test-password!23' }).subscribe();
    httpTesting.expectOne('/api/auth/login').flush(createSession());

    http.get('/api/dashboard/summary').subscribe();
    const apiRequest = httpTesting.expectOne('/api/dashboard/summary');
    expect(apiRequest.request.headers.get('Authorization')).toBe('Bearer manager-token');
    apiRequest.flush({});

    http.get('https://example.test/availability').subscribe();
    const externalRequest = httpTesting.expectOne('https://example.test/availability');
    expect(externalRequest.request.headers.has('Authorization')).toBe(false);
    externalRequest.flush({});
  });
});

function createSession(): AuthenticationResponse {
  return {
    userId: 7,
    email: 'manager@stayflow.local',
    displayName: 'StayFlow Manager',
    roles: ['Manager'],
    accessToken: 'manager-token',
    expiresAtUtc: new Date(Date.now() + 60_000).toISOString(),
  };
}
