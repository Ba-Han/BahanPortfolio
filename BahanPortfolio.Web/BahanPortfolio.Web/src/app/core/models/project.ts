export interface Project {
  id: number;
  title: string;
  description: string;
  challenge: string;
  solution: string;
  imageUrl?: string;
  projectUrl?: string;
  githubUrl?: string;
  technologies?: string;
  displayOrder: number;
  isVisible: boolean;
  createdAt: string;
  updatedAt?: string;
  startYear: number | null;
  endYear: number | null;
}