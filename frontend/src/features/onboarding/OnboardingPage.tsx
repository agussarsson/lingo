import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useQuery, useQueryClient } from '@tanstack/react-query';
import { api } from '../../api/client';
import type { ProfileDto } from '../../types';

const GENDERS = [
  { code: 'female', label: 'Female' },
  { code: 'male', label: 'Male' },
  { code: 'other', label: 'Other' },
  { code: 'unspecified', label: 'Prefer not to say' },
];

const GOALS = [
  { value: 1, label: '🌱 1 lesson a day' },
  { value: 2, label: '🌿 2 lessons a day' },
  { value: 3, label: '🌳 3 lessons a day' },
];

export function OnboardingPage({ initial }: { initial?: ProfileDto | null }) {
  const navigate = useNavigate();
  const qc = useQueryClient();
  const { data: options } = useQuery({ queryKey: ['options'], queryFn: api.profileOptions });

  const [step, setStep] = useState(0);
  const [firstName, setFirstName] = useState(initial?.firstName ?? '');
  const [birthday, setBirthday] = useState(initial?.birthday ?? '');
  const [gender, setGender] = useState(initial?.gender ?? '');
  const [countryCode, setCountryCode] = useState(initial?.countryCode ?? '');
  const [city, setCity] = useState(initial?.city ?? '');
  const [occupationCode, setOccupationCode] = useState(initial?.occupationCode ?? '');
  const [hobbyCodes, setHobbyCodes] = useState<string[]>(initial?.hobbyCodes ?? []);
  const [dailyGoal, setDailyGoal] = useState(initial?.dailyGoal ?? 1);
  const [error, setError] = useState('');
  const [saving, setSaving] = useState(false);

  const totalSteps = 7;

  function toggleHobby(code: string) {
    setHobbyCodes((prev) => {
      if (prev.includes(code)) return prev.filter((c) => c !== code);
      if (prev.length >= 3) return prev;
      return [...prev, code];
    });
  }

  function validateStep(): string | null {
    if (step === 1 && !firstName.trim()) return 'Please enter your first name.';
    if (step === 2) {
      if (!birthday) return 'Please enter your birthday.';
      if (!gender) return 'Please choose an option.';
    }
    if (step === 3 && !countryCode) return 'Please choose a country.';
    if (step === 4 && !occupationCode) return 'Pick the closest occupation.';
    if (step === 5 && hobbyCodes.length < 2) return 'Pick at least 2 hobbies.';
    return null;
  }

  async function next() {
    const err = validateStep();
    if (err) {
      setError(err);
      return;
    }
    setError('');
    if (step < totalSteps - 1) {
      setStep((s) => s + 1);
      return;
    }

    setSaving(true);
    try {
      const saved = await api.saveProfile({
        firstName: firstName.trim(),
        birthday,
        gender,
        countryCode,
        city: city.trim() || null,
        occupationCode,
        hobbyCodes,
        dailyGoal,
      });
      qc.setQueryData(['me'], (old: Record<string, unknown> | undefined) =>
        old ? { ...old, hasProfile: true, profile: saved } : old,
      );
      await qc.invalidateQueries({ queryKey: ['path'] });
      navigate('/', { replace: true });
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Could not save profile.');
    } finally {
      setSaving(false);
    }
  }

  return (
    <div className="max-w-lg mx-auto px-4 py-6">
      <div className="flex justify-center gap-1.5 mb-5">
        {Array.from({ length: totalSteps }).map((_, i) => (
          <span
            key={i}
            className={`h-2 rounded-full transition-all ${
              i === step ? 'w-6 bg-[#d64545]' : i < step ? 'w-2 bg-[#e9a5a5]' : 'w-2 bg-[#e7e1d8]'
            }`}
          />
        ))}
      </div>

      <div className="bg-white rounded-2xl shadow-sm border border-[#e7e1d8] p-6">
        {step === 0 && (
          <div className="text-center space-y-3 py-4">
            <div className="text-5xl">👋</div>
            <h2 className="text-2xl font-extrabold">Nǐ hǎo!</h2>
            <p className="text-[#4a4d52]">Before we start, a few quick questions about you.</p>
            <p className="text-sm text-[#6b6f76]">
              Everything you learn will be built around your own life — your name, where you&apos;re from, what you do,
              and what you love. No random sentences about elephants.
            </p>
          </div>
        )}

        {step === 1 && (
          <div className="space-y-4">
            <h2 className="text-2xl font-bold">What&apos;s your name?</h2>
            <p className="text-sm text-[#6b6f76]">You&apos;ll use this when introducing yourself in Mandarin.</p>
            <input
              type="text"
              value={firstName}
              onChange={(e) => setFirstName(e.target.value)}
              placeholder="e.g. Arvid"
              maxLength={30}
              autoFocus
              className="w-full px-3.5 py-3 rounded-xl border-2 border-[#e7e1d8] focus:border-blue-500 focus:outline-none"
            />
          </div>
        )}

        {step === 2 && (
          <div className="space-y-5">
            <div>
              <h2 className="text-2xl font-bold">A bit about you</h2>
              <p className="text-sm text-[#6b6f76]">Nice to meet you, {firstName}!</p>
            </div>
            <div>
              <label className="block font-semibold text-sm mb-1.5">Birthday</label>
              <input
                type="date"
                value={birthday}
                onChange={(e) => setBirthday(e.target.value)}
                min="1900-01-01"
                max={new Date().toISOString().slice(0, 10)}
                className="w-full px-3.5 py-3 rounded-xl border-2 border-[#e7e1d8] focus:border-blue-500 focus:outline-none"
              />
              <p className="text-xs text-[#6b6f76] mt-1">Used later in Numbers to say your age and birthday.</p>
            </div>
            <div>
              <span className="block font-semibold text-sm mb-2">Gender</span>
              <div className="flex flex-wrap gap-2">
                {GENDERS.map((g) => (
                  <button
                    key={g.code}
                    type="button"
                    onClick={() => setGender(g.code)}
                    className={`px-4 py-2 rounded-full border-2 font-medium text-sm cursor-pointer transition ${
                      gender === g.code
                        ? 'border-blue-600 bg-blue-50 text-blue-700'
                        : 'border-[#e7e1d8] bg-white hover:border-[#cfc6b8]'
                    }`}
                  >
                    {g.label}
                  </button>
                ))}
              </div>
            </div>
          </div>
        )}

        {step === 3 && (
          <div className="space-y-5">
            <div>
              <h2 className="text-2xl font-bold">Where are you from?</h2>
              <p className="text-sm text-[#6b6f76]">You&apos;ll learn to say your nationality and where you live.</p>
            </div>
            <div>
              <label className="block font-semibold text-sm mb-1.5">Country</label>
              <select
                value={countryCode}
                onChange={(e) => setCountryCode(e.target.value)}
                className="w-full px-3.5 py-3 rounded-xl border-2 border-[#e7e1d8] focus:border-blue-500 focus:outline-none bg-white"
              >
                <option value="">Choose a country…</option>
                {options?.countries.map((c) => (
                  <option key={c.code} value={c.code}>{c.label}</option>
                ))}
              </select>
            </div>
            <div>
              <label className="block font-semibold text-sm mb-1.5">City you live in (optional)</label>
              <input
                type="text"
                value={city}
                onChange={(e) => setCity(e.target.value)}
                placeholder="e.g. Stockholm"
                maxLength={40}
                className="w-full px-3.5 py-3 rounded-xl border-2 border-[#e7e1d8] focus:border-blue-500 focus:outline-none"
              />
            </div>
          </div>
        )}

        {step === 4 && (
          <div className="space-y-4">
            <div>
              <h2 className="text-2xl font-bold">What do you do?</h2>
              <p className="text-sm text-[#6b6f76]">You&apos;ll learn the Mandarin word for your occupation.</p>
            </div>
            <div className="flex flex-wrap gap-2">
              {options?.occupations.map((o) => (
                <button
                  key={o.code}
                  type="button"
                  onClick={() => setOccupationCode(o.code)}
                  className={`px-4 py-2 rounded-full border-2 font-medium text-sm cursor-pointer transition ${
                    occupationCode === o.code
                      ? 'border-blue-600 bg-blue-50 text-blue-700'
                      : 'border-[#e7e1d8] bg-white hover:border-[#cfc6b8]'
                  }`}
                >
                  {o.label}
                </button>
              ))}
            </div>
          </div>
        )}

        {step === 5 && (
          <div className="space-y-4">
            <div>
              <h2 className="text-2xl font-bold">What do you like to do?</h2>
              <p className="text-sm text-[#6b6f76]">Pick 2 or 3 hobbies ({hobbyCodes.length} of 3 selected).</p>
            </div>
            <div className="flex flex-wrap gap-2">
              {options?.hobbies.map((h) => {
                const active = hobbyCodes.includes(h.code);
                return (
                  <button
                    key={h.code}
                    type="button"
                    onClick={() => toggleHobby(h.code)}
                    className={`px-3.5 py-2 rounded-full border-2 font-medium text-sm cursor-pointer transition ${
                      active
                        ? 'border-blue-600 bg-blue-50 text-blue-700'
                        : 'border-[#e7e1d8] bg-white hover:border-[#cfc6b8]'
                    }`}
                  >
                    {h.emoji} {h.label}
                  </button>
                );
              })}
            </div>
          </div>
        )}

        {step === 6 && (
          <div className="space-y-4">
            <div>
              <h2 className="text-2xl font-bold">Daily pace</h2>
              <p className="text-sm text-[#6b6f76]">Each day starts with a quick review of what you learned before.</p>
            </div>
            <div className="grid gap-2.5">
              {GOALS.map((g) => (
                <button
                  key={g.value}
                  type="button"
                  onClick={() => setDailyGoal(g.value)}
                  className={`p-3.5 rounded-xl border-2 font-semibold text-left cursor-pointer transition ${
                    dailyGoal === g.value
                      ? 'border-blue-600 bg-blue-50 text-blue-700'
                      : 'border-[#e7e1d8] bg-white hover:border-[#cfc6b8]'
                  }`}
                >
                  {g.label}
                </button>
              ))}
            </div>
          </div>
        )}

        {error && <p role="alert" className="text-sm font-semibold text-[#d64545] mt-4">{error}</p>}
      </div>

      <div className="flex gap-3 mt-4">
        {step > 0 && (
          <button
            type="button"
            onClick={() => { setError(''); setStep((s) => s - 1); }}
            className="px-5 py-3.5 rounded-xl border-2 border-[#e7e1d8] bg-white font-semibold hover:bg-neutral-50 cursor-pointer"
          >
            Back
          </button>
        )}
        <button
          type="button"
          disabled={saving}
          onClick={next}
          className="flex-1 py-3.5 rounded-xl bg-[#d64545] hover:bg-[#b83232] text-white font-bold shadow-[0_3px_0_#b83232] active:translate-y-0.5 disabled:opacity-50 cursor-pointer transition"
        >
          {saving ? 'Saving…' : step === 0 ? "Let's begin" : step === totalSteps - 1 ? 'Start learning' : 'Next'}
        </button>
      </div>
    </div>
  );
}
