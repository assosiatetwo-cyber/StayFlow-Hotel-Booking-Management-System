import { HttpErrorResponse } from '@angular/common/http';
import { CommonModule } from '@angular/common';
import { Component, DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { MatAutocompleteModule } from '@angular/material/autocomplete';
import { MatButtonModule } from '@angular/material/button';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSelectModule } from '@angular/material/select';
import { EMPTY, Subject, catchError, debounceTime, finalize, of, switchMap } from 'rxjs';
import { ManagementShell } from '../../shared/layout/management-shell';
import { HotelApiService } from '../hotels/data-access/hotel-api.service';
import { Hotel } from '../hotels/models/hotel.models';
import { RoomApiService } from './data-access/room-api.service';
import { roomFilterRangeValidator } from './room-filter.validator';
import { RoomFormDialog } from './room-form-dialog';
import {
  Room,
  RoomDetails,
  RoomSearchQuery,
  RoomSortBy,
  RoomType,
  UpdateRoomRequest,
} from './models/room.models';

type SortDirection = 'ascending' | 'descending';

const EMPTY_ROOM_FILTERS = {
  type: '' as RoomType | '',
  minimumCapacity: null as number | null,
  maximumCapacity: null as number | null,
  minimumPrice: null as number | null,
  maximumPrice: null as number | null,
  sortBy: 'RoomNumber' as RoomSortBy,
  sortDirection: 'ascending' as SortDirection,
};

@Component({
  selector: 'app-room-page',
  standalone: true,
  imports: [
    CommonModule,
    ManagementShell,
    MatAutocompleteModule,
    MatButtonModule,
    MatDialogModule,
    MatFormFieldModule,
    MatInputModule,
    MatPaginatorModule,
    MatProgressSpinnerModule,
    MatSelectModule,
    ReactiveFormsModule,
    RouterLink,
  ],
  templateUrl: './room-page.html',
  styleUrl: './room-page.scss',
})
export class RoomPage {
  private readonly destroyRef = inject(DestroyRef);
  private readonly dialog = inject(MatDialog);
  private readonly hotelApi = inject(HotelApiService);
  private readonly roomApi = inject(RoomApiService);
  private readonly hotelSearchRequests = new Subject<string>();
  private readonly roomSearchRequests = new Subject<RoomSearchQuery>();

  readonly hotelSearchControl = new FormControl<Hotel | string>('', { nonNullable: true });
  readonly hotels = signal<Hotel[]>([]);
  readonly selectedHotel = signal<Hotel | null>(null);
  readonly rooms = signal<Room[]>([]);
  readonly totalCount = signal(0);
  readonly pageIndex = signal(0);
  readonly pageSize = signal(20);
  readonly isLoadingHotels = signal(true);
  readonly isLoading = signal(false);
  readonly isSaving = signal(false);
  readonly hotelLoadError = signal<string | null>(null);
  readonly loadError = signal<string | null>(null);
  readonly actionError = signal<string | null>(null);
  readonly notice = signal<string | null>(null);
  readonly confirmingDeactivationId = signal<number | null>(null);
  readonly pageSizeOptions = [10, 20, 50];
  readonly roomTypes: readonly RoomType[] = ['Single', 'Double', 'Twin', 'Suite', 'Family'];
  readonly filterForm = new FormGroup(
    {
      type: new FormControl<RoomType | ''>('', { nonNullable: true }),
      minimumCapacity: new FormControl<number | null>(null, [Validators.min(1)]),
      maximumCapacity: new FormControl<number | null>(null, [Validators.min(1)]),
      minimumPrice: new FormControl<number | null>(null, [Validators.min(0)]),
      maximumPrice: new FormControl<number | null>(null, [Validators.min(0)]),
      sortBy: new FormControl<RoomSortBy>('RoomNumber', { nonNullable: true }),
      sortDirection: new FormControl<SortDirection>('ascending', { nonNullable: true }),
    },
    { validators: roomFilterRangeValidator },
  );

  constructor() {
    this.hotelSearchControl.valueChanges
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe((value) => {
        if (typeof value === 'string') {
          this.selectedHotel.set(null);
          this.rooms.set([]);
          this.totalCount.set(0);
          this.actionError.set(null);
          this.notice.set(null);
          this.hotelSearchRequests.next(value.trim());
        }
      });

    this.hotelSearchRequests
      .pipe(
        debounceTime(250),
        switchMap((search) => {
          this.isLoadingHotels.set(true);
          this.hotelLoadError.set(null);
          return this.hotelApi
            .search({
              search,
              location: '',
              page: 1,
              pageSize: 100,
              sortBy: 'Name',
              descending: false,
            })
            .pipe(
              catchError((error: unknown) => {
                this.hotelLoadError.set(
                  this.getErrorMessage(error, 'We could not load hotels. Try again.'),
                );
                return of(null);
              }),
              finalize(() => this.isLoadingHotels.set(false)),
            );
        }),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe((result) => {
        this.hotels.set(result?.items.filter((hotel) => hotel.isActive) ?? []);
      });

    this.roomSearchRequests
      .pipe(
        switchMap((query) => {
          const hotel = this.selectedHotel();
          if (!hotel) {
            return EMPTY;
          }

          this.isLoading.set(true);
          this.loadError.set(null);
          return this.roomApi.search(hotel.id, query).pipe(
            catchError((error: unknown) => {
              this.loadError.set(
                this.getErrorMessage(error, 'We could not load rooms. Try again.'),
              );
              return EMPTY;
            }),
            finalize(() => this.isLoading.set(false)),
          );
        }),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe((result) => {
        this.rooms.set(result.items);
        this.totalCount.set(result.totalCount);
      });

    this.hotelSearchRequests.next('');
  }

  displayHotel(value: Hotel | string | null): string {
    if (!value) {
      return '';
    }
    return typeof value === 'string' ? value : `${value.name} · ${value.location}`;
  }

  selectHotel(hotel: Hotel): void {
    this.selectedHotel.set(hotel);
    this.hotelSearchControl.setValue(hotel, { emitEvent: false });
    this.filterForm.reset(EMPTY_ROOM_FILTERS);
    this.pageIndex.set(0);
    this.confirmingDeactivationId.set(null);
    this.actionError.set(null);
    this.notice.set(null);
    this.requestRooms();
  }

  retryHotelSearch(): void {
    const value = this.hotelSearchControl.value;
    this.hotelSearchRequests.next(typeof value === 'string' ? value.trim() : '');
  }

  clearHotelSelection(): void {
    this.selectedHotel.set(null);
    this.hotelSearchControl.setValue('');
    this.rooms.set([]);
    this.totalCount.set(0);
    this.pageIndex.set(0);
    this.loadError.set(null);
    this.actionError.set(null);
    this.notice.set(null);
  }

  applyFilters(): void {
    if (this.filterForm.invalid) {
      this.filterForm.markAllAsTouched();
      return;
    }
    this.confirmingDeactivationId.set(null);
    this.pageIndex.set(0);
    this.requestRooms();
  }

  clearFilters(): void {
    this.filterForm.reset(EMPTY_ROOM_FILTERS);
    this.applyFilters();
  }

  retryRooms(): void {
    if (this.filterForm.invalid) {
      this.filterForm.markAllAsTouched();
      return;
    }
    this.requestRooms();
  }

  changePage(event: PageEvent): void {
    this.pageIndex.set(event.pageIndex);
    this.pageSize.set(event.pageSize);
    this.requestRooms();
  }

  openCreateDialog(): void {
    this.openRoomDialog(null);
  }

  openEditDialog(room: Room): void {
    this.openRoomDialog(room);
  }

  requestDeactivation(room: Room): void {
    this.confirmingDeactivationId.set(room.id);
    this.actionError.set(null);
  }

  cancelDeactivation(): void {
    this.confirmingDeactivationId.set(null);
  }

  confirmDeactivation(room: Room): void {
    this.isSaving.set(true);
    this.actionError.set(null);
    this.notice.set(null);
    this.roomApi
      .deactivate(room.id)
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.isSaving.set(false)),
      )
      .subscribe({
        next: () => {
          this.confirmingDeactivationId.set(null);
          this.notice.set(`Room ${room.roomNumber} was deactivated.`);
          this.refreshAfterRemoval();
        },
        error: (error: unknown) => {
          this.actionError.set(
            this.getErrorMessage(error, 'We could not deactivate this room. Try again.'),
          );
        },
      });
  }

  activateRoom(room: Room): void {
    this.saveRoom(
      room,
      {
        roomNumber: room.roomNumber,
        type: room.type,
        capacity: room.capacity,
        pricePerNight: room.pricePerNight,
      },
      true,
    );
  }

  private openRoomDialog(room: Room | null): void {
    const dialogRef = this.dialog.open(RoomFormDialog, {
      width: '520px',
      maxWidth: 'calc(100vw - 32px)',
      data: room,
    });

    dialogRef
      .afterClosed()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe((details: RoomDetails | undefined) => {
        if (details) {
          this.saveRoom(room, details, room?.isActive ?? true);
        }
      });
  }

  private saveRoom(room: Room | null, details: RoomDetails, isActive: boolean): void {
    const hotel = this.selectedHotel();
    if (!hotel) {
      return;
    }

    this.isSaving.set(true);
    this.actionError.set(null);
    this.notice.set(null);
    const request = room
      ? this.roomApi.update(room.id, { ...details, isActive } satisfies UpdateRoomRequest)
      : this.roomApi.create(hotel.id, details);

    request
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.isSaving.set(false)),
      )
      .subscribe({
        next: (savedRoom) => {
          this.notice.set(
            room
              ? `Room ${savedRoom.roomNumber} was updated.`
              : `Room ${savedRoom.roomNumber} was created.`,
          );
          this.confirmingDeactivationId.set(null);
          if (!room) {
            this.pageIndex.set(0);
          }
          this.requestRooms();
        },
        error: (error: unknown) => {
          this.actionError.set(
            this.getErrorMessage(
              error,
              'We could not save this room. Check the details and retry.',
            ),
          );
        },
      });
  }

  private refreshAfterRemoval(): void {
    if (this.rooms().length === 1 && this.pageIndex() > 0) {
      this.pageIndex.update((page) => page - 1);
    }
    this.requestRooms();
  }

  private requestRooms(): void {
    if (!this.selectedHotel()) {
      return;
    }

    const filters = this.filterForm.getRawValue();
    this.roomSearchRequests.next({
      type: filters.type || null,
      minimumCapacity: filters.minimumCapacity,
      maximumCapacity: filters.maximumCapacity,
      minimumPrice: filters.minimumPrice,
      maximumPrice: filters.maximumPrice,
      page: this.pageIndex() + 1,
      pageSize: this.pageSize(),
      sortBy: filters.sortBy,
      descending: filters.sortDirection === 'descending',
    });
  }

  private getErrorMessage(error: unknown, fallback: string): string {
    if (error instanceof HttpErrorResponse && typeof error.error === 'object' && error.error) {
      const problem = error.error as { detail?: unknown; title?: unknown };
      if (typeof problem.detail === 'string') {
        return problem.detail;
      }
      if (typeof problem.title === 'string') {
        return problem.title;
      }
    }
    return fallback;
  }
}
