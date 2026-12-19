export interface LoginCredentials {
  email: string;
  password: string;
}

export interface AuthenticationResponse {
  userId: number;
  email: string;
  displayName: string;
  roles: string[];
  accessToken: string;
  expiresAtUtc: string;
}
