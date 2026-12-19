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
import { PortalSwitch, TopBar } from '../../components/Ui';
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

export function DailyPage() {
  const qc = useQueryClient();
  const [wordOffset, setWordOffset] = useState(0);
  const [factOffset, setFactOffset] = useState(0);
  const [conceptIndex, setConceptIndex] = useState<number | null>(null);
  const [showIndex, setShowIndex] = useState(false);

  const queryKey = ['daily', wordOffset, factOffset, conceptIndex] as const;

  const { data, isLoading, error } = useQuery({
    queryKey,
    queryFn: () => api.dailyKnowledge({ wordOffset, factOffset, conceptIndex }),
    placeholderData: (prev) => prev,
  });

  const conceptMutation = useMutation({
    mutationFn: (payload: { conceptId?: string; markRead?: boolean; setCurrentIndex?: number }) =>
      api.updateConceptState(payload, { wordOffset, factOffset }),
    onSuccess: (updated) => {
      if (conceptIndex === null) {
        qc.setQueryData(['daily', wordOffset, factOffset, null], updated);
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

  if (isLoading && !data) {
    return <div className="text-center py-24 text-muted">Loading today&apos;s brief…</div>;
  }

  if (error || !data) {
    return <div className="text-center py-24 text-accent">Could not load daily brief.</div>;
  }

  const { wordOfTheDay: word, factOfTheDay: fact, activeConcept: concept } = data;
  const activeIdx = concept.index;
  const hasPrev = activeIdx > 0;
  const hasNext = activeIdx < data.totalConcepts - 1;

  function shuffleWord() {
    const step = 1 + Math.floor(Math.random() * Math.max(1, word.total - 1));
    setWordOffset((o) => (o + step) % word.total);
  }

  function shuffleFact() {
    const step = 1 + Math.floor(Math.random() * Math.max(1, fact.total - 1));
    setFactOffset((o) => (o + step) % fact.total);
  }

  function jumpToConcept(idx: number) {
    setConceptIndex(idx);
    setShowIndex(false);
  }

  return (
    <div className="max-w-xl mx-auto px-4 pt-3 pb-16 animate-enter-up">
      <TopBar
        left={<PortalSwitch active="daily" />}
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
        <p className="text-xs font-extrabold uppercase tracking-wider text-muted">
          {formatSwedishDate(data.date)}
        </p>
        <h1 className="text-2xl font-extrabold tracking-tight mt-0.5">Daily knowledge</h1>
        <p className="text-sm text-muted mt-1">
          Curated daily reading — zero tests, zero pressure.
        </p>
      </div>

      <div className="space-y-5">
        {/* ==================== PANEL 1: DAGENS ORD (SWEDISH) ==================== */}
        <section className="card-surface p-5 space-y-3.5">
          <div className="flex items-center justify-between gap-2">
            <div className="flex items-center gap-2.5 min-w-0">
              <span className="w-9 h-9 rounded-[10px] icon-badge-accent grid place-items-center flex-none">
                <BookText size={18} strokeWidth={2} />
              </span>
              <div>
                <h2 className="text-xs font-extrabold uppercase tracking-wider text-muted">
                  Dagens ord
                </h2>
                <span className="text-[11px] font-semibold text-muted">{word.partOfSpeech}</span>
              </div>
            </div>
            <div className="flex items-center gap-1.5">
              {wordOffset !== 0 && (
                <button
                  type="button"
                  onClick={() => setWordOffset(0)}
                  title="Tillbaka till dagens ord"
                  className="btn-secondary px-2.5 py-1.5 text-xs inline-flex items-center gap-1 cursor-pointer"
                >
                  <RotateCcw size={12} strokeWidth={2.2} />
                  Idag
                </button>
              )}
              <button
                type="button"
                onClick={shuffleWord}
                title="Slumpa ett annat ord"
                className="btn-secondary px-2.5 py-1.5 text-xs inline-flex items-center gap-1.5 cursor-pointer"
              >
                <Shuffle size={13} strokeWidth={2.2} />
                Slumpa
              </button>
            </div>
          </div>

          <div className="space-y-1.5">
            <h3 className="text-2xl font-extrabold tracking-tight">{word.word}</h3>
            <p className="text-base font-medium leading-snug">{word.meaning}</p>
          </div>

          <blockquote
            style={{ borderColor: 'var(--accent-border)', backgroundColor: 'var(--bg-subtle)' }}
            className="border-l-2 rounded-r-[10px] px-3.5 py-2.5 text-sm italic"
          >
            &ldquo;{word.example}&rdquo;
          </blockquote>

          <p className="text-xs text-muted leading-relaxed flex items-start gap-2">
            <Lightbulb size={14} strokeWidth={2} className="flex-none mt-0.5 text-accent" />
            <span>{word.nuance}</span>
          </p>
        </section>

        {/* ==================== PANEL 2: ALLMÄNBILDNING (SWEDISH) ==================== */}
        <section className="card-surface p-5 space-y-3.5">
          <div className="flex items-center justify-between gap-2">
            <div className="flex items-center gap-2.5 min-w-0">
              <span className="w-9 h-9 rounded-[10px] icon-badge-jade grid place-items-center flex-none">
                <Globe size={18} strokeWidth={2} />
              </span>
              <div className="min-w-0">
                <h2 className="text-xs font-extrabold uppercase tracking-wider text-muted">
                  Allmänbildning
                </h2>
                <span className="text-[11px] font-semibold text-jade">{fact.category}</span>
              </div>
            </div>
            <div className="flex items-center gap-1.5">
              {factOffset !== 0 && (
                <button
                  type="button"
                  onClick={() => setFactOffset(0)}
                  title="Tillbaka till dagens fakta"
                  className="btn-secondary px-2.5 py-1.5 text-xs inline-flex items-center gap-1 cursor-pointer"
                >
                  <RotateCcw size={12} strokeWidth={2.2} />
                  Idag
                </button>
              )}
              <button
                type="button"
                onClick={shuffleFact}
                title="Slumpa ny allmänbildning"
                className="btn-secondary px-2.5 py-1.5 text-xs inline-flex items-center gap-1.5 cursor-pointer"
              >
                <Shuffle size={13} strokeWidth={2.2} />
                Slumpa
              </button>
            </div>
          </div>

          <h3 className="text-lg font-extrabold tracking-tight leading-snug">{fact.title}</h3>
          <p className="text-sm leading-relaxed text-muted">{fact.body}</p>

          <div className="bg-subtle rounded-[10px] p-3 text-xs font-semibold flex items-start gap-2">
            <Sparkles size={14} strokeWidth={2.2} className="text-jade flex-none mt-0.5" />
            <span>{fact.takeaway}</span>
          </div>
        </section>

        {/* ==================== PANEL 3: AI & STATISTICS (MSc SEQUENCED NOTES) ==================== */}
        <section className="card-surface p-5 space-y-4">
          <div className="flex items-center justify-between gap-2">
            <div className="flex items-center gap-2.5 min-w-0">
              <span
                style={{ backgroundColor: 'var(--select-soft)', color: 'var(--select)' }}
                className="w-9 h-9 rounded-[10px] grid place-items-center flex-none"
              >
                <Brain size={18} strokeWidth={2} />
              </span>
              <div className="min-w-0">
                <h2 className="text-xs font-extrabold uppercase tracking-wider text-muted">
                  AI &amp; Statistics
                </h2>
                <span className="text-[11px] font-semibold text-muted block truncate">
                  {concept.arc}
                </span>
              </div>
            </div>

            <div className="flex items-center gap-1.5 flex-none">
              <span className="text-xs font-semibold text-muted tabular-nums">
                #{concept.order}/{data.totalConcepts}
              </span>
              <button
                type="button"
                onClick={() => setShowIndex((v) => !v)}
                className="btn-secondary px-2.5 py-1.5 text-xs inline-flex items-center gap-1.5 cursor-pointer"
              >
                {showIndex ? <X size={13} strokeWidth={2.2} /> : <List size={13} strokeWidth={2.2} />}
                {showIndex ? 'Close' : 'Topics'}
              </button>
            </div>
          </div>

          {showIndex ? (
            <div className="space-y-4 pt-1 animate-enter-up">
              <div className="flex items-center justify-between text-xs text-muted">
                <span>Jump to any note — nothing is locked.</span>
                <span className="font-bold tabular-nums">
                  {data.readConceptCount}/{data.totalConcepts} read
                </span>
              </div>
              <div className="space-y-4 max-h-[380px] overflow-y-auto pr-1">
                {groupedArcs.map((group) => (
                  <div key={group.arc} className="space-y-1.5">
                    <h4 className="text-[11px] font-extrabold uppercase tracking-wider text-muted px-1">
                      {group.arc}
                    </h4>
                    <div className="space-y-1">
                      {group.items.map((item) => {
                        const isCurrent = item.index === activeIdx;
                        return (
                          <button
                            key={item.id}
                            type="button"
                            onClick={() => jumpToConcept(item.index)}
                            className={`w-full flex items-center gap-2.5 px-3 py-2 rounded-[9px] text-left text-sm transition cursor-pointer ${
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
              <div className="space-y-2">
                <div className="flex items-center justify-between gap-2">
                  <h3 className="text-lg font-extrabold tracking-tight leading-snug">
                    {concept.title}
                  </h3>
                  {concept.isRead && (
                    <span className="inline-flex items-center gap-1 text-[11px] font-bold text-jade flex-none">
                      <Check size={13} strokeWidth={2.6} />
                      Read
                    </span>
                  )}
                </div>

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

              <p className="text-sm leading-relaxed text-muted">{concept.intuition}</p>

              <div className="bg-subtle rounded-[10px] px-3.5 py-3 font-mono text-xs leading-relaxed overflow-x-auto">
                {concept.mathModel}
              </div>

              <div className="space-y-1">
                <div className="text-[11px] font-extrabold uppercase tracking-wider text-muted">
                  In practice
                </div>
                <p className="text-sm leading-relaxed text-muted">{concept.inPractice}</p>
              </div>

              <div
                style={{ borderColor: 'var(--border)' }}
                className="pt-3 border-t flex items-center justify-between gap-2 flex-wrap"
              >
                <div className="flex items-center gap-1.5">
                  <button
                    type="button"
                    disabled={!hasPrev}
                    onClick={() => jumpToConcept(activeIdx - 1)}
                    aria-label="Previous concept"
                    className="btn-secondary w-9 h-9 grid place-items-center cursor-pointer disabled:opacity-40 disabled:cursor-default"
                  >
                    <ChevronLeft size={16} strokeWidth={2.2} />
                  </button>
                  <button
                    type="button"
                    disabled={!hasNext}
                    onClick={() => jumpToConcept(activeIdx + 1)}
                    aria-label="Next concept"
                    className="btn-secondary w-9 h-9 grid place-items-center cursor-pointer disabled:opacity-40 disabled:cursor-default"
                  >
                    <ChevronRight size={16} strokeWidth={2.2} />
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
                  className={`px-4 py-2 text-xs font-bold rounded-[10px] inline-flex items-center gap-1.5 cursor-pointer transition ${
                    concept.isRead ? 'btn-secondary' : 'btn-primary'
                  }`}
                >
                  <Check size={14} strokeWidth={2.5} />
                  {concept.isRead
                    ? 'Marked read'
                    : hasNext
                    ? 'Mark read & next'
                    : 'Mark read'}
                </button>
              </div>
            </>
          )}
        </section>
      </div>
    </div>
  );
}
