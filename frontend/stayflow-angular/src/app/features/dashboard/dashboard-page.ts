import { DecimalPipe } from '@angular/common';
import { Component, DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { finalize } from 'rxjs';
import { DashboardApiService } from './data-access/dashboard-api.service';
import { DashboardSummary } from './models/dashboard.models';
import { DateOnlyPipe } from '../../shared/date-only.pipe';
import { ManagementShell } from '../../shared/layout/management-shell';

@Component({
  selector: 'app-dashboard-page',
  standalone: true,
  imports: [
    DateOnlyPipe,
    DecimalPipe,
    MatButtonModule,
    MatCardModule,
    MatProgressSpinnerModule,
    ManagementShell,
  ],
  templateUrl: './dashboard-page.html',
  styleUrl: './dashboard-page.scss',
})
export class DashboardPage {
  private readonly dashboardApi = inject(DashboardApiService);
  private readonly destroyRef = inject(DestroyRef);

  readonly summary = signal<DashboardSummary | null>(null);
  readonly isLoading = signal(true);
  readonly errorMessage = signal<string | null>(null);

  ngOnInit(): void {
    this.loadSummary();
  }

  loadSummary(): void {
    this.isLoading.set(true);
    this.errorMessage.set(null);

    this.dashboardApi
      .getSummary()
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.isLoading.set(false)),
      )
      .subscribe({
        next: (summary) => this.summary.set(summary),
        error: () =>
          this.errorMessage.set(
            'We could not load the dashboard. Check your connection and try again.',
          ),
      });
  }
}
