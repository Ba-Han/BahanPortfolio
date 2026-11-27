import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';

import { DashboardService } from '../../../core/services/dashboard';
import { DashboardStats } from '../../../core/models/dashboard-stats';

@Component({
  selector: 'app-dashboard',
  imports: [CommonModule, RouterLink],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.scss'
})
export class Dashboard implements OnInit {

  stats = signal<DashboardStats | null>(null);

  isLoading = signal(false);;
  errorMessage = signal('');

  constructor(private dashboardService: DashboardService)
  {
  }

  ngOnInit(): void {
    this.loadDashboardStats();
  }

  loadDashboardStats(): void {
    this.isLoading.set(true);
    this.errorMessage.set('');

    this.dashboardService.getStats().subscribe({
      next: (response) => {
        this.stats.set(response);
        this.isLoading.set(false);
      },
      error: (error) => {
        console.error('Dashboard statistics error:', error);

        this.errorMessage.set('Unable to load dashboard statistics. Please try again.');

        this.isLoading.set(false);
      }
    });
  }
}