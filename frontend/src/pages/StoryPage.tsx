import { useEffect, useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import { AudioPlayer } from '../components/AudioPlayer';
import { ChapterEditor } from '../components/ChapterEditor';
import { StatusBadge } from '../components/StatusBadge';
import { useAuth } from '../context/AuthContext';
import { useStoryPolling } from '../hooks/useStoryPolling';
import { generateAudio, updateChapters } from '../services/stories';
import { listVoices } from '../services/voices';
import type { Chapter, VoiceProfile } from '../types/api';

export function StoryPage() {
  const { id } = useParams<{ id: string }>();
  const { user, updateCredits } = useAuth();
  const { story, loading, error, refresh, setStory } = useStoryPolling(id, user?.accessToken);
  const [chapters, setChapters] = useState<Chapter[]>([]);
  const [voices, setVoices] = useState<VoiceProfile[]>([]);
  const [selectedVoice, setSelectedVoice] = useState('');
  const [saving, setSaving] = useState(false);
  const [generatingAudio, setGeneratingAudio] = useState(false);
  const [actionError, setActionError] = useState<string | null>(null);

  useEffect(() => {
    if (story?.chapters) setChapters(story.chapters);
  }, [story?.chapters]);

  useEffect(() => {
    if (!user) return;
    listVoices(user.accessToken)
      .then((v) => {
        setVoices(v);
        if (v[0]) setSelectedVoice(v[0].id);
      })
      .catch(() => setActionError('Kunde inte ladda röster'));
  }, [user]);

  const canEdit = story && ['TextReady', 'TextEditing'].includes(story.status);
  const isGeneratingText = story?.status === 'TextGenerating';
  const isGeneratingAudio = story?.status === 'AudioGenerating';
  const isCompleted = story?.status === 'Completed';

  const onSaveChapters = async () => {
    if (!user || !story) return;
    setSaving(true);
    setActionError(null);
    try {
      const updated = await updateChapters(
        user.accessToken,
        story.id,
        chapters.map((c) => ({
          chapterId: c.id,
          title: c.title,
          textContent: c.textContent,
        })),
      );
      setStory(updated);
      setChapters(updated.chapters);
    } catch (err) {
      setActionError(err instanceof Error ? err.message : 'Kunde inte spara');
    } finally {
      setSaving(false);
    }
  };

  const onGenerateAudio = async () => {
    if (!user || !story || !selectedVoice) return;
    setGeneratingAudio(true);
    setActionError(null);
    try {
      const result = await generateAudio(user.accessToken, story.id, selectedVoice);
      const cost = story.targetLengthMinutes * 2;
      updateCredits(Math.max(0, user.creditsRemaining - cost));
      setStory(result.story);
      void refresh();
    } catch (err) {
      setActionError(err instanceof Error ? err.message : 'Ljudgenerering misslyckades');
    } finally {
      setGeneratingAudio(false);
    }
  };

  if (loading && !story) return <p className="muted">Laddar berättelse…</p>;
  if (error) return <p className="error">{error}</p>;
  if (!story) return <p className="error">Berättelsen hittades inte.</p>;

  const audioCost = story.targetLengthMinutes * 2;

  return (
    <section className="page">
      <Link to="/" className="back-link">← Tillbiblioteket</Link>

      <div className="page__header">
        <div>
          <h1>{story.title}</h1>
          <p className="page__sub">{story.genre} · mål {story.targetLengthMinutes} min</p>
        </div>
        <StatusBadge status={story.status} />
      </div>

      {isGeneratingText && (
        <div className="notice notice--active">
          <span className="spinner" />
          Genererar text… Detta tar vanligtvis några sekunder.
        </div>
      )}

      {isGeneratingAudio && (
        <div className="notice notice--active">
          <span className="spinner" />
          Genererar ljud per kapitel…
        </div>
      )}

      {story.status === 'Failed' && (
        <div className="notice notice--error">
          Något gick fel. Kontrollera jobbstatus nedan eller skapa en ny berättelse.
        </div>
      )}

      {isCompleted && (
        <div className="card">
          <h2>Lyssna</h2>
          <AudioPlayer
            chapters={story.chapters}
            audioAssets={story.audioAssets}
            title={story.title}
          />
        </div>
      )}

      {story.chapters.length > 0 && (
        <div className="card">
          <div className="card__header">
            <h2>Kapitel</h2>
            {canEdit && (
              <button
                type="button"
                className="btn btn--secondary btn--sm"
                onClick={() => void onSaveChapters()}
                disabled={saving}
              >
                {saving ? 'Sparar…' : 'Spara ändringar'}
              </button>
            )}
          </div>
          <ChapterEditor
            chapters={chapters}
            onChange={setChapters}
            readOnly={!canEdit}
          />
        </div>
      )}

      {canEdit && story.chapters.length > 0 && (
        <div className="card">
          <h2>Generera ljud</h2>
          <p className="muted">
            Välj röst och skapa uppläsning. Kostnad: ca {audioCost} krediter.
          </p>
          <label className="field">
            <span className="field__label">Röst</span>
            <select
              className="input"
              value={selectedVoice}
              onChange={(e) => setSelectedVoice(e.target.value)}
            >
              {voices.map((v) => (
                <option key={v.id} value={v.id}>{v.name}</option>
              ))}
            </select>
          </label>
          <button
            type="button"
            className="btn btn--primary"
            onClick={() => void onGenerateAudio()}
            disabled={generatingAudio || !selectedVoice}
          >
            {generatingAudio ? 'Startar…' : `Generera ljud (${audioCost} krediter)`}
          </button>
        </div>
      )}

      {story.jobs.length > 0 && (
        <div className="card card--muted">
          <h3>Jobbstatus</h3>
          <ul className="job-list">
            {story.jobs.map((job) => (
              <li key={job.id}>
                <strong>{job.jobType}</strong>: {job.status}
                {job.lastError && <span className="error"> — {job.lastError}</span>}
              </li>
            ))}
          </ul>
        </div>
      )}

      {actionError && <p className="error">{actionError}</p>}
    </section>
  );
}