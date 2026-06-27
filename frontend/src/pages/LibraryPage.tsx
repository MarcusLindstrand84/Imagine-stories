import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { StatusBadge } from '../components/StatusBadge';
import { useAuth } from '../context/AuthContext';
import { deleteStory, listLibrary } from '../services/stories';
import type { StorySummary } from '../types/api';

function formatDuration(seconds: number) {
  if (seconds <= 0) return '—';
  const m = Math.round(seconds / 60);
  return `~${m} min`;
}

export function LibraryPage() {
  const { user } = useAuth();
  const [stories, setStories] = useState<StorySummary[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const load = async () => {
    if (!user) return;
    setLoading(true);
    try {
      const data = await listLibrary(user.accessToken);
      setStories(data);
      setError(null);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Kunde inte ladda biblioteket');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    void load();
  }, [user?.accessToken]);

  const onDelete = async (id: string) => {
    if (!user || !confirm('Ta bort denna berättelse?')) return;
    await deleteStory(user.accessToken, id);
    setStories((prev) => prev.filter((s) => s.id !== id));
  };

  if (loading) return <p className="muted">Laddar bibliotek…</p>;
  if (error) return <p className="error">{error}</p>;

  return (
    <section className="page">
      <div className="page__header">
        <div>
          <h1>Mitt bibliotek</h1>
          <p className="page__sub">Dina personliga ljudböcker</p>
        </div>
        <Link to="/create" className="btn btn--primary">+ Ny berättelse</Link>
      </div>

      {stories.length === 0 ? (
        <div className="empty-state">
          <h2>Inga berättelser ännu</h2>
          <p>Skapa din första ljudbok med en prompt — vi sköter text och uppläsning.</p>
          <Link to="/create" className="btn btn--primary">Kom igång</Link>
        </div>
      ) : (
        <div className="story-grid">
          {stories.map((story) => (
            <article key={story.id} className="story-card">
              <div className="story-card__top">
                <StatusBadge status={story.status} />
                <span className="story-card__genre">{story.genre}</span>
              </div>
              <h2 className="story-card__title">
                <Link to={`/stories/${story.id}`}>{story.title}</Link>
              </h2>
              <p className="story-card__meta">
                {formatDuration(story.totalDurationSeconds || story.targetLengthMinutes * 60)}
                {' · '}
                mål {story.targetLengthMinutes} min
              </p>
              <div className="story-card__actions">
                <Link to={`/stories/${story.id}`} className="btn btn--secondary btn--sm">
                  Öppna
                </Link>
                <button
                  type="button"
                  className="btn btn--ghost btn--sm"
                  onClick={() => void onDelete(story.id)}
                >
                  Ta bort
                </button>
              </div>
            </article>
          ))}
        </div>
      )}
    </section>
  );
}