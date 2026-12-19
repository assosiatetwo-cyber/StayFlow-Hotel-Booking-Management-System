import { Routes } from '@angular/router';
import { managementGuard } from './core/auth/management.guard';

export const routes: Routes = [
  {
    path: 'login',
    loadComponent: () => import('./features/auth/login-page').then((module) => module.LoginPage),
  },
  {
    path: 'dashboard',
    canActivate: [managementGuard],
    loadComponent: () =>
      import('./features/dashboard/dashboard-page').then((module) => module.DashboardPage),
  },
  {
    path: 'hotels',
    canActivate: [managementGuard],
    loadComponent: () => import('./features/hotels/hotel-page').then((module) => module.HotelPage),
  },
  {
    path: 'rooms',
    canActivate: [managementGuard],
    loadComponent: () => import('./features/rooms/room-page').then((module) => module.RoomPage),
  },
  {
    path: 'bookings',
    canActivate: [managementGuard],
    loadComponent: () =>
      import('./features/bookings/booking-page').then((module) => module.BookingPage),
  },
  { path: '', pathMatch: 'full', redirectTo: 'dashboard' },
  { path: '**', redirectTo: 'dashboard' },
];
