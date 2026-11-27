import { Component, OnInit, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { ProjectService } from '../../../core/services/project';
import { Project } from '../../../core/models/project';
import { environment } from '../../../../environments/environment.development';

@Component({
  selector: 'app-project-detail',
  imports: [RouterLink],
  templateUrl: './project-detail.html',
  styleUrl: './project-detail.scss'
})
export class ProjectDetail implements OnInit {

  project = signal<Project | null>(null);
  isLoading = signal(false);
  notFound = signal(false);
  errorMessage = signal('');

  constructor(
    private route: ActivatedRoute,
    private projectService: ProjectService
  ) {
  }

  ngOnInit(): void {
    this.loadProject();
  }

  loadProject(): void {

    this.isLoading.set(true);
    this.notFound.set(false);
    this.errorMessage.set('');
    this.project.set(null);

    const idParam = this.route.snapshot.paramMap.get('id');

    if (!idParam) {
      this.isLoading.set(false);
      this.notFound.set(true);
      return;
    }

    const id = Number(idParam);

    if (!Number.isInteger(id) || id <= 0) {      
      this.isLoading.set(false);
      this.notFound.set(true);
      return;
    }

    this.projectService.getProject(id).subscribe({

      next: (project) => {

        this.project.set(project);
        this.isLoading.set(false);

      },

      error: (error) => {

        console.error('Failed to load project:', error);

        this.isLoading.set(false);

        if (error.status === 404) {

          this.notFound.set(true);

        } else {

          this.errorMessage.set('Unable to load this project. Please try again later.');           
        }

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