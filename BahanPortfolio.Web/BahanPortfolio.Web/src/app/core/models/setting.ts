export interface Settings {
  id: number;
  eyebrowTitle: string;
  fullName: string;
  heroHeadline: string;
  heroDescription: string;
  cvUrl?: string | null;
  profileImageUrl?: string | null;
  technicalDisplayList: string;
  footerCopyrightText: string;
  email: string;
  githubUrl?: string | null;
  linkedInUrl?: string | null;
  isActive: boolean;
  updatedAt: string;
}