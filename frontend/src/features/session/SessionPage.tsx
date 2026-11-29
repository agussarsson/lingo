import { useEffect, useMemo, useRef, useState } from 'react';
import { useNavigate, useParams, useSearchParams } from 'react-router-dom';
import { useQueryClient } from '@tanstack/react-query';
import { api, ApiError } from '../../api/client';
import type {
  CompleteLessonResponse,
  CompleteReviewResponse,
  MatchPair,
  ResolvedItem,
  SessionResponse,
  SessionStep,
} from '../../types';
import { PersonalBadge, SpeakerButton } from '../../components/Ui';
import { getToneNumbers, TONE_LABELS, TONE_STYLES } from '../../lib/pinyin';
import { playAudio, stopAudio } from '../../lib/speech';

const PHASE_LABEL: Record<string, string> = {
  warmup: 'Warmup',
  learn: 'Learn',
  practice: 'Practice',
  test: 'Test',
  review: 'Daily review',
};

interface QueuedStep extends SessionStep {
  _uid: number;
  _retry?: boolean;
  _tries?: number;
}

interface GradedResult {
  phase: string;
  ok: boolean;
  type: SessionStep['type'];
  srsKey?: string | null;
  confusedKey?: string | null;
}

export function SessionPage({ mode }: { mode: 'lesson' | 'review' }) {
  const { lessonId } = useParams();
  const [searchParams] = useSearchParams();
  const navigate = useNavigate();
  const qc = useQueryClient();

  const sessionKey = mode === 'lesson' && lessonId ? lessonId : '__review__';
  const forceRestart = searchParams.get('restart') === '1';

  const [session, setSession] = useState<SessionResponse | null>(null);
  const [queue, setQueue] = useState<QueuedStep[]>([]);
  const [index, setIndex] = useState(0);
  const [results, setResults] = useState<GradedResult[]>([]);
  const [loading, setLoading] = useState(true);
  const [loadError, setLoadError] = useState('');
  const [lessonOutcome, setLessonOutcome] = useState<CompleteLessonResponse | null>(null);
  const [reviewOutcome, setReviewOutcome] = useState<CompleteReviewResponse | null>(null);

  const resultsRef = useRef<GradedResult[]>([]);
  const queueRef = useRef<QueuedStep[]>([]);
  resultsRef.current = results;
  queueRef.current = queue;

  async function persistProgress(
    sess: SessionResponse,
    nextIndex: number,
    nextQueue: QueuedStep[],
    nextResults: GradedResult[],
  ) {
    try {
      await api.saveSession(sessionKey, {
        mode: sess.mode,
        title: sess.title,
        isIntroSummary: sess.isIntroSummary,
        currentIndex: nextIndex,
        totalSteps: nextQueue.length,
        queueJson: JSON.stringify(nextQueue),
        resultsJson: JSON.stringify(nextResults),
      });
    } catch {
      // Best-effort auto-save; never interrupt the learner mid-step
    }
  }

  async function load(testOnly = false, ignoreSaved = false) {
    setLoading(true);
    setLoadError('');
    setLessonOutcome(null);
    setReviewOutcome(null);
    setResults([]);
    setIndex(0);

    try {
      if (!testOnly && !ignoreSaved) {
        try {
          const saved = await api.getSavedSession(sessionKey);
          const parsedQueue = JSON.parse(saved.queueJson) as QueuedStep[];
          const parsedResults = JSON.parse(saved.resultsJson) as GradedResult[];
          if (parsedQueue.length > 0 && saved.currentIndex < parsedQueue.length) {
            setSession({
              title: saved.title,
              mode: saved.mode,
              lessonId: saved.mode === 'lesson' ? saved.lessonId : null,
              isIntroSummary: saved.isIntroSummary,
              steps: parsedQueue,
            });
            setQueue(parsedQueue);
            setResults(parsedResults);
            setIndex(saved.currentIndex);
            setLoading(false);
            return;
          }
        } catch (err) {
          if (!(err instanceof ApiError && err.status === 404)) {
            // Fall through to fresh session on parse/network glitch
          }
        }
      }

      const data =
        mode === 'lesson' && lessonId
          ? await api.startLesson(lessonId, testOnly)
          : await api.startReview();
      const freshQueue = data.steps.map((s, i) => ({ ...s, _uid: i }));
      setSession(data);
      setQueue(freshQueue);
      setResults([]);
      setIndex(0);

      if (!testOnly && freshQueue.length > 0) {
        await persistProgress(data, 0, freshQueue, []);
      }
    } catch (e) {
      setLoadError(e instanceof Error ? e.message : 'Could not start session.');
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => {
    load(false, forceRestart);
    return () => stopAudio();
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [mode, lessonId, forceRestart]);

  async function finish(finalResults: GradedResult[]) {
    stopAudio();

    // Only meaning/recognition/sentence misses flag weak words — never tone-mark quizzes!
    const meaningResults = finalResults.filter((r) => r.type !== 'tone');
    const meaningMissedKeys = Array.from(
      new Set(
        meaningResults
          .filter((r) => !r.ok)
          .flatMap((r) => [r.srsKey, r.confusedKey])
          .filter((k): k is string => Boolean(k)),
      ),
    );
    const meaningSucceededKeys = Array.from(
      new Set(
        meaningResults
          .filter((r) => r.ok && r.srsKey)
          .map((r) => r.srsKey!),
      ),
    );

    if (mode === 'lesson' && lessonId) {
      const testResults = finalResults.filter((r) => r.phase === 'test');
      const score = testResults.length ? testResults.filter((r) => r.ok).length / testResults.length : 1;
      const outcome = await api.completeLesson(lessonId, score, meaningMissedKeys, meaningSucceededKeys);
      setLessonOutcome(outcome);
      await qc.invalidateQueries({ queryKey: ['path'] });
    } else {
      const answers = finalResults
        .filter((r) => r.srsKey)
        .map((r) => ({
          srsKey: r.srsKey!,
          correct: r.ok,
          isToneOnly: r.type === 'tone',
        }));
      const extraConfused = Array.from(
        new Set(
          meaningResults
            .filter((r) => !r.ok && r.confusedKey)
            .map((r) => r.confusedKey!),
        ),
      );
      const outcome = await api.completeReview(answers, extraConfused);
      setReviewOutcome(outcome);
      await qc.invalidateQueries({ queryKey: ['path'] });
    }
  }

  function handleAnswer(step: QueuedStep, ok: boolean, confusedItem?: ResolvedItem | null) {
    if (!step.graded) return;

    const confusedKey =
      !ok && step.type !== 'tone' && confusedItem && !confusedItem.noQuiz && confusedItem.id !== step.item?.id
        ? `w:${confusedItem.id}`
        : null;

    let nextResults = resultsRef.current;
    if (!step._retry) {
      nextResults = [
        ...resultsRef.current,
        { phase: step.phase, ok, type: step.type, srsKey: step.srsKey, confusedKey },
      ];
      resultsRef.current = nextResults;
      setResults(nextResults);
    }

    if (!ok && step.phase !== 'test' && (step._tries ?? 0) < 2) {
      const nextQueue = [...queueRef.current];
      const retry: QueuedStep = {
        ...step,
        _uid: Date.now() + Math.random(),
        _retry: true,
        _tries: (step._tries ?? 0) + 1,
      };
      let at = nextQueue.findIndex((s, i) => i > index && s.phase === 'test');
      if (at === -1) at = nextQueue.length;
      at = Math.max(Math.min(index + 3, at), index + 1);
      nextQueue.splice(at, 0, retry);

      // If the learner confused this word with another known word (e.g. guessed "hello" for xièxie),
      // also queue a quick reinforcement check on that confused word right after!
      if (confusedItem && !confusedItem.noQuiz && step.optionItems) {
        const alreadyQueued = nextQueue
          .slice(index + 1, at + 2)
          .some((s) => s._retry && s.srsKey === `w:${confusedItem.id}`);
        if (!alreadyQueued) {
          const allOptions = Object.values(step.optionItems);
          const options =
            step.type === 'mcMeaning'
              ? allOptions.map((o) => o.english)
              : allOptions.map((o) => o.pinyin);
          const confusedStep: QueuedStep = {
            type: step.type,
            phase: step.phase,
            graded: true,
            srsKey: `w:${confusedItem.id}`,
            item: confusedItem,
            options,
            answer: step.type === 'mcMeaning' ? confusedItem.english : confusedItem.pinyin,
            optionItems: step.optionItems,
            _uid: Date.now() + Math.random() + 1,
            _retry: true,
            _tries: 1,
          };
          nextQueue.splice(Math.min(at + 1, nextQueue.length), 0, confusedStep);
        }
      }

      queueRef.current = nextQueue;
      setQueue(nextQueue);
    }
  }

  async function handleNext() {
    stopAudio();
    const nextIdx = index + 1;
    if (nextIdx >= queueRef.current.length) {
      await finish(resultsRef.current);
      return;
    }
    setIndex(nextIdx);
    if (session) {
      persistProgress(session, nextIdx, queueRef.current, resultsRef.current);
    }
  }

  async function handlePause() {
    stopAudio();
    if (session && queueRef.current.length > 0) {
      await persistProgress(session, index, queueRef.current, resultsRef.current);
      await qc.invalidateQueries({ queryKey: ['path'] });
    }
    navigate('/');
  }

  if (loading) return <div className="text-center py-24 text-[#6b6f76]">Preparing your session…</div>;

  if (loadError) {
    return (
      <div className="max-w-lg mx-auto px-4 py-16 text-center">
        <div className="bg-white rounded-2xl border border-[#e7e1d8] p-8 space-y-4">
          <div className="text-4xl">🔒</div>
          <h2 className="text-xl font-bold">Cannot start session</h2>
          <p className="text-[#6b6f76]">{loadError}</p>
          <button
            type="button"
            onClick={() => navigate('/')}
            className="w-full py-3 rounded-xl bg-[#d64545] text-white font-bold cursor-pointer"
          >
            Back to path
          </button>
        </div>
      </div>
    );
  }

  if (session && queue.length === 0 && !lessonOutcome && !reviewOutcome) {
    return (
      <div className="max-w-lg mx-auto px-4 py-16 text-center">
        <div className="bg-white rounded-2xl border border-[#e7e1d8] p-8 space-y-4">
          <div className="text-5xl">✨</div>
          <h2 className="text-2xl font-bold">Nothing to review</h2>
          <p className="text-[#6b6f76]">You&apos;re all caught up!</p>
          <button
            type="button"
            onClick={() => navigate('/')}
            className="w-full py-3.5 rounded-xl bg-[#d64545] text-white font-bold cursor-pointer"
          >
            Back to path
          </button>
        </div>
      </div>
    );
  }

  if (lessonOutcome) {
    const pct = Math.round(lessonOutcome.score * 100);
    if (!lessonOutcome.passed) {
      return (
        <div className="max-w-lg mx-auto px-4 py-12 text-center space-y-3 animate-enter-up">
          <div className="card-surface p-8 space-y-3">
            <div className="text-5xl animate-celebrate">💪</div>
            <h2 className="text-2xl font-extrabold">Almost there!</h2>
            <p className="text-[#6b6f76]">You scored {pct}%. You need 80% to pass.</p>
          </div>
          <button type="button" onClick={() => load(true, true)} className="btn-primary w-full py-3.5 cursor-pointer">
            Retry the test
          </button>
          <button type="button" onClick={() => load(false, true)} className="btn-secondary w-full py-3.5 cursor-pointer">
            Redo the whole lesson
          </button>
          <button
            type="button"
            onClick={() => navigate('/')}
            className="w-full py-3 rounded-[10px] text-[#6b6f76] font-semibold hover:bg-black/5 cursor-pointer transition"
          >
            Back to path
          </button>
        </div>
      );
    }

    return (
      <div className="max-w-lg mx-auto px-4 py-12 text-center space-y-3 animate-enter-up">
        <div className="card-surface p-8 space-y-3">
          <div className="text-5xl animate-celebrate">{lessonOutcome.isIntroSummary ? '🏆' : '🎉'}</div>
          <h2 className="text-2xl font-extrabold">
            {lessonOutcome.isIntroSummary ? 'Block 1 complete!' : 'Lesson complete!'}
          </h2>
          <p className="text-[#6b6f76]">Score: {pct}% · +{lessonOutcome.xpEarned} XP</p>
          <p className="text-sm text-[#6b6f76]">
            {lessonOutcome.firstTime ? 'These words & phrases will show up in your daily reviews.' : 'Great refresh!'}
          </p>
          {lessonOutcome.newWords.length > 0 && (
            <div className="flex flex-wrap justify-center gap-2 pt-3">
              {lessonOutcome.newWords.map((w, i) => (
                <div
                  key={w.id}
                  style={{ animationDelay: `${i * 45}ms` }}
                  className={`px-3 py-2 rounded-[10px] text-center animate-enter-up ${w.personal ? 'bg-amber-50 border border-amber-200/70' : 'bg-[#f7f3ec]'}`}
                >
                  <div className="font-bold text-sm">{w.pinyin}</div>
                  <div className="text-xs text-[#6b6f76]">{w.english}</div>
                </div>
              ))}
            </div>
          )}
        </div>
        {lessonOutcome.isIntroSummary && (
          <button type="button" onClick={() => navigate('/intro')} className="btn-primary w-full py-3.5 cursor-pointer">
            Hear your self-introduction
          </button>
        )}
        <button
          type="button"
          onClick={() => navigate('/')}
          className={`w-full py-3.5 cursor-pointer ${lessonOutcome.isIntroSummary ? 'btn-secondary' : 'btn-primary'}`}
        >
          Continue
        </button>
      </div>
    );
  }

  if (reviewOutcome) {
    const pct = reviewOutcome.totalCount ? Math.round((reviewOutcome.correctCount / reviewOutcome.totalCount) * 100) : 100;
    return (
      <div className="max-w-lg mx-auto px-4 py-12 text-center space-y-4 animate-enter-up">
        <div className="card-surface p-8 space-y-3">
          <div className="text-5xl animate-celebrate">{pct >= 80 ? '🌟' : '🔁'}</div>
          <h2 className="text-2xl font-extrabold">Review done!</h2>
          <p className="text-[#6b6f76]">
            {reviewOutcome.correctCount} of {reviewOutcome.totalCount} right first time ({pct}%) · +{reviewOutcome.xpEarned} XP
          </p>
          <p className="text-sm text-[#6b6f76]">
            {pct >= 80 ? 'Your memory is getting stronger.' : 'The ones you missed will come back sooner.'}
          </p>
        </div>
        <button type="button" onClick={() => navigate('/')} className="btn-primary w-full py-3.5 cursor-pointer">
          Continue
        </button>
      </div>
    );
  }

  const step = queue[index];
  const progressPct = Math.round((index / Math.max(queue.length, 1)) * 100);

  return (
    <div className="max-w-xl mx-auto min-h-dvh flex flex-col">
      <header className="flex items-center gap-3 px-4 pt-4 pb-1">
        <button
          type="button"
          title="Save progress & pause"
          aria-label="Pause lesson"
          onClick={handlePause}
          className="btn-secondary px-3 py-1.5 text-xs cursor-pointer flex items-center gap-1"
        >
          ⏸ Pause
        </button>
        <div className="flex-1 h-3 rounded-full bg-[#ece6dc] overflow-hidden">
          <div className="h-full bg-emerald-600 rounded-full transition-all duration-300" style={{ width: `${progressPct}%` }} />
        </div>
        <span
          className={`text-[11px] font-extrabold uppercase tracking-wider px-2.5 py-1 rounded-md ${
            step.phase === 'test'
              ? 'bg-[#fdecec] text-[#b83232]'
              : step.phase === 'review' || step.phase === 'warmup'
              ? 'bg-amber-100 text-amber-800'
              : 'bg-[#f1ede7] text-[#6b6f76]'
          }`}
        >
          {PHASE_LABEL[step.phase] ?? step.phase}
        </span>
      </header>
      <div className="px-4 text-xs font-semibold text-[#6b6f76] flex items-center justify-between">
        <span>{session?.title}</span>
        <span className="text-[11px] font-normal">Progress auto-saves</span>
      </div>

      <StepRenderer
        key={step._uid}
        step={step}
        onAnswer={(ok, confused) => handleAnswer(step, ok, confused)}
        onNext={handleNext}
      />
    </div>
  );
}

function StepRenderer({
  step,
  onAnswer,
  onNext,
}: {
  step: QueuedStep;
  onAnswer: (ok: boolean, confusedItem?: ResolvedItem | null) => void;
  onNext: () => void;
}) {
  useEffect(() => {
    if (step.type === 'learnWord' && step.item) playAudio(step.item.hanzi);
    if (step.type === 'learnSentence' && step.sentence) playAudio(step.sentence.hanzi);
  }, [step]);

  if (step.type === 'intro') {
    return (
      <>
        <main className="flex-1 p-4 flex items-center">
          <div className="w-full card-surface p-10 text-center space-y-3 animate-enter-up">
            <div className="text-5xl animate-celebrate">{step.emoji}</div>
            <h2 className="text-2xl font-extrabold">{step.title}</h2>
            <p className="text-[#6b6f76]">{step.text}</p>
          </div>
        </main>
        <FooterButton label="Let's go" onClick={onNext} />
      </>
    );
  }

  if (step.type === 'learnWord' && step.item) {
    const item = step.item;
    const tones = getToneNumbers(item.pinyin);
    return (
      <>
        <main className="flex-1 p-4">
          <div className="card-surface p-6 space-y-4 animate-enter-up">
            {item.personal ? <PersonalBadge /> : <span className="inline-block text-xs font-bold uppercase px-2.5 py-1 rounded-md bg-[#f1ede7] text-[#6b6f76]">New word</span>}
            <div className="flex items-center gap-3 flex-wrap animate-enter-up" style={{ animationDelay: '50ms' }}>
              <span className="text-4xl font-bold tracking-tight">{item.pinyin}</span>
              <SpeakerButton hanzi={item.hanzi} />
            </div>
            {tones.length > 0 && (
              <div className="flex flex-wrap gap-1.5 animate-enter-up" style={{ animationDelay: '90ms' }}>
                {tones.map((t, i) => (
                  <span key={i} className={`text-xs font-bold px-2 py-0.5 rounded-md ${TONE_STYLES[t]}`}>
                    {TONE_LABELS[t]}
                  </span>
                ))}
              </div>
            )}
            <div className="text-xl font-medium animate-enter-up" style={{ animationDelay: '130ms' }}>
              {item.emoji ? `${item.emoji} ` : ''}{item.english}
            </div>
            {item.note && (
              <p className="text-sm bg-[#f7f3ec] rounded-[10px] p-3 text-[#4a4d52] animate-enter-up" style={{ animationDelay: '170ms' }}>
                💡 {item.note}
              </p>
            )}
          </div>
        </main>
        <FooterButton label="Got it" onClick={onNext} />
      </>
    );
  }

  if (step.type === 'learnSentence' && step.sentence) {
    const s = step.sentence;
    return (
      <>
        <main className="flex-1 p-4">
          <div className="card-surface p-6 space-y-4 animate-enter-up">
            {s.personal ? <PersonalBadge /> : <span className="inline-block text-xs font-bold uppercase px-2.5 py-1 rounded-md bg-[#f1ede7] text-[#6b6f76]">New phrase</span>}
            <div className="flex items-center gap-3 flex-wrap animate-enter-up" style={{ animationDelay: '50ms' }}>
              <span className="text-2xl font-bold">{s.text}</span>
              <SpeakerButton hanzi={s.hanzi} />
            </div>
            <div className="text-xl animate-enter-up" style={{ animationDelay: '90ms' }}>{s.english}</div>
            <div className="flex flex-wrap gap-2 pt-1">
              {s.words.map((w, i) => (
                <div
                  key={i}
                  style={{ animationDelay: `${110 + i * 40}ms` }}
                  className={`px-3 py-2 rounded-[10px] text-center animate-enter-up ${w.personal ? 'bg-amber-50 border border-amber-200/70' : 'bg-[#f7f3ec]'}`}
                >
                  <div className="font-bold text-sm">{w.pinyin}</div>
                  <div className="text-xs text-[#6b6f76]">{w.english}</div>
                </div>
              ))}
            </div>
            {s.literal && (
              <p className="text-sm bg-[#f7f3ec] rounded-[10px] p-3 text-[#4a4d52]">
                Word by word: <em>{s.literal}</em>
              </p>
            )}
          </div>
        </main>
        <FooterButton label="Continue" onClick={onNext} />
      </>
    );
  }

  if (step.type === 'match' && step.pairs) {
    return <MatchStep pairs={step.pairs} onNext={onNext} />;
  }

  if (step.type === 'build' && step.sentence && step.tiles && step.expectedOrder) {
    return <BuildStep step={step} onAnswer={(ok) => onAnswer(ok)} onNext={onNext} />;
  }

  return <ChoiceStep step={step} onAnswer={onAnswer} onNext={onNext} />;
}

function FooterButton({ label, onClick, disabled = false }: { label: string; onClick: () => void; disabled?: boolean }) {
  return (
    <footer className="sticky bottom-0 p-4 bg-[#faf6f0] border-t-2 border-[#e7e1d8]">
      <button type="button" disabled={disabled} onClick={onClick} className="btn-primary w-full py-3.5 cursor-pointer">
        {label}
      </button>
    </footer>
  );
}

function FeedbackFooter({
  ok,
  title,
  detail,
  onNext,
}: {
  ok: boolean;
  title: string;
  detail?: React.ReactNode;
  onNext: () => void;
}) {
  return (
    <footer
      className={`sticky bottom-0 p-4 border-t-2 flex items-center gap-3 animate-slide-up ${
        ok ? 'bg-emerald-50 border-emerald-200' : 'bg-[#fdecec] border-rose-200'
      }`}
    >
      <div className="flex-1 min-w-0">
        <strong className={ok ? 'text-emerald-700' : 'text-[#d64545]'}>
          {ok ? `✓ ${title}` : `✗ ${title}`}
        </strong>
        {detail && <div className="text-sm mt-0.5">{detail}</div>}
      </div>
      <button type="button" onClick={onNext} className="btn-primary px-6 py-3 cursor-pointer">
        Continue
      </button>
    </footer>
  );
}

function ChoiceStep({
  step,
  onAnswer,
  onNext,
}: {
  step: SessionStep;
  onAnswer: (ok: boolean, confusedItem?: ResolvedItem | null) => void;
  onNext: () => void;
}) {
  const [selected, setSelected] = useState<string | null>(null);
  const [checked, setChecked] = useState(false);

  const isPinyinOpt = step.type === 'mcPinyin' || step.type === 'tone';
  const label =
    step.type === 'mcMeaning' || step.type === 'mcSentence'
      ? 'What does this mean?'
      : step.type === 'tone'
      ? 'Which tones are right?'
      : 'How do you say…';

  const audio =
    step.type === 'mcMeaning' || step.type === 'tone'
      ? step.item?.hanzi
      : step.type === 'mcSentence'
      ? step.sentence?.hanzi
      : undefined;

  const personal = step.item?.personal || step.sentence?.personal;

  function check() {
    if (checked || selected == null) return;
    setChecked(true);
    const ok = selected === step.answer;
    const confused = !ok && step.optionItems ? step.optionItems[selected] ?? null : null;
    onAnswer(ok, confused);
    if (step.sentence) playAudio(step.sentence.hanzi);
    else if (step.item) playAudio(step.item.hanzi);
  }

  return (
    <>
      <main className="flex-1 p-4 space-y-4 animate-enter-up">
        <div className="flex items-center gap-2 font-bold text-sm text-[#6b6f76]">
          <span>{label}</span>
          {personal && <PersonalBadge />}
        </div>

        <div className="flex items-center gap-3 flex-wrap">
          {step.type === 'mcMeaning' && <span className="text-4xl font-bold">{step.item?.pinyin}</span>}
          {step.type === 'mcSentence' && <span className="text-2xl font-bold">{step.sentence?.text}</span>}
          {(step.type === 'mcPinyin' || step.type === 'tone') && (
            <span className="text-2xl font-bold">&ldquo;{step.item?.english}&rdquo;</span>
          )}
          {audio && <SpeakerButton hanzi={audio} />}
        </div>

        <div className="grid gap-2.5 pt-2">
          {(step.options ?? []).map((opt, i) => {
            const isCorrect = checked && opt === step.answer;
            const isWrong = checked && opt === selected && opt !== step.answer;
            const isSel = !checked && opt === selected;
            return (
              <button
                key={opt}
                type="button"
                disabled={checked}
                onClick={() => setSelected(opt)}
                style={{ animationDelay: `${i * 40}ms` }}
                className={`w-full flex items-center gap-3 p-4 rounded-[10px] border-2 text-left transition cursor-pointer disabled:cursor-default animate-enter-up ${
                  isPinyinOpt ? 'text-xl font-semibold' : 'text-base'
                } ${
                  isCorrect
                    ? 'border-emerald-600 bg-emerald-50'
                    : isWrong
                    ? 'border-[#d64545] bg-[#fdecec] animate-shake'
                    : isSel
                    ? 'border-blue-600 bg-blue-50 -translate-y-0.5 shadow-sm'
                    : 'border-[#e7e1d8] bg-white hover:border-[#cfc6b8] hover:-translate-y-0.5'
                }`}
              >
                <span className="w-7 h-7 rounded-[7px] border-2 border-[#e7e1d8] grid place-items-center text-xs font-bold text-[#6b6f76] flex-none">
                  {i + 1}
                </span>
                <span>{opt}</span>
              </button>
            );
          })}
        </div>
      </main>

      {!checked ? (
        <FooterButton label="Check" disabled={selected == null} onClick={check} />
      ) : (
        <FeedbackFooter
          ok={selected === step.answer}
          title={selected === step.answer ? 'Correct!' : 'Not quite'}
          detail={
            step.sentence
              ? `${step.sentence.text} — ${step.sentence.english}`
              : `${step.item?.pinyin} = ${step.item?.english}`
          }
          onNext={onNext}
        />
      )}
    </>
  );
}

function MatchStep({ pairs, onNext }: { pairs: MatchPair[]; onNext: () => void }) {
  const leftList = useMemo(() => [...pairs].sort(() => Math.random() - 0.5), [pairs]);
  const rightList = useMemo(() => [...pairs].sort(() => Math.random() - 0.5), [pairs]);

  const [left, setLeft] = useState<MatchPair | null>(null);
  const [right, setRight] = useState<MatchPair | null>(null);
  const [matched, setMatched] = useState<Set<string>>(new Set());
  const [wrongIds, setWrongIds] = useState<Set<string>>(new Set());
  const [mistakes, setMistakes] = useState(0);

  function pick(side: 'p' | 'en', pair: MatchPair) {
    if (matched.has(pair.id)) return;
    if (side === 'p') playAudio(pair.hanzi);

    const nextL = side === 'p' ? pair : left;
    const nextR = side === 'en' ? pair : right;
    setLeft(nextL);
    setRight(nextR);

    if (nextL && nextR) {
      if (nextL.id === nextR.id) {
        setMatched((prev) => new Set(prev).add(nextL.id));
      } else {
        setMistakes((m) => m + 1);
        setWrongIds(new Set([nextL.id, nextR.id]));
        setTimeout(() => setWrongIds(new Set()), 500);
      }
      setLeft(null);
      setRight(null);
    }
  }

  const done = matched.size === pairs.length;

  return (
    <>
      <main className="flex-1 p-4 space-y-4 animate-enter-up">
        <div className="font-bold text-sm text-[#6b6f76]">Match the pairs</div>
        <div className="grid grid-cols-2 gap-3">
          <div className="space-y-2.5">
            {leftList.map((p, i) => (
              <button
                key={p.id}
                type="button"
                disabled={matched.has(p.id)}
                onClick={() => pick('p', p)}
                style={{ animationDelay: `${i * 35}ms` }}
                className={`w-full min-h-[58px] p-3 rounded-[10px] border-2 text-lg font-semibold cursor-pointer transition animate-enter-up ${
                  matched.has(p.id)
                    ? 'opacity-35 border-emerald-500 bg-emerald-50 cursor-default'
                    : wrongIds.has(p.id)
                    ? 'border-[#d64545] bg-[#fdecec] animate-shake'
                    : left?.id === p.id
                    ? 'border-blue-600 bg-blue-50 -translate-y-0.5'
                    : 'border-[#e7e1d8] bg-white hover:border-[#cfc6b8]'
                }`}
              >
                {p.pinyin}
              </button>
            ))}
          </div>
          <div className="space-y-2.5">
            {rightList.map((p, i) => (
              <button
                key={p.id}
                type="button"
                disabled={matched.has(p.id)}
                onClick={() => pick('en', p)}
                style={{ animationDelay: `${i * 35}ms` }}
                className={`w-full min-h-[58px] p-3 rounded-[10px] border-2 text-sm font-medium cursor-pointer transition animate-enter-up ${
                  matched.has(p.id)
                    ? 'opacity-35 border-emerald-500 bg-emerald-50 cursor-default'
                    : wrongIds.has(p.id)
                    ? 'border-[#d64545] bg-[#fdecec] animate-shake'
                    : right?.id === p.id
                    ? 'border-blue-600 bg-blue-50 -translate-y-0.5'
                    : 'border-[#e7e1d8] bg-white hover:border-[#cfc6b8]'
                }`}
              >
                {p.english}
              </button>
            ))}
          </div>
        </div>
      </main>
      {done ? (
        <FeedbackFooter
          ok
          title={mistakes ? 'All matched!' : 'Perfect match!'}
          detail={mistakes ? `${mistakes} mix-up${mistakes > 1 ? 's' : ''} along the way.` : undefined}
          onNext={onNext}
        />
      ) : (
        <footer className="sticky bottom-0 p-4 bg-[#faf6f0] border-t-2 border-[#e7e1d8] text-center text-sm text-[#6b6f76]">
          Tap a pinyin word, then its meaning.
        </footer>
      )}
    </>
  );
}

function BuildStep({
  step,
  onAnswer,
  onNext,
}: {
  step: SessionStep;
  onAnswer: (ok: boolean) => void;
  onNext: () => void;
}) {
  const s = step.sentence!;
  const tiles = step.tiles!;
  const expected = step.expectedOrder!;

  const [placed, setPlaced] = useState<number[]>([]);
  const [checked, setChecked] = useState(false);
  const [ok, setOk] = useState(false);

  function check() {
    if (checked || placed.length === 0) return;
    const attempt = placed.map((k) => tiles[k].pinyin);
    const isRight = attempt.length === expected.length && attempt.every((p, i) => p === expected[i]);
    setChecked(true);
    setOk(isRight);
    onAnswer(isRight);
    playAudio(s.hanzi);
  }

  return (
    <>
      <main className="flex-1 p-4 space-y-5 animate-enter-up">
        <div className="flex items-center gap-2 font-bold text-sm text-[#6b6f76]">
          <span>Build this sentence</span>
          {s.personal && <PersonalBadge />}
        </div>

        <div className="text-2xl font-bold">&ldquo;{s.english}&rdquo;</div>

        <div
          className={`min-h-[76px] flex flex-wrap gap-2 items-start py-3 border-b-2 ${
            checked ? (ok ? 'border-emerald-600' : 'border-[#d64545]') : 'border-[#e7e1d8]'
          }`}
        >
          {placed.length === 0 ? (
            <span className="text-sm text-[#6b6f76] self-center">Tap the words below in the right order</span>
          ) : (
            placed.map((key) => (
              <button
                key={key}
                type="button"
                disabled={checked}
                onClick={() => setPlaced((prev) => prev.filter((k) => k !== key))}
                className="btn-secondary px-4 py-2 text-lg cursor-pointer disabled:cursor-default animate-tile-pop"
              >
                {tiles[key].pinyin}
              </button>
            ))
          )}
        </div>

        <div className="flex flex-wrap justify-center gap-2 pt-2">
          {tiles.map((t, i) => {
            const used = placed.includes(t.key);
            return (
              <button
                key={t.key}
                type="button"
                disabled={checked || used}
                onClick={() => setPlaced((prev) => [...prev, t.key])}
                style={{ animationDelay: `${i * 30}ms` }}
                className={`btn-secondary px-4 py-2 text-lg cursor-pointer animate-enter-up ${used ? 'invisible' : ''}`}
              >
                {t.pinyin}
              </button>
            );
          })}
        </div>
      </main>

      {!checked ? (
        <FooterButton label="Check" disabled={placed.length === 0} onClick={check} />
      ) : (
        <FeedbackFooter
          ok={ok}
          title={ok ? 'Correct!' : 'Not quite'}
          detail={
            <div className="space-y-0.5">
              <div className="flex items-center gap-2">
                <span className="font-bold">{s.text}</span>
                <SpeakerButton hanzi={s.hanzi} small />
              </div>
              {s.literal && <div className="text-xs text-[#6b6f76]">Word by word: {s.literal}</div>}
            </div>
          }
          onNext={onNext}
        />
      )}
    </>
  );
}
