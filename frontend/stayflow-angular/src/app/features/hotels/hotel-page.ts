import { HttpErrorResponse } from '@angular/common/http';
import { Component, DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSelectModule } from '@angular/material/select';
import { EMPTY, Subject, catchError, finalize, switchMap } from 'rxjs';
import { ManagementShell } from '../../shared/layout/management-shell';
import { HotelApiService } from './data-access/hotel-api.service';
import { HotelFormDialog } from './hotel-form-dialog';
import { Hotel, HotelDetails, HotelSearchQuery, HotelSortBy } from './models/hotel.models';

type SortDirection = 'ascending' | 'descending';

@Component({
  selector: 'app-hotel-page',
  standalone: true,
  imports: [
    ManagementShell,
    MatButtonModule,
    MatDialogModule,
    MatFormFieldModule,
    MatInputModule,
    MatPaginatorModule,
    MatProgressSpinnerModule,
    MatSelectModule,
    ReactiveFormsModule,
  ],
  templateUrl: './hotel-page.html',
  styleUrl: './hotel-page.scss',
})
export class HotelPage {
  private readonly destroyRef = inject(DestroyRef);
  private readonly dialog = inject(MatDialog);
  private readonly hotelApi = inject(HotelApiService);
  private readonly searchRequests = new Subject<HotelSearchQuery>();

  readonly hotels = signal<Hotel[]>([]);
  readonly totalCount = signal(0);
  readonly pageIndex = signal(0);
  readonly pageSize = signal(20);
  readonly isLoading = signal(true);
  readonly isSaving = signal(false);
  readonly loadError = signal<string | null>(null);
  readonly actionError = signal<string | null>(null);
  readonly notice = signal<string | null>(null);
  readonly confirmingDeactivationId = signal<number | null>(null);
  readonly pageSizeOptions = [10, 20, 50];
  readonly filterForm = new FormGroup({
    search: new FormControl('', {
      nonNullable: true,
      validators: [Validators.maxLength(200)],
    }),
    location: new FormControl('', {
      nonNullable: true,
      validators: [Validators.maxLength(300)],
    }),
    sortBy: new FormControl<HotelSortBy>('Name', { nonNullable: true }),
    sortDirection: new FormControl<SortDirection>('ascending', { nonNullable: true }),
  });

  constructor() {
    this.searchRequests
      .pipe(
        switchMap((query) => {
          this.isLoading.set(true);
          this.loadError.set(null);
          return this.hotelApi.search(query).pipe(
            catchError((error: unknown) => {
              this.loadError.set(
                this.getErrorMessage(error, 'We could not load hotels. Try again.'),
              );
              return EMPTY;
            }),
            finalize(() => this.isLoading.set(false)),
          );
        }),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe((result) => {
        this.hotels.set(result.items);
        this.totalCount.set(result.totalCount);
      });

    this.requestHotels();
  }

  applyFilters(): void {
    this.confirmingDeactivationId.set(null);
    this.pageIndex.set(0);
    this.requestHotels();
  }

  clearFilters(): void {
    this.filterForm.reset({
      search: '',
      location: '',
      sortBy: 'Name',
      sortDirection: 'ascending',
    });
    this.applyFilters();
  }

  changePage(event: PageEvent): void {
    this.pageIndex.set(event.pageIndex);
    this.pageSize.set(event.pageSize);
    this.requestHotels();
  }

  openCreateDialog(): void {
    this.openHotelDialog(null);
  }

  openEditDialog(hotel: Hotel): void {
    this.openHotelDialog(hotel);
  }

  requestDeactivation(hotel: Hotel): void {
    this.confirmingDeactivationId.set(hotel.id);
    this.actionError.set(null);
  }

  cancelDeactivation(): void {
    this.confirmingDeactivationId.set(null);
  }

  confirmDeactivation(hotel: Hotel): void {
    this.isSaving.set(true);
    this.actionError.set(null);
    this.notice.set(null);

    this.hotelApi
      .deactivate(hotel.id)
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.isSaving.set(false)),
      )
      .subscribe({
        next: () => {
          this.confirmingDeactivationId.set(null);
          this.notice.set(`${hotel.name} was deactivated.`);
          if (this.hotels().length === 1 && this.pageIndex() > 0) {
            this.pageIndex.update((page) => page - 1);
          }
          this.requestHotels();
        },
        error: (error: unknown) => {
          this.actionError.set(
            this.getErrorMessage(error, 'We could not deactivate this hotel. Try again.'),
          );
        },
      });
  }

  activateHotel(hotel: Hotel): void {
    this.isSaving.set(true);
    this.actionError.set(null);
    this.notice.set(null);

    this.hotelApi
      .update(hotel.id, {
        name: hotel.name,
        location: hotel.location,
        description: hotel.description,
        isActive: true,
      })
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.isSaving.set(false)),
      )
      .subscribe({
        next: () => {
          this.notice.set(`${hotel.name} was activated.`);
          this.requestHotels();
        },
        error: (error: unknown) => {
          this.actionError.set(
            this.getErrorMessage(error, 'We could not activate this hotel. Try again.'),
          );
        },
      });
  }

  private openHotelDialog(hotel: Hotel | null): void {
    const dialogRef = this.dialog.open(HotelFormDialog, {
      width: '560px',
      maxWidth: 'calc(100vw - 32px)',
      data: hotel,
    });

    dialogRef
      .afterClosed()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe((details: HotelDetails | undefined) => {
        if (details) {
          this.saveHotel(hotel, details);
        }
      });
  }

  private saveHotel(hotel: Hotel | null, details: HotelDetails): void {
    this.isSaving.set(true);
    this.actionError.set(null);
    this.notice.set(null);
    const request = hotel
      ? this.hotelApi.update(hotel.id, { ...details, isActive: hotel.isActive })
      : this.hotelApi.create(details);

    request
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.isSaving.set(false)),
      )
      .subscribe({
        next: (savedHotel) => {
          this.notice.set(
            hotel ? `${savedHotel.name} was updated.` : `${savedHotel.name} was created.`,
          );
          if (hotel === null) {
            this.pageIndex.set(0);
          }
          this.requestHotels();
        },
        error: (error: unknown) => {
          this.actionError.set(
            this.getErrorMessage(
              error,
              'We could not save this hotel. Check the details and retry.',
            ),
          );
        },
      });
  }

  private requestHotels(): void {
    const filters = this.filterForm.getRawValue();
    this.searchRequests.next({
      search: filters.search.trim(),
      location: filters.location.trim(),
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
