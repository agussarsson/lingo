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

  if (isLoading) return <div className="text-center py-24 text-[#6b6f76]">Loading your path…</div>;
  if (error || !path) return <div className="text-center py-24 text-[#d64545]">Could not load path.</div>;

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
    <div className="max-w-xl mx-auto px-4 pt-3 pb-16">
      <TopBar
        right={
          <div className="flex items-center gap-2">
            <span title="Day streak" className="px-3 py-1 rounded-full bg-white shadow-sm border border-[#e7e1d8] text-sm font-bold">
              🔥 {path.streak}
            </span>
            <span title="XP" className="px-3 py-1 rounded-full bg-white shadow-sm border border-[#e7e1d8] text-sm font-bold">
              ⭐ {path.xp}
            </span>
            <Link
              to="/settings"
              aria-label="Settings"
              className="w-10 h-10 rounded-xl grid place-items-center text-xl hover:bg-black/5 transition"
            >
              ⚙️
            </Link>
          </div>
        }
      />

      <div className="mb-5">
        <h1 className="text-2xl font-extrabold">Nǐ hǎo, {path.firstName}!</h1>
        <p className="text-sm text-[#6b6f76]">
          {path.reviewedToday ? '✓ Daily review done today.' : 'Every day: review first, then learn something new.'}
          {path.weakWordCount > 0 && (
            <span className="ml-2 inline-block px-2 py-0.5 rounded-full bg-amber-100 text-amber-800 font-semibold text-xs">
              🎯 {path.weakWordCount} weak word{path.weakWordCount > 1 ? 's' : ''} queued for warmup
            </span>
          )}
        </p>
      </div>

      {/* Today Banner */}
      {path.reviewRequired ? (
        <div className="rounded-2xl p-5 mb-5 bg-amber-50 border-2 border-amber-400 flex flex-wrap sm:flex-nowrap items-center gap-4">
          <div className="text-3xl">🔁</div>
          <div className="flex-1 min-w-0">
            <h3 className="font-bold text-base">Daily review</h3>
            <p className="text-sm text-[#6b6f76]">
              {path.dueReviewCount} item{path.dueReviewCount > 1 ? 's' : ''} to refresh before today&apos;s new lesson.
            </p>
          </div>
          <div className="flex gap-2 w-full sm:w-auto">
            {path.hasPausedReview && (
              <button
                type="button"
                onClick={restartReview}
                className="px-3.5 py-3 rounded-xl border-2 border-amber-300 bg-white font-semibold text-sm cursor-pointer"
              >
                Restart
              </button>
            )}
            <button
              type="button"
              onClick={() => navigate('/review')}
              className="flex-1 sm:flex-none px-5 py-3 rounded-xl bg-[#d64545] hover:bg-[#b83232] text-white font-bold shadow-[0_3px_0_#b83232] cursor-pointer"
            >
              {path.hasPausedReview ? 'Resume review' : 'Start review'}
            </button>
          </div>
        </div>
      ) : !path.nextLessonId ? (
        <div className="rounded-2xl p-5 mb-5 bg-emerald-50 border border-emerald-200 flex flex-wrap sm:flex-nowrap items-center gap-4">
          <div className="text-3xl">🏆</div>
          <div className="flex-1">
            <h3 className="font-bold">Block 1 complete!</h3>
            <p className="text-sm text-[#6b6f76]">More blocks are on the way. Keep your daily review streak going!</p>
          </div>
          <Link to="/intro" className="px-4 py-2.5 rounded-xl border-2 border-emerald-300 bg-white font-semibold text-sm">
            Your intro
          </Link>
        </div>
      ) : goalReached ? (
        <div className="rounded-2xl p-5 mb-5 bg-emerald-50 border border-emerald-200 flex flex-wrap sm:flex-nowrap items-center gap-4">
          <div className="text-3xl">🎉</div>
          <div className="flex-1">
            <h3 className="font-bold">Daily goal reached</h3>
            <p className="text-sm text-[#6b6f76]">
              Come back tomorrow for your review and &ldquo;{path.nextLessonTitle}&rdquo;, or keep going now.
            </p>
          </div>
          <button
            type="button"
            onClick={() => navigate(`/lesson/${path.nextLessonId}`)}
            className="px-4 py-2.5 rounded-xl border-2 border-[#e7e1d8] bg-white font-semibold text-sm cursor-pointer"
          >
            {nextNode?.hasPausedSession ? 'Resume' : 'Keep going'}
          </button>
        </div>
      ) : (
        <div className="rounded-2xl p-5 mb-5 bg-white shadow-sm border border-[#e7e1d8] flex flex-wrap sm:flex-nowrap items-center gap-4">
          <div className="text-3xl">{nextNode?.hasPausedSession ? '⏸️' : '📖'}</div>
          <div className="flex-1">
            <h3 className="font-bold">
              {nextNode?.hasPausedSession ? `Paused: ${path.nextLessonTitle}` : `Next: ${path.nextLessonTitle}`}
            </h3>
            <p className="text-sm text-[#6b6f76]">
              {nextNode?.hasPausedSession && nextNode.pausedStep != null && nextNode.pausedTotal != null
                ? `Step ${nextNode.pausedStep + 1} of ${nextNode.pausedTotal} saved`
                : `${KIND_LABEL[path.nextLessonKind ?? ''] ?? ''} · lesson ${path.lessonsToday + 1} of ${path.dailyGoal} today`}
            </p>
          </div>
          <div className="flex gap-2 w-full sm:w-auto">
            {nextNode?.hasPausedSession && (
              <button
                type="button"
                onClick={() => restartLesson(path.nextLessonId!)}
                className="px-3.5 py-3 rounded-xl border-2 border-[#e7e1d8] bg-white font-semibold text-sm cursor-pointer"
              >
                Restart
              </button>
            )}
            <button
              type="button"
              onClick={() => navigate(`/lesson/${path.nextLessonId}`)}
              className="flex-1 sm:flex-none px-5 py-3 rounded-xl bg-[#d64545] hover:bg-[#b83232] text-white font-bold shadow-[0_3px_0_#b83232] cursor-pointer"
            >
              {nextNode?.hasPausedSession ? 'Resume' : 'Start'}
            </button>
          </div>
        </div>
      )}

      {path.block1Complete && (
        <Link
          to="/intro"
          className="block rounded-2xl p-4 mb-5 bg-white shadow-sm border border-[#e7e1d8] font-bold hover:border-[#cfc6b8] transition"
        >
          🎤 Hear your full self-introduction →
        </Link>
      )}

      <h2 className="text-xs font-extrabold uppercase tracking-wider text-[#6b6f76] mt-7 mb-3">Your path</h2>

      <div className="space-y-4">
        {path.blocks.map((block) =>
          block.comingSoon ? (
            <section key={block.id} className="rounded-2xl p-4 border-2 border-dashed border-[#e7e1d8] opacity-75">
              <div className="flex items-start gap-3">
                <span className="text-2xl">{block.emoji}</span>
                <div className="flex-1">
                  <h3 className="font-bold">{block.title}</h3>
                  <p className="text-sm text-[#6b6f76]">{block.description}</p>
                </div>
                <span className="text-[11px] font-bold uppercase px-2.5 py-1 rounded-full bg-[#f1ede7] text-[#6b6f76]">
                  Coming soon
                </span>
              </div>
            </section>
          ) : (
            <section key={block.id} className="rounded-2xl p-5 bg-white shadow-sm border border-[#e7e1d8]">
              <div className="flex items-start gap-3 mb-4">
                <span className="text-2xl">{block.emoji}</span>
                <div className="flex-1">
                  <h3 className="font-bold text-lg">{block.title}</h3>
                  <p className="text-sm text-[#6b6f76]">{block.description}</p>
                </div>
                <span className="text-xs font-bold px-2.5 py-1 rounded-full bg-[#f1ede7] text-[#6b6f76]">
                  {block.completedCount}/{block.totalCount}
                </span>
              </div>

              <ol className="space-y-2">
                {block.lessons.map((lesson) => {
                  const locked = lesson.status === 'locked';
                  const current = lesson.status === 'current';
                  const done = lesson.status === 'done';
                  const paused = lesson.hasPausedSession && !locked;

                  if (paused) {
                    return (
                      <li key={lesson.id}>
                        <div
                          className={`w-full flex flex-wrap sm:flex-nowrap items-center gap-3 p-3.5 rounded-xl border-2 transition ${
                            current ? 'border-[#d64545] bg-[#fdecec]' : 'border-amber-300 bg-amber-50/50'
                          }`}
                        >
                          <span className="w-8 h-8 rounded-full grid place-items-center text-sm font-extrabold flex-none bg-amber-500 text-white">
                            ⏸
                          </span>
                          <span className="flex-1 min-w-0">
                            <span className="block font-semibold truncate">{lesson.title}</span>
                            <span className="block text-xs text-[#6b6f76]">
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
                              className="px-3.5 py-1.5 rounded-lg bg-[#d64545] hover:bg-[#b83232] text-white text-xs font-bold cursor-pointer"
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
                              className="px-3 py-1.5 rounded-lg border border-[#cfc6b8] bg-white hover:bg-neutral-50 text-xs font-semibold cursor-pointer"
                            >
                              Restart
                            </button>
                          </div>
                        </div>
                      </li>
                    );
                  }

                  return (
                    <li key={lesson.id}>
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
                        className={`w-full flex items-center gap-3 p-3.5 rounded-xl border-2 text-left transition ${
                          current
                            ? 'border-[#d64545] bg-[#fdecec] cursor-pointer'
                            : done
                            ? 'border-[#e7e1d8] bg-white hover:border-[#cfc6b8] cursor-pointer'
                            : 'border-[#e7e1d8] bg-white opacity-50 cursor-default'
                        }`}
                      >
                        <span
                          className={`w-8 h-8 rounded-full grid place-items-center text-sm font-extrabold flex-none ${
                            done
                              ? 'bg-emerald-600 text-white'
                              : current
                              ? 'bg-[#d64545] text-white'
                              : 'bg-[#f1ede7] text-[#6b6f76]'
                          }`}
                        >
                          {done ? '✓' : current ? '▶' : '🔒'}
                        </span>
                        <span className="flex-1">
                          <span className="block font-semibold">{lesson.title}</span>
                          <span className="block text-xs text-[#6b6f76]">{KIND_LABEL[lesson.kind]}</span>
                        </span>
                        {done && lesson.bestScore != null && (
                          <span className="text-xs font-bold text-emerald-700">{Math.round(lesson.bestScore * 100)}%</span>
                        )}
                      </button>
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
