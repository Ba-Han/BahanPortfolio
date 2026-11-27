export interface ProjectRequest {
  title: string;
  description: string;
  imageUrl?: string;
  projectUrl?: string;
  githubUrl?: string;
  technologies?: string;
  displayOrder: number;
  isVisible: boolean;
  startYear: number | null;
  endYear: number | null;
}