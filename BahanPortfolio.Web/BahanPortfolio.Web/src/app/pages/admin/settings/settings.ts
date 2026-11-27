import { Component, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { DatePipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { SettingsService } from '../../../core/services/settings';
import { Settings } from '../../../core/models/setting';
import { SettingsRequest } from '../../../core/models/settings-request';
import { environment } from '../../../../environments/environment.development';

@Component({
  selector: 'app-settings',
  imports: [FormsModule, DatePipe],
  templateUrl: './settings.html',
  styleUrl: './settings.scss'
})
export class AdminSettings implements OnInit {
  settingsList = signal<Settings[]>([]);

  isLoading = signal(false);
  errorMessage = signal('');

  showCreateForm = signal(false);
  isCreating = signal(false);
  createErrorMessage = signal('');

  newSettings: SettingsRequest = this.getEmptyRequest();

  showEditForm = signal(false);
  isEditing = signal(false);
  editErrorMessage = signal('');
  editingSettingsId = signal<number | null>(null);

  editSettings: SettingsRequest = this.getEmptyRequest();

  isDeleting = signal(false);
  deleteErrorMessage = signal('');
  deletingSettingsId = signal<number | null>(null);

  activeLoadingId = signal<number | null>(null);
  activeErrorMessage = signal('');

  createValidationErrors: {
    eyebrowTitle?: string;
    fullName?: string;
    heroHeadline?: string;
    heroDescription?: string;
    email?: string;
  } = {};

  editValidationErrors: {
    eyebrowTitle?: string;
    fullName?: string;
    heroHeadline?: string;
    heroDescription?: string;
    email?: string;
  } = {};

  // ========================================
  // PROFILE IMAGE FUNCTIONALITY
  // ========================================

  createImageFile: File | null = null;
  editImageFile: File | null = null;

  createImagePreview = signal<string>('');
  editImagePreview = signal<string>('');

  createImageFileName = signal<string>('');
  editImageFileName = signal<string>('');

  // ========================================
  // CV PDF FUNCTIONALITY
  // ========================================

  createCvFile: File | null = null;
  editCvFile: File | null = null;

  createCvFileName = signal<string>('');
  editCvFileName = signal<string>('');

  constructor(private settingsService: SettingsService) {}

  ngOnInit(): void {
    this.loadSettings();
  }

  private getEmptyRequest(): SettingsRequest {
    return {
      eyebrowTitle: '',
      fullName: '',
      heroHeadline: '',
      heroDescription: '',
      cvUrl: '',
      profileImageUrl: '',
      technicalDisplayList: '',
      footerCopyrightText: '',
      email: '',
      githubUrl: '',
      linkedInUrl: '',
      isActive: true
    };
  }

  loadSettings(): void {
    this.isLoading.set(true);
    this.errorMessage.set('');

    this.settingsService.getAdminSettings().subscribe({
      next: (data) => {
        this.settingsList.set(data);
        this.isLoading.set(false);
      },
      error: () => {
        this.errorMessage.set('Unable to load settings. Please try again later.');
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
    this.newSettings = this.getEmptyRequest();

    this.showEditForm.set(false);
    this.editingSettingsId.set(null);

    this.clearCreateImage();
    this.clearCreateCv();

    this.showCreateForm.set(true);
  }

  cancelCreate(): void {
    if (this.isCreating()) {
      return;
    }

    this.showCreateForm.set(false);
    this.createErrorMessage.set('');
    this.createValidationErrors = {};

    this.clearCreateImage();
    this.clearCreateCv();
  }

  createSettings(): void {
    this.createErrorMessage.set('');

    if (!this.validateForm(this.newSettings, 'create')) {
      return;
    }

    this.isCreating.set(true);

    const payload = this.normalizePayload(this.newSettings);

    this.settingsService
      .createSettings(payload, this.createImageFile, this.createCvFile)
      .subscribe({
        next: () => {
          this.isCreating.set(false);
          this.showCreateForm.set(false);
          this.clearCreateImage();
          this.clearCreateCv();
          this.loadSettings();
        },
        error: (error) => {
          this.createErrorMessage.set(this.getApiErrorMessage(error, 'create settings'));
          this.isCreating.set(false);
        }
      });
  }

  openEditForm(item: Settings): void {
    this.editErrorMessage.set('');
    this.editValidationErrors = {};
    this.editingSettingsId.set(item.id);

    this.editSettings = {
      eyebrowTitle: item.eyebrowTitle,
      fullName: item.fullName,
      heroHeadline: item.heroHeadline,
      heroDescription: item.heroDescription,
      cvUrl: item.cvUrl ?? '',
      profileImageUrl: item.profileImageUrl ?? '',
      technicalDisplayList: item.technicalDisplayList,
      footerCopyrightText: item.footerCopyrightText,
      email: item.email,
      githubUrl: item.githubUrl ?? '',
      linkedInUrl: item.linkedInUrl ?? '',
      isActive: item.isActive
    };

    this.showCreateForm.set(false);
    this.showEditForm.set(true);

    // Reset profile image state & show existing image preview
    this.editImageFile = null;
    this.editImageFileName.set('');
    this.editImagePreview.set(this.getFileUrl(item.profileImageUrl));

    // Reset CV state
    this.editCvFile = null;
    this.editCvFileName.set('');
  }

  cancelEdit(): void {
    if (this.isEditing()) {
      return;
    }

    this.showEditForm.set(false);
    this.editErrorMessage.set('');
    this.editingSettingsId.set(null);
    this.editValidationErrors = {};

    this.clearEditImage();
    this.clearEditCv();
  }

  updateSettings(): void {
    this.editErrorMessage.set('');

    const id = this.editingSettingsId();
    if (id === null) {
      return;
    }

    if (!this.validateForm(this.editSettings, 'edit')) {
      return;
    }

    this.isEditing.set(true);

    const payload = this.normalizePayload(this.editSettings);

    this.settingsService
      .updateSettings(id, payload, this.editImageFile, this.editCvFile)
      .subscribe({
        next: () => {
          this.isEditing.set(false);
          this.showEditForm.set(false);
          this.editingSettingsId.set(null);
          this.clearEditImage();
          this.clearEditCv();
          this.loadSettings();
        },
        error: (error) => {
          this.editErrorMessage.set(this.getApiErrorMessage(error, 'update settings'));
          this.isEditing.set(false);
        }
      });
  }

  toggleActive(item: Settings): void {
    if (this.activeLoadingId() !== null) {
      return;
    }

    this.activeErrorMessage.set('');
    this.activeLoadingId.set(item.id);

    const updatedSettings: SettingsRequest = {
      eyebrowTitle: item.eyebrowTitle,
      fullName: item.fullName,
      heroHeadline: item.heroHeadline,
      heroDescription: item.heroDescription,
      cvUrl: item.cvUrl ?? null,
      profileImageUrl: item.profileImageUrl ?? null,
      technicalDisplayList: item.technicalDisplayList,
      footerCopyrightText: item.footerCopyrightText,
      email: item.email,
      githubUrl: item.githubUrl ?? null,
      linkedInUrl: item.linkedInUrl ?? null,
      isActive: !item.isActive
    };

    this.settingsService.updateSettings(item.id, updatedSettings).subscribe({
      next: () => {
        this.activeLoadingId.set(null);
        this.loadSettings();
      },
      error: (error) => {
        this.activeErrorMessage.set(
          this.getApiErrorMessage(error, 'update active status')
        );
        this.activeLoadingId.set(null);
      }
    });
  }

  deleteSettings(item: Settings): void {
    const confirmed = window.confirm(
      `Are you sure you want to delete the profile settings for "${item.fullName}"?`
    );

    if (!confirmed) {
      return;
    }

    this.deleteErrorMessage.set('');
    this.isDeleting.set(true);
    this.deletingSettingsId.set(item.id);

    this.settingsService.deleteSettings(item.id).subscribe({
      next: () => {
        this.isDeleting.set(false);
        this.deletingSettingsId.set(null);
        this.loadSettings();
      },
      error: (error) => {
        this.deleteErrorMessage.set(this.getApiErrorMessage(error, 'delete settings'));
        this.isDeleting.set(false);
        this.deletingSettingsId.set(null);
      }
    });
  }

  // ========================================
  // PROFILE IMAGE HANDLERS
  // ========================================

  onCreateImageSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (!input.files || input.files.length === 0) {
      return;
    }

    const file = input.files[0];
    this.createImageFile = file;
    this.createImageFileName.set(file.name);
    this.createImagePreview.set(URL.createObjectURL(file));
  }

  onEditImageSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (!input.files || input.files.length === 0) {
      return;
    }

    const file = input.files[0];
    this.editImageFile = file;
    this.editImageFileName.set(file.name);
    this.editImagePreview.set(URL.createObjectURL(file));
  }

  clearCreateImage(): void {
    this.createImageFile = null;
    this.createImageFileName.set('');
    this.createImagePreview.set('');
  }

  clearEditImage(): void {
    this.editImageFile = null;
    this.editImageFileName.set('');
    this.editImagePreview.set(this.getFileUrl(this.editSettings.profileImageUrl));
  }

  // ========================================
  // CV PDF HANDLERS
  // ========================================

  onCreateCvSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (!input.files || input.files.length === 0) {
      return;
    }

    const file = input.files[0];
    this.createCvFile = file;
    this.createCvFileName.set(file.name);
  }

  onEditCvSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (!input.files || input.files.length === 0) {
      return;
    }

    const file = input.files[0];
    this.editCvFile = file;
    this.editCvFileName.set(file.name);
  }

  clearCreateCv(): void {
    this.createCvFile = null;
    this.createCvFileName.set('');
  }

  clearEditCv(): void {
    this.editCvFile = null;
    this.editCvFileName.set('');
  }

  // ========================================
  // HELPERS & VALIDATION
  // ========================================

  private normalizePayload(data: SettingsRequest): SettingsRequest {
    return {
      ...data,
      cvUrl: data.cvUrl?.trim() ? data.cvUrl.trim() : null,
      profileImageUrl: data.profileImageUrl?.trim() ? data.profileImageUrl.trim() : null,
      githubUrl: data.githubUrl?.trim() ? data.githubUrl.trim() : null,
      linkedInUrl: data.linkedInUrl?.trim() ? data.linkedInUrl.trim() : null
    };
  }

  private validateForm(data: SettingsRequest, mode: 'create' | 'edit'): boolean {
    const errors: {
      eyebrowTitle?: string;
      fullName?: string;
      heroHeadline?: string;
      heroDescription?: string;
      email?: string;
    } = {};

    let isValid = true;

    if (!data.eyebrowTitle.trim()) {
      errors.eyebrowTitle = 'Eyebrow title is required.';
      isValid = false;
    }

    if (!data.fullName.trim()) {
      errors.fullName = 'Full name is required.';
      isValid = false;
    }

    if (!data.heroHeadline.trim()) {
      errors.heroHeadline = 'Hero headline is required.';
      isValid = false;
    }

    if (!data.heroDescription.trim()) {
      errors.heroDescription = 'Hero description is required.';
      isValid = false;
    }

    if (!data.email.trim()) {
      errors.email = 'Email is required.';
      isValid = false;
    } else if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(data.email.trim())) {
      errors.email = 'Please enter a valid email address.';
      isValid = false;
    }

    if (mode === 'create') {
      this.createValidationErrors = errors;
    } else {
      this.editValidationErrors = errors;
    }

    return isValid;
  }

  getApiErrorMessage(error: HttpErrorResponse, action: string): string {
    switch (error.status) {
      case 400:
        return `Unable to ${action}. The submitted data is invalid.`;
      case 401:
        return `Unable to ${action}. Your session may have expired. Please log in again.`;
      case 403:
        return `Unable to ${action}. You are not authorized to perform this action.`;
      case 404:
        return `Unable to ${action}. The settings record could not be found.`;
      case 409:
        return `Unable to ${action}. The settings conflict with existing data.`;
      case 500:
        return `Unable to ${action}. A server error occurred. Please try again later.`;
      default:
        return `Unable to ${action}. Please try again later.`;
    }
  }

  getFileUrl(fileUrl: string | null | undefined): string {
    if (!fileUrl) {
      return '';
    }

    if (fileUrl.startsWith('http://') || fileUrl.startsWith('https://')) {
      return fileUrl;
    }

    const baseUrl = environment.apiUrl.replace(/\/api$/, '');
    return `${baseUrl}${fileUrl}`;
  }
}