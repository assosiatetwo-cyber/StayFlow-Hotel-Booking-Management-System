import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { afterEach, beforeEach, describe, expect, it } from 'vitest';
import { AuthService } from './auth.service';
import { AuthenticationResponse } from './auth.models';

describe('AuthService', () => {
  let auth: AuthService;
  let httpTesting: HttpTestingController;

  beforeEach(() => {
    sessionStorage.clear();
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    auth = TestBed.inject(AuthService);
    httpTesting = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpTesting.verify();
    sessionStorage.clear();
  });

  it('stores the returned session and grants management access to managers', () => {
    let response: AuthenticationResponse | undefined;
    auth.login({ email: 'manager@stayflow.local', password: 'Test-password!23' }).subscribe({
      next: (result) => (response = result),
    });

    httpTesting.expectOne('/api/auth/login').flush(createSession(['Manager']));

    expect(response?.accessToken).toBe('manager-token');
    expect(auth.isAuthenticated()).toBe(true);
    expect(auth.hasManagementAccess()).toBe(true);
    expect(auth.getAccessToken()).toBe('manager-token');
  });

  it('authenticates customers without granting dashboard access', () => {
    auth.login({ email: 'guest@stayflow.local', password: 'Test-password!23' }).subscribe();

    httpTesting.expectOne('/api/auth/login').flush(createSession(['Customer']));

    expect(auth.isAuthenticated()).toBe(true);
    expect(auth.hasManagementAccess()).toBe(false);
  });
});

function createSession(roles: string[]): AuthenticationResponse {
  return {
    userId: 7,
    email: 'manager@stayflow.local',
    displayName: 'StayFlow Manager',
    roles,
    accessToken: 'manager-token',
    expiresAtUtc: new Date(Date.now() + 60_000).toISOString(),
  };
}
