import { useEffect, useState } from 'react';
import { getStory } from '../services/stories';
import type { StoryDetail, StoryStatus } from '../types/api';

const POLLING_STATUSES: StoryStatus[] = [
  'TextGenerating',
  'AudioGenerating',
];

export function useStoryPolling(
  storyId: string | undefined,
  token: string | undefined,
  intervalMs = 2500,
) {
  const [story, setStory] = useState<StoryDetail | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (!storyId || !token) return;

    let cancelled = false;
    let timer: ReturnType<typeof setTimeout>;

    const fetchStory = async () => {
      try {
        const data = await getStory(storyId, token);
        if (cancelled) return;
        setStory(data);
        setError(null);
        setLoading(false);

        if (POLLING_STATUSES.includes(data.status)) {
          timer = setTimeout(fetchStory, intervalMs);
        }
      } catch (err) {
        if (cancelled) return;
        setError(err instanceof Error ? err.message : 'Kunde inte hämta berättelsen');
        setLoading(false);
      }
    };

    setLoading(true);
    fetchStory();

    return () => {
      cancelled = true;
      clearTimeout(timer);
    };
  }, [storyId, token, intervalMs]);

  const refresh = async () => {
    if (!storyId || !token) return;
    const data = await getStory(storyId, token);
    setStory(data);
    return data;
  };

  return { story, loading, error, refresh, setStory };
}