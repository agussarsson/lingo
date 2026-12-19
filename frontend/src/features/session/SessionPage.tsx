import { useEffect, useMemo, useRef, useState } from 'react';
import { useNavigate, useParams, useSearchParams } from 'react-router-dom';
import { useQueryClient } from '@tanstack/react-query';
import { BookOpen, Flame, Lightbulb, Lock, Pause, RotateCcw, Volume2 } from 'lucide-react';
import { api, ApiError } from '../../api/client';
import type {
  AudioLang,
  CompleteLessonResponse,
  CompleteReviewResponse,
  CourseId,
  DialogueData,
  MatchPair,
  ResolvedItem,
  SessionResponse,
  SessionStep,
} from '../../types';
import { PersonalBadge, SpeakerButton } from '../../components/Ui';
import { courseAudioLang, courseForLessonId, getActiveCourse } from '../../lib/course';
import { getToneNumbers, isTypedTargetMatch, TONE_LABELS, TONE_STYLES } from '../../lib/pinyin';
import { playAudio, stopAudio } from '../../lib/speech';

function wordSrsKey(item: ResolvedItem): string {
  return item.id.startsWith('fr:') ? `fr:w:${item.id.slice(3)}` : `w:${item.id}`;
}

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

  const courseParam = searchParams.get('course');
  const course: CourseId =
    mode === 'lesson' && lessonId
      ? courseForLessonId(lessonId)
      : courseParam === 'fr' || courseParam === 'zh'
      ? courseParam
      : getActiveCourse();
  const sessionKey =
    mode === 'lesson' && lessonId
      ? lessonId
      : course === 'fr'
      ? '__review_fr__'
      : '__review__';
  const forceRestart = searchParams.get('restart') === '1';
  const startTestOnly = searchParams.get('testOnly') === '1';

  const [session, setSession] = useState<SessionResponse | null>(null);
  const [queue, setQueue] = useState<QueuedStep[]>([]);
  const [index, setIndex] = useState(0);
  const [results, setResults] = useState<GradedResult[]>([]);
  const [loading, setLoading] = useState(true);
  const [loadError, setLoadError] = useState('');
  const [lessonOutcome, setLessonOutcome] = useState<CompleteLessonResponse | null>(null);
  const [reviewOutcome, setReviewOutcome] = useState<CompleteReviewResponse | null>(null);
  const [finishing, setFinishing] = useState(false);
  const [finishError, setFinishError] = useState('');
  const [combo, setCombo] = useState(0);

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
    setCombo(0);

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
              courseId: course,
              audioLang: courseAudioLang(course),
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
          : await api.startReview(course);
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
    load(startTestOnly, forceRestart || startTestOnly);
    return () => stopAudio();
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [mode, lessonId, forceRestart, startTestOnly]);

  async function finish(finalResults: GradedResult[]) {
    if (finishing) return;
    stopAudio();
    setFinishing(true);
    setFinishError('');

    try {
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
        const outcome = await api.completeReview(answers, extraConfused, course);
        setReviewOutcome(outcome);
        await qc.invalidateQueries({ queryKey: ['path'] });
      }
    } catch (err) {
      setFinishError(err instanceof Error ? err.message : 'Could not save your progress. Please try again.');
    } finally {
      setFinishing(false);
    }
  }

  function handleAnswer(step: QueuedStep, ok: boolean, confusedItem?: ResolvedItem | null) {
    if (!step.graded) return;
    setCombo((c) => (ok ? c + 1 : 0));

    const confusedKey =
      !ok && step.type !== 'tone' && confusedItem && !confusedItem.noQuiz && confusedItem.id !== step.item?.id
        ? wordSrsKey(confusedItem)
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

      // If the learner confused this word with another known word,
      // also queue a quick reinforcement check on that confused word right after!
      if (confusedItem && !confusedItem.noQuiz && step.optionItems) {
        const confusedSrs = wordSrsKey(confusedItem);
        const alreadyQueued = nextQueue
          .slice(index + 1, at + 2)
          .some((s) => s._retry && s.srsKey === confusedSrs);
        if (!alreadyQueued) {
          const allOptions = Object.values(step.optionItems);
          const isEnglishOpts = step.type === 'mcMeaning' || step.type === 'listenMeaning';
          const options = isEnglishOpts
            ? allOptions.map((o) => o.english)
            : allOptions.map((o) => o.pinyin);
          const confusedStep: QueuedStep = {
            type: step.type,
            phase: step.phase,
            graded: true,
            srsKey: confusedSrs,
            item: confusedItem,
            options,
            answer: isEnglishOpts ? confusedItem.english : confusedItem.pinyin,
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
    navigate('/languages');
  }

  async function handleRestart() {
    if (!window.confirm('Restart from the beginning?')) return;
    stopAudio();
    try {
      await api.discardSession(sessionKey);
    } catch {
      // Ignore if no saved session exists
    }
    await load(startTestOnly, true);
  }

  if (loading) return <div className="text-center py-24 text-muted">Preparing your session…</div>;

  if (loadError) {
    return (
      <div className="max-w-lg mx-auto px-4 py-16 text-center">
        <div className="card-surface p-8 space-y-4">
          <div className="w-12 h-12 rounded-xl bg-subtle text-muted grid place-items-center mx-auto">
            <Lock size={22} strokeWidth={2} />
          </div>
          <h2 className="text-xl font-bold">Cannot start session</h2>
          <p className="text-muted">{loadError}</p>
          <button type="button" onClick={() => navigate('/languages')} className="btn-primary w-full py-3 cursor-pointer">
            Back to path
          </button>
        </div>
      </div>
    );
  }

  if (session && queue.length === 0 && !lessonOutcome && !reviewOutcome) {
    return (
      <div className="max-w-lg mx-auto px-4 py-16 text-center">
        <div className="card-surface p-8 space-y-4">
          <div className="text-5xl">✨</div>
          <h2 className="text-2xl font-bold">Nothing to review</h2>
          <p className="text-muted">You&apos;re all caught up!</p>
          <button type="button" onClick={() => navigate('/languages')} className="btn-primary w-full py-3.5 cursor-pointer">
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
            <p className="text-muted">You scored {pct}%. You need 80% to pass.</p>
          </div>
          <button type="button" onClick={() => load(true, true)} className="btn-primary w-full py-3.5 cursor-pointer">
            Retry the test
          </button>
          {lessonId && (
            <button
              type="button"
              onClick={() => navigate(`/lesson/${lessonId}/cheatsheet?from=fail`)}
              className="btn-secondary w-full py-3.5 cursor-pointer inline-flex items-center justify-center gap-2"
            >
              <BookOpen size={17} strokeWidth={2} />
              Review cheat sheet
            </button>
          )}
          <button type="button" onClick={() => load(false, true)} className="btn-secondary w-full py-3.5 cursor-pointer">
            Redo the whole lesson
          </button>
          <button
            type="button"
            onClick={() => navigate('/languages')}
            className="w-full py-3 rounded-[10px] text-muted font-semibold hover:opacity-80 cursor-pointer transition"
          >
            Back to path
          </button>
        </div>
      );
    }

    const partsDone = lessonOutcome.partsCompleted ?? 1;
    const totalParts = lessonOutcome.totalParts ?? 1;
    const podMastered = partsDone >= totalParts;

    return (
      <div className="max-w-lg mx-auto px-4 py-12 text-center space-y-3 animate-enter-up">
        <div className="card-surface p-8 space-y-3">
          <div className="text-5xl animate-celebrate">
            {lessonOutcome.isIntroSummary && podMastered ? '🏆' : podMastered ? '🎉' : '⚡'}
          </div>
          <h2 className="text-2xl font-extrabold">
            {lessonOutcome.isIntroSummary && podMastered
              ? 'Block 1 complete!'
              : !podMastered
              ? `Part ${partsDone} of ${totalParts} complete!`
              : totalParts > 1
              ? 'Pod mastered!'
              : 'Lesson complete!'}
          </h2>
          {totalParts > 1 && (
            <div className="flex items-center justify-center gap-1.5 pt-1">
              {Array.from({ length: totalParts }).map((_, pIdx) => (
                <span
                  key={pIdx}
                  style={{
                    backgroundColor: pIdx < partsDone ? 'var(--jade)' : 'var(--border)',
                  }}
                  className="h-2 w-10 rounded-full"
                />
              ))}
            </div>
          )}
          <p className="text-muted">Score: {pct}% · +{lessonOutcome.xpEarned} XP</p>
          <p className="text-sm text-muted">
            {!podMastered
              ? `Complete Part ${partsDone + 1} to keep building active recall and unlock the next pod.`
              : lessonOutcome.firstTime
              ? 'These words & phrases will show up in your daily reviews.'
              : 'Great refresh!'}
          </p>
          {lessonOutcome.newWords.length > 0 && partsDone === 1 && (
            <div className="flex flex-wrap justify-center gap-2 pt-3">
              {lessonOutcome.newWords.map((w, i) => (
                <div
                  key={w.id}
                  style={{ animationDelay: `${i * 45}ms` }}
                  className={`px-3 py-2 rounded-[10px] text-center animate-enter-up ${w.personal ? 'badge-personal' : 'bg-subtle'}`}
                >
                  <div className="font-bold text-sm">{w.pinyin}</div>
                  <div className="text-xs text-muted">{w.english}</div>
                </div>
              ))}
            </div>
          )}
        </div>
        {!podMastered && (
          <button
            type="button"
            onClick={() => load(false, true)}
            className="btn-primary w-full py-3.5 cursor-pointer"
          >
            Start Part {partsDone + 1} of {totalParts}
          </button>
        )}
        {lessonOutcome.isIntroSummary && podMastered && (
          <button type="button" onClick={() => navigate('/intro')} className="btn-primary w-full py-3.5 cursor-pointer">
            Hear your self-introduction
          </button>
        )}
        {lessonId && (
          <button
            type="button"
            onClick={() => navigate(`/lesson/${lessonId}/cheatsheet`)}
            className="btn-secondary w-full py-3 cursor-pointer inline-flex items-center justify-center gap-2"
          >
            <BookOpen size={17} strokeWidth={2} />
            View cheat sheet
          </button>
        )}
        <button
          type="button"
          onClick={() => navigate('/languages')}
          className={`w-full py-3.5 cursor-pointer ${!podMastered || (lessonOutcome.isIntroSummary && podMastered) ? 'btn-secondary' : 'btn-primary'}`}
        >
          {!podMastered ? 'Back to path' : 'Continue'}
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
          <p className="text-muted">
            {reviewOutcome.correctCount} of {reviewOutcome.totalCount} right first time ({pct}%) · +{reviewOutcome.xpEarned} XP
          </p>
          <p className="text-sm text-muted">
            {pct >= 80 ? 'Your memory is getting stronger.' : 'The ones you missed will come back sooner.'}
          </p>
        </div>
        <button type="button" onClick={() => navigate('/languages')} className="btn-primary w-full py-3.5 cursor-pointer">
          Continue
        </button>
      </div>
    );
  }

  const step = queue[index];
  const progressPct = Math.round((index / Math.max(queue.length, 1)) * 100);
  const audioLang: AudioLang = session?.audioLang ?? courseAudioLang(course);

  return (
    <div className="max-w-xl mx-auto min-h-dvh flex flex-col">
      <header className="flex items-center gap-2 px-4 pt-4 pb-2">
        <button
          type="button"
          title="Pause lesson"
          aria-label="Pause lesson"
          onClick={handlePause}
          className="btn-secondary px-3 py-2 text-xs cursor-pointer inline-flex items-center gap-1.5"
        >
          <Pause size={14} strokeWidth={2.2} />
          Pause
        </button>
        <button
          type="button"
          title="Restart from beginning"
          aria-label="Restart from beginning"
          onClick={handleRestart}
          className="btn-secondary w-9 h-9 grid place-items-center text-muted hover:text-accent cursor-pointer flex-none"
        >
          <RotateCcw size={15} strokeWidth={2} />
        </button>
        <div className="flex-1 h-3 rounded-full bg-subtle overflow-hidden">
          <div
            className="h-full rounded-full transition-all duration-300"
            style={{ width: `${progressPct}%`, backgroundColor: 'var(--jade)' }}
          />
        </div>
        <span
          className={`text-[11px] font-extrabold uppercase tracking-wider px-2.5 py-1 rounded-md ${
            step.phase === 'test'
              ? 'text-accent'
              : step.phase === 'review' || step.phase === 'warmup'
              ? 'badge-personal'
              : 'badge-muted'
          }`}
          style={step.phase === 'test' ? { backgroundColor: 'var(--accent-soft)' } : undefined}
        >
          {PHASE_LABEL[step.phase] ?? step.phase}
        </span>
      </header>
      <div className="px-4 pt-2 pb-1 flex items-center justify-between gap-2">
        <div className="flex items-center gap-2 min-w-0">
          <span className="text-base font-bold tracking-tight truncate">{session?.title}</span>
          {session?.totalParts && session.totalParts > 1 && (
            <span className="badge-muted text-[11px] font-bold px-2 py-0.5 rounded-md tabular-nums flex-none">
              Part {session.part ?? 1}/{session.totalParts}
            </span>
          )}
        </div>
        {combo >= 3 && (
          <span
            key={combo}
            className="badge-personal text-xs font-extrabold px-2.5 py-0.5 rounded-full whitespace-nowrap inline-flex items-center gap-1 animate-enter-up"
          >
            <Flame size={13} strokeWidth={2.2} />
            {combo} in a row
          </span>
        )}
      </div>

      {finishError && (
        <div
          style={{ backgroundColor: 'var(--accent-soft)', borderColor: 'var(--accent-border)' }}
          className="mx-4 mt-2 rounded-[10px] border px-3.5 py-2.5 flex items-center justify-between gap-3 text-sm"
        >
          <span className="text-accent font-medium">{finishError}</span>
          <button
            type="button"
            disabled={finishing}
            onClick={() => void finish(resultsRef.current)}
            className="btn-primary px-3.5 py-1.5 text-xs flex-none cursor-pointer"
          >
            {finishing ? 'Saving…' : 'Retry'}
          </button>
        </div>
      )}

      <StepRenderer
        key={step._uid}
        step={step}
        audioLang={audioLang}
        onAnswer={(ok, confused) => handleAnswer(step, ok, confused)}
        onNext={handleNext}
      />
    </div>
  );
}

function StepRenderer({
  step,
  audioLang,
  onAnswer,
  onNext,
}: {
  step: QueuedStep;
  audioLang: AudioLang;
  onAnswer: (ok: boolean, confusedItem?: ResolvedItem | null) => void;
  onNext: () => void;
}) {
  const isFrench = audioLang === 'fr-FR';

  useEffect(() => {
    if (step.type === 'learnWord' && step.item) playAudio(step.item.hanzi, false, audioLang);
    if (step.type === 'learnSentence' && step.sentence) playAudio(step.sentence.hanzi, false, audioLang);
    if (step.type === 'listenMeaning' && step.item) playAudio(step.item.hanzi, false, audioLang);
  }, [step, audioLang]);

  if (step.type === 'intro') {
    return (
      <>
        <main className="flex-1 p-4 flex items-center">
          <div className="w-full card-surface p-10 text-center space-y-3 animate-enter-up">
            <div className="text-5xl animate-celebrate">{step.emoji}</div>
            <h2 className="text-2xl font-extrabold">{step.title}</h2>
            <p className="text-muted">{step.text}</p>
          </div>
        </main>
        <FooterButton label="Let's go" onClick={onNext} />
      </>
    );
  }

  if (step.type === 'tip') {
    return (
      <>
        <main className="flex-1 p-4 flex items-center">
          <div className="w-full card-surface p-6 space-y-4 animate-enter-up">
            <span className="badge-personal inline-flex items-center gap-1.5 text-xs font-bold uppercase tracking-wider px-2.5 py-1 rounded-md">
              <Lightbulb size={14} strokeWidth={2.2} />
              Good to know
            </span>
            <h2 className="text-xl font-extrabold tracking-tight">{step.title}</h2>
            <p className="text-sm leading-relaxed text-muted">{step.text}</p>
            {step.answer && (
              <div className="bg-subtle rounded-[10px] p-3.5 text-sm font-semibold">
                {step.answer}
              </div>
            )}
          </div>
        </main>
        <FooterButton label="Got it" onClick={onNext} />
      </>
    );
  }

  if (step.type === 'learnWord' && step.item) {
    const item = step.item;
    const tones = isFrench ? [] : getToneNumbers(item.pinyin);
    return (
      <>
        <main className="flex-1 p-4">
          <div className="card-surface p-6 space-y-4 animate-enter-up">
            {item.personal ? <PersonalBadge /> : <span className="badge-muted inline-block text-xs font-bold uppercase px-2.5 py-1 rounded-md">New word</span>}
            <div className="flex items-center gap-3 flex-wrap animate-enter-up" style={{ animationDelay: '50ms' }}>
              <span className="text-3xl sm:text-4xl font-bold tracking-tight break-words">{item.pinyin}</span>
              <SpeakerButton hanzi={item.hanzi} lang={audioLang} />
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
              <p className="text-sm bg-subtle rounded-[10px] p-3 text-muted flex items-start gap-2 animate-enter-up" style={{ animationDelay: '170ms' }}>
                <Lightbulb size={16} strokeWidth={2} className="flex-none mt-0.5" />
                <span>{item.note}</span>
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
            {s.personal ? <PersonalBadge /> : <span className="badge-muted inline-block text-xs font-bold uppercase px-2.5 py-1 rounded-md">New phrase</span>}
            <div className="flex items-center gap-3 flex-wrap animate-enter-up" style={{ animationDelay: '50ms' }}>
              <span className="text-2xl font-bold">{s.text}</span>
              <SpeakerButton hanzi={s.hanzi} lang={audioLang} />
            </div>
            <div className="text-xl animate-enter-up" style={{ animationDelay: '90ms' }}>{s.english}</div>
            <div className="flex flex-wrap gap-2 pt-1">
              {s.words.map((w, i) => (
                <div
                  key={i}
                  style={{ animationDelay: `${110 + i * 40}ms` }}
                  className={`px-3 py-2 rounded-[10px] text-center animate-enter-up ${w.personal ? 'badge-personal' : 'bg-subtle'}`}
                >
                  <div className="font-bold text-sm">{w.pinyin}</div>
                  <div className="text-xs text-muted">{w.english}</div>
                </div>
              ))}
            </div>
            {s.literal && (
              <p className="text-sm bg-subtle rounded-[10px] p-3 text-muted">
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
    return <MatchStep pairs={step.pairs} audioLang={audioLang} onNext={onNext} />;
  }

  if (step.type === 'dialogue' && step.dialogue) {
    return <DialogueStep dialogue={step.dialogue} audioLang={audioLang} onNext={onNext} />;
  }

  if (step.type === 'build' && step.sentence && step.tiles && step.expectedOrder) {
    return <BuildStep step={step} audioLang={audioLang} onAnswer={(ok) => onAnswer(ok)} onNext={onNext} />;
  }

  if (step.type === 'fillBlank' && step.fillBlank) {
    return <FillBlankStep step={step} audioLang={audioLang} onAnswer={(ok) => onAnswer(ok)} onNext={onNext} />;
  }

  if (step.type === 'listenMeaning' && step.item) {
    return <ListenStep step={step} audioLang={audioLang} onAnswer={onAnswer} onNext={onNext} />;
  }

  if ((step.type === 'typePinyin' && step.item) || (step.type === 'typePinyinSentence' && step.sentence)) {
    return <TypePinyinStep step={step} audioLang={audioLang} onAnswer={(ok) => onAnswer(ok)} onNext={onNext} />;
  }

  return <ChoiceStep step={step} audioLang={audioLang} onAnswer={onAnswer} onNext={onNext} />;
}

function FooterButton({ label, onClick, disabled = false }: { label: string; onClick: () => void; disabled?: boolean }) {
  return (
    <footer
      className="sticky bottom-0 px-4 pt-4 pb-[max(1rem,env(safe-area-inset-bottom))] border-t-2"
      style={{ backgroundColor: 'var(--bg)', borderColor: 'var(--border)' }}
    >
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
      style={
        ok
          ? { backgroundColor: 'var(--jade-soft)', borderColor: 'var(--jade-border)' }
          : { backgroundColor: 'var(--accent-soft)', borderColor: 'var(--accent-border)' }
      }
      className="sticky bottom-0 px-4 pt-4 pb-[max(1rem,env(safe-area-inset-bottom))] border-t-2 flex items-center gap-3 animate-slide-up"
    >
      <div className="flex-1 min-w-0">
        <strong className={ok ? 'text-jade' : 'text-accent'}>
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
  audioLang,
  onAnswer,
  onNext,
}: {
  step: SessionStep;
  audioLang: AudioLang;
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
    if (step.sentence) playAudio(step.sentence.hanzi, true, audioLang);
    else if (step.item) playAudio(step.item.hanzi, true, audioLang);
  }

  return (
    <>
      <main className="flex-1 p-4 space-y-4 animate-enter-up">
        <div className="flex items-center gap-2 font-bold text-sm text-muted">
          <span>{label}</span>
          {personal && <PersonalBadge />}
        </div>

        <div className="flex items-center gap-3 flex-wrap">
          {step.type === 'mcMeaning' && <span className="text-3xl sm:text-4xl font-bold break-words">{step.item?.pinyin}</span>}
          {step.type === 'mcSentence' && <span className="text-xl sm:text-2xl font-bold break-words">{step.sentence?.text}</span>}
          {(step.type === 'mcPinyin' || step.type === 'tone') && (
            <span className="text-xl sm:text-2xl font-bold break-words">&ldquo;{step.item?.english}&rdquo;</span>
          )}
          {audio && <SpeakerButton hanzi={audio} lang={audioLang} />}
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
                className={`option-card w-full flex items-center gap-3 p-4 text-left cursor-pointer disabled:cursor-default animate-enter-up ${
                  isPinyinOpt ? 'text-xl font-semibold' : 'text-base'
                } ${isCorrect ? 'is-correct' : isWrong ? 'is-wrong animate-shake' : isSel ? 'is-selected' : ''}`}
              >
                <span
                  style={{ borderColor: 'var(--border)' }}
                  className="w-7 h-7 rounded-[7px] border-2 grid place-items-center text-xs font-bold text-muted flex-none"
                >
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

function ListenStep({
  step,
  audioLang,
  onAnswer,
  onNext,
}: {
  step: SessionStep;
  audioLang: AudioLang;
  onAnswer: (ok: boolean, confusedItem?: ResolvedItem | null) => void;
  onNext: () => void;
}) {
  const item = step.item!;
  const isFrench = audioLang === 'fr-FR';
  const [selected, setSelected] = useState<string | null>(null);
  const [checked, setChecked] = useState(false);
  const [revealed, setRevealed] = useState(false);

  function check() {
    if (checked || selected == null) return;
    setChecked(true);
    const ok = selected === step.answer;
    const confused = !ok && step.optionItems ? step.optionItems[selected] ?? null : null;
    onAnswer(ok, confused);
    playAudio(item.hanzi, true, audioLang);
  }

  return (
    <>
      <main className="flex-1 p-4 space-y-4 animate-enter-up">
        <div className="flex items-center gap-2 font-bold text-sm text-muted">
          <span>Listen &amp; choose the meaning</span>
          {item.personal && <PersonalBadge />}
        </div>

        <div className="card-surface p-5 flex flex-col items-center gap-3 text-center">
          <button
            type="button"
            onClick={() => playAudio(item.hanzi, true, audioLang)}
            className="btn-secondary px-6 py-3.5 text-base font-bold inline-flex items-center gap-2.5 cursor-pointer"
          >
            <Volume2 size={20} strokeWidth={2} style={{ color: 'var(--select)' }} />
            <span>Listen</span>
          </button>

          {revealed || checked ? (
            <div className="text-2xl font-bold tracking-tight animate-enter-up">{item.pinyin}</div>
          ) : (
            <button
              type="button"
              onClick={() => setRevealed(true)}
              className="text-xs font-semibold text-muted hover:opacity-80 underline underline-offset-2 cursor-pointer"
            >
              {isFrench ? "Can't listen? Show French" : "Can't listen? Show pinyin"}
            </button>
          )}
        </div>

        <div className="grid gap-2.5 pt-1">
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
                className={`option-card w-full flex items-center gap-3 p-4 text-left text-base cursor-pointer disabled:cursor-default animate-enter-up ${
                  isCorrect ? 'is-correct' : isWrong ? 'is-wrong animate-shake' : isSel ? 'is-selected' : ''
                }`}
              >
                <span
                  style={{ borderColor: 'var(--border)' }}
                  className="w-7 h-7 rounded-[7px] border-2 grid place-items-center text-xs font-bold text-muted flex-none"
                >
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
          detail={`${item.pinyin} = ${item.english}`}
          onNext={onNext}
        />
      )}
    </>
  );
}

function TypePinyinStep({
  step,
  audioLang,
  onAnswer,
  onNext,
}: {
  step: SessionStep;
  audioLang: AudioLang;
  onAnswer: (ok: boolean) => void;
  onNext: () => void;
}) {
  const isFrench = audioLang === 'fr-FR';
  const isSentence = step.type === 'typePinyinSentence' && Boolean(step.sentence);
  const promptEnglish = isSentence ? step.sentence!.english : step.item!.english;
  const expectedPinyin = step.answer ?? (isSentence ? step.sentence!.text : step.item!.pinyin);
  const hanzi = isSentence ? step.sentence!.hanzi : step.item!.hanzi;
  const personal = isSentence ? step.sentence!.personal : step.item!.personal;

  const inputRef = useRef<HTMLInputElement>(null);
  const [value, setValue] = useState('');
  const [checked, setChecked] = useState(false);
  const [isCorrect, setIsCorrect] = useState(false);

  const trimmed = value.trim();

  function check() {
    if (checked || !trimmed) return;
    inputRef.current?.blur();
    const ok = isTypedTargetMatch(trimmed, expectedPinyin, audioLang);
    setIsCorrect(ok);
    setChecked(true);
    onAnswer(ok);
    playAudio(hanzi, true, audioLang);
  }

  return (
    <>
      <main className="flex-1 p-4 space-y-4 animate-enter-up">
        <div className="flex items-center gap-2 font-bold text-sm text-muted">
          <span>
            {isFrench
              ? isSentence
                ? 'Type this sentence in French'
                : 'Type in French'
              : isSentence
              ? 'Type this sentence in pinyin'
              : 'Type in pinyin'}
          </span>
          {personal && <PersonalBadge />}
        </div>

        <div className="text-2xl sm:text-3xl font-bold tracking-tight break-words">
          &ldquo;{promptEnglish}&rdquo;
        </div>

        <div className="space-y-2 pt-2">
          <input
            ref={inputRef}
            type="text"
            value={value}
            disabled={checked}
            autoFocus
            enterKeyHint="done"
            autoCapitalize="none"
            autoCorrect="off"
            spellCheck={false}
            placeholder={
              isFrench
                ? isSentence
                  ? 'Type French (accents & punctuation optional)...'
                  : 'Type French (accents optional)...'
                : isSentence
                ? 'Type pinyin (tones & punctuation optional)...'
                : 'Type pinyin (tones optional)...'
            }
            onChange={(e) => setValue(e.target.value)}
            onKeyDown={(e) => {
              if (e.key === 'Enter') {
                e.preventDefault();
                inputRef.current?.blur();
              }
            }}
            className="input-field w-full text-lg font-semibold px-4 py-3.5"
          />
          <p className="text-xs text-muted">
            {isFrench
              ? isSentence
                ? 'Accents & punctuation are optional — e.g. "hier je suis alle au cinema"'
                : 'Accents are optional — e.g. "ca marche" or "plutot"'
              : isSentence
              ? 'Tones & punctuation are optional — e.g. "wo hen hao"'
              : 'Tone marks are optional — e.g. "ni hao"'}
          </p>
        </div>
      </main>

      {!checked ? (
        <FooterButton label="Check" disabled={!trimmed} onClick={check} />
      ) : (
        <FeedbackFooter
          ok={isCorrect}
          title={isCorrect ? 'Correct!' : 'Not quite'}
          detail={isSentence ? `${step.sentence!.text} — ${promptEnglish}` : `${step.item!.pinyin} = ${promptEnglish}`}
          onNext={onNext}
        />
      )}
    </>
  );
}

function FillBlankStep({
  step,
  audioLang,
  onAnswer,
  onNext,
}: {
  step: SessionStep;
  audioLang: AudioLang;
  onAnswer: (ok: boolean) => void;
  onNext: () => void;
}) {
  const fb = step.fillBlank!;
  const inputRef = useRef<HTMLInputElement>(null);
  const [selected, setSelected] = useState<string | null>(null);
  const [typedValue, setTypedValue] = useState('');
  const [checked, setChecked] = useState(false);
  const [isCorrect, setIsCorrect] = useState(false);

  const canCheck = fb.typed ? typedValue.trim().length > 0 : selected !== null;

  function check() {
    if (checked || !canCheck) return;
    inputRef.current?.blur();
    const ok = fb.typed
      ? isTypedTargetMatch(typedValue.trim(), fb.blankAnswer, audioLang)
      : selected === fb.blankAnswer;
    setIsCorrect(ok);
    setChecked(true);
    onAnswer(ok);
    playAudio(fb.fullText, true, audioLang);
  }

  const displayedBlank = checked
    ? fb.blankAnswer
    : fb.typed
    ? typedValue.trim() || '___'
    : selected ?? '___';

  return (
    <>
      <main className="flex-1 p-4 space-y-4 animate-enter-up">
        <div className="flex items-center justify-between gap-2 flex-wrap">
          <span className="font-bold text-sm text-muted">
            {fb.typed ? 'Type the missing form' : 'Complete the sentence'}
          </span>
          <span className="badge-personal text-xs font-bold px-2.5 py-1 rounded-md">
            {fb.cue}
          </span>
        </div>

        <div className="card-surface p-5 space-y-2.5">
          <p className="text-xl sm:text-2xl font-bold leading-snug break-words">
            {fb.promptBefore}
            <span
              style={
                checked
                  ? isCorrect
                    ? { backgroundColor: 'var(--jade-soft)', color: 'var(--jade)', borderColor: 'var(--jade-border)' }
                    : { backgroundColor: 'var(--accent-soft)', color: 'var(--accent)', borderColor: 'var(--accent-border)' }
                  : { backgroundColor: 'var(--select-soft)', color: 'var(--select)', borderColor: 'var(--border)' }
              }
              className="inline-block px-2.5 py-0.5 mx-0.5 rounded-[8px] border font-extrabold"
            >
              {displayedBlank}
            </span>
            {fb.promptAfter}
          </p>
          <p className="text-sm text-muted">&ldquo;{fb.english}&rdquo;</p>
        </div>

        {fb.typed ? (
          <div className="space-y-2 pt-1">
            <input
              ref={inputRef}
              type="text"
              value={typedValue}
              disabled={checked}
              autoFocus
              enterKeyHint="done"
              autoCapitalize="none"
              autoCorrect="off"
              spellCheck={false}
              placeholder="Type the missing word(s) (accents optional)..."
              onChange={(e) => setTypedValue(e.target.value)}
              onKeyDown={(e) => {
                if (e.key === 'Enter') {
                  e.preventDefault();
                  inputRef.current?.blur();
                }
              }}
              className="input-field w-full text-lg font-semibold px-4 py-3.5"
            />
            <p className="text-xs text-muted">Accents are optional — focus on the right form.</p>
          </div>
        ) : (
          <div className="grid gap-2.5 pt-1">
            {(fb.options ?? []).map((opt, i) => {
              const optCorrect = checked && opt === fb.blankAnswer;
              const optWrong = checked && opt === selected && opt !== fb.blankAnswer;
              const optSel = !checked && opt === selected;
              return (
                <button
                  key={opt}
                  type="button"
                  disabled={checked}
                  onClick={() => setSelected(opt)}
                  style={{ animationDelay: `${i * 40}ms` }}
                  className={`option-card w-full flex items-center gap-3 p-4 text-left text-lg font-semibold cursor-pointer disabled:cursor-default animate-enter-up ${
                    optCorrect ? 'is-correct' : optWrong ? 'is-wrong animate-shake' : optSel ? 'is-selected' : ''
                  }`}
                >
                  <span
                    style={{ borderColor: 'var(--border)' }}
                    className="w-7 h-7 rounded-[7px] border-2 grid place-items-center text-xs font-bold text-muted flex-none"
                  >
                    {i + 1}
                  </span>
                  <span>{opt}</span>
                </button>
              );
            })}
          </div>
        )}
      </main>

      {!checked ? (
        <FooterButton label="Check" disabled={!canCheck} onClick={check} />
      ) : (
        <FeedbackFooter
          ok={isCorrect}
          title={isCorrect ? 'Correct!' : 'Not quite'}
          detail={
            <div className="space-y-1">
              <div className="flex items-center gap-2">
                <span className="font-bold">{fb.fullText}</span>
                <SpeakerButton hanzi={fb.fullText} lang={audioLang} small />
              </div>
              {fb.note && <div className="text-xs text-muted">{fb.note}</div>}
            </div>
          }
          onNext={onNext}
        />
      )}
    </>
  );
}

function MatchStep({ pairs, audioLang, onNext }: { pairs: MatchPair[]; audioLang: AudioLang; onNext: () => void }) {
  const leftList = useMemo(() => [...pairs].sort(() => Math.random() - 0.5), [pairs]);
  const rightList = useMemo(() => [...pairs].sort(() => Math.random() - 0.5), [pairs]);

  const [left, setLeft] = useState<MatchPair | null>(null);
  const [right, setRight] = useState<MatchPair | null>(null);
  const [matched, setMatched] = useState<Set<string>>(new Set());
  const [wrongIds, setWrongIds] = useState<Set<string>>(new Set());
  const [mistakes, setMistakes] = useState(0);

  function pick(side: 'p' | 'en', pair: MatchPair) {
    if (matched.has(pair.id)) return;
    if (side === 'p') playAudio(pair.hanzi, true, audioLang);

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
        <div className="font-bold text-sm text-muted">Match the pairs</div>
        <div className="grid grid-cols-2 gap-3">
          <div className="space-y-2.5">
            {leftList.map((p, i) => (
              <button
                key={p.id}
                type="button"
                disabled={matched.has(p.id)}
                onClick={() => pick('p', p)}
                style={{ animationDelay: `${i * 35}ms` }}
                className={`option-card w-full min-h-[58px] p-3 text-lg font-semibold cursor-pointer animate-enter-up ${
                  matched.has(p.id)
                    ? 'is-correct opacity-35 cursor-default'
                    : wrongIds.has(p.id)
                    ? 'is-wrong animate-shake'
                    : left?.id === p.id
                    ? 'is-selected'
                    : ''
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
                className={`option-card w-full min-h-[58px] p-3 text-sm font-medium cursor-pointer animate-enter-up ${
                  matched.has(p.id)
                    ? 'is-correct opacity-35 cursor-default'
                    : wrongIds.has(p.id)
                    ? 'is-wrong animate-shake'
                    : right?.id === p.id
                    ? 'is-selected'
                    : ''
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
        <footer
          style={{ backgroundColor: 'var(--bg)', borderColor: 'var(--border)' }}
          className="sticky bottom-0 px-4 pt-4 pb-[max(1rem,env(safe-area-inset-bottom))] border-t-2 text-center text-sm text-muted"
        >
          Match each word to its meaning.
        </footer>
      )}
    </>
  );
}

function BuildStep({
  step,
  audioLang,
  onAnswer,
  onNext,
}: {
  step: SessionStep;
  audioLang: AudioLang;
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
    playAudio(s.hanzi, true, audioLang);
  }

  return (
    <>
      <main className="flex-1 p-4 space-y-5 animate-enter-up">
        <div className="flex items-center gap-2 font-bold text-sm text-muted">
          <span>Build this sentence</span>
          {s.personal && <PersonalBadge />}
        </div>

        <div className="text-2xl font-bold">&ldquo;{s.english}&rdquo;</div>

        <div
          style={{ borderColor: checked ? (ok ? 'var(--jade)' : 'var(--accent)') : 'var(--border)' }}
          className="min-h-[76px] flex flex-wrap gap-2 items-start py-3 border-b-2"
        >
          {placed.length === 0 ? (
            <span className="text-sm text-muted self-center">Tap words in order</span>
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
                <SpeakerButton hanzi={s.hanzi} lang={audioLang} small />
              </div>
              {s.literal && <div className="text-xs text-muted">Word by word: {s.literal}</div>}
            </div>
          }
          onNext={onNext}
        />
      )}
    </>
  );
}

function DialogueStep({ dialogue, audioLang, onNext }: { dialogue: DialogueData; audioLang: AudioLang; onNext: () => void }) {
  const { turns } = dialogue;

  // Reveal initial partner turns until the first user turn (or end)
  const firstUserIdx = turns.findIndex((t) => t.speaker === 'user');
  const [activeIdx, setActiveIdx] = useState(firstUserIdx === -1 ? turns.length : firstUserIdx);
  const [placed, setPlaced] = useState<number[]>([]);
  const [wrongMsg, setWrongMsg] = useState<string | null>(null);
  const [revealedHints, setRevealedHints] = useState<Set<number>>(new Set());

  const completed = activeIdx >= turns.length;
  const activeTurn = !completed ? turns[activeIdx] : null;

  // Auto-play the latest partner line whenever the visible history advances
  useEffect(() => {
    const lastPartnerIdx = activeIdx - 1;
    if (lastPartnerIdx >= 0 && turns[lastPartnerIdx]?.speaker === 'partner') {
      playAudio(turns[lastPartnerIdx].sentence.hanzi, false, audioLang);
    }
  }, [activeIdx, turns, audioLang]);

  function toggleHint(i: number) {
    setRevealedHints((prev) => {
      const next = new Set(prev);
      if (next.has(i)) next.delete(i);
      else next.add(i);
      return next;
    });
  }

  function advancePastPartners(fromIdx: number) {
    let idx = fromIdx;
    while (idx < turns.length && turns[idx].speaker === 'partner') {
      idx++;
    }
    setActiveIdx(idx);
    setPlaced([]);
    setWrongMsg(null);
  }

  function checkTurn() {
    if (!activeTurn || activeTurn.speaker !== 'user' || !activeTurn.tiles || !activeTurn.expectedOrder) return;
    const attempt = placed.map((k) => activeTurn.tiles![k].pinyin);
    const isRight =
      attempt.length === activeTurn.expectedOrder.length &&
      attempt.every((p, i) => p === activeTurn.expectedOrder![i]);

    if (isRight) {
      playAudio(activeTurn.sentence.hanzi, true, audioLang);
      advancePastPartners(activeIdx + 1);
    } else {
      setWrongMsg(activeTurn.sentence.text);
      setPlaced([]);
    }
  }

  const visibleTurns = turns.slice(0, activeIdx);

  return (
    <>
      <main className="flex-1 p-4 space-y-4 animate-enter-up">
        <div className="flex items-center gap-2 font-bold text-sm text-muted">
          <span>💬 Conversation · {dialogue.title}</span>
        </div>

        {/* Chat thread */}
        <div className="space-y-3">
          {visibleTurns.map((t, i) => {
            const isPartner = t.speaker === 'partner';
            const showEn = revealedHints.has(i);
            return (
              <div
                key={t.sentence.id}
                className={`flex gap-2.5 animate-enter-up ${isPartner ? 'justify-start' : 'justify-end'}`}
              >
                {isPartner && (
                  <div className="w-9 h-9 rounded-[10px] bg-subtle grid place-items-center text-lg flex-none mt-0.5">
                    {dialogue.partnerEmoji}
                  </div>
                )}
                <div
                  style={
                    isPartner
                      ? { backgroundColor: 'var(--surface)', borderColor: 'var(--border)' }
                      : { backgroundColor: 'var(--accent-soft)', borderColor: 'var(--accent-border)' }
                  }
                  className="max-w-[82%] rounded-xl border px-3.5 py-2.5 space-y-1 shadow-xs"
                >
                  {isPartner && <div className="text-[11px] font-bold text-muted">{dialogue.partnerName}</div>}
                  <div className="flex items-center gap-2">
                    <span className="font-bold text-base break-words">{t.sentence.text}</span>
                    <SpeakerButton hanzi={t.sentence.hanzi} lang={audioLang} small />
                  </div>
                  {isPartner ? (
                    <button
                      type="button"
                      onClick={() => toggleHint(i)}
                      className="text-xs text-muted hover:underline cursor-pointer text-left"
                    >
                      {showEn ? t.sentence.english : 'Tap for English'}
                    </button>
                  ) : (
                    <div className="text-xs text-muted">{t.sentence.english}</div>
                  )}
                </div>
              </div>
            );
          })}
        </div>

        {/* Active user turn */}
        {activeTurn && activeTurn.speaker === 'user' && activeTurn.tiles && (
          <div className="card-surface p-4 space-y-3 animate-enter-up">
            <div className="text-xs font-bold uppercase tracking-wider text-accent">Your turn</div>
            <div className="font-bold text-base">{activeTurn.cue || activeTurn.sentence.english}</div>

            {wrongMsg && (
              <div
                style={{ backgroundColor: 'var(--accent-soft)', borderColor: 'var(--accent-border)' }}
                className="rounded-[10px] border p-2.5 text-sm animate-shake"
              >
                <span className="font-bold text-accent">Try: </span>
                <span className="font-semibold">{wrongMsg}</span>
              </div>
            )}

            <div
              style={{ borderColor: 'var(--border)' }}
              className="min-h-[60px] flex flex-wrap gap-2 items-start py-2 border-b-2"
            >
              {placed.length === 0 ? (
                <span className="text-sm text-muted self-center">Tap words in order</span>
              ) : (
                placed.map((key) => (
                  <button
                    key={key}
                    type="button"
                    onClick={() => setPlaced((prev) => prev.filter((k) => k !== key))}
                    className="btn-secondary px-3.5 py-1.5 text-base cursor-pointer animate-tile-pop"
                  >
                    {activeTurn.tiles![key].pinyin}
                  </button>
                ))
              )}
            </div>

            <div className="flex flex-wrap justify-center gap-2 pt-1">
              {activeTurn.tiles.map((t, i) => {
                const used = placed.includes(t.key);
                return (
                  <button
                    key={t.key}
                    type="button"
                    disabled={used}
                    onClick={() => {
                      setWrongMsg(null);
                      setPlaced((prev) => [...prev, t.key]);
                    }}
                    style={{ animationDelay: `${i * 25}ms` }}
                    className={`btn-secondary px-3.5 py-1.5 text-base cursor-pointer animate-enter-up ${used ? 'invisible' : ''}`}
                  >
                    {t.pinyin}
                  </button>
                );
              })}
            </div>
          </div>
        )}
      </main>

      {completed ? (
        <FeedbackFooter ok title="Great conversation!" detail="You handled every turn." onNext={onNext} />
      ) : (
        <FooterButton label="Send reply" disabled={placed.length === 0} onClick={checkTurn} />
      )}
    </>
  );
}
