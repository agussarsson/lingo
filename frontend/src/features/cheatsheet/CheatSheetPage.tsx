import { useNavigate, useParams, useSearchParams } from 'react-router-dom';
import { useQuery } from '@tanstack/react-query';
import { api } from '../../api/client';
import { PersonalBadge, SpeakerButton, TopBar } from '../../components/Ui';
import { getToneNumbers, TONE_LABELS, TONE_STYLES } from '../../lib/pinyin';

export function CheatSheetPage() {
  const { lessonId } = useParams();
  const [searchParams] = useSearchParams();
  const navigate = useNavigate();
  const fromFail = searchParams.get('from') === 'fail';

  const { data, isLoading, error } = useQuery({
    queryKey: ['cheatsheet', lessonId],
    queryFn: () => api.cheatSheet(lessonId!),
    enabled: Boolean(lessonId),
  });

  if (isLoading) return <div className="text-center py-24 text-muted">Loading cheat sheet…</div>;

  if (error || !data) {
    return (
      <div className="max-w-lg mx-auto px-4 py-16 text-center">
        <div className="card-surface p-8 space-y-4">
          <div className="text-4xl">🔒</div>
          <h2 className="text-xl font-bold">Cheat sheet locked</h2>
          <p className="text-muted">Finish the previous lesson first to unlock this cheat sheet.</p>
          <button type="button" onClick={() => navigate('/')} className="btn-primary w-full py-3 cursor-pointer">
            Back to path
          </button>
        </div>
      </div>
    );
  }

  return (
    <div className="max-w-xl mx-auto px-4 pt-3 pb-24 space-y-5 animate-enter-up">
      <TopBar back="/" title="Cheat sheet" />

      <div className="space-y-1">
        <div className="flex items-center gap-2">
          <span className="text-2xl">📖</span>
          <h2 className="text-2xl font-extrabold tracking-tight">{data.title}</h2>
        </div>
        <p className="text-sm text-muted">
          Tap 🔊 on any word or sentence to hear pronunciation.
        </p>
      </div>

      {data.words.length > 0 && (
        <section className="space-y-2.5">
          <h3 className="text-xs font-extrabold uppercase tracking-wider text-muted">
            Words ({data.words.length})
          </h3>
          <div className="space-y-2.5">
            {data.words.map((w, idx) => {
              const tones = getToneNumbers(w.pinyin);
              return (
                <div
                  key={w.id}
                  style={{ animationDelay: `${Math.min(idx * 30, 200)}ms` }}
                  className="card-surface p-4 space-y-2 animate-enter-up"
                >
                  <div className="flex items-center justify-between gap-3">
                    <div className="min-w-0">
                      <div className="flex items-center gap-2 flex-wrap">
                        <span className="text-xl font-bold break-words">{w.pinyin}</span>
                        {w.personal && <PersonalBadge />}
                      </div>
                      <div className="text-sm mt-0.5">
                        {w.emoji ? `${w.emoji} ` : ''}{w.english}
                      </div>
                    </div>
                    <SpeakerButton hanzi={w.hanzi} small />
                  </div>
                  {tones.length > 0 && (
                    <div className="flex flex-wrap gap-1">
                      {tones.map((t, i) => (
                        <span key={i} className={`text-[11px] font-bold px-2 py-0.5 rounded-md ${TONE_STYLES[t]}`}>
                          {TONE_LABELS[t]}
                        </span>
                      ))}
                    </div>
                  )}
                  {w.note && <p className="text-xs bg-subtle rounded-[8px] p-2.5 text-muted">💡 {w.note}</p>}
                </div>
              );
            })}
          </div>
        </section>
      )}

      {data.sentences.length > 0 && (
        <section className="space-y-2.5">
          <h3 className="text-xs font-extrabold uppercase tracking-wider text-muted">
            Example sentences ({data.sentences.length})
          </h3>
          <div className="space-y-2.5">
            {data.sentences.map((s, idx) => (
              <div
                key={s.id}
                style={{ animationDelay: `${Math.min(idx * 35, 220)}ms` }}
                className="card-surface p-4 space-y-1.5 animate-enter-up"
              >
                <div className="flex items-center justify-between gap-3">
                  <span className="font-bold text-base break-words">{s.text}</span>
                  <SpeakerButton hanzi={s.hanzi} small />
                </div>
                <div className="text-sm">{s.english}</div>
                {s.literal && <div className="text-xs text-muted">Word by word: <em>{s.literal}</em></div>}
              </div>
            ))}
          </div>
        </section>
      )}

      <div className="pt-2 space-y-2.5">
        {fromFail ? (
          <button
            type="button"
            onClick={() => navigate(`/lesson/${data.lessonId}?testOnly=1`)}
            className="btn-primary w-full py-3.5 cursor-pointer"
          >
            Retry the test
          </button>
        ) : (
          <button
            type="button"
            onClick={() => navigate(`/lesson/${data.lessonId}`)}
            className="btn-primary w-full py-3.5 cursor-pointer"
          >
            {data.isCompleted ? 'Practice this lesson again' : 'Start lesson'}
          </button>
        )}
        <button type="button" onClick={() => navigate('/')} className="btn-secondary w-full py-3 cursor-pointer">
          Back to path
        </button>
      </div>
    </div>
  );
}
