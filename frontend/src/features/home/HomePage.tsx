import { Link, useNavigate } from 'react-router-dom';
import { useQuery, useQueryClient } from '@tanstack/react-query';
import { api } from '../../api/client';
import { TopBar } from '../../components/Ui';

const KIND_LABEL: Record<string, string> = {
  words: 'Words',
  phrases: 'Phrases',
  review: 'Block review',
};

export function HomePage() {
  const navigate = useNavigate();
  const qc = useQueryClient();
  const { data: path, isLoading, error } = useQuery({ queryKey: ['path'], queryFn: api.path });

  if (isLoading) return <div className="text-center py-24 text-muted">Loading your path…</div>;
  if (error || !path) return <div className="text-center py-24 text-accent">Could not load path.</div>;

  const goalReached = path.lessonsToday >= path.dailyGoal;
  const allLessons = path.blocks.flatMap((b) => b.lessons);
  const nextNode = allLessons.find((l) => l.id === path.nextLessonId) ?? null;

  async function restartLesson(lessonId: string) {
    await api.discardSession(lessonId);
    await qc.invalidateQueries({ queryKey: ['path'] });
    navigate(`/lesson/${lessonId}?restart=1`);
  }

  async function restartReview() {
    await api.discardSession('__review__');
    await qc.invalidateQueries({ queryKey: ['path'] });
    navigate('/review?restart=1');
  }

  return (
    <div className="max-w-xl mx-auto px-4 pt-3 pb-16 animate-enter-up">
      <TopBar
        right={
          <div className="flex items-center gap-2">
            <span title="Day streak" className="card-surface px-3 py-1 rounded-[10px] text-sm font-bold">
              🔥 {path.streak}
            </span>
            <span title="XP" className="card-surface px-3 py-1 rounded-[10px] text-sm font-bold">
              ⭐ {path.xp}
            </span>
            <Link
              to="/words"
              title="My words"
              aria-label="My words"
              className="w-10 h-10 rounded-[10px] grid place-items-center text-xl hover:opacity-75 transition"
            >
              📚
            </Link>
            <Link
              to="/settings"
              aria-label="Settings"
              className="w-10 h-10 rounded-[10px] grid place-items-center text-xl hover:opacity-75 transition"
            >
              ⚙️
            </Link>
          </div>
        }
      />

      <div className="mb-5">
        <h1 className="text-2xl font-extrabold tracking-tight">Nǐ hǎo, {path.firstName}!</h1>
        {(path.reviewedToday || path.weakWordCount > 0) && (
          <p className="text-sm text-muted mt-1 flex flex-wrap items-center gap-2">
            {path.reviewedToday && <span>✓ Review done today</span>}
            {path.weakWordCount > 0 && (
              <span className="badge-personal inline-block px-2 py-0.5 rounded-md font-semibold text-xs">
                🎯 {path.weakWordCount} weak word{path.weakWordCount > 1 ? 's' : ''}
              </span>
            )}
          </p>
        )}
      </div>

      {/* Today Banner */}
      {path.reviewRequired ? (
        <div className="banner-review rounded-xl p-5 mb-5 shadow-sm flex flex-wrap sm:flex-nowrap items-center gap-4">
          <div className="text-3xl">🔁</div>
          <div className="flex-1 min-w-0">
            <h3 className="font-bold text-base">Daily review</h3>
            <p className="text-sm text-muted">
              {path.dueReviewCount} item{path.dueReviewCount > 1 ? 's' : ''} to refresh before today&apos;s new lesson.
            </p>
          </div>
          <div className="flex gap-2 w-full sm:w-auto">
            {path.hasPausedReview && (
              <button type="button" onClick={restartReview} className="btn-secondary px-3.5 py-2.5 text-sm cursor-pointer">
                Restart
              </button>
            )}
            <button
              type="button"
              onClick={() => navigate('/review')}
              className="btn-primary flex-1 sm:flex-none px-5 py-2.5 cursor-pointer"
            >
              {path.hasPausedReview ? 'Resume review' : 'Start review'}
            </button>
          </div>
        </div>
      ) : !path.nextLessonId ? (
        <div className="banner-jade rounded-xl p-5 mb-5 flex flex-wrap sm:flex-nowrap items-center gap-4">
          <div className="text-3xl">🏆</div>
          <div className="flex-1">
            <h3 className="font-bold">Block 1 complete!</h3>
            <p className="text-sm text-muted">More blocks coming soon.</p>
          </div>
          <Link to="/intro" className="btn-secondary px-4 py-2.5 text-sm">
            Your intro
          </Link>
        </div>
      ) : goalReached ? (
        <div className="banner-jade rounded-xl p-5 mb-5 flex flex-wrap sm:flex-nowrap items-center gap-4">
          <div className="text-3xl">🎉</div>
          <div className="flex-1">
            <h3 className="font-bold">Daily goal reached</h3>
            <p className="text-sm text-muted">
              Next up: &ldquo;{path.nextLessonTitle}&rdquo;
            </p>
          </div>
          <button
            type="button"
            onClick={() => navigate(`/lesson/${path.nextLessonId}`)}
            className="btn-secondary px-4 py-2.5 text-sm cursor-pointer"
          >
            {nextNode?.hasPausedSession ? 'Resume' : 'Keep going'}
          </button>
        </div>
      ) : (
        <div className="card-surface p-5 mb-5 flex flex-wrap sm:flex-nowrap items-center gap-4">
          <div className="text-3xl">{nextNode?.hasPausedSession ? '⏸️' : '📖'}</div>
          <div className="flex-1">
            <h3 className="font-bold">
              {nextNode?.hasPausedSession ? `Paused: ${path.nextLessonTitle}` : `Next: ${path.nextLessonTitle}`}
            </h3>
            <p className="text-sm text-muted">
              {nextNode?.hasPausedSession && nextNode.pausedStep != null && nextNode.pausedTotal != null
                ? `Step ${nextNode.pausedStep + 1} of ${nextNode.pausedTotal}`
                : `${KIND_LABEL[path.nextLessonKind ?? ''] ?? ''} · lesson ${path.lessonsToday + 1} of ${path.dailyGoal} today`}
            </p>
          </div>
          <div className="flex gap-2 w-full sm:w-auto">
            {nextNode?.hasPausedSession && (
              <button
                type="button"
                onClick={() => restartLesson(path.nextLessonId!)}
                className="btn-secondary px-3.5 py-2.5 text-sm cursor-pointer"
              >
                Restart
              </button>
            )}
            <button
              type="button"
              onClick={() => navigate(`/lesson/${path.nextLessonId}`)}
              className="btn-primary flex-1 sm:flex-none px-5 py-2.5 cursor-pointer"
            >
              {nextNode?.hasPausedSession ? 'Resume' : 'Start'}
            </button>
          </div>
        </div>
      )}

      {path.block1Complete && (
        <Link
          to="/intro"
          className="card-surface block p-4 mb-5 font-bold hover:-translate-y-0.5 transition"
        >
          🎤 Hear your full self-introduction →
        </Link>
      )}

      <h2 className="text-xs font-extrabold uppercase tracking-wider text-muted mt-7 mb-3">Your path</h2>

      <div className="space-y-4">
        {path.blocks.map((block) =>
          block.comingSoon ? (
            <section
              key={block.id}
              style={{ borderColor: 'var(--border)' }}
              className="rounded-xl p-4 border-2 border-dashed opacity-75"
            >
              <div className="flex items-start gap-3">
                <span className="text-2xl">{block.emoji}</span>
                <div className="flex-1">
                  <h3 className="font-bold">{block.title}</h3>
                  <p className="text-sm text-muted">{block.description}</p>
                </div>
                <span className="badge-muted text-[11px] font-bold uppercase px-2.5 py-1 rounded-md">
                  Coming soon
                </span>
              </div>
            </section>
          ) : (
            <section key={block.id} className="card-surface p-5">
              <div className="flex items-start gap-3 mb-4">
                <span className="text-2xl">{block.emoji}</span>
                <div className="flex-1">
                  <h3 className="font-bold text-lg">{block.title}</h3>
                  <p className="text-sm text-muted">{block.description}</p>
                </div>
                <span className="badge-muted text-xs font-bold px-2.5 py-1 rounded-md">
                  {block.completedCount}/{block.totalCount}
                </span>
              </div>

              <ol className="space-y-2.5">
                {block.lessons.map((lesson, idx) => {
                  const locked = lesson.status === 'locked';
                  const current = lesson.status === 'current';
                  const done = lesson.status === 'done';
                  const paused = lesson.hasPausedSession && !locked;

                  if (paused) {
                    return (
                      <li key={lesson.id} className="animate-enter-up" style={{ animationDelay: `${Math.min(idx * 30, 240)}ms` }}>
                        <div
                          className={`w-full flex flex-wrap sm:flex-nowrap items-center gap-3 p-3.5 rounded-[10px] border-2 transition ${
                            current ? 'lesson-row-current' : 'lesson-row-paused'
                          }`}
                        >
                          <span className="w-8 h-8 rounded-[8px] grid place-items-center text-sm font-extrabold flex-none bg-amber-500 text-white">
                            ⏸
                          </span>
                          <span className="flex-1 min-w-0">
                            <span className="block font-semibold truncate">{lesson.title}</span>
                            <span className="block text-xs text-muted">
                              Paused · step {(lesson.pausedStep ?? 0) + 1} of {lesson.pausedTotal ?? '?'}
                            </span>
                          </span>
                          <div className="flex items-center gap-2 ml-auto">
                            <button
                              type="button"
                              onClick={() => {
                                if (current && path.reviewRequired) {
                                  navigate('/review');
                                  return;
                                }
                                navigate(`/lesson/${lesson.id}`);
                              }}
                              className="btn-primary px-3.5 py-2 text-xs cursor-pointer"
                            >
                              Resume
                            </button>
                            <button
                              type="button"
                              onClick={() => {
                                if (current && path.reviewRequired) {
                                  navigate('/review');
                                  return;
                                }
                                restartLesson(lesson.id);
                              }}
                              className="btn-secondary px-3 py-2 text-xs cursor-pointer"
                            >
                              Restart
                            </button>
                          </div>
                        </div>
                      </li>
                    );
                  }

                  return (
                    <li key={lesson.id} className="animate-enter-up" style={{ animationDelay: `${Math.min(idx * 30, 240)}ms` }}>
                      <div className="flex items-stretch gap-2">
                        <button
                          type="button"
                          disabled={locked}
                          onClick={() => {
                            if (current && path.reviewRequired) {
                              navigate('/review');
                              return;
                            }
                            navigate(`/lesson/${lesson.id}`);
                          }}
                          className={`flex-1 flex items-center gap-3 p-3.5 rounded-[10px] border-2 text-left transition ${
                            current
                              ? 'lesson-row-current hover:-translate-y-0.5 hover:shadow-sm cursor-pointer'
                              : done
                              ? 'lesson-row-default hover:-translate-y-0.5 cursor-pointer'
                              : 'lesson-row-default opacity-45 cursor-default'
                          }`}
                        >
                          <span
                            style={
                              done
                                ? { backgroundColor: 'var(--jade)', color: '#fff' }
                                : current
                                ? { backgroundColor: 'var(--accent)', color: '#fff' }
                                : { backgroundColor: 'var(--surface-subtle)', color: 'var(--muted)' }
                            }
                            className="w-8 h-8 rounded-[8px] grid place-items-center text-sm font-extrabold flex-none"
                          >
                            {done ? '✓' : current ? '▶' : '🔒'}
                          </span>
                          <span className="flex-1">
                            <span className="block font-semibold">{lesson.title}</span>
                            <span className="block text-xs text-muted">{KIND_LABEL[lesson.kind]}</span>
                          </span>
                          {done && lesson.bestScore != null && (
                            <span className="text-xs font-bold text-jade">{Math.round(lesson.bestScore * 100)}%</span>
                          )}
                        </button>
                        {done && (
                          <Link
                            to={`/lesson/${lesson.id}/cheatsheet`}
                            title="Cheat sheet"
                            aria-label={`Cheat sheet for ${lesson.title}`}
                            className="btn-secondary px-3 grid place-items-center text-base flex-none"
                          >
                            📖
                          </Link>
                        )}
                      </div>
                    </li>
                  );
                })}
              </ol>
            </section>
          ),
        )}
      </div>
    </div>
  );
}
