import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { API_ROOT } from '../api/api-root';
import { AuthService } from './auth.service';

export const authInterceptor: HttpInterceptorFn = (request, next) => {
  const isApiRequest = request.url === API_ROOT || request.url.startsWith(`${API_ROOT}/`);
  const token = isApiRequest ? inject(AuthService).getAccessToken() : null;

  if (!token) {
    return next(request);
  }

  return next(
    request.clone({
      setHeaders: { Authorization: `Bearer ${token}` },
    }),
  );
};
