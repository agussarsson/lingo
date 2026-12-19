import type { ReactNode } from 'react';
import { Link } from 'react-router-dom';
import { ArrowLeft, Sparkles, Volume2 } from 'lucide-react';
import { playAudio } from '../lib/speech';
import type { AudioLang } from '../types';

export function SpeakerButton({
  hanzi,
  small = false,
  lang = 'zh-CN',
}: {
  hanzi: string;
  small?: boolean;
  lang?: AudioLang;
}) {
  return (
    <button
      type="button"
      title="Listen"
      aria-label="Listen"
      onClick={(e) => {
        e.stopPropagation();
        playAudio(hanzi, true, lang);
      }}
      style={{ background: 'var(--select-soft)', borderColor: 'var(--border)', color: 'var(--select)' }}
      className={`inline-grid place-items-center rounded-[10px] border hover:-translate-y-0.5 active:translate-y-0 transition cursor-pointer flex-none ${
        small ? 'w-9 h-9' : 'w-11 h-11'
      }`}
    >
      <Volume2 size={small ? 18 : 20} strokeWidth={2} />
    </button>
  );
}

export function PersonalBadge() {
  return (
    <span className="badge-personal inline-flex items-center gap-1 text-xs font-bold px-2.5 py-1 rounded-md">
      <Sparkles size={13} strokeWidth={2.2} />
      About you
    </span>
  );
}

export function TopBar({
  back,
  title,
  left,
  right,
}: {
  back?: string;
  title?: string;
  left?: ReactNode;
  right?: ReactNode;
}) {
  return (
    <header className="flex items-center justify-between gap-2 pb-4 pt-1">
      {back ? (
        <Link
          to={back}
          aria-label="Back"
          className="w-10 h-10 rounded-[10px] grid place-items-center text-muted hover:opacity-75 transition"
        >
          <ArrowLeft size={20} strokeWidth={2} />
        </Link>
      ) : left ? (
        left
      ) : (
        <span className="font-extrabold text-accent text-lg tracking-tight">Lingo</span>
      )}
      {title ? <h1 className="text-lg font-bold m-0">{title}</h1> : <span />}
      {right ?? <span className="w-10" />}
    </header>
  );
}

export function PortalSwitch({ active }: { active: 'languages' | 'daily' }) {
  return (
    <nav
      aria-label="Portal section"
      className="inline-flex items-center rounded-[10px] p-1 bg-subtle border"
      style={{ borderColor: 'var(--border)' }}
    >
      <Link
        to="/"
        className={`px-3 py-1 rounded-[7px] text-xs font-bold transition ${
          active === 'languages' ? 'card-surface shadow-xs' : 'text-muted hover:opacity-80'
        }`}
      >
        Languages
      </Link>
      <Link
        to="/daily"
        className={`px-3 py-1 rounded-[7px] text-xs font-bold transition ${
          active === 'daily' ? 'card-surface shadow-xs' : 'text-muted hover:opacity-80'
        }`}
      >
        Daily
      </Link>
    </nav>
  );
}
