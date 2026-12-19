import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { afterEach, beforeEach, describe, expect, it } from 'vitest';
import { BookingApiService } from './booking-api.service';
import { Booking, BookingSearchQuery, PagedBookings } from '../models/booking.models';

describe('BookingApiService', () => {
  let bookingApi: BookingApiService;
  let httpTesting: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    bookingApi = TestBed.inject(BookingApiService);
    httpTesting = TestBed.inject(HttpTestingController);
  });

  afterEach(() => httpTesting.verify());

  it('sends management filters, sorting, and pagination to the API', () => {
    const query: BookingSearchQuery = {
      guestId: 31,
      roomId: 8,
      status: 'Pending',
      checkInFrom: '2026-07-01',
      checkInTo: '2026-07-31',
      page: 2,
      pageSize: 10,
      sortBy: 'CheckIn',
      descending: true,
    };
    let response: PagedBookings | undefined;

    bookingApi.search(query).subscribe((result) => (response = result));

    const request = httpTesting.expectOne(
      (candidate) =>
        candidate.method === 'GET' &&
        candidate.url === '/api/bookings' &&
        candidate.params.get('guestId') === '31' &&
        candidate.params.get('roomId') === '8' &&
        candidate.params.get('status') === 'Pending' &&
        candidate.params.get('checkInFrom') === '2026-07-01' &&
        candidate.params.get('checkInTo') === '2026-07-31' &&
        candidate.params.get('page') === '2' &&
        candidate.params.get('pageSize') === '10' &&
        candidate.params.get('sortBy') === 'CheckIn' &&
        candidate.params.get('descending') === 'true',
    );
    request.flush({
      items: [createBooking()],
      page: 2,
      pageSize: 10,
      totalCount: 11,
      totalPages: 2,
    });

    expect(response?.items[0].id).toBe(17);
    expect(response?.totalCount).toBe(11);
  });

  it('uses the booking lifecycle endpoints', () => {
    let confirmed: Booking | undefined;
    bookingApi.confirm(17).subscribe((booking) => (confirmed = booking));
    const confirmRequest = httpTesting.expectOne('/api/bookings/17/confirm');
    expect(confirmRequest.request.method).toBe('PATCH');
    expect(confirmRequest.request.body).toBeNull();
    confirmRequest.flush({ ...createBooking(), status: 'Confirmed' });
    expect(confirmed?.status).toBe('Confirmed');

    let cancelled: Booking | undefined;
    bookingApi.cancel(17).subscribe((booking) => (cancelled = booking));
    const cancelRequest = httpTesting.expectOne('/api/bookings/17/cancel');
    expect(cancelRequest.request.method).toBe('PATCH');
    expect(cancelRequest.request.body).toBeNull();
    cancelRequest.flush({ ...createBooking(), status: 'Cancelled' });
    expect(cancelled?.status).toBe('Cancelled');
  });
});

function createBooking(): Booking {
  return {
    id: 17,
    roomId: 8,
    guestId: 31,
    checkIn: '2026-07-10',
    checkOut: '2026-07-12',
    nights: 2,
    pricePerNight: 145,
    totalPrice: 290,
    status: 'Pending',
  };
}
