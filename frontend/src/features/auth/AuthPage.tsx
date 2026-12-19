import { useState, type FormEvent } from 'react';
import { useNavigate } from 'react-router-dom';
import { useQuery, useQueryClient } from '@tanstack/react-query';
import { api, ApiError, consumeSessionExpiredNotice } from '../../api/client';

export function AuthPage() {
  const [mode, setMode] = useState<'login' | 'register'>('login');
  const [username, setUsername] = useState('');
  const [password, setPassword] = useState('');
  const [inviteCode, setInviteCode] = useState('');
  const [error, setError] = useState('');
  const [sessionExpired] = useState(consumeSessionExpiredNotice);
  const [submitting, setSubmitting] = useState(false);
  const navigate = useNavigate();
  const qc = useQueryClient();

  const { data: authConfig } = useQuery({ queryKey: ['authConfig'], queryFn: api.authConfig });

  async function onSubmit(e: FormEvent) {
    e.preventDefault();
    setError('');
    setSubmitting(true);
    try {
      const me =
        mode === 'login'
          ? await api.login(username.trim(), password)
          : await api.register(username.trim(), password, inviteCode.trim() || undefined);
      qc.setQueryData(['me'], me);
      navigate(me.hasProfile ? '/' : '/welcome', { replace: true });
    } catch (err) {
      if (err instanceof ApiError && err.status === 401) {
        setError('Wrong username or password.');
      } else {
        setError(err instanceof Error ? err.message : 'Something went wrong.');
      }
    } finally {
      setSubmitting(false);
    }
  }

  return (
    <div className="max-w-lg mx-auto px-4 pt-[8vh] pb-12 animate-enter-up">
      <div className="text-center mb-6">
        <div className="text-5xl mb-1 animate-celebrate">🧱</div>
        <h1 className="text-3xl font-extrabold text-accent tracking-tight">Lingo</h1>
        <p className="text-xs font-bold uppercase tracking-widest text-muted mt-0.5">The Pīnyīn Path</p>
        <p className="text-muted max-w-sm mx-auto mt-2">
          Learn Mandarin one building block at a time — starting with words about you.
        </p>
      </div>

      <form onSubmit={onSubmit} className="card-surface p-6 space-y-4">
        <h2 className="text-xl font-bold">{mode === 'login' ? 'Welcome back' : 'Create your account'}</h2>

        {sessionExpired && !error && (
          <div
            style={{ backgroundColor: 'var(--accent-soft)', borderColor: 'var(--accent-border)' }}
            className="rounded-[10px] border px-3.5 py-2.5 text-sm font-medium text-accent"
          >
            Your session expired — please sign in again.
          </div>
        )}

        <div>
          <label htmlFor="username" className="block font-semibold text-sm mb-1.5">Username</label>
          <input
            id="username"
            type="text"
            value={username}
            onChange={(e) => setUsername(e.target.value)}
            autoComplete="username"
            autoCapitalize="none"
            spellCheck={false}
            maxLength={32}
            required
            className="input-field px-3.5 py-3"
          />
        </div>

        <div>
          <label htmlFor="password" className="block font-semibold text-sm mb-1.5">Password</label>
          <input
            id="password"
            type="password"
            value={password}
            onChange={(e) => setPassword(e.target.value)}
            autoComplete={mode === 'login' ? 'current-password' : 'new-password'}
            maxLength={200}
            required
            className="input-field px-3.5 py-3"
          />
          {mode === 'register' && <p className="text-xs text-muted mt-1">At least 8 characters.</p>}
        </div>

        {mode === 'register' && authConfig?.inviteRequired && (
          <div>
            <label htmlFor="inviteCode" className="block font-semibold text-sm mb-1.5">Invite code</label>
            <input
              id="inviteCode"
              type="password"
              value={inviteCode}
              onChange={(e) => setInviteCode(e.target.value)}
              required
              className="input-field px-3.5 py-3"
            />
          </div>
        )}

        {error && <p role="alert" className="text-sm font-semibold text-accent">{error}</p>}

        <button type="submit" disabled={submitting} className="btn-primary w-full py-3.5 cursor-pointer">
          {submitting ? 'Please wait…' : mode === 'login' ? 'Log in' : 'Create account'}
        </button>

        <p className="text-center text-sm text-muted pt-1">
          {mode === 'login' ? 'New here? ' : 'Already have an account? '}
          <button
            type="button"
            onClick={() => { setMode(mode === 'login' ? 'register' : 'login'); setError(''); }}
            className="text-accent font-semibold hover:underline cursor-pointer"
          >
            {mode === 'login' ? 'Create an account' : 'Log in'}
          </button>
        </p>
      </form>
    </div>
  );
}
