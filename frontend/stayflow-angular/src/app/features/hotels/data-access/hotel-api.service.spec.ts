import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { afterEach, beforeEach, describe, expect, it } from 'vitest';
import { HotelApiService } from './hotel-api.service';
import { Hotel, HotelDetails, PagedResponse } from '../models/hotel.models';

describe('HotelApiService', () => {
  let hotelApi: HotelApiService;
  let httpTesting: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    hotelApi = TestBed.inject(HotelApiService);
    httpTesting = TestBed.inject(HttpTestingController);
  });

  afterEach(() => httpTesting.verify());

  it('sends hotel search, sorting, and pagination filters to the API', () => {
    let response: PagedResponse<Hotel> | undefined;
    hotelApi
      .search({
        search: 'harbor',
        location: 'Seattle',
        page: 2,
        pageSize: 10,
        sortBy: 'Location',
        descending: true,
      })
      .subscribe((result) => (response = result));

    const request = httpTesting.expectOne(
      (candidate) =>
        candidate.method === 'GET' &&
        candidate.url === '/api/hotels' &&
        candidate.params.get('search') === 'harbor' &&
        candidate.params.get('location') === 'Seattle' &&
        candidate.params.get('page') === '2' &&
        candidate.params.get('pageSize') === '10' &&
        candidate.params.get('sortBy') === 'Location' &&
        candidate.params.get('descending') === 'true',
    );
    request.flush({ items: [createHotel()], page: 2, pageSize: 10, totalCount: 11, totalPages: 2 });

    expect(response?.items[0].name).toBe('Harbor House');
    expect(response?.totalCount).toBe(11);
  });

  it('uses the management endpoints and payloads for hotel create, update, and deactivation', () => {
    const details: HotelDetails = {
      name: 'Harbor House',
      location: 'Seattle',
      description: null,
    };

    hotelApi.create(details).subscribe();
    const createRequest = httpTesting.expectOne('/api/hotels');
    expect(createRequest.request.method).toBe('POST');
    expect(createRequest.request.body).toEqual(details);
    createRequest.flush(createHotel());

    hotelApi.update(7, { ...details, isActive: true }).subscribe();
    const updateRequest = httpTesting.expectOne('/api/hotels/7');
    expect(updateRequest.request.method).toBe('PUT');
    expect(updateRequest.request.body).toEqual({ ...details, isActive: true });
    updateRequest.flush(createHotel());

    hotelApi.deactivate(7).subscribe();
    const deactivateRequest = httpTesting.expectOne('/api/hotels/7');
    expect(deactivateRequest.request.method).toBe('DELETE');
    deactivateRequest.flush(null);
  });
});

function createHotel(): Hotel {
  return {
    id: 7,
    name: 'Harbor House',
    location: 'Seattle',
    description: null,
    isActive: true,
  };
}
