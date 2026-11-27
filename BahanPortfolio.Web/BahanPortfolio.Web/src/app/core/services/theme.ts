import { Injectable, signal } from '@angular/core';

export type Theme = 'light' | 'dark';

@Injectable({
  providedIn: 'root'
})
export class ThemeService {

  private readonly themeKey = 'portfolio_theme';

  private readonly themeSignal = signal<Theme>('light');

  readonly theme = this.themeSignal.asReadonly();


  constructor() {
    const savedTheme = localStorage.getItem(this.themeKey);

     // 1. Use saved user preference first
    if ( savedTheme === 'light' || savedTheme === 'dark') {

      this.applyTheme(savedTheme);

      this.themeSignal.set(savedTheme);

      return;
    }

   // 2. No saved preference
   // Use system preference
    const systemTheme = this.getSystemTheme();

    this.applyTheme(systemTheme);
    this.themeSignal.set(systemTheme);
  }


  setTheme(theme: Theme): void {

    this.themeSignal.set(theme);

    this.applyTheme(theme);

    localStorage.setItem(this.themeKey, theme);
  }


  toggleTheme(): void {

    const currentTheme = this.themeSignal();

    const newTheme: Theme = currentTheme === 'light' ? 'dark' : 'light';

    this.setTheme(newTheme);
  }

  private getSystemTheme(): Theme {

    const prefersDark = window.matchMedia('(prefers-color-scheme: dark)').matches;

    return prefersDark ? 'dark' : 'light';
  }

  private applyTheme(theme: Theme): void {

    document.documentElement.setAttribute('data-theme', theme);
  }
}
