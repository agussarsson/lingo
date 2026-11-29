import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useQuery, useQueryClient } from '@tanstack/react-query';
import { api } from '../../api/client';
import type { MeResponse } from '../../types';
import { TopBar } from '../../components/Ui';

export function SettingsPage({ me }: { me: MeResponse }) {
  const navigate = useNavigate();
  const qc = useQueryClient();
  const { data: options } = useQuery({ queryKey: ['options'], queryFn: api.profileOptions });
  const p = me.profile!;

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
    <div className="max-w-xl mx-auto px-4 pt-3 pb-16 space-y-5">
      <TopBar back="/" title="Settings" />

      <section className="bg-white rounded-2xl border border-[#e7e1d8] p-6 space-y-4">
        <div>
          <h2 className="text-lg font-bold">About you</h2>
          <p className="text-sm text-[#6b6f76]">Lessons are built from these answers. Change them any time.</p>
        </div>

        <div>
          <label className="block font-semibold text-sm mb-1">First name</label>
          <input value={firstName} onChange={(e) => setFirstName(e.target.value)} maxLength={30}
            className="w-full px-3.5 py-2.5 rounded-xl border-2 border-[#e7e1d8]" />
        </div>

        <div>
          <label className="block font-semibold text-sm mb-1">Birthday</label>
          <input type="date" value={birthday} onChange={(e) => setBirthday(e.target.value)}
            className="w-full px-3.5 py-2.5 rounded-xl border-2 border-[#e7e1d8]" />
        </div>

        <div>
          <label className="block font-semibold text-sm mb-1">Gender</label>
          <select value={gender} onChange={(e) => setGender(e.target.value)}
            className="w-full px-3.5 py-2.5 rounded-xl border-2 border-[#e7e1d8] bg-white">
            <option value="female">Female</option>
            <option value="male">Male</option>
            <option value="other">Other</option>
            <option value="unspecified">Prefer not to say</option>
          </select>
        </div>

        <div>
          <label className="block font-semibold text-sm mb-1">Country</label>
          <select value={countryCode} onChange={(e) => setCountryCode(e.target.value)}
            className="w-full px-3.5 py-2.5 rounded-xl border-2 border-[#e7e1d8] bg-white">
            {options?.countries.map((c) => <option key={c.code} value={c.code}>{c.label}</option>)}
          </select>
        </div>

        <div>
          <label className="block font-semibold text-sm mb-1">City (optional)</label>
          <input value={city} onChange={(e) => setCity(e.target.value)} maxLength={40}
            className="w-full px-3.5 py-2.5 rounded-xl border-2 border-[#e7e1d8]" />
        </div>

        <div>
          <label className="block font-semibold text-sm mb-1">Occupation</label>
          <select value={occupationCode} onChange={(e) => setOccupationCode(e.target.value)}
            className="w-full px-3.5 py-2.5 rounded-xl border-2 border-[#e7e1d8] bg-white">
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
                  className={`px-3 py-1.5 rounded-full border-2 text-sm cursor-pointer ${
                    active ? 'border-blue-600 bg-blue-50 text-blue-700' : 'border-[#e7e1d8] bg-white'
                  }`}
                >
                  {h.emoji} {h.label}
                </button>
              );
            })}
          </div>
        </div>

        <div>
          <label className="block font-semibold text-sm mb-1">Daily goal</label>
          <select value={dailyGoal} onChange={(e) => setDailyGoal(Number(e.target.value))}
            className="w-full px-3.5 py-2.5 rounded-xl border-2 border-[#e7e1d8] bg-white">
            <option value={1}>1 lesson a day</option>
            <option value={2}>2 lessons a day</option>
            <option value={3}>3 lessons a day</option>
          </select>
        </div>

        {error && <p className="text-sm font-semibold text-[#d64545]">{error}</p>}

        <button
          type="button"
          disabled={saving}
          onClick={save}
          className="w-full py-3.5 rounded-xl bg-[#d64545] hover:bg-[#b83232] text-white font-bold shadow-[0_3px_0_#b83232] cursor-pointer"
        >
          {saving ? 'Saving…' : 'Save changes'}
        </button>
      </section>

      <section className="bg-white rounded-2xl border border-[#e7e1d8] p-6 space-y-3">
        <h2 className="text-lg font-bold">Account</h2>
        <p className="text-sm text-[#6b6f76]">
          Logged in as <strong className="text-[#1f2328]">{me.username}</strong>.
        </p>
        <button
          type="button"
          onClick={async () => {
            await api.logout();
            qc.clear();
            navigate('/login', { replace: true });
          }}
          className="w-full py-3 rounded-xl border-2 border-[#e7e1d8] font-semibold hover:bg-neutral-50 cursor-pointer"
        >
          Log out
        </button>
      </section>

      <section className="bg-white rounded-2xl border border-rose-200 p-6 space-y-3">
        <h2 className="text-lg font-bold">Start over</h2>
        <p className="text-sm text-[#6b6f76]">Erase all lesson progress, reviews, streak and XP. Your profile stays.</p>
        <button
          type="button"
          onClick={async () => {
            if (!window.confirm('Really erase all your progress? This cannot be undone.')) return;
            await api.resetProgress();
            await qc.invalidateQueries({ queryKey: ['path'] });
            navigate('/');
          }}
          className="w-full py-3 rounded-xl border-2 border-[#d64545] text-[#d64545] font-semibold hover:bg-[#fdecec] cursor-pointer"
        >
          Reset progress
        </button>
      </section>
    </div>
  );
}
