import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { API_ROOT } from '../../../core/api/api-root';
import { Booking, BookingSearchQuery, PagedBookings } from '../models/booking.models';

@Injectable({ providedIn: 'root' })
export class BookingApiService {
  private readonly http = inject(HttpClient);
  private readonly bookingsUrl = `${API_ROOT}/bookings`;

  search(query: BookingSearchQuery): Observable<PagedBookings> {
    let params = new HttpParams()
      .set('page', query.page)
      .set('pageSize', query.pageSize)
      .set('sortBy', query.sortBy)
      .set('descending', query.descending);

    if (query.guestId !== null) {
      params = params.set('guestId', query.guestId);
    }
    if (query.roomId !== null) {
      params = params.set('roomId', query.roomId);
    }
    if (query.status) {
      params = params.set('status', query.status);
    }
    if (query.checkInFrom) {
      params = params.set('checkInFrom', query.checkInFrom);
    }
    if (query.checkInTo) {
      params = params.set('checkInTo', query.checkInTo);
    }

    return this.http.get<PagedBookings>(this.bookingsUrl, { params });
  }

  confirm(id: number): Observable<Booking> {
    return this.http.patch<Booking>(`${this.bookingsUrl}/${id}/confirm`, null);
  }

  cancel(id: number): Observable<Booking> {
    return this.http.patch<Booking>(`${this.bookingsUrl}/${id}/cancel`, null);
  }
}
