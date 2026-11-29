import { useQuery } from '@tanstack/react-query';
import { api } from '../../api/client';
import { SpeakerButton, TopBar } from '../../components/Ui';
import { playAudio } from '../../lib/speech';

export function IntroPage() {
  const { data, isLoading } = useQuery({ queryKey: ['intro'], queryFn: api.introduction });

  return (
    <div className="max-w-xl mx-auto px-4 pt-3 pb-16">
      <TopBar back="/" title="Your introduction" />
      <div className="bg-white rounded-2xl border border-[#e7e1d8] p-6 space-y-4">
        <div className="text-5xl text-center">🎤</div>
        <p className="text-center text-sm text-[#6b6f76]">Read it out loud — this is all you, in Mandarin.</p>

        {isLoading ? (
          <p className="text-center text-[#6b6f76] py-6">Loading…</p>
        ) : (
          <>
            <ul className="divide-y divide-[#e7e1d8]">
              {data?.lines.map((s) => (
                <li key={s.id} className="py-3.5 space-y-1">
                  <div className="flex items-center gap-2">
                    <span className="font-bold text-lg">{s.text}</span>
                    <SpeakerButton hanzi={s.hanzi} small />
                  </div>
                  <div className="text-sm text-[#6b6f76]">{s.english}</div>
                </li>
              ))}
            </ul>
            <button
              type="button"
              onClick={() => playAudio((data?.lines ?? []).map((s) => s.hanzi).join(''))}
              className="w-full py-3.5 rounded-xl bg-[#d64545] hover:bg-[#b83232] text-white font-bold shadow-[0_3px_0_#b83232] cursor-pointer"
            >
              ▶ Play all
            </button>
          </>
        )}
      </div>
    </div>
  );
}
