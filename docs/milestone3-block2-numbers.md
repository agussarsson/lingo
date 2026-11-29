# Milestone 3 — Block 1 Cumulative Callbacks & Block 2 (Numbers)

## Goals
1. **Natural cumulative building blocks in Block 1**: Weave earlier greetings/facts into later Block 1 phrase lessons where real speakers naturally combine them (`b1-l2`, `b1-l6`, `b1-l8`, `b1-l10`).
2. **Dynamic Chinese number conversion (`ChineseNumberConverter`)**: Pure domain service converting any integer `0–99` into tone-marked pinyin + hidden hanzi (for accurate `zh-CN` TTS), powering personal slots:
   - `{age}` — learner's exact age (computed from `Birthday`)
   - `{birthMonth}` — learner's birth month (e.g. `sì yuè` / April)
   - `{birthDay}` — learner's birth day (e.g. `shí'èr hào` / the 12th)
   - `{birthday}` — full birthday (e.g. `sì yuè shí'èr hào` / April 12)
3. **Block 2 — Numbers (7 lessons)**:
   - `b2-l1` (Words): Numbers 1–5 (`yī, èr, sān, sì, wǔ`)
   - `b2-l2` (Words): Numbers 6–10 (`liù, qī, bā, jiǔ, shí`)
   - `b2-l3` (Phrases): Counting & your age (`shíyī`, `èrshí`, `{age}`)
   - `b2-l4` (Words): Talking about age (`duō`, `dà`, `suì`, `jīnnián`)
   - `b2-l5` (Phrases): How old are you? (combines with Block 1: *"Hi! I'm {name}, I'm {age} years old."*)
   - `b2-l6` (Words): Months & birthdays (`yuè`, `hào`, `shēngrì`, `jīntiān`, `{birthMonth}`, `{birthDay}`)
   - `b2-l7` (Review): Your age & birthday! (combines Block 1 + Block 2 together)
