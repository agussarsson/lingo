import { useNavigate, useParams, useSearchParams } from 'react-router-dom';
import { useQuery } from '@tanstack/react-query';
import { BookOpen, Lightbulb, Lock, Volume2 } from 'lucide-react';
import { api } from '../../api/client';
import { PersonalBadge, SpeakerButton, TopBar } from '../../components/Ui';
import { courseAudioLang, courseForLessonId } from '../../lib/course';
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
          <div className="w-12 h-12 rounded-xl bg-subtle text-muted grid place-items-center mx-auto">
            <Lock size={22} strokeWidth={2} />
          </div>
          <h2 className="text-xl font-bold">Cheat sheet locked</h2>
          <p className="text-muted">Finish the previous lesson first to unlock this cheat sheet.</p>
          <button type="button" onClick={() => navigate('/languages')} className="btn-primary w-full py-3 cursor-pointer">
            Back to path
          </button>
        </div>
      </div>
    );
  }

  const audioLang = data.audioLang ?? courseAudioLang(courseForLessonId(data.lessonId));
  const isFrench = audioLang === 'fr-FR';

  return (
    <div className="max-w-xl mx-auto px-4 pt-3 pb-16 space-y-5 animate-enter-up">
      <TopBar back="/languages" title="Cheat sheet" />

      <div className="space-y-3">
        <div className="space-y-1">
          <div className="flex items-center gap-2.5">
            <span className="w-9 h-9 rounded-[10px] icon-badge-accent grid place-items-center flex-none">
              <BookOpen size={18} strokeWidth={2} />
            </span>
            <h2 className="text-2xl font-extrabold tracking-tight">{data.title}</h2>
          </div>
          <p className="text-sm text-muted inline-flex items-center gap-1.5">
            Tap <Volume2 size={14} strokeWidth={2} className="inline" /> on any word or sentence to hear pronunciation.
          </p>
        </div>

        <div className="flex gap-2.5">
          {fromFail ? (
            <button
              type="button"
              onClick={() => navigate(`/lesson/${data.lessonId}?testOnly=1`)}
              className="btn-primary flex-1 py-2.5 text-sm cursor-pointer"
            >
              Retry the test
            </button>
          ) : (
            <button
              type="button"
              onClick={() => navigate(`/lesson/${data.lessonId}`)}
              className="btn-primary flex-1 py-2.5 text-sm cursor-pointer"
            >
              {data.isCompleted ? 'Practice this lesson again' : 'Start lesson'}
            </button>
          )}
        </div>
      </div>

      {data.tips && data.tips.length > 0 && (
        <section className="space-y-2.5">
          <h3 className="text-xs font-extrabold uppercase tracking-wider text-muted">
            Good to know
          </h3>
          <div className="space-y-2.5">
            {data.tips.map((tip, idx) => (
              <div
                key={idx}
                className="card-surface p-4 space-y-2 animate-enter-up"
              >
                <div className="flex items-center gap-2 font-bold text-sm">
                  <Lightbulb size={16} strokeWidth={2.2} className="text-accent flex-none" />
                  <span>{tip.title}</span>
                </div>
                <p className="text-sm text-muted leading-relaxed">{tip.body}</p>
                {tip.example && (
                  <p className="text-xs font-semibold bg-subtle rounded-[8px] p-2.5">
                    {tip.example}
                  </p>
                )}
              </div>
            ))}
          </div>
        </section>
      )}

      {data.words.length > 0 && (
        <section className="space-y-2.5">
          <h3 className="text-xs font-extrabold uppercase tracking-wider text-muted">
            Words ({data.words.length})
          </h3>
          <div className="space-y-2.5">
            {data.words.map((w, idx) => {
              const tones = isFrench ? [] : getToneNumbers(w.pinyin);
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
                    <SpeakerButton hanzi={w.hanzi} lang={audioLang} small />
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
                  {w.note && (
                    <p className="text-xs bg-subtle rounded-[8px] p-2.5 text-muted flex items-start gap-2">
                      <Lightbulb size={14} strokeWidth={2} className="flex-none mt-0.5" />
                      <span>{w.note}</span>
                    </p>
                  )}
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
                  <SpeakerButton hanzi={s.hanzi} lang={audioLang} small />
                </div>
                <div className="text-sm">{s.english}</div>
                {s.literal && <div className="text-xs text-muted">Word by word: <em>{s.literal}</em></div>}
              </div>
            ))}
          </div>
        </section>
      )}
    </div>
  );
}
