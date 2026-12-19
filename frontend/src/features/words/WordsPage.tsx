import { useMemo, useState } from 'react';
import { useQuery } from '@tanstack/react-query';
import { BookMarked } from 'lucide-react';
import { api } from '../../api/client';
import { PersonalBadge, SpeakerButton, TopBar } from '../../components/Ui';
import { courseAudioLang, getActiveCourse, setActiveCourse } from '../../lib/course';
import type { CourseId } from '../../types';

type Filter = 'all' | 'weak' | 'mastered';

export function WordsPage() {
  const [course, setCourse] = useState<CourseId>(getActiveCourse);
  const { data, isLoading } = useQuery({
    queryKey: ['words', course],
    queryFn: () => api.words(course),
  });
  const [query, setQuery] = useState('');
  const [filter, setFilter] = useState<Filter>('all');

  const words = data?.words ?? [];
  const audioLang = data?.audioLang ?? courseAudioLang(course);

  function switchCourse(next: CourseId) {
    setActiveCourse(next);
    setCourse(next);
  }

  const filtered = useMemo(() => {
    const q = query.trim().toLowerCase();
    return words.filter((w) => {
      if (filter === 'weak' && !w.isWeak) return false;
      if (filter === 'mastered' && !(w.leitnerBox >= 4 && !w.isWeak)) return false;
      if (!q) return true;
      return (
        w.pinyin.toLowerCase().includes(q) ||
        w.english.toLowerCase().includes(q) ||
        w.id.toLowerCase().includes(q)
      );
    });
  }, [words, query, filter]);

  const weakCount = words.filter((w) => w.isWeak).length;
  const masteredCount = words.filter((w) => w.leitnerBox >= 4 && !w.isWeak).length;

  return (
    <div className="max-w-xl mx-auto px-4 pt-3 pb-16 space-y-4 animate-enter-up">
      <TopBar
        back="/languages"
        title="My words"
        right={
          <div
            role="tablist"
            aria-label="Course language"
            className="inline-flex items-center rounded-[10px] p-1 bg-subtle border"
            style={{ borderColor: 'var(--border)' }}
          >
            {(
              [
                ['zh', 'ZH'],
                ['fr', 'FR'],
              ] as [CourseId, string][]
            ).map(([id, label]) => (
              <button
                key={id}
                role="tab"
                aria-selected={course === id}
                type="button"
                onClick={() => switchCourse(id)}
                className={`px-2.5 py-1 rounded-[7px] text-xs font-bold transition cursor-pointer ${
                  course === id ? 'card-surface shadow-xs' : 'text-muted hover:opacity-80'
                }`}
              >
                {label}
              </button>
            ))}
          </div>
        }
      />

      <div className="space-y-3">
        <input
          type="search"
          value={query}
          onChange={(e) => setQuery(e.target.value)}
          placeholder={course === 'fr' ? 'Search French or English…' : 'Search pinyin or English…'}
          className="input-field px-3.5 py-2.5"
        />

        <div className="flex gap-2">
          {(
            [
              ['all', `All (${words.length})`],
              ['weak', `Weak (${weakCount})`],
              ['mastered', `Mastered (${masteredCount})`],
            ] as [Filter, string][]
          ).map(([key, label]) => (
            <button
              key={key}
              type="button"
              onClick={() => setFilter(key)}
              className={`chip-choice px-3 py-1.5 text-xs font-bold cursor-pointer ${filter === key ? 'is-active' : ''}`}
            >
              {label}
            </button>
          ))}
        </div>
      </div>

      {isLoading ? (
        <p className="text-center text-muted py-16">Loading your words…</p>
      ) : words.length === 0 ? (
        <div className="card-surface p-8 text-center space-y-2">
          <div className="w-12 h-12 rounded-xl bg-subtle text-muted grid place-items-center mx-auto">
            <BookMarked size={22} strokeWidth={2} />
          </div>
          <h2 className="font-bold text-lg">No words yet</h2>
          <p className="text-sm text-muted">Complete your first lesson and your learned words will appear here.</p>
        </div>
      ) : filtered.length === 0 ? (
        <p className="text-center text-muted py-12 text-sm">No matching words.</p>
      ) : (
        <div className="space-y-2.5">
          {filtered.map((w, idx) => (
            <div
              key={w.id}
              style={{ animationDelay: `${Math.min(idx * 20, 180)}ms` }}
              className="card-surface p-4 space-y-1.5 animate-enter-up"
            >
              <div className="flex items-center justify-between gap-3">
                <div className="min-w-0">
                  <div className="flex items-center gap-2 flex-wrap">
                    <span className="text-lg font-bold break-words">{w.pinyin}</span>
                    {w.personal && <PersonalBadge />}
                    {w.isWeak && (
                      <span className="text-[11px] font-bold px-2 py-0.5 rounded-md text-accent" style={{ backgroundColor: 'var(--accent-soft)' }}>
                        Weak
                      </span>
                    )}
                  </div>
                  <div className="text-sm text-muted">
                    {w.emoji ? `${w.emoji} ` : ''}{w.english}
                  </div>
                </div>
                <SpeakerButton hanzi={w.hanzi} lang={audioLang} small />
              </div>

              {/* Leitner mastery dots (1..6) */}
              <div className="flex items-center gap-1 pt-0.5" title={`Memory box ${w.leitnerBox} of 6`}>
                {[1, 2, 3, 4, 5, 6].map((lvl) => (
                  <span
                    key={lvl}
                    style={{
                      backgroundColor:
                        lvl <= w.leitnerBox ? (w.isWeak ? 'var(--accent)' : 'var(--jade)') : 'var(--border)',
                    }}
                    className="w-2.5 h-1.5 rounded-full"
                  />
                ))}
              </div>
            </div>
          ))}
        </div>
      )}
    </div>
  );
}
