import type { AudioLang } from '../types';

const cachedVoices: Partial<Record<AudioLang, SpeechSynthesisVoice | null>> = {};
// Keep a strong reference to prevent iOS Safari from garbage-collecting the active utterance.
let activeUtterance: SpeechSynthesisUtterance | null = null;
let audioCtx: AudioContext | null = null;

function isIOS(): boolean {
  if (typeof navigator === 'undefined') return false;
  return (
    /iPad|iPhone|iPod/.test(navigator.userAgent) ||
    (navigator.platform === 'MacIntel' && navigator.maxTouchPoints > 1)
  );
}

/**
 * Plays a 1-sample silent buffer via Web Audio API inside a user gesture so iOS
 * wakes its AVAudioSession immediately and doesn't swallow the start of TTS words.
 */
function warmAudioSession() {
  if (typeof window === 'undefined') return;
  try {
    const Ctx = window.AudioContext || (window as unknown as { webkitAudioContext?: typeof AudioContext }).webkitAudioContext;
    if (!Ctx) return;
    if (!audioCtx) audioCtx = new Ctx();
    if (audioCtx.state === 'suspended') {
      void audioCtx.resume();
    }
    const buf = audioCtx.createBuffer(1, 1, 22050);
    const src = audioCtx.createBufferSource();
    src.buffer = buf;
    src.connect(audioCtx.destination);
    src.start(0);
  } catch {
    // Best-effort wake-up; never block TTS
  }
}

function pickVoice(lang: AudioLang = 'zh-CN'): SpeechSynthesisVoice | null {
  if (typeof window === 'undefined' || !('speechSynthesis' in window)) return null;
  const voices = window.speechSynthesis.getVoices();
  if (!voices.length) return null;
  if (lang === 'fr-FR') {
    cachedVoices['fr-FR'] =
      voices.find((v) => /^fr[-_]FR/i.test(v.lang)) ||
      voices.find((v) => /^fr/i.test(v.lang)) ||
      null;
    return cachedVoices['fr-FR'] ?? null;
  }
  cachedVoices['zh-CN'] =
    voices.find((v) => /^zh[-_]CN/i.test(v.lang)) ||
    voices.find((v) => /^zh/i.test(v.lang) && !/HK|yue/i.test(v.lang)) ||
    voices.find((v) => /^zh/i.test(v.lang)) ||
    null;
  return cachedVoices['zh-CN'] ?? null;
}

export function initSpeech() {
  if (typeof window === 'undefined' || !('speechSynthesis' in window)) return;
  const refresh = () => {
    pickVoice('zh-CN');
    pickVoice('fr-FR');
  };
  refresh();
  window.speechSynthesis.addEventListener?.('voiceschanged', refresh);
}

/**
 * Plays TTS for the given target-language text (`zh-CN` Mandarin or `fr-FR` French).
 * Pass `fromUserGesture = false` for automatic card-load playback so iOS Safari
 * (which blocks non-gesture speech and can wedge its queue) skips auto-play safely.
 */
export function playAudio(text: string, fromUserGesture = true, lang: AudioLang = 'zh-CN') {
  if (typeof window === 'undefined' || !('speechSynthesis' in window) || !text) return;
  const ios = isIOS();
  if (!fromUserGesture && ios) return;

  const synth = window.speechSynthesis;
  const voice = cachedVoices[lang] ?? pickVoice(lang);

  if (fromUserGesture && ios) {
    warmAudioSession();
  }

  if (synth.paused) {
    synth.resume();
  }

  // Cancel any in-flight utterance synchronously so speak() stays inside the iOS user gesture.
  if (synth.speaking || synth.pending) {
    synth.cancel();
  }

  // On iOS, short Mandarin words can lose their leading consonant while the audio hardware ramps up;
  // a leading comma adds a brief silent lead-in without speaking extra text.
  const textToSpeak =
    ios && lang === 'zh-CN' && text.length <= 4
      ? `，${text}`
      : ios && lang === 'fr-FR' && text.length <= 6
      ? `, ${text}`
      : text;

  const u = new SpeechSynthesisUtterance(textToSpeak);
  u.lang = lang;
  if (voice) u.voice = voice;
  u.rate = lang === 'fr-FR' ? 0.92 : 0.82;
  u.onend = () => {
    if (activeUtterance === u) activeUtterance = null;
  };
  u.onerror = () => {
    if (activeUtterance === u) activeUtterance = null;
  };
  activeUtterance = u;
  synth.speak(u);
}

export function stopAudio() {
  if (typeof window === 'undefined' || !('speechSynthesis' in window)) return;
  activeUtterance = null;
  if (window.speechSynthesis.speaking || window.speechSynthesis.pending) {
    window.speechSynthesis.cancel();
  }
}
