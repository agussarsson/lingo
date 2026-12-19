import { useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { useQuery } from '@tanstack/react-query';
import {
  ArrowRight,
  BookMarked,
  BookOpen,
  Briefcase,
  Calendar,
  Check,
  Clock,
  CloudSun,
  Compass,
  Flame,
  Hand,
  Heart,
  HeartPulse,
  Laptop,
  Layers,
  Lock,
  MessageSquare,
  Mic,
  Pause,
  Plane,
  Play,
  RefreshCw,
  Scale,
  Settings,
  ShoppingBag,
  Sparkles,
  Star,
  Target,
  Trophy,
  Utensils,
  Zap,
  type LucideIcon,
} from 'lucide-react';
import { api } from '../../api/client';
import { TopBar } from '../../components/Ui';
import { getActiveCourse, setActiveCourse } from '../../lib/course';
import type { CourseId } from '../../types';

const KIND_LABEL: Record<string, string> = {
  words: 'Words',
  phrases: 'Phrases',
  practice: 'Deep dive',
  review: 'Block review',
};

const BLOCK_ICONS: Record<string, LucideIcon> = {
  b1: Hand,
  b2: Utensils,
  b3: Calendar,
  b4: Clock,
  b5: Compass,
  b6: ShoppingBag,
  b7: CloudSun,
  b8: Heart,
  b9: Plane,
  b10: HeartPulse,
  b11: Briefcase,
  'fr-b1': MessageSquare,
  'fr-b2': BookOpen,
  'fr-b3': Compass,
  'fr-b4': Zap,
  'fr-b5': Scale,
  'fr-b6': Laptop,
  'fr-b7': Utensils,
  'fr-b8': Flame,
};

export function HomePage() {
  const navigate = useNavigate();
  const [course, setCourse] = useState<CourseId>(getActiveCourse);
  const { data: path, isLoading, error, refetch } = useQuery({
    queryKey: ['path', course],
    queryFn: () => api.path(course),
  });

  function switchCourse(next: CourseId) {
    setActiveCourse(next);
    setCourse(next);
  }

  if (isLoading) return <div className="text-center py-24 text-muted">Loading your path…</div>;
  if (error || !path) {
    return (
      <div className="max-w-md mx-auto px-4 py-20 text-center space-y-3">
        <p className="text-accent font-semibold">Could not load your path.</p>
        <button type="button" onClick={() => void refetch()} className="btn-primary px-5 py-2.5 text-sm cursor-pointer">
          Try again
        </button>
      </div>
    );
  }

  const goalReached = path.lessonsToday >= path.dailyGoal;
  const allLessons = path.blocks.flatMap((b) => b.lessons);
  const nextNode = allLessons.find((l) => l.id === path.nextLessonId) ?? null;

  return (
    <div className="max-w-xl mx-auto px-4 pt-3 pb-16 animate-enter-up">
      <TopBar
        back="/"
        title="Lingo"
        right={
          <div className="flex items-center gap-1.5">
            <span
              title="Day streak"
              className="card-surface px-2.5 py-1.5 rounded-[10px] text-sm font-bold inline-flex items-center gap-1.5 tabular-nums"
            >
              <Flame size={15} strokeWidth={2.2} className="text-accent" />
              {path.streak}
            </span>
            <span
              title="XP"
              className="card-surface px-2.5 py-1.5 rounded-[10px] text-sm font-bold inline-flex items-center gap-1.5 tabular-nums"
            >
              <Star size={15} strokeWidth={2.2} style={{ color: 'var(--gold-ink)' }} />
              {path.xp}
            </span>
            <Link
              to="/words"
              title="My words"
              aria-label="My words"
              className="w-9 h-9 rounded-[10px] grid place-items-center text-muted hover:opacity-75 transition"
            >
              <BookMarked size={19} strokeWidth={2} />
            </Link>
            <Link
              to="/settings"
              title="Settings"
              aria-label="Settings"
              className="w-9 h-9 rounded-[10px] grid place-items-center text-muted hover:opacity-75 transition"
            >
              <Settings size={19} strokeWidth={2} />
            </Link>
          </div>
        }
      />

      <div className="mt-1 mb-6">
        <div className="flex items-center justify-between gap-3 flex-wrap">
          <h1 className="text-2xl font-extrabold tracking-tight">
            {course === 'fr' ? `Salut, ${path.firstName}!` : `Nǐ hǎo, ${path.firstName}!`}
          </h1>
          <div
            role="tablist"
            aria-label="Course language"
            className="inline-flex items-center rounded-[10px] p-1 bg-subtle border"
            style={{ borderColor: 'var(--border)' }}
          >
            {(
              [
                ['zh', 'Mandarin'],
                ['fr', 'French'],
              ] as [CourseId, string][]
            ).map(([id, label]) => {
              const active = course === id;
              return (
                <button
                  key={id}
                  role="tab"
                  aria-selected={active}
                  type="button"
                  onClick={() => switchCourse(id)}
                  className={`px-3 py-1 rounded-[7px] text-xs font-bold transition cursor-pointer ${
                    active ? 'card-surface shadow-xs' : 'text-muted hover:opacity-80'
                  }`}
                >
                  {label}
                </button>
              );
            })}
          </div>
        </div>
        {(path.reviewedToday || path.weakWordCount > 0) && (
          <div className="mt-3 flex flex-wrap items-center gap-2.5 text-sm text-muted">
            {path.reviewedToday && (
              <span className="inline-flex items-center gap-1 text-jade font-semibold text-xs">
                <Check size={14} strokeWidth={2.5} />
                Review done today
              </span>
            )}
            {path.weakWordCount > 0 && (
              <Link
                to="/words"
                className="badge-personal inline-flex items-center gap-1.5 px-2.5 py-1 rounded-md font-semibold text-xs hover:opacity-85 transition"
              >
                <Target size={13} strokeWidth={2.2} />
                {path.weakWordCount} weak word{path.weakWordCount > 1 ? 's' : ''}
              </Link>
            )}
          </div>
        )}
      </div>

      {/* Today Banner */}
      {path.reviewRequired ? (
        <div className="banner-review rounded-xl p-4 sm:p-5 mb-6 flex flex-wrap sm:flex-nowrap items-center gap-3.5">
          <div className="w-11 h-11 rounded-[10px] icon-badge-accent grid place-items-center flex-none">
            <RefreshCw size={20} strokeWidth={2} />
          </div>
          <div className="flex-1 min-w-0">
            <h3 className="font-bold text-base">Daily review</h3>
            <p className="text-sm text-muted">
              {path.dueReviewCount} item{path.dueReviewCount > 1 ? 's' : ''} to refresh before today&apos;s new lesson.
            </p>
          </div>
          <button
            type="button"
            onClick={() => navigate(`/review?course=${course}`)}
            className="btn-primary w-full sm:w-auto px-5 py-2.5 text-sm cursor-pointer"
          >
            {path.hasPausedReview ? 'Resume review' : 'Start review'}
          </button>
        </div>
      ) : !path.nextLessonId ? (
        <div className="banner-jade rounded-xl p-4 sm:p-5 mb-6 flex flex-wrap sm:flex-nowrap items-center gap-3.5">
          <div className="w-11 h-11 rounded-[10px] icon-badge-jade grid place-items-center flex-none">
            <Trophy size={20} strokeWidth={2} />
          </div>
          <div className="flex-1 min-w-0">
            <h3 className="font-bold">All lessons complete!</h3>
            <p className="text-sm text-muted">Keep refreshing with daily reviews or revisit any lesson.</p>
          </div>
          <Link to="/intro" className="btn-secondary px-4 py-2 text-sm">
            Your intro
          </Link>
        </div>
      ) : goalReached ? (
        <div className="banner-jade rounded-xl p-4 sm:p-5 mb-6 flex flex-wrap sm:flex-nowrap items-center gap-3.5">
          <div className="w-11 h-11 rounded-[10px] icon-badge-jade grid place-items-center flex-none">
            <Sparkles size={20} strokeWidth={2} />
          </div>
          <div className="flex-1 min-w-0">
            <h3 className="font-bold">Daily goal reached</h3>
            <p className="text-sm text-muted truncate">
              Next up: &ldquo;{path.nextLessonTitle}&rdquo;
            </p>
          </div>
          <button
            type="button"
            onClick={() => navigate(`/lesson/${path.nextLessonId}`)}
            className="btn-secondary px-4 py-2 text-sm cursor-pointer"
          >
            {nextNode?.hasPausedSession ? 'Resume' : 'Keep going'}
          </button>
        </div>
      ) : (
        <div className="card-surface p-4 sm:p-5 mb-6 flex flex-wrap sm:flex-nowrap items-center gap-3.5">
          <div className="w-11 h-11 rounded-[10px] icon-badge-accent grid place-items-center flex-none">
            {nextNode?.hasPausedSession ? <Pause size={20} strokeWidth={2} /> : <BookOpen size={20} strokeWidth={2} />}
          </div>
          <div className="flex-1 min-w-0">
            <h3 className="font-bold truncate">
              {nextNode?.hasPausedSession ? `Continue: ${path.nextLessonTitle}` : `Next: ${path.nextLessonTitle}`}
            </h3>
            <p className="text-sm text-muted">
              {nextNode?.hasPausedSession && nextNode.pausedStep != null && nextNode.pausedTotal != null
                ? `Step ${nextNode.pausedStep + 1} of ${nextNode.pausedTotal}`
                : `${KIND_LABEL[path.nextLessonKind ?? ''] ?? ''} · lesson ${path.lessonsToday + 1} of ${path.dailyGoal} today`}
            </p>
          </div>
          <button
            type="button"
            onClick={() => navigate(`/lesson/${path.nextLessonId}`)}
            className="btn-primary w-full sm:w-auto px-5 py-2.5 text-sm cursor-pointer"
          >
            {nextNode?.hasPausedSession ? 'Resume' : 'Start'}
          </button>
        </div>
      )}

      {path.block1Complete && (
        <Link
          to="/intro"
          className="card-surface flex items-center justify-between gap-3 p-4 mb-6 font-bold text-sm hover:-translate-y-0.5 transition"
        >
          <span className="inline-flex items-center gap-2.5">
            <Mic size={18} strokeWidth={2} className="text-accent" />
            Hear your full self-introduction
          </span>
          <ArrowRight size={17} strokeWidth={2} className="text-muted" />
        </Link>
      )}

      <h2 className="text-xs font-extrabold uppercase tracking-wider text-muted mt-8 mb-5">Your path</h2>

      <div className="space-y-9">
        {path.blocks.map((block) => {
          const BlockIcon = BLOCK_ICONS[block.id] ?? Layers;

          if (block.comingSoon) {
            return (
              <section
                key={block.id}
                style={{ borderColor: 'var(--border)' }}
                className="rounded-xl p-4 border border-dashed opacity-70"
              >
                <div className="flex items-start gap-3">
                  <span className="w-9 h-9 rounded-[10px] bg-subtle text-muted grid place-items-center flex-none">
                    <BlockIcon size={18} strokeWidth={2} />
                  </span>
                  <div className="flex-1 min-w-0">
                    <div className="flex items-baseline justify-between gap-2">
                      <h3 className="font-bold">{block.title}</h3>
                      <span className="text-[11px] font-bold uppercase tracking-wider text-muted">Coming soon</span>
                    </div>
                    <p className="text-sm text-muted mt-0.5">{block.description}</p>
                  </div>
                </div>
              </section>
            );
          }

          return (
            <section key={block.id}>
              <div className="flex items-start gap-3 mb-3.5 px-0.5">
                <span className="w-9 h-9 rounded-[10px] bg-subtle text-muted grid place-items-center flex-none mt-0.5">
                  <BlockIcon size={18} strokeWidth={2} />
                </span>
                <div className="flex-1 min-w-0">
                  <div className="flex items-baseline justify-between gap-3">
                    <h3 className="font-bold text-lg tracking-tight">{block.title}</h3>
                    <span className="text-sm font-semibold text-muted tabular-nums flex-none">
                      {block.completedCount}/{block.totalCount}
                    </span>
                  </div>
                  <p className="text-sm text-muted mt-0.5">{block.description}</p>
                </div>
              </div>

              <ol className="space-y-2">
                {block.lessons.map((lesson, idx) => {
                  const locked = lesson.status === 'locked';
                  const current = lesson.status === 'current';
                  const inProgress = lesson.status === 'in_progress';
                  const done = lesson.status === 'done';
                  const paused = lesson.hasPausedSession && !locked;
                  const partsDone = lesson.partsCompleted ?? (done ? 1 : 0);
                  const totalParts = lesson.totalParts ?? 1;
                  const showPodBar = (current || inProgress) && totalParts > 1;
                  const showCheatSheet = done || partsDone > 0;

                  const subtitle = paused
                    ? `In progress · step ${(lesson.pausedStep ?? 0) + 1} of ${lesson.pausedTotal ?? '?'}`
                    : showPodBar
                    ? `${KIND_LABEL[lesson.kind]} · part ${Math.min(partsDone + 1, totalParts)} of ${totalParts}`
                    : KIND_LABEL[lesson.kind];

                  const openLesson = () => {
                    if (locked) return;
                    if (current && path.reviewRequired) {
                      navigate(`/review?course=${course}`);
                      return;
                    }
                    navigate(`/lesson/${lesson.id}`);
                  };

                  return (
                    <li
                      key={lesson.id}
                      className="animate-enter-up"
                      style={{ animationDelay: `${Math.min(idx * 25, 200)}ms` }}
                    >
                      <div
                        className={`flex items-center rounded-[12px] border transition ${
                          current
                            ? 'lesson-row-current border-[1.5px] hover:-translate-y-0.5 hover:shadow-sm'
                            : done || inProgress
                            ? 'lesson-row-default hover:-translate-y-0.5'
                            : 'lesson-row-locked'
                        }`}
                      >
                        <button
                          type="button"
                          disabled={locked}
                          onClick={openLesson}
                          className={`flex-1 min-w-0 flex items-center gap-3 p-3.5 text-left ${
                            locked ? 'cursor-default' : 'cursor-pointer'
                          }`}
                        >
                          <span
                            style={
                              done
                                ? { backgroundColor: 'var(--jade)', color: '#fff' }
                                : current
                                ? { backgroundColor: 'var(--accent)', color: '#fff' }
                                : inProgress
                                ? { backgroundColor: 'var(--jade-soft)', color: 'var(--jade)' }
                                : { backgroundColor: 'var(--surface)', color: 'var(--muted)' }
                            }
                            className="w-8 h-8 rounded-[8px] grid place-items-center flex-none"
                          >
                            {done ? (
                              <Check size={16} strokeWidth={2.75} />
                            ) : current || inProgress ? (
                              <Play size={14} strokeWidth={2.5} fill="currentColor" className="translate-x-[0.5px]" />
                            ) : (
                              <Lock size={14} strokeWidth={2} />
                            )}
                          </span>

                          <span className="flex-1 min-w-0">
                            <span className="block font-semibold truncate">{lesson.title}</span>
                            <span className="block text-xs text-muted truncate">{subtitle}</span>
                            {showPodBar && (
                              <span className="mt-1.5 flex items-center gap-1" aria-label={`Part ${partsDone} of ${totalParts} completed`}>
                                {Array.from({ length: totalParts }).map((_, pIdx) => (
                                  <span
                                    key={pIdx}
                                    style={{
                                      backgroundColor: pIdx < partsDone ? 'var(--jade)' : 'var(--border)',
                                    }}
                                    className="h-1.5 flex-1 max-w-[36px] rounded-full transition-colors"
                                  />
                                ))}
                              </span>
                            )}
                          </span>

                          {showPodBar && (
                            <span className={`text-xs font-bold tabular-nums flex-none ${current ? 'text-accent' : 'text-jade'}`}>
                              {partsDone}/{totalParts}
                            </span>
                          )}

                          {done && lesson.bestScore != null && (
                            <span className="text-xs font-bold text-jade tabular-nums flex-none">
                              {Math.round(lesson.bestScore * 100)}%
                            </span>
                          )}
                        </button>

                        {showCheatSheet && (
                          <Link
                            to={`/lesson/${lesson.id}/cheatsheet`}
                            title="Cheat sheet"
                            aria-label={`Cheat sheet for ${lesson.title}`}
                            style={{ borderColor: 'var(--border)' }}
                            className="w-11 self-stretch grid place-items-center border-l text-muted hover:text-accent transition flex-none rounded-r-[12px]"
                          >
                            <BookOpen size={17} strokeWidth={2} />
                          </Link>
                        )}
                      </div>
                    </li>
                  );
                })}
              </ol>
            </section>
          );
        })}
      </div>
    </div>
  );
}
