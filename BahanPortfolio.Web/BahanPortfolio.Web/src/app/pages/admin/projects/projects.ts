import { Component, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { ProjectService } from '../../../core/services/project';
import { Project } from '../../../core/models/project';
import { ProjectRequest } from '../../../core/models/project-request';
import { environment } from '../../../../environments/environment.development';

@Component({
  selector: 'app-projects',
  imports: [FormsModule],
  templateUrl: './projects.html',
  styleUrl: './projects.scss'
})
export class Projects implements OnInit {

  projects = signal<Project[]>([]);

  isLoading = signal(false);
  errorMessage = signal('');

  showCreateForm = signal(false);
  isCreating = signal(false);
  createErrorMessage = signal('');

  newProject: ProjectRequest = {
    title: '',
    description: '',
    challenge: '',
    solution: '',
    imageUrl: '',
    projectUrl: '',
    githubUrl: '',
    technologies: '',
    displayOrder: 0,
    isVisible: true,
    startYear: null,
    endYear: null
  };

  showEditForm = signal(false);
  isEditing = signal(false);
  editErrorMessage = signal('');
  editingProjectId = signal<number | null>(null);

  editProject: ProjectRequest = {
    title: '',
    description: '',
    challenge: '',
    solution: '',
    imageUrl: '',
    projectUrl: '',
    githubUrl: '',
    technologies: '',
    displayOrder: 0,
    isVisible: true,
    startYear: null,
    endYear: null
  };

  isDeleting = signal(false);
  deleteErrorMessage = signal('');

  deletingProjectId = signal<number | null>(null);
  visibilityLoadingId = signal<number | null>(null);
  visibilityErrorMessage = signal('');

  createValidationErrors: {
    title?: string;
    description?: string;
    displayOrder?: string;
  } = {};

  editValidationErrors: {
    title?: string;
    description?: string;
    displayOrder?: string;
  } = {};


  // ========================================
  // IMAGE FUNCTIONALITY
  // ========================================

  createImageSource = signal<'url' | 'upload'>('url');

  editImageSource = signal<'url' | 'upload'>('url');

  createImageFile: File | null = null;
  editImageFile: File | null = null;

  createImagePreview = signal<string>('');
  editImagePreview = signal<string>('');

  createImageFileName = signal<string>('');
  editImageFileName = signal<string>('');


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

    this.projectService
      .getAdminProjects()
      .subscribe({

        next: (projects) => {

          this.projects.set(projects);

          this.isLoading.set(false);
        },

        error: (error) => {

          //console.error('Failed to load admin projects:', error);

          this.errorMessage.set(
            'Unable to load projects. Please try again later.'
          );

          this.isLoading.set(false);
        }

      });
  }


  openCreateForm(): void {

    if (this.isEditing()) {
      return;
    }

    this.createErrorMessage.set('');
    this.createValidationErrors = {};

    this.newProject = {
      title: '',
      description: '',
      challenge: '',
      solution: '',
      imageUrl: '',
      projectUrl: '',
      githubUrl: '',
      technologies: '',
      displayOrder: 0,
      isVisible: true,
      startYear: null,
      endYear: null
    };

    this.showEditForm.set(false);
    this.editingProjectId.set(null);

    // IMAGE FUNCTIONALITY
    this.createImageSource.set('url');
    this.createImageFile = null;
    this.createImagePreview.set('');
    this.createImageFileName.set('');

    this.showCreateForm.set(true);
  }


  cancelCreate(): void {

    if (this.isCreating()) {
      return;
    }

    this.showCreateForm.set(false);
    this.createErrorMessage.set('');
    this.createValidationErrors = {};

    // IMAGE FUNCTIONALITY
    this.clearCreateImage();
  }

  createProject(): void {

    this.createErrorMessage.set('');

    if (!this.validateCreateForm()) {
      return;
    }

    this.isCreating.set(true);

    // ------------------------------------------------
    // Upload image first if user selected a file
    // ------------------------------------------------

    if (this.createImageFile) {

      this.projectService
        .uploadProjectImage(this.createImageFile)
        .subscribe({

          next: (response) => {

            // Use the uploaded image URL
            this.newProject.imageUrl = response.imageUrl;

            // Continue with the existing create flow
            this.createProjectRecord();

          },

          error: (error) => {

            this.createErrorMessage.set(
              this.getApiErrorMessage(error, 'upload project image')
            );

            this.isCreating.set(false);
          }

        });

      return;
    }

    // ------------------------------------------------
    // No file selected
    // Continue with the existing create flow
    // ------------------------------------------------

    this.createProjectRecord();
  }

  private createProjectRecord(): void {

    this.projectService
      .createProject(this.newProject)
      .subscribe({

        next: (project) => {

          //console.log('Project created:', project);

          this.isCreating.set(false);
          this.showCreateForm.set(false);

          this.loadProjects();
        },

        error: (error) => {

          //console.error('Failed to create project:', error);

          this.createErrorMessage.set(
            this.getApiErrorMessage(error, 'create project')
          );

          this.isCreating.set(false);
        }

      });
  }

  openEditForm(project: Project): void {

    this.editErrorMessage.set('');
    this.editValidationErrors = {};

    this.editingProjectId.set(project.id);

    this.editProject = {
      title: project.title,
      description: project.description,
      challenge: project.challenge,
      solution: project.solution,
      imageUrl: project.imageUrl ?? '',
      projectUrl: project.projectUrl ?? '',
      githubUrl: project.githubUrl ?? '',
      technologies: project.technologies ?? '',
      displayOrder: project.displayOrder,
      isVisible: project.isVisible,
      startYear: project.startYear,
      endYear: project.endYear
    };

    this.showCreateForm.set(false);
    this.showEditForm.set(true);

    // IMAGE FUNCTIONALITY
    this.editImageFile = null;
    this.editImageFileName.set('');
    this.editImageSource.set(
      project.imageUrl ? 'url' : 'url'
    );

    this.editImagePreview.set(
      this.getImageUrl(project.imageUrl) ?? ''
    );
  }


  cancelEdit(): void {

    if (this.isEditing()) {
      return;
    }

    this.showEditForm.set(false);
    this.editErrorMessage.set('');
    this.editingProjectId.set(null);
    this.editValidationErrors = {};

    // IMAGE FUNCTIONALITY
    this.clearEditImage();
  }


  updateProject(): void {

    this.editErrorMessage.set('');

    const id = this.editingProjectId();

    if (id === null) {
      return;
    }

    if (!this.validateEditForm()) {
      return;
    }

    this.isEditing.set(true);

    // ------------------------------------------------
    // Upload new image first if user selected a file
    // ------------------------------------------------

    if (this.editImageFile) {

      this.projectService
        .uploadProjectImage(this.editImageFile)
        .subscribe({

          next: (response) => {

            // Replace the existing image URL
            // with the newly uploaded image URL.
            this.editProject.imageUrl = response.imageUrl;

            // Continue with the existing update flow
            this.updateProjectRecord(id);

          },

          error: (error) => {

            this.editErrorMessage.set(
              this.getApiErrorMessage(
                error,
                'upload project image'
              )
            );

            this.isEditing.set(false);
          }

        });

      return;
    }

    // ------------------------------------------------
    // No new image selected
    // Keep the existing image URL
    // and continue with the existing update flow
    // ------------------------------------------------

    this.updateProjectRecord(id);
  }

  private updateProjectRecord(id: number): void {

    this.projectService
      .updateProject(
        id,
        this.editProject
      )
      .subscribe({

        next: (project) => {

          //console.log('Project updated:', project);

          this.isEditing.set(false);
          this.showEditForm.set(false);
          this.editingProjectId.set(null);

          this.loadProjects();
        },

        error: (error) => {

          //console.error('Failed to update project:', error);

          this.editErrorMessage.set(
            this.getApiErrorMessage(
              error,
              'update project'
            )
          );

          this.isEditing.set(false);
        }

      });
  }


  toggleVisibility(project: Project): void {

    // Prevent another visibility update while one is running
    if (this.visibilityLoadingId() !== null) {
      return;
    }

    this.visibilityErrorMessage.set('');

    this.visibilityLoadingId.set(project.id);

    const updatedProject: ProjectRequest = {
      title: project.title,
      description: project.description,      
      challenge: project.challenge,
      solution: project.solution,
      imageUrl: project.imageUrl ?? '',
      projectUrl: project.projectUrl ?? '',
      githubUrl: project.githubUrl ?? '',
      technologies: project.technologies ?? '',
      displayOrder: project.displayOrder,
      isVisible: !project.isVisible,
      startYear: project.startYear,
      endYear: project.endYear
    };

    this.projectService
      .updateProject(
        project.id,
        updatedProject
      )
      .subscribe({

        next: (updatedProject) => {

          //console.log('Project visibility updated:', updatedProject);

          this.visibilityLoadingId.set(null);

          this.loadProjects();
        },

        error: (error) => {

          this.visibilityErrorMessage.set(
            this.getApiErrorMessage(
              error,
              'update project visibility'
            )
          );

          this.visibilityLoadingId.set(null);
        }

      });
  }


  deleteProject(project: Project): void {

    const confirmed = window.confirm(
      `Are you sure you want to delete "${project.title}"?`
    );

    if (!confirmed) {
      return;
    }

    this.deleteErrorMessage.set('');

    this.isDeleting.set(true);

    this.deletingProjectId.set(project.id);

    this.projectService
      .deleteProject(project.id)
      .subscribe({

        next: () => {

          //console.log('Project deleted:', project.id);

          this.isDeleting.set(false);
          this.deletingProjectId.set(null);

          this.loadProjects();
        },

        error: (error) => {

          //console.error('Failed to delete project:', error);

          this.deleteErrorMessage.set(
            this.getApiErrorMessage(error, 'delete project')
          );

          this.isDeleting.set(false);
          this.deletingProjectId.set(null);
        }

      });
  }


  // ========================================
  // IMAGE FUNCTIONALITY
  // ========================================

  setCreateImageSource(
    source: 'url' | 'upload'
  ): void {

    this.createImageSource.set(source);

    if (source === 'url') {

      this.clearCreateImageFileOnly();

    } else {

      // When switching to upload, keep the URL
      // value unchanged until a file is selected.
      this.createImagePreview.set('');
    }
  }


  setEditImageSource(
    source: 'url' | 'upload'
  ): void {

    this.editImageSource.set(source);

    if (source === 'url') {

      this.clearEditImageFileOnly();

      this.editImagePreview.set(
        this.getImageUrl(this.editProject.imageUrl) || ''
      );

    } else {

      // When switching to upload, keep existing URL
      // until a new file is selected.
      this.editImagePreview.set(
         this.getImageUrl(this.editProject.imageUrl) || ''
      );
    }
  }


  onCreateImageSelected(
    event: Event
  ): void {

    const input = event.target as HTMLInputElement;

    if (!input.files || input.files.length === 0) {
      return;
    }

    const file = input.files[0];

    this.createImageFile = file;
    this.createImageFileName.set(file.name);

    this.createImagePreview.set(
      URL.createObjectURL(file)
    );
  }


  onEditImageSelected(
    event: Event
  ): void {

    const input = event.target as HTMLInputElement;

    if (!input.files || input.files.length === 0) {
      return;
    }

    const file = input.files[0];

    this.editImageFile = file;
    this.editImageFileName.set(file.name);

    this.editImagePreview.set(
      URL.createObjectURL(file)
    );
  }


  clearCreateImage(): void {

    this.createImageFile = null;

    this.createImageFileName.set('');

    this.createImagePreview.set('');

    this.createImageSource.set('url');
  }


  clearEditImage(): void {

    this.editImageFile = null;

    this.editImageFileName.set('');

    this.editImagePreview.set('');

    this.editImageSource.set('url');
  }


  private clearCreateImageFileOnly(): void {

    this.createImageFile = null;

    this.createImageFileName.set('');
    this.createImagePreview.set('');
  }


  private clearEditImageFileOnly(): void {

    this.editImageFile = null;

    this.editImageFileName.set('');
  }


  validateCreateForm(): boolean {

    this.createValidationErrors = {};

    let isValid = true;

    if (!this.newProject.title.trim()) {

      this.createValidationErrors.title =
        'Title is required.';

      isValid = false;
    }

    if (!this.newProject.description.trim()) {

      this.createValidationErrors.description =
        'Description is required.';

      isValid = false;
    }

    if (this.newProject.displayOrder < 0) {

      this.createValidationErrors.displayOrder =
        'Display order cannot be negative.';

      isValid = false;
    }

    return isValid;
  }


  validateEditForm(): boolean {

    this.editValidationErrors = {};

    let isValid = true;

    if (!this.editProject.title.trim()) {

      this.editValidationErrors.title =
        'Title is required.';

      isValid = false;
    }

    if (!this.editProject.description.trim()) {

      this.editValidationErrors.description =
        'Description is required.';

      isValid = false;
    }

    if (this.editProject.displayOrder < 0) {

      this.editValidationErrors.displayOrder =
        'Display order cannot be negative.';

      isValid = false;
    }

    return isValid;
  }


  getApiErrorMessage(
    error: HttpErrorResponse,
    action: string
  ): string {

    switch (error.status) {

      case 400:
        return `Unable to ${action}. The submitted data is invalid.`;

      case 401:
        return `Unable to ${action}. Your session may have expired. Please log in again.`;

      case 403:
        return `Unable to ${action}. You are not authorized to perform this action.`;

      case 404:
        return `Unable to ${action}. The project could not be found.`;

      case 409:
        return `Unable to ${action}. The project conflicts with existing data.`;

      case 500:
        return `Unable to ${action}. A server error occurred. Please try again later.`;

      default:
        return `Unable to ${action}. Please try again later.`;
    }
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
