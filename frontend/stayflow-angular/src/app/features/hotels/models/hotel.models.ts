export type HotelSortBy = 'Name' | 'Location';

export interface Hotel {
  id: number;
  name: string;
  location: string;
  description: string | null;
  isActive: boolean;
}

export interface HotelDetails {
  name: string;
  location: string;
  description: string | null;
}

export interface UpdateHotelRequest extends HotelDetails {
  isActive: boolean;
}

export interface HotelSearchQuery {
  search: string;
  location: string;
  page: number;
  pageSize: number;
  sortBy: HotelSortBy;
  descending: boolean;
}

export type { PagedResponse } from '../../../core/api/paged-response.model';
