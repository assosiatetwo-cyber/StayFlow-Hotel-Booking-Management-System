import { PagedResponse } from '../../../core/api/paged-response.model';

import type { BookingStatus } from '../../../core/models/booking-status.model';

export type { BookingStatus } from '../../../core/models/booking-status.model';

export type BookingSortBy = 'CheckIn' | 'CheckOut' | 'Status';

export interface Booking {
  id: number;
  roomId: number;
  guestId: number;
  checkIn: string;
  checkOut: string;
  nights: number;
  pricePerNight: number;
  totalPrice: number;
  status: BookingStatus;
}

export interface BookingSearchQuery {
  guestId: number | null;
  roomId: number | null;
  status: BookingStatus | null;
  checkInFrom: string;
  checkInTo: string;
  page: number;
  pageSize: number;
  sortBy: BookingSortBy;
  descending: boolean;
}

export type PagedBookings = PagedResponse<Booking>;
