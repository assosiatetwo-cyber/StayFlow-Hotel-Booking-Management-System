import type { BookingStatus } from '../../../core/models/booking-status.model';

export type { BookingStatus } from '../../../core/models/booking-status.model';

export interface RecentBooking {
  id: number;
  guestName: string;
  hotelName: string;
  roomNumber: string;
  checkIn: string;
  checkOut: string;
  totalPrice: number;
  status: BookingStatus;
}

export interface DashboardSummary {
  asOfUtcDate: string;
  revenueMonth: string;
  totalBookings: number;
  activeHotels: number;
  activeRooms: number;
  occupiedRoomsToday: number;
  occupancyRatePercent: number;
  confirmedBookingValueThisMonth: number;
  recentBookings: RecentBooking[];
}
