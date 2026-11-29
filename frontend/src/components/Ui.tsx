import type { ReactNode } from 'react';
import { Link } from 'react-router-dom';
import { playAudio } from '../lib/speech';

export function SpeakerButton({ hanzi, small = false }: { hanzi: string; small?: boolean }) {
  return (
    <button
      type="button"
      title="Listen"
      aria-label="Listen"
      onClick={(e) => {
        e.stopPropagation();
        playAudio(hanzi);
      }}
      className={`inline-grid place-items-center rounded-full bg-blue-50 hover:bg-blue-100 active:scale-95 transition cursor-pointer flex-none ${
        small ? 'w-9 h-9 text-base' : 'w-11 h-11 text-xl'
      }`}
    >
      🔊
    </button>
  );
}

export function PersonalBadge() {
  return (
    <span className="inline-block text-xs font-bold px-2.5 py-1 rounded-full bg-amber-100 text-amber-800">
      ⭐ About you
    </span>
  );
}

export function TopBar({ back, title, right }: { back?: string; title?: string; right?: ReactNode }) {
  return (
    <header className="flex items-center justify-between gap-2 pb-4 pt-1">
      {back ? (
        <Link
          to={back}
          aria-label="Back"
          className="w-10 h-10 rounded-xl grid place-items-center text-xl hover:bg-black/5 transition"
        >
          ←
        </Link>
      ) : (
        <span className="font-extrabold text-[#d64545] text-lg tracking-tight">Pīnyīn Path</span>
      )}
      {title ? <h1 className="text-lg font-bold m-0">{title}</h1> : <span />}
      {right ?? <span className="w-10" />}
    </header>
  );
}
