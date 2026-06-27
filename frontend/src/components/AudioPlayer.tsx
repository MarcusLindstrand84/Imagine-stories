import { useEffect, useMemo, useRef, useState, type ChangeEvent } from 'react';
import type { AudioAsset, Chapter } from '../types/api';

interface AudioPlayerProps {
  chapters: Chapter[];
  audioAssets: AudioAsset[];
  title: string;
}

function formatTime(seconds: number) {
  const m = Math.floor(seconds / 60);
  const s = Math.floor(seconds % 60);
  return `${m}:${s.toString().padStart(2, '0')}`;
}

export function AudioPlayer({ chapters, audioAssets, title }: AudioPlayerProps) {
  const audioRef = useRef<HTMLAudioElement>(null);
  const [currentChapterIndex, setCurrentChapterIndex] = useState(0);
  const [playing, setPlaying] = useState(false);
  const [progress, setProgress] = useState(0);

  const playlist = useMemo(() => {
    return chapters
      .map((ch) => {
        const asset = audioAssets.find((a) => a.chapterId === ch.id);
        return asset ? { chapter: ch, asset } : null;
      })
      .filter((x): x is { chapter: Chapter; asset: AudioAsset } => x !== null);
  }, [chapters, audioAssets]);

  const totalDuration = playlist.reduce((sum, p) => sum + p.asset.durationSeconds, 0);
  const current = playlist[currentChapterIndex];

  useEffect(() => {
    const audio = audioRef.current;
    if (!audio || !current) return;

    audio.src = current.asset.publicUrl;
    audio.load();
    if (playing) void audio.play();
  }, [current, currentChapterIndex]);

  const onTimeUpdate = () => {
    const audio = audioRef.current;
    if (!audio || !current) return;
    const elapsedBefore = playlist
      .slice(0, currentChapterIndex)
      .reduce((s, p) => s + p.asset.durationSeconds, 0);
    setProgress(elapsedBefore + audio.currentTime);
  };

  const onEnded = () => {
    if (currentChapterIndex < playlist.length - 1) {
      setCurrentChapterIndex((i) => i + 1);
    } else {
      setPlaying(false);
    }
  };

  const togglePlay = async () => {
    const audio = audioRef.current;
    if (!audio) return;
    if (playing) {
      audio.pause();
      setPlaying(false);
    } else {
      await audio.play();
      setPlaying(true);
    }
  };

  const seek = (e: ChangeEvent<HTMLInputElement>) => {
    const value = Number(e.target.value);
    let accumulated = 0;
    for (let i = 0; i < playlist.length; i++) {
      const dur = playlist[i].asset.durationSeconds;
      if (value <= accumulated + dur) {
        setCurrentChapterIndex(i);
        const audio = audioRef.current;
        if (audio) audio.currentTime = value - accumulated;
        setProgress(value);
        return;
      }
      accumulated += dur;
    }
  };

  if (playlist.length === 0) {
    return (
      <div className="player player--empty">
        <p>Inget ljud tillgängligt ännu.</p>
      </div>
    );
  }

  return (
    <div className="player">
      <audio
        ref={audioRef}
        onTimeUpdate={onTimeUpdate}
        onEnded={onEnded}
        onPlay={() => setPlaying(true)}
        onPause={() => setPlaying(false)}
      />
      <div className="player__info">
        <h3 className="player__title">{title}</h3>
        <p className="player__chapter">
          {current?.chapter.title ?? '—'} ({currentChapterIndex + 1}/{playlist.length})
        </p>
      </div>
      <div className="player__controls">
        <button type="button" className="btn btn--primary player__play" onClick={() => void togglePlay()}>
          {playing ? '⏸ Pausa' : '▶ Spela'}
        </button>
        <input
          type="range"
          className="player__seek"
          min={0}
          max={totalDuration}
          value={progress}
          onChange={seek}
        />
        <span className="player__time">
          {formatTime(progress)} / {formatTime(totalDuration)}
        </span>
      </div>
      <ul className="player__chapters">
        {playlist.map((item, index) => (
          <li key={item.chapter.id}>
            <button
              type="button"
              className={index === currentChapterIndex ? 'chapter-btn chapter-btn--active' : 'chapter-btn'}
              onClick={() => {
                setCurrentChapterIndex(index);
                setProgress(
                  playlist.slice(0, index).reduce((s, p) => s + p.asset.durationSeconds, 0),
                );
              }}
            >
              {item.chapter.chapterNumber}. {item.chapter.title}
            </button>
          </li>
        ))}
      </ul>
    </div>
  );
}