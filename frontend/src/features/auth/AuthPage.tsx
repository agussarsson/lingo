import { useState, type FormEvent } from 'react';
import { useNavigate } from 'react-router-dom';
import { useQueryClient } from '@tanstack/react-query';
import { api, ApiError } from '../../api/client';

export function AuthPage() {
  const [mode, setMode] = useState<'login' | 'register'>('login');
  const [username, setUsername] = useState('');
  const [password, setPassword] = useState('');
  const [error, setError] = useState('');
  const [submitting, setSubmitting] = useState(false);
  const navigate = useNavigate();
  const qc = useQueryClient();

  async function onSubmit(e: FormEvent) {
    e.preventDefault();
    setError('');
    setSubmitting(true);
    try {
      const me = mode === 'login' ? await api.login(username.trim(), password) : await api.register(username.trim(), password);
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
    <div className="max-w-lg mx-auto px-4 pt-[8vh] pb-12">
      <div className="text-center mb-6">
        <div className="text-5xl mb-1">🧱</div>
        <h1 className="text-3xl font-extrabold text-[#d64545] tracking-tight">Pīnyīn Path</h1>
        <p className="text-[#6b6f76] max-w-sm mx-auto mt-1">
          Learn Mandarin one building block at a time — starting with words about you.
        </p>
      </div>

      <form onSubmit={onSubmit} className="bg-white rounded-2xl shadow-sm border border-[#e7e1d8] p-6 space-y-4">
        <h2 className="text-xl font-bold">{mode === 'login' ? 'Welcome back' : 'Create your account'}</h2>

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
            className="w-full px-3.5 py-3 rounded-xl border-2 border-[#e7e1d8] focus:border-blue-500 focus:outline-none"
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
            className="w-full px-3.5 py-3 rounded-xl border-2 border-[#e7e1d8] focus:border-blue-500 focus:outline-none"
          />
          {mode === 'register' && <p className="text-xs text-[#6b6f76] mt-1">At least 8 characters.</p>}
        </div>

        {error && <p role="alert" className="text-sm font-semibold text-[#d64545]">{error}</p>}

        <button
          type="submit"
          disabled={submitting}
          className="w-full py-3.5 rounded-xl bg-[#d64545] hover:bg-[#b83232] text-white font-bold shadow-[0_3px_0_#b83232] active:translate-y-0.5 disabled:opacity-50 cursor-pointer transition"
        >
          {submitting ? 'Please wait…' : mode === 'login' ? 'Log in' : 'Create account'}
        </button>

        <p className="text-center text-sm text-[#6b6f76] pt-1">
          {mode === 'login' ? 'New here? ' : 'Already have an account? '}
          <button
            type="button"
            onClick={() => { setMode(mode === 'login' ? 'register' : 'login'); setError(''); }}
            className="text-[#d64545] font-semibold hover:underline cursor-pointer"
          >
            {mode === 'login' ? 'Create an account' : 'Log in'}
          </button>
        </p>
      </form>
    </div>
  );
}
