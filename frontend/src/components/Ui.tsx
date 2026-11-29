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
      className={`inline-grid place-items-center rounded-[10px] bg-blue-50 hover:bg-blue-100 border border-blue-200/70 hover:-translate-y-0.5 active:translate-y-0 transition cursor-pointer flex-none ${
        small ? 'w-9 h-9 text-base' : 'w-11 h-11 text-xl'
      }`}
    >
      🔊
    </button>
  );
}

export function PersonalBadge() {
  return (
    <span className="inline-flex items-center gap-1 text-xs font-bold px-2.5 py-1 rounded-md bg-amber-100/90 text-amber-900 border border-amber-200/80">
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
          className="w-10 h-10 rounded-[10px] grid place-items-center text-xl hover:bg-black/5 transition"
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
