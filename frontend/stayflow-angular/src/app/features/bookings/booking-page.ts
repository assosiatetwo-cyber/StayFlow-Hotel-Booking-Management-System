import { HttpErrorResponse } from '@angular/common/http';
import { CommonModule } from '@angular/common';
import { Component, DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSelectModule } from '@angular/material/select';
import { EMPTY, Subject, catchError, finalize, switchMap } from 'rxjs';
import { BookingApiService } from './data-access/booking-api.service';
import { bookingDateRangeValidator } from './booking-date-range.validator';
import { ManagementShell } from '../../shared/layout/management-shell';
import { DateOnlyPipe } from '../../shared/date-only.pipe';
import { Booking, BookingSearchQuery, BookingSortBy, BookingStatus } from './models/booking.models';

type SortDirection = 'ascending' | 'descending';

const EMPTY_BOOKING_FILTERS = {
  guestId: null as number | null,
  roomId: null as number | null,
  status: '' as BookingStatus | '',
  checkInFrom: '',
  checkInTo: '',
  sortBy: 'CheckIn' as BookingSortBy,
  sortDirection: 'ascending' as SortDirection,
};

@Component({
  selector: 'app-booking-page',
  standalone: true,
  imports: [
    CommonModule,
    DateOnlyPipe,
    ManagementShell,
    MatButtonModule,
    MatFormFieldModule,
    MatInputModule,
    MatPaginatorModule,
    MatProgressSpinnerModule,
    MatSelectModule,
    ReactiveFormsModule,
  ],
  templateUrl: './booking-page.html',
  styleUrl: './booking-page.scss',
})
export class BookingPage {
  private readonly destroyRef = inject(DestroyRef);
  private readonly bookingApi = inject(BookingApiService);
  private readonly searchRequests = new Subject<BookingSearchQuery>();

  readonly bookings = signal<Booking[]>([]);
  readonly totalCount = signal(0);
  readonly pageIndex = signal(0);
  readonly pageSize = signal(20);
  readonly isLoading = signal(true);
  readonly actionInProgressId = signal<number | null>(null);
  readonly loadError = signal<string | null>(null);
  readonly actionError = signal<string | null>(null);
  readonly notice = signal<string | null>(null);
  readonly confirmingCancellationId = signal<number | null>(null);
  readonly pageSizeOptions = [10, 20, 50];
  readonly statuses: readonly BookingStatus[] = ['Pending', 'Confirmed', 'Cancelled'];
  readonly filterForm = new FormGroup(
    {
      guestId: new FormControl<number | null>(null, [
        Validators.min(1),
        Validators.max(2147483647),
      ]),
      roomId: new FormControl<number | null>(null, [Validators.min(1), Validators.max(2147483647)]),
      status: new FormControl<BookingStatus | ''>('', { nonNullable: true }),
      checkInFrom: new FormControl('', { nonNullable: true }),
      checkInTo: new FormControl('', { nonNullable: true }),
      sortBy: new FormControl<BookingSortBy>('CheckIn', { nonNullable: true }),
      sortDirection: new FormControl<SortDirection>('ascending', { nonNullable: true }),
    },
    { validators: bookingDateRangeValidator },
  );

  constructor() {
    this.searchRequests
      .pipe(
        switchMap((query) => {
          this.isLoading.set(true);
          this.loadError.set(null);
          return this.bookingApi.search(query).pipe(
            catchError((error: unknown) => {
              this.loadError.set(
                this.getErrorMessage(error, 'We could not load bookings. Try again.'),
              );
              return EMPTY;
            }),
            finalize(() => this.isLoading.set(false)),
          );
        }),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe((result) => {
        this.bookings.set(result.items);
        this.totalCount.set(result.totalCount);
      });

    this.requestBookings();
  }

  applyFilters(): void {
    if (this.filterForm.invalid) {
      this.filterForm.markAllAsTouched();
      return;
    }
    this.confirmingCancellationId.set(null);
    this.pageIndex.set(0);
    this.requestBookings();
  }

  clearFilters(): void {
    this.filterForm.reset(EMPTY_BOOKING_FILTERS);
    this.applyFilters();
  }

  changePage(event: PageEvent): void {
    this.pageIndex.set(event.pageIndex);
    this.pageSize.set(event.pageSize);
    this.requestBookings();
  }

  retrySearch(): void {
    if (this.filterForm.invalid) {
      this.filterForm.markAllAsTouched();
      return;
    }
    this.requestBookings();
  }

  confirmBooking(booking: Booking): void {
    this.updateBooking(booking, 'confirm');
  }

  requestCancellation(booking: Booking): void {
    this.confirmingCancellationId.set(booking.id);
    this.actionError.set(null);
    this.notice.set(null);
  }

  cancelCancellation(): void {
    this.confirmingCancellationId.set(null);
  }

  cancelBooking(booking: Booking): void {
    this.updateBooking(booking, 'cancel');
  }

  private updateBooking(booking: Booking, action: 'confirm' | 'cancel'): void {
    this.actionInProgressId.set(booking.id);
    this.actionError.set(null);
    this.notice.set(null);
    const request =
      action === 'confirm'
        ? this.bookingApi.confirm(booking.id)
        : this.bookingApi.cancel(booking.id);

    request
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.actionInProgressId.set(null)),
      )
      .subscribe({
        next: (updatedBooking) => {
          this.confirmingCancellationId.set(null);
          this.notice.set(
            action === 'confirm'
              ? `Booking #${updatedBooking.id} was confirmed.`
              : `Booking #${updatedBooking.id} was cancelled.`,
          );
          if (this.bookings().length === 1 && this.pageIndex() > 0) {
            this.pageIndex.update((page) => page - 1);
          }
          this.requestBookings();
        },
        error: (error: unknown) => {
          this.actionError.set(
            this.getErrorMessage(
              error,
              `We could not ${action} booking #${booking.id}. Try again.`,
            ),
          );
          this.requestBookings();
        },
      });
  }

  private requestBookings(): void {
    if (this.filterForm.invalid) {
      return;
    }

    const filters = this.filterForm.getRawValue();
    this.searchRequests.next({
      guestId: filters.guestId,
      roomId: filters.roomId,
      status: filters.status || null,
      checkInFrom: filters.checkInFrom,
      checkInTo: filters.checkInTo,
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
