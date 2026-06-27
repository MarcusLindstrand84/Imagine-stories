import type { StoryStatus } from '../types/api';

const LABELS: Record<StoryStatus, string> = {
  Draft: 'Utkast',
  TextGenerating: 'Genererar text…',
  TextReady: 'Text klar',
  TextEditing: 'Redigerar',
  VoiceSelection: 'Väljer röst',
  AudioGenerating: 'Genererar ljud…',
  Completed: 'Klar',
  Failed: 'Misslyckades',
};

const VARIANTS: Record<StoryStatus, string> = {
  Draft: 'muted',
  TextGenerating: 'active',
  TextReady: 'success',
  TextEditing: 'active',
  VoiceSelection: 'active',
  AudioGenerating: 'active',
  Completed: 'success',
  Failed: 'error',
};

export function StatusBadge({ status }: { status: StoryStatus }) {
  return (
    <span className={`badge badge--${VARIANTS[status]}`}>
      {LABELS[status]}
    </span>
  );
}