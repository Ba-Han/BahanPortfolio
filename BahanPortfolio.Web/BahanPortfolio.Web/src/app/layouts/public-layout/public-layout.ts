import { Component, OnInit, signal } from '@angular/core';
import {
  RouterLink,
  RouterLinkActive,
  RouterOutlet
} from '@angular/router';
import { ThemeService } from '../../core/services/theme';
import { SettingsService } from '../../core/services/settings';
import { Settings } from '../../core/models/setting';

@Component({
  selector: 'app-public-layout',
  imports: [
    RouterLink,
    RouterLinkActive,
    RouterOutlet
  ],
  templateUrl: './public-layout.html',
  styleUrl: './public-layout.scss',
})
export class PublicLayout implements OnInit {

  isMenuOpen = false;

  readonly theme;

  // --- NEW: Site Settings State for Footer ---
  siteSetting = signal<Settings | null>(null);

  constructor(
    private themeService: ThemeService,
    private siteSettingService: SettingsService
  ) {
    this.theme = this.themeService.theme;
  }

  ngOnInit(): void {
    this.loadSiteSettings();
  }

  loadSiteSettings(): void {
    this.siteSettingService.getPublicSettings().subscribe({
      next: (settings) => {
        this.siteSetting.set(settings);
      },
      error: (error) => {
        console.error('Failed to load site settings:', error);
      }
    });
  }

  toggleMenu(): void {
    this.isMenuOpen = !this.isMenuOpen;
  }

  closeMenu(): void {
    this.isMenuOpen = false;
  }

  toggleTheme(): void {
    this.themeService.toggleTheme();
  }
}