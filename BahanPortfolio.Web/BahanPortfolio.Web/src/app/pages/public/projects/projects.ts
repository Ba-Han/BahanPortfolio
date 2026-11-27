import { Component, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';

import { ProjectService } from '../../../core/services/project';
import { Project } from '../../../core/models/project';
import { environment } from '../../../../environments/environment.development';

@Component({
  selector: 'app-projects',
  imports: [RouterLink],
  templateUrl: './projects.html',
  styleUrl: './projects.scss'
})
export class Projects implements OnInit {

  projects = signal<Project[]>([]);
  isLoading = signal(false);
  errorMessage = signal('');

  constructor(
    private projectService: ProjectService
  ) {
  }

  ngOnInit(): void {
    this.loadProjects();
  }

  loadProjects(): void {

    this.isLoading.set(true);
    this.errorMessage.set('');

    this.projectService.getProjects().subscribe({
      next: (projects) => {
        this.projects.set(projects);
        this.isLoading.set(false);
      },

      error: (error) => {
        console.error('Failed to load projects:', error);

        this.errorMessage.set(
          ''
        );

        this.isLoading.set(false);
      }
    });
  }
  
  getImageUrl(imageUrl: string | null | undefined): string {
    if (!imageUrl) {
      return '';
    }

    // External image URL
    if (
      imageUrl.startsWith('http://') ||
      imageUrl.startsWith('https://')
    ) {
      return imageUrl;
    }

    // Remove /api from the API URL
    const baseUrl = environment.apiUrl.replace(/\/api$/, '');

    return `${baseUrl}${imageUrl}`;
  }
  
}