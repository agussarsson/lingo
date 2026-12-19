import { useQuery } from '@tanstack/react-query';
import { api } from '../../api/client';
import { SpeakerButton, TopBar } from '../../components/Ui';
import { playAudio } from '../../lib/speech';

export function IntroPage() {
  const { data, isLoading } = useQuery({ queryKey: ['intro'], queryFn: api.introduction });

  return (
    <div className="max-w-xl mx-auto px-4 pt-3 pb-16 animate-enter-up">
      <TopBar back="/languages" title="Your introduction" />
      <div className="card-surface p-6 space-y-4">
        <div className="text-5xl text-center animate-celebrate">🎤</div>
        <p className="text-center text-sm text-muted">Read it out loud — this is all you, in Mandarin.</p>

        {isLoading ? (
          <p className="text-center text-muted py-6">Loading…</p>
        ) : (
          <>
            <ul className="divide-y" style={{ borderColor: 'var(--border)' }}>
              {data?.lines.map((s, idx) => (
                <li
                  key={s.id}
                  className="py-3.5 space-y-1 animate-enter-up"
                  style={{ animationDelay: `${idx * 60}ms`, borderColor: 'var(--border)' }}
                >
                  <div className="flex items-center gap-2">
                    <span className="font-bold text-lg">{s.text}</span>
                    <SpeakerButton hanzi={s.hanzi} small />
                  </div>
                  <div className="text-sm text-muted">{s.english}</div>
                </li>
              ))}
            </ul>
            <button
              type="button"
              onClick={() => playAudio((data?.lines ?? []).map((s) => s.hanzi).join(''))}
              className="btn-primary w-full py-3.5 cursor-pointer"
            >
              ▶ Play all
            </button>
          </>
        )}
      </div>
    </div>
  );
}
