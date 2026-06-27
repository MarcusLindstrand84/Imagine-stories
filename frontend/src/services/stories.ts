import type {
  CreateStoryResponse,
  StoryDetail,
  StoryGenre,
  StorySummary,
} from '../types/api';
import { apiFetch } from './api';

export function listLibrary(token: string) {
  return apiFetch<StorySummary[]>('/api/library', {}, token);
}

export function getStory(id: string, token: string) {
  return apiFetch<StoryDetail>(`/api/stories/${id}`, {}, token);
}

export function createStory(
  token: string,
  data: {
    title: string;
    genre: StoryGenre;
    prompt: string;
    targetLengthMinutes: number;
  },
) {
  return apiFetch<CreateStoryResponse>('/api/stories', {
    method: 'POST',
    body: JSON.stringify(data),
  }, token);
}

export function updateChapters(
  token: string,
  storyId: string,
  chapters: { chapterId: string; title: string; textContent: string }[],
) {
  return apiFetch<StoryDetail>(`/api/stories/${storyId}/chapters`, {
    method: 'PUT',
    body: JSON.stringify({ chapters }),
  }, token);
}

export function generateAudio(token: string, storyId: string, voiceProfileId: string) {
  return apiFetch<{ story: StoryDetail; audioJobId: string }>(
    `/api/stories/${storyId}/generate-audio`,
    {
      method: 'POST',
      body: JSON.stringify({ voiceProfileId }),
    },
    token,
  );
}

export function deleteStory(token: string, storyId: string) {
  return apiFetch<void>(`/api/library/${storyId}`, { method: 'DELETE' }, token);
}