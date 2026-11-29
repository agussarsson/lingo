const TONE_MAP: Record<string, number> = {
  ā: 1, á: 2, ǎ: 3, à: 4, Ā: 1, Á: 2, Ǎ: 3, À: 4,
  ē: 1, é: 2, ě: 3, è: 4, Ē: 1, É: 2, Ě: 3, È: 4,
  ī: 1, í: 2, ǐ: 3, ì: 4, Ī: 1, Í: 2, Ǐ: 3, Ì: 4,
  ō: 1, ó: 2, ǒ: 3, ò: 4, Ō: 1, Ó: 2, Ǒ: 3, Ò: 4,
  ū: 1, ú: 2, ǔ: 3, ù: 4, Ū: 1, Ú: 2, Ǔ: 3, Ù: 4,
  ǖ: 1, ǘ: 2, ǚ: 3, ǜ: 4, Ǖ: 1, Ǘ: 2, Ǚ: 3, Ǜ: 4,
};

export function getToneNumbers(pinyin: string): number[] {
  const tones: number[] = [];
  for (const ch of pinyin) {
    const t = TONE_MAP[ch];
    if (t) tones.push(t);
  }
  return tones;
}

export const TONE_LABELS = ['', '1st · high', '2nd · rising', '3rd · dip', '4th · falling'];

export const TONE_STYLES = [
  '',
  'bg-blue-500/15 text-blue-600 dark:text-blue-300',
  'bg-emerald-500/15 text-emerald-700 dark:text-emerald-300',
  'bg-amber-500/15 text-amber-800 dark:text-amber-300',
  'bg-rose-500/15 text-rose-700 dark:text-rose-300',
];
