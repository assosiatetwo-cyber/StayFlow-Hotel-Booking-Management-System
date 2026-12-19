import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { API_ROOT } from '../../../core/api/api-root';
import {
  PagedRooms,
  Room,
  RoomDetails,
  RoomSearchQuery,
  UpdateRoomRequest,
} from '../models/room.models';

@Injectable({ providedIn: 'root' })
export class RoomApiService {
  private readonly http = inject(HttpClient);
  private readonly roomsUrl = `${API_ROOT}/rooms`;

  search(hotelId: number, query: RoomSearchQuery): Observable<PagedRooms> {
    let params = new HttpParams()
      .set('page', query.page)
      .set('pageSize', query.pageSize)
      .set('sortBy', query.sortBy)
      .set('descending', query.descending);

    if (query.type) {
      params = params.set('type', query.type);
    }
    if (query.minimumCapacity !== null) {
      params = params.set('minimumCapacity', query.minimumCapacity);
    }
    if (query.maximumCapacity !== null) {
      params = params.set('maximumCapacity', query.maximumCapacity);
    }
    if (query.minimumPrice !== null) {
      params = params.set('minimumPrice', query.minimumPrice);
    }
    if (query.maximumPrice !== null) {
      params = params.set('maximumPrice', query.maximumPrice);
    }

    return this.http.get<PagedRooms>(`${API_ROOT}/hotels/${hotelId}/rooms`, { params });
  }

  create(hotelId: number, details: RoomDetails): Observable<Room> {
    return this.http.post<Room>(`${API_ROOT}/hotels/${hotelId}/rooms`, details);
  }

  update(id: number, request: UpdateRoomRequest): Observable<Room> {
    return this.http.put<Room>(`${this.roomsUrl}/${id}`, request);
  }

  deactivate(id: number): Observable<void> {
    return this.http.delete<void>(`${this.roomsUrl}/${id}`);
  }
}
