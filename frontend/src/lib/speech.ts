let cachedVoice: SpeechSynthesisVoice | null = null;
// Keep a strong reference to prevent iOS Safari from garbage-collecting the active utterance.
let activeUtterance: SpeechSynthesisUtterance | null = null;

function isIOS(): boolean {
  if (typeof navigator === 'undefined') return false;
  return (
    /iPad|iPhone|iPod/.test(navigator.userAgent) ||
    (navigator.platform === 'MacIntel' && navigator.maxTouchPoints > 1)
  );
}

function pickVoice(): SpeechSynthesisVoice | null {
  if (typeof window === 'undefined' || !('speechSynthesis' in window)) return null;
  const voices = window.speechSynthesis.getVoices();
  if (!voices.length) return null;
  cachedVoice =
    voices.find((v) => /^zh[-_]CN/i.test(v.lang)) ||
    voices.find((v) => /^zh/i.test(v.lang) && !/HK|yue/i.test(v.lang)) ||
    voices.find((v) => /^zh/i.test(v.lang)) ||
    null;
  return cachedVoice;
}

export function initSpeech() {
  if (typeof window === 'undefined' || !('speechSynthesis' in window)) return;
  pickVoice();
  window.speechSynthesis.addEventListener?.('voiceschanged', pickVoice);
}

/**
 * Plays Mandarin TTS for the given hanzi string.
 * Pass `fromUserGesture = false` for automatic card-load playback so iOS Safari
 * (which blocks non-gesture speech and can wedge its queue) skips auto-play safely.
 */
export function playAudio(hanziText: string, fromUserGesture = true) {
  if (typeof window === 'undefined' || !('speechSynthesis' in window) || !hanziText) return;
  if (!fromUserGesture && isIOS()) return;

  const synth = window.speechSynthesis;
  if (!cachedVoice) pickVoice();

  if (synth.paused) {
    synth.resume();
  }

  const speakNow = () => {
    const u = new SpeechSynthesisUtterance(hanziText);
    u.lang = 'zh-CN';
    if (cachedVoice) u.voice = cachedVoice;
    u.rate = 0.82;
    u.onend = () => {
      if (activeUtterance === u) activeUtterance = null;
    };
    u.onerror = () => {
      if (activeUtterance === u) activeUtterance = null;
    };
    activeUtterance = u;
    synth.speak(u);
  };

  // On iOS Safari, calling cancel() unconditionally right before speak() can swallow the new utterance.
  // Only cancel when actually speaking/pending, then yield a micro-tick before speaking.
  if (synth.speaking || synth.pending) {
    synth.cancel();
    if (isIOS()) {
      window.setTimeout(speakNow, 60);
      return;
    }
  }

  speakNow();
}

export function stopAudio() {
  if (typeof window === 'undefined' || !('speechSynthesis' in window)) return;
  activeUtterance = null;
  if (window.speechSynthesis.speaking || window.speechSynthesis.pending) {
    window.speechSynthesis.cancel();
  }
}
