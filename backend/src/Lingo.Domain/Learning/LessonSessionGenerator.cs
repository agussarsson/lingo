using Lingo.Domain.Curriculum;
using Lingo.Domain.Learner;

namespace Lingo.Domain.Learning;

public sealed record MatchPair(string Id, string Pinyin, string English, string Hanzi);
public sealed record WordTile(int Key, string Pinyin);

public sealed record DialogueTurnStep(
    string Speaker, // "partner" | "user"
    string? Cue,
    ResolvedSentence Sentence,
    IReadOnlyList<WordTile>? Tiles = null,
    IReadOnlyList<string>? ExpectedOrder = null);

public sealed record DialogueData(
    string Id,
    string PartnerName,
    string PartnerEmoji,
    string Title,
    IReadOnlyList<DialogueTurnStep> Turns);

public sealed record SessionStep(
    string Type,
    string Phase,
    bool Graded,
    string? SrsKey = null,
    string? Emoji = null,
    string? Title = null,
    string? Text = null,
    ResolvedItem? Item = null,
    ResolvedSentence? Sentence = null,
    IReadOnlyList<string>? Options = null,
    string? Answer = null,
    IReadOnlyDictionary<string, ResolvedItem>? OptionItems = null,
    IReadOnlyList<MatchPair>? Pairs = null,
    IReadOnlyList<WordTile>? Tiles = null,
    IReadOnlyList<string>? ExpectedOrder = null,
    DialogueData? Dialogue = null);

public sealed record LessonContent(
    IReadOnlyList<ResolvedItem> NewItems,
    IReadOnlyList<ResolvedItem> ReviewItems,
    IReadOnlyList<ResolvedSentence> Sentences);

/// <summary>
/// Domain service that builds personalized lesson steps (Learn → Practice → Test) and daily review exercises.
/// </summary>
public static class LessonSessionGenerator
{
    public static string WordKey(ResolvedItem item) => $"w:{item.Id}";
    public static string SentenceKey(ResolvedSentence sentence) => $"s:{sentence.Id}";

    public static LessonContent ResolveLessonContent(LessonDefinition lesson, LearnerProfile profile)
    {
        List<ResolvedItem> ResolveList(IReadOnlyList<string> refs) =>
            refs.Select(r => PersonalizationService.ResolveRef(r, profile))
                .Where(id => id is not null)
                .Select(id => PersonalizationService.GetItem(id!, profile))
                .Where(item => item is not null)
                .Cast<ResolvedItem>()
                .DistinctBy(i => i.Id)
                .ToList();

        var newItems = ResolveList(lesson.NewWords);
        var newIds = newItems.Select(i => i.Id).ToHashSet();
        var reviewItems = ResolveList(lesson.ReviewWords).Where(i => !newIds.Contains(i.Id)).ToList();
        var sentences = lesson.Sentences
            .Select(s => PersonalizationService.ResolveSentence(s, profile))
            .Where(s => s is not null)
            .Cast<ResolvedSentence>()
            .ToList();

        return new LessonContent(newItems, reviewItems, sentences);
    }

    public static List<string> SrsKeysForLesson(LessonDefinition lesson, LearnerProfile profile)
    {
        var content = ResolveLessonContent(lesson, profile);
        return content.NewItems.Where(i => !i.NoQuiz).Select(WordKey)
            .Concat(content.Sentences.Select(SentenceKey))
            .ToList();
    }

    public static List<ResolvedItem> KnownPool(int upToIndex, LearnerProfile profile)
    {
        var ids = new HashSet<string>();
        for (var i = 0; i <= upToIndex && i < CurriculumCatalog.Lessons.Count; i++)
        {
            var l = CurriculumCatalog.Lessons[i];
            foreach (var r in l.NewWords.Concat(l.ReviewWords))
            {
                var id = PersonalizationService.ResolveRef(r, profile);
                if (id is not null) ids.Add(id);
            }
        }
        return ids.Select(id => PersonalizationService.GetItem(id, profile))
            .Where(i => i is not null && !i.NoQuiz)
            .Cast<ResolvedItem>()
            .ToList();
    }

    public static List<SessionStep> BuildLessonSteps(
        int lessonIndex,
        LearnerProfile profile,
        bool testOnly = false,
        IReadOnlyList<string>? dueWeakWordKeys = null,
        IReadOnlyList<string>? refreshWordKeys = null,
        Random? rng = null,
        int part = 1)
    {
        rng ??= Random.Shared;
        var lesson = CurriculumCatalog.Lessons[lessonIndex];
        part = Math.Clamp(part, 1, lesson.TotalParts);
        var (newItems, reviewItems, sentences) = ResolveLessonContent(lesson, profile);
        var pool = KnownPool(lessonIndex, profile);
        var quizNew = newItems.Where(i => !i.NoQuiz).ToList();

        var steps = new List<SessionStep>();
        void Add(SessionStep? step) { if (step is not null) steps.Add(step); }

        // Optional warmup: due weak words + 1–2 older completed words for memory refresh
        if (!testOnly)
        {
            var newIds = newItems.Select(i => i.Id).ToHashSet();
            var lessonIds = newIds.Concat(reviewItems.Select(i => i.Id)).ToHashSet();
            var weakItems = (dueWeakWordKeys ?? [])
                .Where(k => k.StartsWith("w:", StringComparison.Ordinal))
                .Select(k => PersonalizationService.GetItem(k[2..], profile))
                .Where(i => i is not null && !i.NoQuiz && !newIds.Contains(i.Id))
                .Cast<ResolvedItem>()
                .DistinctBy(i => i.Id)
                .Take(3)
                .ToList();

            var weakIds = weakItems.Select(i => i.Id).ToHashSet();
            var refreshItems = (refreshWordKeys ?? [])
                .Where(k => k.StartsWith("w:", StringComparison.Ordinal))
                .Select(k => PersonalizationService.GetItem(k[2..], profile))
                .Where(i => i is not null && !i.NoQuiz && !lessonIds.Contains(i.Id) && !weakIds.Contains(i.Id))
                .Cast<ResolvedItem>()
                .DistinctBy(i => i.Id)
                .Take(weakItems.Count > 0 ? 1 : 2)
                .ToList();

            var warmupItems = weakItems.Concat(refreshItems).ToList();
            if (warmupItems.Count > 0)
            {
                var warmupTitle = weakItems.Count > 0 ? "Warmup" : "Memory refresh";
                var warmupText = weakItems.Count > 0
                    ? $"Quick refresh on {warmupItems.Count} earlier word{(warmupItems.Count > 1 ? "s" : "")}."
                    : $"Keep {warmupItems.Count} earlier word{(warmupItems.Count > 1 ? "s" : "")} fresh before today's lesson.";
                Add(Intro("warmup", weakItems.Count > 0 ? "🎯" : "🔁", warmupTitle, warmupText));
                foreach (var w in warmupItems)
                {
                    Add(rng.Next(2) == 0
                        ? McMeaning("warmup", w, pool, profile, rng)
                        : McPinyin("warmup", w, pool, profile, rng));
                }
            }
        }

        // Part 2 (Drill) and Mastery Part (Part 3 on 3-part pods, Part 2 on 2-part pods):
        // skip the new-word intro wall and focus heavily on sentence repetition, Pinyin -> English & typed pinyin!
        if (part >= 2)
        {
            var isMastery = part >= lesson.TotalParts;
            var topicWords = Shuffle(
                newItems.Concat(reviewItems).Where(i => !i.NoQuiz).DistinctBy(i => i.Id).ToList(),
                rng);
            var sentenceDistractors = sentences.Count >= 3
                ? sentences
                : KnownSentencesPool(lessonIndex, profile);
            var shortSentences = Shuffle(sentences.Where(s => s.Words.Count is >= 2 and <= 5).ToList(), rng);
            var testPoolPart = new List<SessionStep>();

            if (!testOnly)
            {
                if (isMastery)
                {
                    Add(Intro("practice", "🔥", $"Part {part} of {lesson.TotalParts} · Mastery",
                        "Active recall: type pinyin, translate Mandarin to English, and nail the sentences."));

                    // Heavy active recall on topic words: typed pinyin + Pinyin->English + listening
                    foreach (var w in topicWords.Take(3))
                        Add(TypePinyin("practice", w));
                    foreach (var w in Shuffle(topicWords, rng).Take(2))
                        Add(McMeaning("practice", w, pool, profile, rng));
                    if (topicWords.Count > 0)
                        Add(ListenMeaning("practice", topicWords[rng.Next(topicWords.Count)], pool, profile, rng));

                    // Sentences: typed pinyin on up to 2 short sentences + build + Pinyin->English
                    var typedIds = shortSentences.Take(2).Select(s => s.Id).ToHashSet();
                    foreach (var s in shortSentences.Take(2))
                        Add(TypePinyinSentence("practice", s));
                    foreach (var s in Shuffle(sentences.Where(s => !typedIds.Contains(s.Id)), rng).Take(3))
                        Add(BuildSentence("practice", s, pool, rng));
                    foreach (var s in Shuffle(sentences, rng).Take(3))
                        Add(McSentence("practice", s, sentenceDistractors.Where(o => o.Id != s.Id).ToList(), rng));

                    if (lesson.Dialogues is { Count: > 0 })
                    {
                        foreach (var d in lesson.Dialogues)
                            Add(BuildDialogue("practice", d, pool, profile, rng));
                    }
                }
                else
                {
                    Add(Intro("practice", "⚡", $"Part {part} of {lesson.TotalParts} · Drill",
                        "Translate Mandarin to English, type pinyin, and drill the sentences."));

                    foreach (var w in topicWords.Take(3))
                        Add(McMeaning("practice", w, pool, profile, rng));
                    foreach (var w in Shuffle(topicWords, rng).Take(2))
                        Add(TypePinyin("practice", w));
                    if (topicWords.Count > 0)
                        Add(ListenMeaning("practice", topicWords[0], pool, profile, rng));

                    foreach (var s in Shuffle(sentences, rng).Take(4))
                        Add(BuildSentence("practice", s, pool, rng));
                    foreach (var s in Shuffle(sentences, rng).Take(3))
                        Add(McSentence("practice", s, sentenceDistractors.Where(o => o.Id != s.Id).ToList(), rng));
                    if (shortSentences.Count > 0)
                        Add(TypePinyinSentence("practice", shortSentences[0]));
                }
            }

            // Focused test for Part 2 & Mastery Part: typed pinyin + Pinyin->English + sentence recall
            var testWords = Shuffle(topicWords, rng);
            if (isMastery)
            {
                foreach (var w in testWords.Take(2))
                    testPoolPart.Add(TypePinyin("test", w));
                if (shortSentences.Count > 0)
                    testPoolPart.Add(TypePinyinSentence("test", shortSentences[0]));
                if (testWords.Count > 2)
                    testPoolPart.Add(McMeaning("test", testWords[2], pool, profile, rng));
                foreach (var s in Shuffle(sentences, rng).Take(2))
                {
                    var mc = McSentence("test", s, sentenceDistractors.Where(o => o.Id != s.Id).ToList(), rng);
                    testPoolPart.Add(mc ?? BuildSentence("test", s, pool, rng));
                }
            }
            else
            {
                foreach (var w in testWords.Take(2))
                    testPoolPart.Add(McMeaning("test", w, pool, profile, rng));
                if (testWords.Count > 2)
                    testPoolPart.Add(TypePinyin("test", testWords[2]));
                foreach (var s in Shuffle(sentences, rng).Take(2))
                    testPoolPart.Add(BuildSentence("test", s, pool, rng));
                var mcTarget = Shuffle(sentences, rng).FirstOrDefault();
                if (mcTarget is not null)
                {
                    var mc = McSentence("test", mcTarget, sentenceDistractors.Where(o => o.Id != mcTarget.Id).ToList(), rng);
                    if (mc is not null) testPoolPart.Add(mc);
                }
            }

            var partTestSteps = Shuffle(testPoolPart, rng);
            if (partTestSteps.Count > 0)
            {
                Add(Intro("test", "📝", isMastery ? "Mastery test" : $"Part {part} test",
                    $"Score at least {(int)(LearnerProgress.PassThreshold * 100)}% to pass. No second chances in the test — take your time!"));
                steps.AddRange(partTestSteps);
            }

            return steps;
        }

        if (!testOnly && newItems.Count > 0)
        {
            Add(Intro("learn", "🧱", "New words", $"{newItems.Count} new building block{(newItems.Count > 1 ? "s" : "")} for this lesson."));
            foreach (var group in newItems.Chunk(3))
            {
                foreach (var item in group)
                    Add(new SessionStep("learnWord", "learn", false, Item: item));
                foreach (var item in group.Where(i => !i.NoQuiz))
                    Add(McMeaning("learn", item, pool, profile, rng));
            }
        }

        var testPool = new List<SessionStep>();
        if (lesson.Kind == LessonKind.Words)
        {
            if (!testOnly)
            {
                Add(Intro("practice", "💪", "Practice", "Match, listen for tones and recall the words."));
                Add(MatchPairs("practice", Shuffle(quizNew, rng)));
                foreach (var item in Shuffle(quizNew, rng))
                    Add(ToneQuiz("practice", item, rng));
                var recallOrder = Shuffle(quizNew, rng);
                for (var ri = 0; ri < recallOrder.Count; ri++)
                {
                    var item = recallOrder[ri];
                    // Mix in 1 listening-only check and (from lesson 2+) 1 tone-optional typed pinyin check
                    if (ri == 0)
                        Add(ListenMeaning("practice", item, pool, profile, rng));
                    else if (ri == 1 && lessonIndex >= 1)
                        Add(TypePinyin("practice", item));
                    else
                        Add(McPinyin("practice", item, pool, profile, rng));
                }
                if (lesson.Tips is { Count: > 0 })
                {
                    foreach (var tip in lesson.Tips)
                        Add(new SessionStep("tip", "practice", false, Title: tip.Title, Text: tip.Body, Answer: tip.Example));
                }
                foreach (var s in sentences)
                {
                    Add(new SessionStep("learnSentence", "practice", false, Sentence: s));
                    Add(BuildSentence("practice", s, pool, rng));
                }
            }

            for (var wi = 0; wi < quizNew.Count; wi++)
            {
                var item = quizNew[wi];
                testPool.Add(McPinyin("test", item, pool, profile, rng));
                // Mix Pinyin → English (mcMeaning) and Tone recognition so every Words test checks both directions
                testPool.Add(wi % 2 == 0
                    ? McMeaning("test", item, pool, profile, rng)
                    : (ToneQuiz("test", item, rng) ?? McMeaning("test", item, pool, profile, rng)));
            }
            foreach (var s in sentences)
                testPool.Add(BuildSentence("test", s, pool, rng));
        }
        else if (lesson.Kind == LessonKind.Practice)
        {
            var quizRev = Shuffle(reviewItems.Where(i => !i.NoQuiz).ToList(), rng);
            if (!testOnly)
            {
                Add(Intro("practice", "⚡", "Quick recall & sentences",
                    "Warm up the words, then dive into fresh sentences."));
                Add(MatchPairs("practice", Shuffle(reviewItems, rng)));
                if (quizRev.Count > 0)
                    Add(ListenMeaning("practice", quizRev[0], pool, profile, rng));
                if (quizRev.Count > 1 && lessonIndex >= 1)
                    Add(TypePinyin("practice", quizRev[1]));
                if (quizRev.Count > 2)
                    Add(McPinyin("practice", quizRev[2], pool, profile, rng));

                if (lesson.Tips is { Count: > 0 })
                {
                    foreach (var tip in lesson.Tips)
                        Add(new SessionStep("tip", "practice", false, Title: tip.Title, Text: tip.Body, Answer: tip.Example));
                }
                foreach (var s in sentences)
                {
                    Add(new SessionStep("learnSentence", "practice", false, Sentence: s));
                    Add(BuildSentence("practice", s, pool, rng));
                }
                foreach (var s in Shuffle(sentences, rng).Take(2))
                    Add(McSentence("practice", s, sentences.Where(o => o.Id != s.Id).ToList(), rng));
                if (lesson.Dialogues is { Count: > 0 })
                {
                    foreach (var d in lesson.Dialogues)
                        Add(BuildDialogue("practice", d, pool, profile, rng));
                }
            }

            // Brisk 4–5 question test: build up to 3 sentences + 1 sentence recognition + 1 word recall
            foreach (var s in Shuffle(sentences, rng).Take(3))
                testPool.Add(BuildSentence("test", s, pool, rng));
            var testSent = Shuffle(sentences, rng).FirstOrDefault();
            if (testSent is not null)
            {
                var ex = McSentence("test", testSent, sentences.Where(o => o.Id != testSent.Id).ToList(), rng);
                if (ex is not null) testPool.Add(ex);
            }
            if (quizRev.Count > 0)
                testPool.Add(McPinyin("test", quizRev[0], pool, profile, rng));
        }
        else
        {
            if (!testOnly)
            {
                Add(Intro("practice", "🧩", lesson.Kind == LessonKind.Review ? "Put it all together" : "Phrases",
                    "See each phrase, then build it yourself from the word tiles."));
                Add(MatchPairs("practice", Shuffle(reviewItems, rng)));
                if (lesson.Tips is { Count: > 0 })
                {
                    foreach (var tip in lesson.Tips)
                        Add(new SessionStep("tip", "practice", false, Title: tip.Title, Text: tip.Body, Answer: tip.Example));
                }
                foreach (var s in sentences)
                {
                    Add(new SessionStep("learnSentence", "practice", false, Sentence: s));
                    Add(BuildSentence("practice", s, pool, rng));
                }
                foreach (var s in Shuffle(sentences, rng))
                    Add(McSentence("practice", s, sentences.Where(o => o.Id != s.Id).ToList(), rng));
                // Mix in 1 listening-only & 1 typed pinyin recall on review words
                var quizRev = Shuffle(reviewItems.Where(i => !i.NoQuiz).ToList(), rng);
                if (quizRev.Count > 0)
                    Add(ListenMeaning("practice", quizRev[0], pool, profile, rng));
                if (quizRev.Count > 1 && lessonIndex >= 1)
                    Add(TypePinyin("practice", quizRev[1]));
                if (lesson.Dialogues is { Count: > 0 })
                {
                    foreach (var d in lesson.Dialogues)
                        Add(BuildDialogue("practice", d, pool, profile, rng));
                }
            }

            foreach (var s in sentences)
                testPool.Add(BuildSentence("test", s, pool, rng));
            foreach (var item in quizNew)
                testPool.Add(McPinyin("test", item, pool, profile, rng));
            foreach (var s in Shuffle(sentences, rng).Take(2))
            {
                var ex = McSentence("test", s, sentences.Where(o => o.Id != s.Id).ToList(), rng);
                if (ex is not null) testPool.Add(ex);
            }
        }

        var testSteps = Shuffle(testPool, rng);
        if (testSteps.Count > 0)
        {
            Add(Intro("test", "📝", lesson.Kind == LessonKind.Review ? "Block test" : "Lesson test",
                $"Score at least {(int)(LearnerProgress.PassThreshold * 100)}% to pass. No second chances in the test — take your time!"));
            steps.AddRange(testSteps);
        }

        return steps;
    }

    public static List<SessionStep> BuildDailyReviewSteps(
        LearnerProfile profile,
        LearnerProgress progress,
        DateOnly today,
        int maxSteps = 12,
        Random? rng = null)
    {
        rng ??= Random.Shared;
        var lastCompleted = -1;
        for (var i = 0; i < CurriculumCatalog.Lessons.Count; i++)
        {
            if (progress.PartsCompletedFor(CurriculumCatalog.Lessons[i].Id) > 0)
                lastCompleted = i;
        }
        var pool = KnownPool(Math.Max(lastCompleted, 0), profile);
        var steps = new List<SessionStep>();

        foreach (var due in progress.DueReviewItems(today))
        {
            if (steps.Count >= maxSteps) break;
            SessionStep? step = null;

            if (due.ItemKey.StartsWith("w:", StringComparison.Ordinal))
            {
                var item = PersonalizationService.GetItem(due.ItemKey[2..], profile);
                if (item is null || item.NoQuiz) continue;
                var choice = rng.Next(3);
                step = choice switch
                {
                    0 => McMeaning("review", item, pool, profile, rng),
                    1 => McPinyin("review", item, pool, profile, rng),
                    _ => ToneQuiz("review", item, rng) ?? McPinyin("review", item, pool, profile, rng),
                };
            }
            else if (due.ItemKey.StartsWith("s:", StringComparison.Ordinal))
            {
                var tpl = CurriculumCatalog.FindSentence(due.ItemKey[2..]);
                var sentence = tpl is not null ? PersonalizationService.ResolveSentence(tpl, profile) : null;
                if (sentence is not null)
                    step = BuildSentence("review", sentence, pool, rng);
            }

            if (step is not null) steps.Add(step);
        }

        return Shuffle(steps, rng);
    }

    private static SessionStep Intro(string phase, string emoji, string title, string text) =>
        new("intro", phase, false, Emoji: emoji, Title: title, Text: text);

    private static List<ResolvedItem> PickDistractors(
        ResolvedItem item,
        IReadOnlyList<ResolvedItem> pool,
        int count,
        Func<ResolvedItem, string> keySelector,
        LearnerProfile profile,
        Random rng)
    {
        var seen = new HashSet<string> { keySelector(item) };
        var candidates = PersonalizationService.AlternativesFor(item, profile, 2, rng)
            .Concat(Shuffle(pool, rng))
            .Concat(Shuffle(PersonalizationService.AllCoreItems(profile), rng));

        var result = new List<ResolvedItem>(count);
        foreach (var c in candidates)
        {
            if (c.NoQuiz || c.Id == item.Id) continue;
            var k = keySelector(c);
            if (!seen.Add(k)) continue;
            result.Add(c);
            if (result.Count == count) break;
        }
        return result;
    }

    private static SessionStep McMeaning(string phase, ResolvedItem item, IReadOnlyList<ResolvedItem> pool, LearnerProfile profile, Random rng)
    {
        var d = PickDistractors(item, pool, 3, x => x.English, profile, rng);
        var all = new[] { item }.Concat(d).ToList();
        var optionItems = all.ToDictionary(x => x.English, x => x);
        var options = Shuffle(all.Select(x => x.English), rng);
        return new("mcMeaning", phase, true, SrsKey: WordKey(item), Item: item, Options: options, Answer: item.English, OptionItems: optionItems);
    }

    private static SessionStep McPinyin(string phase, ResolvedItem item, IReadOnlyList<ResolvedItem> pool, LearnerProfile profile, Random rng)
    {
        var d = PickDistractors(item, pool, 3, x => x.Pinyin, profile, rng);
        var all = new[] { item }.Concat(d).ToList();
        var optionItems = all.ToDictionary(x => x.Pinyin, x => x);
        var options = Shuffle(all.Select(x => x.Pinyin), rng);
        return new("mcPinyin", phase, true, SrsKey: WordKey(item), Item: item, Options: options, Answer: item.Pinyin, OptionItems: optionItems);
    }

    private static SessionStep ListenMeaning(string phase, ResolvedItem item, IReadOnlyList<ResolvedItem> pool, LearnerProfile profile, Random rng)
    {
        var d = PickDistractors(item, pool, 3, x => x.English, profile, rng);
        var all = new[] { item }.Concat(d).ToList();
        var optionItems = all.ToDictionary(x => x.English, x => x);
        var options = Shuffle(all.Select(x => x.English), rng);
        return new("listenMeaning", phase, true, SrsKey: WordKey(item), Item: item, Options: options, Answer: item.English, OptionItems: optionItems);
    }

    private static SessionStep TypePinyin(string phase, ResolvedItem item) =>
        new("typePinyin", phase, true, SrsKey: WordKey(item), Item: item, Answer: item.Pinyin);

    private static SessionStep? ToneQuiz(string phase, ResolvedItem item, Random rng)
    {
        var variants = PinyinHelper.GenerateToneVariants(item.Pinyin, 3, rng);
        if (variants.Count < 2) return null;
        var options = Shuffle([item.Pinyin, .. variants], rng);
        return new("tone", phase, true, SrsKey: WordKey(item), Item: item, Options: options, Answer: item.Pinyin);
    }

    private static SessionStep? MatchPairs(string phase, IReadOnlyList<ResolvedItem> items)
    {
        var pairs = items.Where(i => !i.NoQuiz)
            .DistinctBy(i => i.English)
            .DistinctBy(i => i.Pinyin)
            .Take(5)
            .Select(i => new MatchPair(i.Id, i.Pinyin, i.English, i.Hanzi))
            .ToList();
        return pairs.Count >= 3 ? new("match", phase, false, Pairs: pairs) : null;
    }

    private static SessionStep BuildSentence(string phase, ResolvedSentence sentence, IReadOnlyList<ResolvedItem> pool, Random rng)
    {
        var expected = sentence.Words.Select(w => w.Pinyin).ToList();
        var used = expected.ToHashSet();
        var extraCount = expected.Count >= 4 ? 2 : 1;
        var extras = Shuffle(pool.Where(i => !used.Contains(i.Pinyin)).ToList(), rng)
            .Take(extraCount)
            .Select(i => i.Pinyin);
        var tiles = Shuffle(expected.Concat(extras).ToList(), rng)
            .Select((p, idx) => new WordTile(idx, p))
            .ToList();
        return new("build", phase, true, SrsKey: SentenceKey(sentence), Sentence: sentence, Tiles: tiles, ExpectedOrder: expected);
    }

    private static SessionStep? BuildDialogue(
        string phase,
        DialogueTemplate template,
        IReadOnlyList<ResolvedItem> pool,
        LearnerProfile profile,
        Random rng)
    {
        var turns = new List<DialogueTurnStep>();
        foreach (var t in template.Turns)
        {
            var resolved = PersonalizationService.ResolveSentence(t.Sentence, profile);
            if (resolved is null) return null;
            if (t.Speaker == "user")
            {
                var expected = resolved.Words.Select(w => w.Pinyin).ToList();
                var used = expected.ToHashSet();
                var extras = Shuffle(pool.Where(i => !used.Contains(i.Pinyin)).ToList(), rng)
                    .Take(2)
                    .Select(i => i.Pinyin);
                var tiles = Shuffle(expected.Concat(extras).ToList(), rng)
                    .Select((p, idx) => new WordTile(idx, p))
                    .ToList();
                var cue = PersonalizationService.FillTemplate(t.CueTemplate, profile);
                turns.Add(new("user", cue, resolved, tiles, expected));
            }
            else
            {
                turns.Add(new("partner", null, resolved));
            }
        }

        return new("dialogue", phase, false,
            Dialogue: new DialogueData(template.Id, template.PartnerName, template.PartnerEmoji, template.Title, turns));
    }

    private static List<ResolvedSentence> KnownSentencesPool(int upToIndex, LearnerProfile profile)
    {
        var list = new List<ResolvedSentence>();
        var seen = new HashSet<string>();
        for (var i = 0; i <= upToIndex && i < CurriculumCatalog.Lessons.Count; i++)
        {
            foreach (var tpl in CurriculumCatalog.Lessons[i].Sentences)
            {
                var resolved = PersonalizationService.ResolveSentence(tpl, profile);
                if (resolved is not null && seen.Add(resolved.English))
                    list.Add(resolved);
            }
        }
        return list;
    }

    private static SessionStep TypePinyinSentence(string phase, ResolvedSentence sentence) =>
        new("typePinyinSentence", phase, true, SrsKey: SentenceKey(sentence), Sentence: sentence, Answer: sentence.Text);

    private static SessionStep? McSentence(string phase, ResolvedSentence sentence, IReadOnlyList<ResolvedSentence> others, Random rng)
    {
        var d = Shuffle(others.Where(o => o.English != sentence.English).ToList(), rng)
            .DistinctBy(o => o.English)
            .Take(3)
            .ToList();
        if (d.Count < 2) return null;
        var options = Shuffle([sentence.English, .. d.Select(o => o.English)], rng);
        return new("mcSentence", phase, true, SrsKey: SentenceKey(sentence), Sentence: sentence, Options: options, Answer: sentence.English);
    }

    private static List<T> Shuffle<T>(IEnumerable<T> source, Random rng)
    {
        var list = source.ToList();
        for (var i = list.Count - 1; i > 0; i--)
        {
            var j = rng.Next(i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
        return list;
    }
}
