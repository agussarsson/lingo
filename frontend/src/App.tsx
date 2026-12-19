import { useEffect, useRef } from 'react';
import { BrowserRouter, Navigate, Route, Routes } from 'react-router-dom';
import { useQuery, useQueryClient } from '@tanstack/react-query';
import { api, ApiError } from './api/client';
import { AuthPage } from './features/auth/AuthPage';
import { OnboardingPage } from './features/onboarding/OnboardingPage';
import { HomePage } from './features/home/HomePage';
import { HubPage } from './features/hub/HubPage';
import { SessionPage } from './features/session/SessionPage';
import { SettingsPage } from './features/settings/SettingsPage';
import { IntroPage } from './features/settings/IntroPage';
import { CheatSheetPage } from './features/cheatsheet/CheatSheetPage';
import { WordsPage } from './features/words/WordsPage';
import { DailyFactPage, DailyHubPage, DailyMlPage, DailyWordPage } from './features/daily/DailyPage';

export function App() {
  const qc = useQueryClient();
  const syncedTzRef = useRef<string | null>(null);
  const { data: me, isLoading, error } = useQuery({
    queryKey: ['me'],
    queryFn: async () => {
      try {
        return await api.me();
      } catch (e) {
        if (e instanceof ApiError && e.status === 401) return null;
        throw e;
      }
    },
    retry: (failureCount, err) => {
      if (err instanceof ApiError && err.status >= 400 && err.status < 500) return false;
      return failureCount < 2;
    },
  });

  // When returning to a backgrounded PWA tab after >1 min, silently re-verify auth status
  useEffect(() => {
    let hiddenAt = 0;
    const onVisibility = () => {
      if (document.visibilityState === 'hidden') {
        hiddenAt = Date.now();
      } else if (document.visibilityState === 'visible' && hiddenAt > 0 && Date.now() - hiddenAt > 60_000) {
        void qc.invalidateQueries({ queryKey: ['me'] });
      }
    };
    document.addEventListener('visibilitychange', onVisibility);
    return () => document.removeEventListener('visibilitychange', onVisibility);
  }, [qc]);

  // Automatically sync device timezone when traveling so midnight resets & reminders stay local
  useEffect(() => {
    if (!me?.hasProfile || !me.profile) return;
    let deviceTz: string | undefined;
    try {
      deviceTz = Intl.DateTimeFormat().resolvedOptions().timeZone;
    } catch {
      return;
    }
    if (!deviceTz || deviceTz === me.profile.timeZoneId || syncedTzRef.current === deviceTz) return;
    syncedTzRef.current = deviceTz;
    api
      .updateTimeZone(deviceTz)
      .then(({ timeZoneId }) => {
        qc.setQueryData(['me'], { ...me, profile: { ...me.profile!, timeZoneId } });
      })
      .catch(() => {
        // Best-effort timezone sync
      });
  }, [me, qc]);

  if (isLoading) {
    return <div className="text-center py-36 text-muted">Loading…</div>;
  }

  if (error) {
    return (
      <div className="max-w-md mx-auto px-4 py-24 text-center">
        <div className="card-surface p-6 space-y-3">
          <h2 className="text-xl font-bold">Could not reach the server</h2>
          <p className="text-sm text-muted">Make sure the .NET backend is running on port 5080.</p>
          <button type="button" onClick={() => window.location.reload()} className="btn-primary px-5 py-2.5 cursor-pointer">
            Retry
          </button>
        </div>
      </div>
    );
  }

  return (
    <BrowserRouter>
      <Routes>
        <Route path="/login" element={me ? <Navigate to={me.hasProfile ? '/' : '/welcome'} replace /> : <AuthPage />} />
        <Route
          path="/welcome"
          element={!me ? <Navigate to="/login" replace /> : <OnboardingPage initial={me.profile} />}
        />
        <Route
          path="/"
          element={!me ? <Navigate to="/login" replace /> : !me.hasProfile ? <Navigate to="/welcome" replace /> : <HubPage />}
        />
        <Route
          path="/languages"
          element={!me ? <Navigate to="/login" replace /> : !me.hasProfile ? <Navigate to="/welcome" replace /> : <HomePage />}
        />
        <Route
          path="/daily"
          element={!me ? <Navigate to="/login" replace /> : !me.hasProfile ? <Navigate to="/welcome" replace /> : <DailyHubPage />}
        />
        <Route
          path="/daily/word"
          element={!me ? <Navigate to="/login" replace /> : !me.hasProfile ? <Navigate to="/welcome" replace /> : <DailyWordPage />}
        />
        <Route
          path="/daily/fact"
          element={!me ? <Navigate to="/login" replace /> : !me.hasProfile ? <Navigate to="/welcome" replace /> : <DailyFactPage />}
        />
        <Route
          path="/daily/ml"
          element={!me ? <Navigate to="/login" replace /> : !me.hasProfile ? <Navigate to="/welcome" replace /> : <DailyMlPage />}
        />
        <Route
          path="/lesson/:lessonId/cheatsheet"
          element={!me ? <Navigate to="/login" replace /> : !me.hasProfile ? <Navigate to="/welcome" replace /> : <CheatSheetPage />}
        />
        <Route
          path="/lesson/:lessonId"
          element={!me ? <Navigate to="/login" replace /> : !me.hasProfile ? <Navigate to="/welcome" replace /> : <SessionPage mode="lesson" />}
        />
        <Route
          path="/review"
          element={!me ? <Navigate to="/login" replace /> : !me.hasProfile ? <Navigate to="/welcome" replace /> : <SessionPage mode="review" />}
        />
        <Route
          path="/words"
          element={!me ? <Navigate to="/login" replace /> : !me.hasProfile ? <Navigate to="/welcome" replace /> : <WordsPage />}
        />
        <Route
          path="/settings"
          element={!me ? <Navigate to="/login" replace /> : !me.hasProfile ? <Navigate to="/welcome" replace /> : <SettingsPage me={me} />}
        />
        <Route
          path="/intro"
          element={!me ? <Navigate to="/login" replace /> : !me.hasProfile ? <Navigate to="/welcome" replace /> : <IntroPage />}
        />
        <Route path="*" element={<Navigate to="/" replace />} />
      </Routes>
    </BrowserRouter>
  );
}
