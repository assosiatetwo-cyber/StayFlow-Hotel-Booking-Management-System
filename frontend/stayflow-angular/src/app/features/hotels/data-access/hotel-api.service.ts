import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { API_ROOT } from '../../../core/api/api-root';
import {
  Hotel,
  HotelDetails,
  HotelSearchQuery,
  PagedResponse,
  UpdateHotelRequest,
} from '../models/hotel.models';

@Injectable({ providedIn: 'root' })
export class HotelApiService {
  private readonly http = inject(HttpClient);
  private readonly hotelsUrl = `${API_ROOT}/hotels`;

  search(query: HotelSearchQuery): Observable<PagedResponse<Hotel>> {
    let params = new HttpParams()
      .set('page', query.page)
      .set('pageSize', query.pageSize)
      .set('sortBy', query.sortBy)
      .set('descending', query.descending);

    if (query.search) {
      params = params.set('search', query.search);
    }

    if (query.location) {
      params = params.set('location', query.location);
    }

    return this.http.get<PagedResponse<Hotel>>(this.hotelsUrl, { params });
  }

  create(details: HotelDetails): Observable<Hotel> {
    return this.http.post<Hotel>(this.hotelsUrl, details);
  }

  update(id: number, request: UpdateHotelRequest): Observable<Hotel> {
    return this.http.put<Hotel>(`${this.hotelsUrl}/${id}`, request);
  }

  deactivate(id: number): Observable<void> {
    return this.http.delete<void>(`${this.hotelsUrl}/${id}`);
  }
}
