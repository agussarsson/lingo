import { useMemo, useState } from 'react';
import { Link } from 'react-router-dom';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import {
  BookText,
  Brain,
  Check,
  ChevronLeft,
  ChevronRight,
  Globe,
  Lightbulb,
  Link2,
  List,
  RotateCcw,
  Settings,
  Shuffle,
  Sparkles,
  X,
} from 'lucide-react';
import { api } from '../../api/client';
import { MathFormula } from '../../components/MathFormula';
import { TopBar } from '../../components/Ui';
import type { MlConceptSummaryDto } from '../../types';

function formatSwedishDate(isoDate: string): string {
  try {
    const [y, m, d] = isoDate.split('-').map(Number);
    const dt = new Date(Date.UTC(y, (m ?? 1) - 1, d ?? 1));
    const formatted = new Intl.DateTimeFormat('sv-SE', {
      weekday: 'long',
      day: 'numeric',
      month: 'long',
      timeZone: 'UTC',
    }).format(dt);
    return formatted.charAt(0).toUpperCase() + formatted.slice(1);
  } catch {
    return isoDate;
  }
}

export function DailyHubPage() {
  const { data } = useQuery({
    queryKey: ['daily', 0, 0, null],
    queryFn: () => api.dailyKnowledge(),
  });

  return (
    <div className="max-w-xl mx-auto px-4 pt-3 pb-16 animate-enter-up">
      <TopBar
        back="/"
        title="Daily"
        right={
          <Link
            to="/settings"
            title="Settings"
            aria-label="Settings"
            className="w-9 h-9 rounded-[10px] grid place-items-center text-muted hover:opacity-75 transition"
          >
            <Settings size={19} strokeWidth={2} />
          </Link>
        }
      />

      <div className="mt-1 mb-6">
        {data && (
          <p className="text-xs font-extrabold uppercase tracking-wider text-muted">
            {formatSwedishDate(data.date)}
          </p>
        )}
        <h1 className="text-2xl font-extrabold tracking-tight mt-0.5">Daily knowledge</h1>
        <p className="text-sm text-muted mt-1">
          Pick a section — relaxed daily reads with zero tests.
        </p>
      </div>

      <div className="space-y-3">
        <Link
          to="/daily/word"
          className="card-surface p-5 flex items-center gap-4 hover:-translate-y-0.5 hover:shadow-sm transition group"
        >
          <span className="w-11 h-11 rounded-[11px] icon-badge-accent grid place-items-center flex-none">
            <BookText size={20} strokeWidth={2} />
          </span>
          <div className="flex-1 min-w-0">
            <h2 className="text-base font-extrabold tracking-tight">Dagens ord</h2>
            <p className="text-sm text-muted">Swedish word of the day</p>
          </div>
          <ChevronRight size={19} strokeWidth={2} className="text-muted flex-none group-hover:translate-x-0.5 transition" />
        </Link>

        <Link
          to="/daily/fact"
          className="card-surface p-5 flex items-center gap-4 hover:-translate-y-0.5 hover:shadow-sm transition group"
        >
          <span className="w-11 h-11 rounded-[11px] icon-badge-jade grid place-items-center flex-none">
            <Globe size={20} strokeWidth={2} />
          </span>
          <div className="flex-1 min-w-0">
            <h2 className="text-base font-extrabold tracking-tight">Allmänbildning</h2>
            <p className="text-sm text-muted">Daily Swedish 30-second micro-read</p>
          </div>
          <ChevronRight size={19} strokeWidth={2} className="text-muted flex-none group-hover:translate-x-0.5 transition" />
        </Link>

        <Link
          to="/daily/ml"
          className="card-surface p-5 flex items-center gap-4 hover:-translate-y-0.5 hover:shadow-sm transition group"
        >
          <span
            style={{ backgroundColor: 'var(--select-soft)', color: 'var(--select)' }}
            className="w-11 h-11 rounded-[11px] grid place-items-center flex-none"
          >
            <Brain size={20} strokeWidth={2} />
          </span>
          <div className="flex-1 min-w-0">
            <div className="flex items-center gap-2">
              <h2 className="text-base font-extrabold tracking-tight">AI &amp; Statistics</h2>
              {data && (
                <span className="badge-muted text-[11px] font-bold px-2 py-0.5 rounded-md tabular-nums">
                  #{data.currentConceptIndex + 1}/{data.totalConcepts}
                </span>
              )}
            </div>
            <p className="text-sm text-muted">
              {data
                ? `Ground-up refresher · ${data.readConceptCount} read`
                : 'Ground-up AI & stats refresher'}
            </p>
          </div>
          <ChevronRight size={19} strokeWidth={2} className="text-muted flex-none group-hover:translate-x-0.5 transition" />
        </Link>
      </div>
    </div>
  );
}

export function DailyWordPage() {
  const [wordOffset, setWordOffset] = useState(0);
  const { data, isLoading, error, refetch } = useQuery({
    queryKey: ['daily', wordOffset, 0, null],
    queryFn: () => api.dailyKnowledge({ wordOffset }),
    placeholderData: (prev) => prev,
  });

  if (isLoading && !data) return <div className="text-center py-24 text-muted">Laddar dagens ord…</div>;
  if (error || !data) {
    return (
      <div className="max-w-md mx-auto px-4 py-20 text-center space-y-3">
        <p className="text-accent font-semibold">Could not load word of the day.</p>
        <button type="button" onClick={() => void refetch()} className="btn-primary px-5 py-2.5 text-sm cursor-pointer">
          Try again
        </button>
      </div>
    );
  }

  const word = data.wordOfTheDay;

  function shuffleWord() {
    const step = 1 + Math.floor(Math.random() * Math.max(1, word.total - 1));
    setWordOffset((o) => (o + step) % word.total);
  }

  return (
    <div className="max-w-xl mx-auto px-4 pt-3 pb-16 space-y-5 animate-enter-up">
      <TopBar back="/daily" title="Dagens ord" />

      <div className="card-surface p-6 space-y-4">
        <div className="flex items-center justify-between gap-2">
          <span className="badge-muted text-xs font-bold px-2.5 py-1 rounded-md">
            {word.partOfSpeech}
          </span>
          <span className="text-xs font-semibold text-muted">
            {wordOffset === 0 ? formatSwedishDate(data.date) : 'Slumpat ord'}
          </span>
        </div>

        <div className="space-y-2 pt-1">
          <h1 className="text-3xl font-extrabold tracking-tight">{word.word}</h1>
          <p className="text-lg font-medium leading-snug">{word.meaning}</p>
        </div>

        <blockquote
          style={{ borderColor: 'var(--accent-border)', backgroundColor: 'var(--bg-subtle)' }}
          className="border-l-2 rounded-r-[10px] px-4 py-3 text-sm italic leading-relaxed"
        >
          &ldquo;{word.example}&rdquo;
        </blockquote>

        <p className="text-sm text-muted leading-relaxed flex items-start gap-2.5 pt-1">
          <Lightbulb size={16} strokeWidth={2} className="flex-none mt-0.5 text-accent" />
          <span>{word.nuance}</span>
        </p>
      </div>

      <div className="flex items-center gap-2.5">
        {wordOffset !== 0 && (
          <button
            type="button"
            onClick={() => setWordOffset(0)}
            className="btn-secondary flex-1 py-3 text-sm inline-flex items-center justify-center gap-2 cursor-pointer"
          >
            <RotateCcw size={15} strokeWidth={2.2} />
            Tillbaka till dagens
          </button>
        )}
        <button
          type="button"
          onClick={shuffleWord}
          className="btn-secondary flex-1 py-3 text-sm inline-flex items-center justify-center gap-2 cursor-pointer"
        >
          <Shuffle size={15} strokeWidth={2.2} />
          Slumpa ett till
        </button>
      </div>
    </div>
  );
}

export function DailyFactPage() {
  const [factOffset, setFactOffset] = useState(0);
  const { data, isLoading, error, refetch } = useQuery({
    queryKey: ['daily', 0, factOffset, null],
    queryFn: () => api.dailyKnowledge({ factOffset }),
    placeholderData: (prev) => prev,
  });

  if (isLoading && !data) return <div className="text-center py-24 text-muted">Laddar allmänbildning…</div>;
  if (error || !data) {
    return (
      <div className="max-w-md mx-auto px-4 py-20 text-center space-y-3">
        <p className="text-accent font-semibold">Could not load daily fact.</p>
        <button type="button" onClick={() => void refetch()} className="btn-primary px-5 py-2.5 text-sm cursor-pointer">
          Try again
        </button>
      </div>
    );
  }

  const fact = data.factOfTheDay;

  function shuffleFact() {
    const step = 1 + Math.floor(Math.random() * Math.max(1, fact.total - 1));
    setFactOffset((o) => (o + step) % fact.total);
  }

  return (
    <div className="max-w-xl mx-auto px-4 pt-3 pb-16 space-y-5 animate-enter-up">
      <TopBar back="/daily" title="Allmänbildning" />

      <div className="card-surface p-6 space-y-4">
        <div className="flex items-center justify-between gap-2">
          <span
            className="text-xs font-bold px-2.5 py-1 rounded-md text-jade"
            style={{ backgroundColor: 'var(--jade-soft)' }}
          >
            {fact.category}
          </span>
          <span className="text-xs font-semibold text-muted">
            {factOffset === 0 ? formatSwedishDate(data.date) : 'Slumpat ämne'}
          </span>
        </div>

        <h1 className="text-2xl font-extrabold tracking-tight leading-snug">{fact.title}</h1>
        <p className="text-base leading-relaxed text-muted">{fact.body}</p>

        <div className="bg-subtle rounded-[10px] p-3.5 text-sm font-semibold flex items-start gap-2.5">
          <Sparkles size={16} strokeWidth={2.2} className="text-jade flex-none mt-0.5" />
          <span>{fact.takeaway}</span>
        </div>
      </div>

      <div className="flex items-center gap-2.5">
        {factOffset !== 0 && (
          <button
            type="button"
            onClick={() => setFactOffset(0)}
            className="btn-secondary flex-1 py-3 text-sm inline-flex items-center justify-center gap-2 cursor-pointer"
          >
            <RotateCcw size={15} strokeWidth={2.2} />
            Tillbaka till dagens
          </button>
        )}
        <button
          type="button"
          onClick={shuffleFact}
          className="btn-secondary flex-1 py-3 text-sm inline-flex items-center justify-center gap-2 cursor-pointer"
        >
          <Shuffle size={15} strokeWidth={2.2} />
          Slumpa en till
        </button>
      </div>
    </div>
  );
}

export function DailyMlPage() {
  const qc = useQueryClient();
  const [conceptIndex, setConceptIndex] = useState<number | null>(null);
  const [showIndex, setShowIndex] = useState(false);

  const { data, isLoading, error, refetch } = useQuery({
    queryKey: ['daily', 0, 0, conceptIndex],
    queryFn: () => api.dailyKnowledge({ conceptIndex }),
    placeholderData: (prev) => prev,
  });

  const conceptMutation = useMutation({
    mutationFn: (payload: { conceptId?: string; markRead?: boolean; setCurrentIndex?: number }) =>
      api.updateConceptState(payload),
    onSuccess: (updated) => {
      if (conceptIndex === null) {
        qc.setQueryData(['daily', 0, 0, null], updated);
      } else {
        void qc.invalidateQueries({ queryKey: ['daily'] });
      }
    },
  });

  const groupedArcs = useMemo(() => {
    if (!data) return [];
    const groups: { arc: string; items: MlConceptSummaryDto[] }[] = [];
    for (const c of data.allConcepts) {
      let g = groups.find((x) => x.arc === c.arc);
      if (!g) {
        g = { arc: c.arc, items: [] };
        groups.push(g);
      }
      g.items.push(c);
    }
    return groups;
  }, [data]);

  if (isLoading && !data) return <div className="text-center py-24 text-muted">Loading note…</div>;
  if (error || !data) {
    return (
      <div className="max-w-md mx-auto px-4 py-20 text-center space-y-3">
        <p className="text-accent font-semibold">Could not load AI &amp; Statistics note.</p>
        <button type="button" onClick={() => void refetch()} className="btn-primary px-5 py-2.5 text-sm cursor-pointer">
          Try again
        </button>
      </div>
    );
  }

  const concept = data.activeConcept;
  const activeIdx = concept.index;
  const hasPrev = activeIdx > 0;
  const hasNext = activeIdx < data.totalConcepts - 1;

  function jumpToConcept(idx: number) {
    setConceptIndex(idx);
    setShowIndex(false);
  }

  return (
    <div className="max-w-xl mx-auto px-4 pt-3 pb-16 space-y-5 animate-enter-up">
      <TopBar
        back="/daily"
        title="AI & Statistics"
        right={
          <button
            type="button"
            onClick={() => setShowIndex((v) => !v)}
            className="btn-secondary px-3 py-1.5 text-xs inline-flex items-center gap-1.5 cursor-pointer"
          >
            {showIndex ? <X size={14} strokeWidth={2.2} /> : <List size={14} strokeWidth={2.2} />}
            {showIndex ? 'Close' : 'Topics'}
          </button>
        }
      />

      {showIndex ? (
        <div className="card-surface p-5 space-y-4 animate-enter-up">
          <div className="flex items-center justify-between text-xs text-muted">
            <span>Jump to any note — nothing is locked.</span>
            <span className="font-bold tabular-nums">
              {data.readConceptCount}/{data.totalConcepts} read
            </span>
          </div>
          <div className="space-y-5">
            {groupedArcs.map((group) => (
              <div key={group.arc} className="space-y-1.5">
                <h2 className="text-[11px] font-extrabold uppercase tracking-wider text-muted px-1">
                  {group.arc}
                </h2>
                <div className="space-y-1">
                  {group.items.map((item) => {
                    const isCurrent = item.index === activeIdx;
                    return (
                      <button
                        key={item.id}
                        type="button"
                        onClick={() => jumpToConcept(item.index)}
                        className={`w-full flex items-center gap-2.5 px-3 py-2.5 rounded-[9px] text-left text-sm transition cursor-pointer ${
                          isCurrent ? 'bg-subtle font-bold' : 'hover:bg-subtle'
                        }`}
                      >
                        <span
                          style={
                            item.isRead
                              ? { backgroundColor: 'var(--jade)', color: '#fff' }
                              : { backgroundColor: 'var(--bg-subtle)', color: 'var(--muted)' }
                          }
                          className="w-5 h-5 rounded-full grid place-items-center text-[10px] font-bold flex-none tabular-nums"
                        >
                          {item.isRead ? <Check size={11} strokeWidth={3} /> : item.order}
                        </span>
                        <span className="flex-1 min-w-0 truncate">{item.title}</span>
                      </button>
                    );
                  })}
                </div>
              </div>
            ))}
          </div>
        </div>
      ) : (
        <>
          <div className="card-surface p-6 space-y-4">
            <div className="flex items-center justify-between gap-2 flex-wrap">
              <span
                style={{ backgroundColor: 'var(--select-soft)', color: 'var(--select)' }}
                className="text-xs font-bold px-2.5 py-1 rounded-md"
              >
                {concept.arc}
              </span>
              <div className="flex items-center gap-2">
                {concept.isRead && (
                  <span className="inline-flex items-center gap-1 text-xs font-bold text-jade">
                    <Check size={13} strokeWidth={2.6} />
                    Read
                  </span>
                )}
                <span className="text-xs font-semibold text-muted tabular-nums">
                  #{concept.order} / {data.totalConcepts}
                </span>
              </div>
            </div>

            <div className="space-y-2">
              <h1 className="text-2xl font-extrabold tracking-tight leading-snug">{concept.title}</h1>

              {concept.buildsOn.length > 0 && (
                <div className="flex flex-wrap items-center gap-1.5">
                  <span className="text-[11px] font-semibold text-muted inline-flex items-center gap-1">
                    <Link2 size={12} strokeWidth={2} />
                    Builds on:
                  </span>
                  {concept.buildsOn.map((ref) => (
                    <button
                      key={ref.id}
                      type="button"
                      onClick={() => jumpToConcept(ref.index)}
                      className="badge-muted px-2 py-0.5 rounded-md text-[11px] font-bold hover:opacity-80 transition cursor-pointer"
                    >
                      #{ref.order} {ref.title}
                    </button>
                  ))}
                </div>
              )}
            </div>

            <div className="space-y-1.5">
              <div className="text-[11px] font-extrabold uppercase tracking-wider text-muted">
                The intuition
              </div>
              <p className="text-sm sm:text-[15px] leading-relaxed">{concept.intuition}</p>
            </div>

            <MathFormula latex={concept.mathModel} />

            <div className="space-y-1.5">
              <div className="text-[11px] font-extrabold uppercase tracking-wider text-muted">
                In practice
              </div>
              <p className="text-sm leading-relaxed text-muted">{concept.inPractice}</p>
            </div>
          </div>

          <div className="flex items-center justify-between gap-2 flex-wrap">
            <div className="flex items-center gap-1.5">
              <button
                type="button"
                disabled={!hasPrev}
                onClick={() => jumpToConcept(activeIdx - 1)}
                aria-label="Previous concept"
                className="btn-secondary w-10 h-10 grid place-items-center cursor-pointer disabled:opacity-40 disabled:cursor-default"
              >
                <ChevronLeft size={17} strokeWidth={2.2} />
              </button>
              <button
                type="button"
                disabled={!hasNext}
                onClick={() => jumpToConcept(activeIdx + 1)}
                aria-label="Next concept"
                className="btn-secondary w-10 h-10 grid place-items-center cursor-pointer disabled:opacity-40 disabled:cursor-default"
              >
                <ChevronRight size={17} strokeWidth={2.2} />
              </button>
              {conceptIndex !== null && conceptIndex !== data.currentConceptIndex && (
                <button
                  type="button"
                  onClick={() => setConceptIndex(null)}
                  className="text-xs font-semibold text-muted hover:underline px-2 cursor-pointer"
                >
                  Back to #{data.currentConceptIndex + 1}
                </button>
              )}
            </div>

            <button
              type="button"
              disabled={conceptMutation.isPending}
              onClick={() =>
                conceptMutation.mutate({
                  conceptId: concept.id,
                  markRead: !concept.isRead,
                })
              }
              className={`px-5 py-2.5 text-sm font-bold rounded-[10px] inline-flex items-center gap-1.5 cursor-pointer transition ${
                concept.isRead ? 'btn-secondary' : 'btn-primary'
              }`}
            >
              <Check size={15} strokeWidth={2.5} />
              {concept.isRead
                ? 'Marked read'
                : hasNext
                ? 'Mark read & next'
                : 'Mark read'}
            </button>
          </div>
        </>
      )}
    </div>
  );
}
