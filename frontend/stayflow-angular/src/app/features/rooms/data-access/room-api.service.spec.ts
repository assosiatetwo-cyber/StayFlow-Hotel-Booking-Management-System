import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { afterEach, beforeEach, describe, expect, it } from 'vitest';
import { RoomApiService } from './room-api.service';
import { Room, RoomDetails, RoomSearchQuery } from '../models/room.models';

describe('RoomApiService', () => {
  let roomApi: RoomApiService;
  let httpTesting: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    roomApi = TestBed.inject(RoomApiService);
    httpTesting = TestBed.inject(HttpTestingController);
  });

  afterEach(() => httpTesting.verify());

  it('sends hotel-scoped room filters, sorting, and pagination', () => {
    const query: RoomSearchQuery = {
      type: 'Suite',
      minimumCapacity: 2,
      maximumCapacity: null,
      minimumPrice: 125,
      maximumPrice: 500,
      page: 2,
      pageSize: 10,
      sortBy: 'PricePerNight',
      descending: true,
    };
    let response: { items: Room[]; totalCount: number } | undefined;

    roomApi.search(12, query).subscribe((result) => (response = result));

    const request = httpTesting.expectOne(
      (candidate) =>
        candidate.method === 'GET' &&
        candidate.url === '/api/hotels/12/rooms' &&
        candidate.params.get('type') === 'Suite' &&
        candidate.params.get('minimumCapacity') === '2' &&
        candidate.params.get('maximumCapacity') === null &&
        candidate.params.get('minimumPrice') === '125' &&
        candidate.params.get('maximumPrice') === '500' &&
        candidate.params.get('page') === '2' &&
        candidate.params.get('pageSize') === '10' &&
        candidate.params.get('sortBy') === 'PricePerNight' &&
        candidate.params.get('descending') === 'true',
    );
    request.flush({ items: [createRoom()], page: 2, pageSize: 10, totalCount: 11, totalPages: 2 });

    expect(response?.items[0].roomNumber).toBe('204');
    expect(response?.totalCount).toBe(11);
  });

  it('uses the room management endpoints and payloads', () => {
    const details: RoomDetails = {
      roomNumber: '204',
      type: 'Suite',
      capacity: 3,
      pricePerNight: 225,
    };

    roomApi.create(12, details).subscribe();
    const createRequest = httpTesting.expectOne('/api/hotels/12/rooms');
    expect(createRequest.request.method).toBe('POST');
    expect(createRequest.request.body).toEqual(details);
    createRequest.flush(createRoom());

    roomApi.update(8, { ...details, isActive: true }).subscribe();
    const updateRequest = httpTesting.expectOne('/api/rooms/8');
    expect(updateRequest.request.method).toBe('PUT');
    expect(updateRequest.request.body).toEqual({ ...details, isActive: true });
    updateRequest.flush(createRoom());

    roomApi.deactivate(8).subscribe();
    const deactivateRequest = httpTesting.expectOne('/api/rooms/8');
    expect(deactivateRequest.request.method).toBe('DELETE');
    deactivateRequest.flush(null);
  });
});

function createRoom(): Room {
  return {
    id: 8,
    hotelId: 12,
    roomNumber: '204',
    type: 'Suite',
    capacity: 3,
    pricePerNight: 225,
    isActive: true,
  };
}
