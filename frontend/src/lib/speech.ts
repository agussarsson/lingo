let cachedVoice: SpeechSynthesisVoice | null = null;

function pickVoice(): SpeechSynthesisVoice | null {
  if (!('speechSynthesis' in window)) return null;
  const voices = window.speechSynthesis.getVoices();
  cachedVoice =
    voices.find((v) => /^zh[-_]CN/i.test(v.lang)) ||
    voices.find((v) => /^zh/i.test(v.lang) && !/HK|yue/i.test(v.lang)) ||
    voices.find((v) => /^zh/i.test(v.lang)) ||
    null;
  return cachedVoice;
}

export function initSpeech() {
  if (!('speechSynthesis' in window)) return;
  pickVoice();
  window.speechSynthesis.addEventListener('voiceschanged', pickVoice);
}

export function playAudio(hanziText: string) {
  if (!('speechSynthesis' in window)) return;
  if (!cachedVoice) pickVoice();
  window.speechSynthesis.cancel();
  const u = new SpeechSynthesisUtterance(hanziText);
  u.lang = 'zh-CN';
  if (cachedVoice) u.voice = cachedVoice;
  u.rate = 0.8;
  window.speechSynthesis.speak(u);
}

export function stopAudio() {
  if ('speechSynthesis' in window) window.speechSynthesis.cancel();
}
