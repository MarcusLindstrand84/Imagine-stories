import type { GenreInfo, VoiceProfile } from '../types/api';
import { apiFetch } from './api';

export function listVoices(token: string) {
  return apiFetch<VoiceProfile[]>('/api/voices', {}, token);
}

export function listGenres(token: string) {
  return apiFetch<GenreInfo[]>('/api/genres', {}, token);
}