import { Component, OnInit, computed, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { SkillService } from '../../../core/services/skillservice';
import { Skill } from '../../../core/models/skill';
import { ProjectService } from '../../../core/services/project';
import { Project } from '../../../core/models/project';
import { SettingsService } from '../../../core/services/settings';
import { Settings } from '../../../core/models/setting';
import { environment } from '../../../../environments/environment.development';

@Component({
  selector: 'app-home',
  imports: [RouterLink],
  templateUrl: './home.html',
  styleUrl: './home.scss',
})
export class Home implements OnInit {

  skills = signal<Skill[]>([]);
  isSkillsLoading = signal(false);
  skillsErrorMessage = signal('');

  featuredProjects = signal<Project[]>([]);
  isProjectsLoading = signal(false);
  projectsErrorMessage = signal('');

  siteSetting = signal<Settings | null>(null);
  isHeroLoading = signal(false);
  heroErrorMessage = signal('');
  
  emailCopied = signal(false);

  copyEmail(email: string): void {
    navigator.clipboard.writeText(email).then(() => {
      this.emailCopied.set(true);
      setTimeout(() => this.emailCopied.set(false), 2500);
    });
  }

  heroTechnologies = computed(() => {
    const rawList = this.siteSetting()?.technicalDisplayList;
    if (!rawList) {
      return [];
    }
    return rawList
      .split(',')
      .map(tech => tech.trim())
      .filter(tech => tech.length > 0);
  });

  constructor(
    private skillService: SkillService,
    private projectService: ProjectService,
    private siteSettingService: SettingsService
  ) {}

  ngOnInit(): void {
    this.loadSiteSettings();
    this.loadSkills();
    this.loadFeaturedProjects();
  }

  loadSiteSettings(): void {
    this.isHeroLoading.set(true);
    this.heroErrorMessage.set('');

    this.siteSettingService.getPublicSettings().subscribe({
      next: (settings) => {
        this.siteSetting.set(settings);
        this.isHeroLoading.set(false);
      },
      error: (error) => {
        console.error('Failed to load site settings:', error);
        this.heroErrorMessage.set('Unable to load profile details.');
        this.isHeroLoading.set(false);
      }
    });
  }

  loadSkills(): void {
    this.isSkillsLoading.set(true);
    this.skillsErrorMessage.set('');

    this.skillService.getPublicSkills().subscribe({
      next: (skills) => {
        this.skills.set(skills);
        this.isSkillsLoading.set(false);
      },
      error: (error) => {
        console.error('Failed to load skills:', error);
        this.skillsErrorMessage.set('Unable to load skills at the moment.');
        this.isSkillsLoading.set(false);
      }
    });
  }

  loadFeaturedProjects(): void {
    this.isProjectsLoading.set(true);
    this.projectsErrorMessage.set('');

    this.projectService.getProjects().subscribe({
      next: (projects) => {
        // Show top 3 projects based on your DisplayOrder
        this.featuredProjects.set(projects.slice(0, 3));
        this.isProjectsLoading.set(false);
      },
      error: (error) => {
        console.error('Failed to load featured projects:', error);
        this.projectsErrorMessage.set('Unable to load featured projects.');
        this.isProjectsLoading.set(false);
      }
    });
  }

  getImageUrl(imageUrl: string | null | undefined): string {
    if (!imageUrl) {
      return '';
    }

    if (
      imageUrl.startsWith('http://') ||
      imageUrl.startsWith('https://')
    ) {
      return imageUrl;
    }

    const baseUrl = environment.apiUrl.replace(/\/api$/, '');
    return `${baseUrl}${imageUrl}`;
  }

  getCvUrl(cvUrl: string | null | undefined): string {
    if (!cvUrl) {
      return '';
    }

    if (cvUrl.startsWith('http://') || cvUrl.startsWith('https://')) {
      return cvUrl;
    }

    const baseUrl = environment.apiUrl.replace(/\/api$/, '');
    return `${baseUrl}${cvUrl}`;
  }

}