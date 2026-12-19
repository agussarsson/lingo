import { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useQuery, useQueryClient } from '@tanstack/react-query';
import { Bell, BellOff, Flame, Monitor, Moon, Send, Sun, type LucideIcon } from 'lucide-react';
import { api } from '../../api/client';
import type { MeResponse } from '../../types';
import { TopBar } from '../../components/Ui';
import { getThemePreference, setThemePreference, type ThemePreference } from '../../lib/theme';
import { getActiveCourse } from '../../lib/course';
import { isIOSNonStandalone, isPushSupported, subscribeBrowserPush, unsubscribeBrowserPush } from '../../lib/push';

const REMINDER_HOURS = [15, 16, 17, 18, 19, 20, 21, 22, 23];

const THEMES: { value: ThemePreference; label: string; Icon: LucideIcon }[] = [
  { value: 'light', label: 'Light', Icon: Sun },
  { value: 'dark', label: 'Dark', Icon: Moon },
  { value: 'system', label: 'System', Icon: Monitor },
];

export function SettingsPage({ me }: { me: MeResponse }) {
  const navigate = useNavigate();
  const qc = useQueryClient();
  const course = getActiveCourse();
  const { data: options } = useQuery({ queryKey: ['options'], queryFn: api.profileOptions });
  const { data: stats } = useQuery({ queryKey: ['stats', course], queryFn: () => api.stats(course) });
  const { data: pushStatus, refetch: refetchPush } = useQuery({ queryKey: ['pushStatus'], queryFn: api.pushStatus });
  const p = me.profile!;

  const [reminderHours, setReminderHours] = useState<number[]>([15, 20, 22, 23]);
  const [pushBusy, setPushBusy] = useState(false);
  const [pushMsg, setPushMsg] = useState('');
  const [pushErr, setPushErr] = useState('');

  useEffect(() => {
    if (pushStatus?.reminderHours) {
      setReminderHours(pushStatus.reminderHours);
    }
  }, [pushStatus]);

  async function enablePush() {
    if (!pushStatus?.publicKey) return;
    setPushErr('');
    setPushMsg('');
    setPushBusy(true);
    try {
      const sub = await subscribeBrowserPush(pushStatus.publicKey);
      await api.pushSubscribe({ ...sub, reminderHours });
      await refetchPush();
      setPushMsg('Daily reminders enabled on this device.');
    } catch (err) {
      setPushErr(err instanceof Error ? err.message : 'Could not enable notifications.');
    } finally {
      setPushBusy(false);
    }
  }

  async function disablePush() {
    setPushErr('');
    setPushMsg('');
    setPushBusy(true);
    try {
      await unsubscribeBrowserPush();
      await api.pushUnsubscribe();
      await refetchPush();
      setPushMsg('Daily reminders turned off.');
    } catch (err) {
      setPushErr(err instanceof Error ? err.message : 'Could not turn off notifications.');
    } finally {
      setPushBusy(false);
    }
  }

  async function toggleReminderHour(hour: number) {
    const next = reminderHours.includes(hour)
      ? reminderHours.filter((h) => h !== hour)
      : [...reminderHours, hour].sort((a, b) => a - b);
    setReminderHours(next);
    setPushErr('');
    setPushMsg('');
    if (pushStatus?.subscribed) {
      try {
        await api.pushUpdatePreferences(next);
      } catch (err) {
        setPushErr(err instanceof Error ? err.message : 'Could not save reminder times.');
      }
    }
  }

  async function sendTestPush() {
    setPushErr('');
    setPushMsg('');
    setPushBusy(true);
    try {
      const res = await api.pushTest();
      setPushMsg(res.sent > 0 ? 'Test notification sent!' : 'No active subscription received the test.');
    } catch (err) {
      setPushErr(err instanceof Error ? err.message : 'Could not send test notification.');
    } finally {
      setPushBusy(false);
    }
  }

  const [theme, setTheme] = useState<ThemePreference>(getThemePreference);
  const [firstName, setFirstName] = useState(p.firstName);
  const [birthday, setBirthday] = useState(p.birthday);
  const [gender, setGender] = useState(p.gender);
  const [countryCode, setCountryCode] = useState(p.countryCode);
  const [city, setCity] = useState(p.city ?? '');
  const [occupationCode, setOccupationCode] = useState(p.occupationCode);
  const [hobbyCodes, setHobbyCodes] = useState<string[]>(p.hobbyCodes);
  const [dailyGoal, setDailyGoal] = useState(p.dailyGoal);
  const [error, setError] = useState('');
  const [saving, setSaving] = useState(false);

  const [currentPassword, setCurrentPassword] = useState('');
  const [newPassword, setNewPassword] = useState('');
  const [pwError, setPwError] = useState('');
  const [pwSaved, setPwSaved] = useState(false);
  const [changingPw, setChangingPw] = useState(false);

  async function handleChangePassword(e: React.FormEvent) {
    e.preventDefault();
    setPwError('');
    setPwSaved(false);
    setChangingPw(true);
    try {
      await api.changePassword(currentPassword, newPassword);
      setCurrentPassword('');
      setNewPassword('');
      setPwSaved(true);
    } catch (err) {
      setPwError(err instanceof Error ? err.message : 'Could not change password.');
    } finally {
      setChangingPw(false);
    }
  }

  function chooseTheme(pref: ThemePreference) {
    setTheme(pref);
    setThemePreference(pref);
  }

  function toggleHobby(code: string) {
    setHobbyCodes((prev) => {
      if (prev.includes(code)) return prev.filter((c) => c !== code);
      if (prev.length >= 3) return prev;
      return [...prev, code];
    });
  }

  async function save() {
    setError('');
    if (hobbyCodes.length < 2) {
      setError('Pick at least 2 hobbies.');
      return;
    }
    setSaving(true);
    try {
      const updated = await api.saveProfile({
        firstName: firstName.trim(),
        birthday,
        gender,
        countryCode,
        city: city.trim() || null,
        occupationCode,
        hobbyCodes,
        dailyGoal,
      });
      qc.setQueryData(['me'], { ...me, profile: updated });
      await qc.invalidateQueries({ queryKey: ['path'] });
      navigate('/');
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Could not save changes.');
    } finally {
      setSaving(false);
    }
  }

  return (
    <div className="max-w-xl mx-auto px-4 pt-3 pb-16 space-y-5 animate-enter-up">
      <TopBar back="/" title="Profile & Settings" />

      {stats && (
        <section className="card-surface p-6 space-y-3">
          <h2 className="text-lg font-bold">Your progress</h2>
          <div className="grid grid-cols-2 sm:grid-cols-4 gap-2.5">
            <div className="bg-subtle rounded-[10px] p-3 text-center">
              <div className="text-2xl font-extrabold">{stats.lessonsCompleted}/{stats.totalLessons}</div>
              <div className="text-xs text-muted">Lessons</div>
            </div>
            <div className="bg-subtle rounded-[10px] p-3 text-center">
              <div className="text-2xl font-extrabold">{stats.wordsLearned}</div>
              <div className="text-xs text-muted">Words</div>
            </div>
            <div className="bg-subtle rounded-[10px] p-3 text-center">
              <div className="text-2xl font-extrabold text-jade">{stats.wordsMastered}</div>
              <div className="text-xs text-muted">Mastered</div>
            </div>
            <div className="bg-subtle rounded-[10px] p-3 text-center">
              <div className="text-2xl font-extrabold text-accent inline-flex items-center justify-center gap-1 tabular-nums">
                <Flame size={20} strokeWidth={2.2} />
                {stats.currentStreak}
              </div>
              <div className="text-xs text-muted">Day streak</div>
            </div>
          </div>
        </section>
      )}

      <section className="card-surface p-6 space-y-3">
        <h2 className="text-lg font-bold">Appearance</h2>
        <div className="grid grid-cols-3 gap-2">
          {THEMES.map(({ value, label, Icon }) => (
            <button
              key={value}
              type="button"
              onClick={() => chooseTheme(value)}
              className={`chip-choice py-2.5 text-sm font-semibold inline-flex items-center justify-center gap-1.5 cursor-pointer ${theme === value ? 'is-active' : ''}`}
            >
              <Icon size={15} strokeWidth={2} />
              {label}
            </button>
          ))}
        </div>
      </section>

      <section className="card-surface p-6 space-y-4">
        <div className="flex items-start justify-between gap-3">
          <div>
            <h2 className="text-lg font-bold">Daily reminders</h2>
            <p className="text-sm text-muted">
              Only sent if you haven&apos;t finished today&apos;s goal yet. Synced to{' '}
              <strong style={{ color: 'var(--ink)' }}>{p.timeZoneId || 'Europe/Stockholm'}</strong>.
            </p>
          </div>
          <span className="w-9 h-9 rounded-[10px] icon-badge-accent grid place-items-center flex-none">
            {pushStatus?.subscribed ? <Bell size={18} strokeWidth={2} /> : <BellOff size={18} strokeWidth={2} />}
          </span>
        </div>

        {isIOSNonStandalone() ? (
          <p className="text-sm bg-subtle rounded-[10px] p-3 text-muted">
            On iPhone, open Lingo from your Home Screen first (Safari → Share → <strong>Add to Home Screen</strong>) to enable notifications.
          </p>
        ) : !isPushSupported() ? (
          <p className="text-sm bg-subtle rounded-[10px] p-3 text-muted">
            Push notifications aren&apos;t supported in this browser.
          </p>
        ) : pushStatus && !pushStatus.configured ? (
          <p className="text-sm bg-subtle rounded-[10px] p-3 text-muted">
            Push keys aren&apos;t configured on the server yet.
          </p>
        ) : (
          <>
            <div>
              <span className="block font-semibold text-sm mb-2">Reminder hours (local time)</span>
              <div className="grid grid-cols-3 gap-2">
                {REMINDER_HOURS.map((h) => {
                  const active = reminderHours.includes(h);
                  return (
                    <button
                      key={h}
                      type="button"
                      onClick={() => toggleReminderHour(h)}
                      className={`chip-choice py-2 text-sm font-semibold tabular-nums cursor-pointer ${active ? 'is-active' : ''}`}
                    >
                      {String(h).padStart(2, '0')}:00
                    </button>
                  );
                })}
              </div>
            </div>

            {pushErr && <p role="alert" className="text-sm font-semibold text-accent">{pushErr}</p>}
            {pushMsg && <p className="text-sm font-semibold text-jade">{pushMsg}</p>}

            <div className="flex flex-wrap gap-2">
              {pushStatus?.subscribed ? (
                <>
                  <button
                    type="button"
                    disabled={pushBusy}
                    onClick={sendTestPush}
                    className="btn-primary flex-1 py-2.5 text-sm inline-flex items-center justify-center gap-1.5 cursor-pointer"
                  >
                    <Send size={15} strokeWidth={2} />
                    Send test
                  </button>
                  <button
                    type="button"
                    disabled={pushBusy}
                    onClick={disablePush}
                    className="btn-secondary px-4 py-2.5 text-sm cursor-pointer"
                  >
                    Turn off
                  </button>
                </>
              ) : (
                <button
                  type="button"
                  disabled={pushBusy || !pushStatus?.publicKey}
                  onClick={enablePush}
                  className="btn-primary w-full py-2.5 text-sm inline-flex items-center justify-center gap-2 cursor-pointer"
                >
                  <Bell size={16} strokeWidth={2} />
                  {pushBusy ? 'Enabling…' : 'Enable notifications'}
                </button>
              )}
            </div>
          </>
        )}
      </section>

      <section className="card-surface p-6 space-y-4">
        <div>
          <h2 className="text-lg font-bold">About you</h2>
          <p className="text-sm text-muted">Used to personalize your lessons.</p>
        </div>

        <div>
          <label className="block font-semibold text-sm mb-1">First name</label>
          <input value={firstName} onChange={(e) => setFirstName(e.target.value)} maxLength={30} className="input-field px-3.5 py-2.5" />
        </div>

        <div>
          <label className="block font-semibold text-sm mb-1">Birthday</label>
          <input type="date" value={birthday} onChange={(e) => setBirthday(e.target.value)} className="input-field px-3.5 py-2.5" />
        </div>

        <div>
          <label className="block font-semibold text-sm mb-1">Gender</label>
          <select value={gender} onChange={(e) => setGender(e.target.value)} className="input-field px-3.5 py-2.5">
            <option value="female">Female</option>
            <option value="male">Male</option>
            <option value="other">Other</option>
            <option value="unspecified">Prefer not to say</option>
          </select>
        </div>

        <div>
          <label className="block font-semibold text-sm mb-1">Country</label>
          <select value={countryCode} onChange={(e) => setCountryCode(e.target.value)} className="input-field px-3.5 py-2.5">
            {options?.countries.map((c) => <option key={c.code} value={c.code}>{c.label}</option>)}
          </select>
        </div>

        <div>
          <label className="block font-semibold text-sm mb-1">City (optional)</label>
          <input value={city} onChange={(e) => setCity(e.target.value)} maxLength={40} className="input-field px-3.5 py-2.5" />
        </div>

        <div>
          <label className="block font-semibold text-sm mb-1">Occupation</label>
          <select value={occupationCode} onChange={(e) => setOccupationCode(e.target.value)} className="input-field px-3.5 py-2.5">
            {options?.occupations.map((o) => <option key={o.code} value={o.code}>{o.label}</option>)}
          </select>
        </div>

        <div>
          <span className="block font-semibold text-sm mb-1.5">Hobbies (pick 2–3)</span>
          <div className="flex flex-wrap gap-2">
            {options?.hobbies.map((h) => {
              const active = hobbyCodes.includes(h.code);
              return (
                <button
                  key={h.code}
                  type="button"
                  onClick={() => toggleHobby(h.code)}
                  className={`chip-choice px-3 py-1.5 text-sm cursor-pointer ${active ? 'is-active' : ''}`}
                >
                  {h.emoji} {h.label}
                </button>
              );
            })}
          </div>
        </div>

        <div>
          <label className="block font-semibold text-sm mb-1">Daily goal</label>
          <select value={dailyGoal} onChange={(e) => setDailyGoal(Number(e.target.value))} className="input-field px-3.5 py-2.5">
            <option value={1}>1 lesson a day</option>
            <option value={2}>2 lessons a day</option>
            <option value={3}>3 lessons a day</option>
          </select>
        </div>

        {error && <p className="text-sm font-semibold text-accent">{error}</p>}

        <button type="button" disabled={saving} onClick={save} className="btn-primary w-full py-3.5 cursor-pointer">
          {saving ? 'Saving…' : 'Save changes'}
        </button>
      </section>

      <section className="card-surface p-6 space-y-4">
        <h2 className="text-lg font-bold">Account</h2>
        <p className="text-sm text-muted">
          Logged in as <strong style={{ color: 'var(--ink)' }}>{me.username}</strong>.
        </p>

        <form onSubmit={handleChangePassword} className="space-y-3 pt-2 border-t" style={{ borderColor: 'var(--border)' }}>
          <div className="font-semibold text-sm">Change password</div>
          <input
            type="password"
            value={currentPassword}
            onChange={(e) => setCurrentPassword(e.target.value)}
            placeholder="Current password"
            autoComplete="current-password"
            maxLength={200}
            required
            className="input-field px-3.5 py-2.5"
          />
          <input
            type="password"
            value={newPassword}
            onChange={(e) => setNewPassword(e.target.value)}
            placeholder="New password (8+ characters)"
            autoComplete="new-password"
            minLength={8}
            maxLength={200}
            required
            className="input-field px-3.5 py-2.5"
          />
          {pwError && <p role="alert" className="text-sm font-semibold text-accent">{pwError}</p>}
          {pwSaved && <p className="text-sm font-semibold text-jade">✓ Password updated. Other devices will be signed out.</p>}
          <button type="submit" disabled={changingPw} className="btn-secondary w-full py-2.5 cursor-pointer">
            {changingPw ? 'Updating…' : 'Update password'}
          </button>
        </form>

        <button
          type="button"
          onClick={async () => {
            await api.logout();
            qc.clear();
            navigate('/login', { replace: true });
          }}
          className="btn-secondary w-full py-3 cursor-pointer"
        >
          Log out
        </button>
      </section>

      <section className="card-surface p-6 space-y-3" style={{ borderColor: 'var(--accent-border)' }}>
        <h2 className="text-lg font-bold">Start over</h2>
        <p className="text-sm text-muted">Erase all lesson progress, reviews, streak and XP. Your profile stays.</p>
        <button
          type="button"
          onClick={async () => {
            if (!window.confirm('Really erase all your progress? This cannot be undone.')) return;
            await api.resetProgress();
            await qc.invalidateQueries({ queryKey: ['path'] });
            navigate('/');
          }}
          style={{ borderColor: 'var(--accent)', color: 'var(--accent)' }}
          className="w-full py-3 rounded-[10px] border-2 font-semibold hover:opacity-85 cursor-pointer transition"
        >
          Reset progress
        </button>
      </section>
    </div>
  );
}
