import { Component, computed, inject, input } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { AuthService } from '../../core/auth/auth.service';

export type ManagementSection = 'overview' | 'hotels' | 'rooms' | 'bookings';

@Component({
  selector: 'app-management-shell',
  standalone: true,
  imports: [MatButtonModule, RouterLink],
  templateUrl: './management-shell.html',
  styleUrl: './management-shell.scss',
})
export class ManagementShell {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);

  readonly activeSection = input.required<ManagementSection>();
  readonly displayName = computed(() => this.auth.currentSession()?.displayName ?? 'Manager');
  readonly initials = computed(() => {
    const words = this.displayName().trim().split(/\s+/).filter(Boolean);
    return words.length > 1
      ? `${words[0][0]}${words[1][0]}`.toUpperCase()
      : (words[0]?.slice(0, 2).toUpperCase() ?? 'SF');
  });
  readonly sectionTitle = computed(() => {
    switch (this.activeSection()) {
      case 'overview':
        return 'Overview';
      case 'hotels':
        return 'Hotels';
      case 'rooms':
        return 'Rooms';
      case 'bookings':
        return 'Bookings';
    }
  });

  logout(): void {
    this.auth.logout();
    void this.router.navigateByUrl('/login');
  }
}
