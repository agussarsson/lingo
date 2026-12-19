import { Link } from 'react-router-dom';
import { useQuery } from '@tanstack/react-query';
import {
  ChevronRight,
  Compass,
  Flame,
  Languages,
  RefreshCw,
  Settings,
  Sparkles,
  Star,
} from 'lucide-react';
import { api } from '../../api/client';
import { TopBar } from '../../components/Ui';
import { getActiveCourse } from '../../lib/course';

function formatTodayLabel(): string {
  try {
    const formatted = new Intl.DateTimeFormat('sv-SE', {
      weekday: 'long',
      day: 'numeric',
      month: 'long',
    }).format(new Date());
    return formatted.charAt(0).toUpperCase() + formatted.slice(1);
  } catch {
    return 'Today';
  }
}

export function HubPage() {
  const course = getActiveCourse();
  const { data: path } = useQuery({
    queryKey: ['path', course],
    queryFn: () => api.path(course),
  });
  const { data: daily } = useQuery({
    queryKey: ['daily', 0, 0, null],
    queryFn: () => api.dailyKnowledge(),
  });

  const firstName = path?.firstName;
  const goalReached = path ? path.lessonsToday >= path.dailyGoal : false;

  return (
    <div className="max-w-xl mx-auto px-4 pt-3 pb-16 animate-enter-up">
      <TopBar
        right={
          <div className="flex items-center gap-1.5">
            {path && (
              <>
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
              </>
            )}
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

      <div className="mt-2 mb-7">
        <p className="text-xs font-extrabold uppercase tracking-wider text-muted">
          {formatTodayLabel()}
        </p>
        <h1 className="text-3xl font-extrabold tracking-tight mt-1">
          {firstName ? `Hej, ${firstName}!` : 'Welcome back'}
        </h1>
        <p className="text-sm text-muted mt-1">What do you feel like diving into?</p>
      </div>

      <div className="space-y-3.5">
        {/* Card 1: Lingo (Languages) */}
        <Link
          to="/languages"
          className="card-surface p-5 flex items-center gap-4 hover:-translate-y-0.5 hover:shadow-sm transition group"
        >
          <span className="w-12 h-12 rounded-[12px] icon-badge-accent grid place-items-center flex-none">
            <Languages size={23} strokeWidth={2} />
          </span>
          <div className="flex-1 min-w-0 space-y-1">
            <div className="flex items-center gap-2 flex-wrap">
              <h2 className="text-lg font-extrabold tracking-tight">Lingo</h2>
              {path?.reviewRequired ? (
                <span
                  className="text-[11px] font-bold px-2 py-0.5 rounded-md text-accent inline-flex items-center gap-1"
                  style={{ backgroundColor: 'var(--accent-soft)' }}
                >
                  <RefreshCw size={11} strokeWidth={2.4} />
                  Review due
                </span>
              ) : goalReached ? (
                <span
                  className="text-[11px] font-bold px-2 py-0.5 rounded-md text-jade inline-flex items-center gap-1"
                  style={{ backgroundColor: 'var(--jade-soft)' }}
                >
                  <Sparkles size={11} strokeWidth={2.4} />
                  Goal reached
                </span>
              ) : null}
            </div>
            <p className="text-sm text-muted">
              Mandarin &amp; French · Active recall lessons
            </p>
            {path?.nextLessonTitle && !path.reviewRequired && (
              <p className="text-xs font-semibold text-muted truncate">
                {course === 'fr' ? 'French' : 'Mandarin'} · Next: {path.nextLessonTitle}
              </p>
            )}
          </div>
          <ChevronRight size={20} strokeWidth={2} className="text-muted flex-none group-hover:translate-x-0.5 transition" />
        </Link>

        {/* Card 2: Daily (Knowledge Portal) */}
        <Link
          to="/daily"
          className="card-surface p-5 flex items-center gap-4 hover:-translate-y-0.5 hover:shadow-sm transition group"
        >
          <span className="w-12 h-12 rounded-[12px] icon-badge-jade grid place-items-center flex-none">
            <Compass size={23} strokeWidth={2} />
          </span>
          <div className="flex-1 min-w-0 space-y-1">
            <h2 className="text-lg font-extrabold tracking-tight">Daily</h2>
            <p className="text-sm text-muted">
              Dagens ord · Allmänbildning · AI &amp; Statistics
            </p>
            <p className="text-xs font-semibold text-muted">
              {daily
                ? `3 sections · AI & Stats ${daily.readConceptCount}/${daily.totalConcepts} read`
                : '3 daily reads · Zero tests'}
            </p>
          </div>
          <ChevronRight size={20} strokeWidth={2} className="text-muted flex-none group-hover:translate-x-0.5 transition" />
        </Link>
      </div>
    </div>
  );
}
