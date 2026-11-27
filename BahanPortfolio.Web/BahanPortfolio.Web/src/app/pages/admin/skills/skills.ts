import { Component, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { SkillService } from '../../../core/services/skillservice';
import { Skill } from '../../../core/models/skill';
import { SkillRequest } from '../../../core/models/skill-request';

@Component({
  selector: 'app-skills',
  imports: [FormsModule],
  templateUrl: './skills.html',
  styleUrl: './skills.scss'
})
export class Skills implements OnInit {

  skills = signal<Skill[]>([]);

  isLoading = signal(false);
  errorMessage = signal('');

  showCreateForm = signal(false);
  isCreating = signal(false);
  createErrorMessage = signal('');

  newSkill: SkillRequest = {
    category: '',
    technologies: '',
    displayOrder: 0,
    isActive: true
  };

  showEditForm = signal(false);
  isEditing = signal(false);
  editErrorMessage = signal('');
  editingSkillId = signal<number | null>(null);

  editSkill: SkillRequest = {
    category: '',
    technologies: '',
    displayOrder: 0,
    isActive: true
  };

  isDeleting = signal(false);
  deleteErrorMessage = signal('');

  deletingSkillId = signal<number | null>(null);
  visibilityLoadingId = signal<number | null>(null);
  visibilityErrorMessage = signal('');

  createValidationErrors: {
    category?: string;
    technologies?: string;
    displayOrder?: string;
  } = {};

  editValidationErrors: {
    category?: string;
    technologies?: string;
    displayOrder?: string;
  } = {};

  constructor(
    private skillService: SkillService
  ) {}

  ngOnInit(): void {
    this.loadSkills();
  }

  loadSkills(): void {
    this.isLoading.set(true);
    this.errorMessage.set('');

    this.skillService
      .getAdminSkills()
      .subscribe({
        next: (skills) => {
          this.skills.set(skills);
          this.isLoading.set(false);
        },
        error: () => {
          this.errorMessage.set(
            'Unable to load skills. Please try again later.'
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

    this.newSkill = {
      category: '',
      technologies: '',
      displayOrder: 0,
      isActive: true
    };

    this.showEditForm.set(false);
    this.editingSkillId.set(null);

    this.showCreateForm.set(true);
  }

  cancelCreate(): void {
    if (this.isCreating()) {
      return;
    }

    this.showCreateForm.set(false);
    this.createErrorMessage.set('');
    this.createValidationErrors = {};
  }

  createSkill(): void {
    this.createErrorMessage.set('');

    if (!this.validateCreateForm()) {
      return;
    }

    this.isCreating.set(true);

    this.skillService
      .createSkill(this.newSkill)
      .subscribe({
        next: () => {
          this.isCreating.set(false);
          this.showCreateForm.set(false);
          this.loadSkills();
        },
        error: (error) => {
          this.createErrorMessage.set(
            this.getApiErrorMessage(error, 'create skill')
          );
          this.isCreating.set(false);
        }
      });
  }

  openEditForm(skill: Skill): void {
    this.editErrorMessage.set('');
    this.editValidationErrors = {};

    this.editingSkillId.set(skill.id);

    this.editSkill = {
      category: skill.category,
      technologies: skill.technologies,
      displayOrder: skill.displayOrder,
      isActive: skill.isActive
    };

    this.showCreateForm.set(false);
    this.showEditForm.set(true);
  }

  cancelEdit(): void {
    if (this.isEditing()) {
      return;
    }

    this.showEditForm.set(false);
    this.editErrorMessage.set('');
    this.editingSkillId.set(null);
    this.editValidationErrors = {};
  }

  updateSkill(): void {
    this.editErrorMessage.set('');

    const id = this.editingSkillId();
    if (id === null) {
      return;
    }

    if (!this.validateEditForm()) {
      return;
    }

    this.isEditing.set(true);

    this.skillService
      .updateSkill(id, this.editSkill)
      .subscribe({
        next: () => {
          this.isEditing.set(false);
          this.showEditForm.set(false);
          this.editingSkillId.set(null);
          this.loadSkills();
        },
        error: (error) => {
          this.editErrorMessage.set(
            this.getApiErrorMessage(error, 'update skill')
          );
          this.isEditing.set(false);
        }
      });
  }

  toggleVisibility(skill: Skill): void {
    if (this.visibilityLoadingId() !== null) {
      return;
    }

    this.visibilityErrorMessage.set('');
    this.visibilityLoadingId.set(skill.id);

    const updatedSkill: SkillRequest = {
      category: skill.category,
      technologies: skill.technologies,
      displayOrder: skill.displayOrder,
      isActive: !skill.isActive
    };

    this.skillService
      .updateSkill(skill.id, updatedSkill)
      .subscribe({
        next: () => {
          this.visibilityLoadingId.set(null);
          this.loadSkills();
        },
        error: (error) => {
          this.visibilityErrorMessage.set(
            this.getApiErrorMessage(error, 'update skill visibility')
          );
          this.visibilityLoadingId.set(null);
        }
      });
  }

  deleteSkill(skill: Skill): void {
    const confirmed = window.confirm(
      `Are you sure you want to delete "${skill.category}"?`
    );

    if (!confirmed) {
      return;
    }

    this.deleteErrorMessage.set('');
    this.isDeleting.set(true);
    this.deletingSkillId.set(skill.id);

    this.skillService
      .deleteSkill(skill.id)
      .subscribe({
        next: () => {
          this.isDeleting.set(false);
          this.deletingSkillId.set(null);
          this.loadSkills();
        },
        error: (error) => {
          this.deleteErrorMessage.set(
            this.getApiErrorMessage(error, 'delete skill')
          );
          this.isDeleting.set(false);
          this.deletingSkillId.set(null);
        }
      });
  }

  validateCreateForm(): boolean {
    this.createValidationErrors = {};
    let isValid = true;

    if (!this.newSkill.category.trim()) {
      this.createValidationErrors.category = 'Category is required.';
      isValid = false;
    }

    if (!this.newSkill.technologies.trim()) {
      this.createValidationErrors.technologies = 'Technologies are required.';
      isValid = false;
    }

    if (this.newSkill.displayOrder < 0) {
      this.createValidationErrors.displayOrder = 'Display order cannot be negative.';
      isValid = false;
    }

    return isValid;
  }

  validateEditForm(): boolean {
    this.editValidationErrors = {};
    let isValid = true;

    if (!this.editSkill.category.trim()) {
      this.editValidationErrors.category = 'Category is required.';
      isValid = false;
    }

    if (!this.editSkill.technologies.trim()) {
      this.editValidationErrors.technologies = 'Technologies are required.';
      isValid = false;
    }

    if (this.editSkill.displayOrder < 0) {
      this.editValidationErrors.displayOrder = 'Display order cannot be negative.';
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
        return `Unable to ${action}. The skill category could not be found.`;
      case 409:
        return `Unable to ${action}. The skill category conflicts with existing data.`;
      case 500:
        return `Unable to ${action}. A server error occurred. Please try again later.`;
      default:
        return `Unable to ${action}. Please try again later.`;
    }
  }
}