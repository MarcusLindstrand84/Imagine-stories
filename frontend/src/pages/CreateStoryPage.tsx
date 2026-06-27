import { useEffect, useState, type FormEvent } from 'react';
import { useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import { createStory } from '../services/stories';
import { listGenres } from '../services/voices';
import type { GenreInfo, StoryGenre } from '../types/api';

const GENRE_FALLBACK: GenreInfo[] = [
  { id: 'Fantasy', name: 'Fantasy', description: 'Magiska världar och äventyr' },
  { id: 'SciFi', name: 'Science Fiction', description: 'Framtid och teknik' },
  { id: 'Mystery', name: 'Mystery', description: 'Deckare och spänning' },
  { id: 'Romance', name: 'Romance', description: 'Kärlek och relationer' },
  { id: 'Horror', name: 'Horror', description: 'Skräck och atmosfär' },
];

export function CreateStoryPage() {
  const { user, updateCredits } = useAuth();
  const navigate = useNavigate();
  const [genres, setGenres] = useState<GenreInfo[]>(GENRE_FALLBACK);
  const [title, setTitle] = useState('');
  const [genre, setGenre] = useState<StoryGenre>('Fantasy');
  const [prompt, setPrompt] = useState('');
  const [targetLengthMinutes, setTargetLengthMinutes] = useState(15);
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState(false);

  useEffect(() => {
    if (!user) return;
    listGenres(user.accessToken)
      .then(setGenres)
      .catch(() => setGenres(GENRE_FALLBACK));
  }, [user]);

  const onSubmit = async (e: FormEvent) => {
    e.preventDefault();
    if (!user) return;
    setError(null);
    setLoading(true);
    try {
      const result = await createStory(user.accessToken, {
        title,
        genre,
        prompt,
        targetLengthMinutes,
      });
      updateCredits(user.creditsRemaining - 1);
      navigate(`/stories/${result.story.id}`);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Kunde inte skapa berättelsen');
    } finally {
      setLoading(false);
    }
  };

  const selectedGenre = genres.find((g) => g.id === genre);

  return (
    <section className="page page--narrow">
      <h1>Ny berättelse</h1>
      <p className="page__sub">
        Beskriv din idé — vi genererar kapitelindelad text som du kan redigera innan uppläsning.
      </p>

      <form onSubmit={(e) => void onSubmit(e)} className="form card">
        <label className="field">
          <span className="field__label">Titel</span>
          <input
            className="input"
            value={title}
            onChange={(e) => setTitle(e.target.value)}
            placeholder="T.ex. Den försvunna stjärnan"
            required
          />
        </label>

        <label className="field">
          <span className="field__label">Genre</span>
          <select
            className="input"
            value={genre}
            onChange={(e) => setGenre(e.target.value as StoryGenre)}
          >
            {genres.map((g) => (
              <option key={g.id} value={g.id}>{g.name}</option>
            ))}
          </select>
          {selectedGenre && (
            <span className="field__hint">{selectedGenre.description}</span>
          )}
        </label>

        <label className="field">
          <span className="field__label">Prompt</span>
          <textarea
            className="textarea"
            rows={5}
            value={prompt}
            onChange={(e) => setPrompt(e.target.value)}
            placeholder="Beskriv handling, karaktärer och stämning…"
            required
            maxLength={2000}
          />
        </label>

        <label className="field">
          <span className="field__label">Mållängd: {targetLengthMinutes} min</span>
          <input
            type="range"
            min={10}
            max={40}
            value={targetLengthMinutes}
            onChange={(e) => setTargetLengthMinutes(Number(e.target.value))}
            className="range"
          />
          <span className="field__hint">Korta historier: 10–40 minuter</span>
        </label>

        {error && <p className="error">{error}</p>}

        <button type="submit" className="btn btn--primary" disabled={loading}>
          {loading ? 'Startar generering…' : 'Generera text (1 kredit)'}
        </button>
      </form>
    </section>
  );
}