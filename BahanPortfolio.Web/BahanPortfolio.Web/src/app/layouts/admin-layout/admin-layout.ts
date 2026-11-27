import { Component, OnDestroy, OnInit, signal } from '@angular/core';
import {
  NavigationEnd,
  Router,
  RouterLink,
  RouterLinkActive,
  RouterOutlet
} from '@angular/router';
import { Subscription, filter } from 'rxjs';

import { AuthService } from '../../core/services/auth';
import { ThemeService } from '../../core/services/theme';

@Component({
  selector: 'app-admin-layout',
  imports: [
    RouterLink,
    RouterLinkActive,
    RouterOutlet
  ],
  templateUrl: './admin-layout.html',
  styleUrl: './admin-layout.scss',
})
export class AdminLayout implements OnInit, OnDestroy {

  isSettingsOpen = signal(false);
  isSettingsRouteActive = signal(false);

  private routerSubscription?: Subscription;

  constructor(
    private authService: AuthService,
    private themeService: ThemeService,
    private router: Router
  ) {
  }

  ngOnInit(): void {
    this.syncSettingsMenu(this.router.url);

    this.routerSubscription = this.router.events
      .pipe(filter((event): event is NavigationEnd => event instanceof NavigationEnd))
      .subscribe((event) => {
        this.syncSettingsMenu(event.urlAfterRedirects);
      });
  }

  ngOnDestroy(): void {
    this.routerSubscription?.unsubscribe();
  }

  get isLoggedIn() {
    return this.authService.isAuthenticated;
  }

  get theme() {
    return this.themeService.theme;
  }

  toggleTheme(): void {
    this.themeService.toggleTheme();
  }

  toggleSettingsMenu(): void {
    this.isSettingsOpen.update((current) => !current);
  }

  logout(): void {

    const confirmed = window.confirm(`Are you sure you want to logout from the admin panel?`);

    if (!confirmed) {
      return;
    }

    this.authService.logout();

    this.router.navigate(['/admin/login']);
  }

  private syncSettingsMenu(url: string): void {
    const isOnSettings = url.startsWith('/admin/settings');

    this.isSettingsRouteActive.set(isOnSettings);

    if (isOnSettings) {
      this.isSettingsOpen.set(true);
    }
  }
}