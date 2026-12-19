import { StrictMode } from 'react';
import { createRoot } from 'react-dom/client';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { App } from './App';
import { ApiError, setUnauthorizedHandler } from './api/client';
import { initSpeech } from './lib/speech';
import { initTheme } from './lib/theme';
import './index.css';

initTheme();
initSpeech();

if ('serviceWorker' in navigator) {
  window.addEventListener('load', () => {
    navigator.serviceWorker.register('/sw.js').catch(() => {
      // Service worker registration is best-effort
    });
  });
}

// Touch browsers delay CSS :active in case of scroll; apply instant tactile press on pointerdown.
document.addEventListener(
  'pointerdown',
  (e) => {
    const target = (e.target as HTMLElement | null)?.closest('button, a');
    if (!target || (target as HTMLButtonElement).disabled) return;
    target.classList.add('is-pressed');
    window.setTimeout(() => target.classList.remove('is-pressed'), 120);
  },
  { passive: true },
);

const queryClient = new QueryClient({
  defaultOptions: {
    queries: {
      staleTime: 30_000,
      refetchOnWindowFocus: false,
      retry: (failureCount, error) => {
        if (error instanceof ApiError && error.status >= 400 && error.status < 500) {
          return false;
        }
        return failureCount < 2;
      },
      retryDelay: (attempt) => Math.min(1500 * (attempt + 1), 4000),
    },
  },
});

setUnauthorizedHandler(() => {
  queryClient.setQueryData(['me'], null);
  queryClient.removeQueries({ predicate: (q) => q.queryKey[0] !== 'me' });
});

createRoot(document.getElementById('app')!).render(
  <StrictMode>
    <QueryClientProvider client={queryClient}>
      <App />
    </QueryClientProvider>
  </StrictMode>,
);
