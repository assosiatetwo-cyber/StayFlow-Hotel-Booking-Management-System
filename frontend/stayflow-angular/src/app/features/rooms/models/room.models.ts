import { PagedResponse } from '../../../core/api/paged-response.model';

export type RoomType = 'Single' | 'Double' | 'Twin' | 'Suite' | 'Family';
export type RoomSortBy = 'RoomNumber' | 'Capacity' | 'PricePerNight';

export interface Room {
  id: number;
  hotelId: number;
  roomNumber: string;
  type: RoomType;
  capacity: number;
  pricePerNight: number;
  isActive: boolean;
}

export interface RoomDetails {
  roomNumber: string;
  type: RoomType;
  capacity: number;
  pricePerNight: number;
}

export interface UpdateRoomRequest extends RoomDetails {
  isActive: boolean;
}

export interface RoomSearchQuery {
  type: RoomType | null;
  minimumCapacity: number | null;
  maximumCapacity: number | null;
  minimumPrice: number | null;
  maximumPrice: number | null;
  page: number;
  pageSize: number;
  sortBy: RoomSortBy;
  descending: boolean;
}

export type PagedRooms = PagedResponse<Room>;
