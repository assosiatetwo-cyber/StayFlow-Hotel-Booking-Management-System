import { CanActivateFn, Router } from '@angular/router';
import { inject } from '@angular/core';
import { AuthService } from './auth.service';

export const managementGuard: CanActivateFn = () => {
  const auth = inject(AuthService);
  const router = inject(Router);

  if (!auth.isAuthenticated()) {
    return router.createUrlTree(['/login']);
  }

  if (!auth.hasManagementAccess()) {
    return router.createUrlTree(['/login'], {
      queryParams: { reason: 'management-access' },
    });
  }

  return true;
};
