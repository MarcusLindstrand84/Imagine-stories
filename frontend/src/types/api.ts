export type StoryGenre = 'Fantasy' | 'SciFi' | 'Mystery' | 'Romance' | 'Horror';

export type StoryStatus =
  | 'Draft'
  | 'TextGenerating'
  | 'TextReady'
  | 'TextEditing'
  | 'VoiceSelection'
  | 'AudioGenerating'
  | 'Completed'
  | 'Failed';

export type GenerationJobType = 'TextGeneration' | 'AudioGeneration';
export type GenerationJobStatus = 'Pending' | 'Running' | 'Completed' | 'Failed' | 'DeadLetter';

export interface AuthResponse {
  userId: string;
  email: string;
  accessToken: string;
  creditsRemaining: number;
}

export interface StorySummary {
  id: string;
  title: string;
  genre: StoryGenre;
  status: StoryStatus;
  targetLengthMinutes: number;
  totalDurationSeconds: number;
  createdAt: string;
  updatedAt: string;
}

export interface Chapter {
  id: string;
  chapterNumber: number;
  title: string;
  textContent: string;
  startTimeSeconds: number;
  durationSeconds: number;
}

export interface AudioAsset {
  id: string;
  chapterId: string;
  publicUrl: string;
  durationSeconds: number;
  voiceIdUsed: string;
}

export interface GenerationJob {
  id: string;
  jobType: GenerationJobType;
  status: GenerationJobStatus;
  attemptCount: number;
  lastError: string | null;
  startedAt: string | null;
  completedAt: string | null;
  costEstimateUsd: number;
}

export interface StoryDetail {
  id: string;
  title: string;
  genre: StoryGenre;
  promptUsed: string;
  status: StoryStatus;
  targetLengthMinutes: number;
  totalDurationSeconds: number;
  createdAt: string;
  updatedAt: string;
  chapters: Chapter[];
  audioAssets: AudioAsset[];
  jobs: GenerationJob[];
}

export interface VoiceProfile {
  id: string;
  name: string;
  provider: string;
  language: string;
}

export interface GenreInfo {
  id: string;
  name: string;
  description: string;
}

export interface CreateStoryResponse {
  story: StoryDetail;
  textJobId: string;
}

export interface ProblemDetails {
  title?: string;
  detail?: string;
  status?: number;
}