import type { Chapter } from '../types/api';

interface ChapterEditorProps {
  chapters: Chapter[];
  onChange: (chapters: Chapter[]) => void;
  readOnly?: boolean;
}

export function ChapterEditor({ chapters, onChange, readOnly }: ChapterEditorProps) {
  const update = (index: number, field: 'title' | 'textContent', value: string) => {
    const next = chapters.map((ch, i) =>
      i === index ? { ...ch, [field]: value } : ch,
    );
    onChange(next);
  };

  return (
    <div className="chapter-list">
      {chapters.map((chapter, index) => (
        <article key={chapter.id} className="chapter-card">
          <div className="chapter-card__header">
            <span className="chapter-card__number">Kapitel {chapter.chapterNumber}</span>
          </div>
          <label className="field">
            <span className="field__label">Titel</span>
            <input
              className="input"
              value={chapter.title}
              onChange={(e) => update(index, 'title', e.target.value)}
              readOnly={readOnly}
            />
          </label>
          <label className="field">
            <span className="field__label">Text</span>
            <textarea
              className="textarea"
              rows={8}
              value={chapter.textContent}
              onChange={(e) => update(index, 'textContent', e.target.value)}
              readOnly={readOnly}
            />
          </label>
        </article>
      ))}
    </div>
  );
}