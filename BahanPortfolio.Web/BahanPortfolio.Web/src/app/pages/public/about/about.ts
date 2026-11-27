import { Component, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { SkillService } from '../../../core/services/skillservice';
import { Skill } from '../../../core/models/skill';

@Component({
  selector: 'app-about',
  imports: [RouterLink],
  templateUrl: './about.html',
  styleUrl: './about.scss',
})
export class About implements OnInit {

  skills = signal<Skill[]>([]);
  isSkillsLoading = signal(false);
  skillsErrorMessage = signal('');

  constructor(
    private skillService: SkillService
  ) {}

  ngOnInit(): void {
    this.loadSkills();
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

        this.skillsErrorMessage.set(
          'Unable to load skills at the moment.'
        );

        this.isSkillsLoading.set(false);
      }
    });
  }

  getTechList(technologies: string | null | undefined): string[] {
    if (!technologies) {
      return [];
    }

    return technologies
      .split(',')
      .map(tech => tech.trim())
      .filter(tech => tech.length > 0);
  }

}