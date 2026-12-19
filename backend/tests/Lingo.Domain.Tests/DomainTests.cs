using Lingo.Domain.Common;
using Lingo.Domain.Curriculum;
using Lingo.Domain.Knowledge;
using Lingo.Domain.Learner;
using Lingo.Domain.Learning;

namespace Lingo.Domain.Tests;

public sealed class DomainTests
{
    private static readonly DateOnly Today = new(2026, 11, 29);

    private static LearnerProfile SampleProfile(
        string country = "sweden",
        string? city = "Stockholm",
        string occupation = "programmer",
        string[]? hobbies = null) =>
        LearnerProfile.Create(
            Guid.NewGuid(),
            "Arvid",
            new DateOnly(1995, 4, 12),
            "male",
            country,
            city,
            occupation,
            hobbies ?? ["reading", "music", "hiking"],
            1,
            Today);

    [Fact]
    public void Profile_EnforcesInvariants()
    {
        var p = SampleProfile();
        Assert.Equal(31, p.AgeOn(Today));

        Assert.Throws<DomainException>(() =>
            LearnerProfile.Create(Guid.NewGuid(), "123", new DateOnly(1995, 1, 1), "male", "sweden", null, "student", ["reading", "music"], 1, Today));
        Assert.Throws<DomainException>(() =>
            LearnerProfile.Create(Guid.NewGuid(), "Arvid", new DateOnly(1995, 1, 1), "male", "sweden", null, "student", ["reading"], 1, Today));
        Assert.Throws<DomainException>(() =>
            LearnerProfile.Create(Guid.NewGuid(), "Arvid", new DateOnly(1995, 1, 1), "male", "mars", null, "student", ["reading", "music"], 1, Today));
        Assert.Throws<DomainException>(() =>
            LearnerProfile.Create(Guid.NewGuid(), "Arvid", new DateOnly(1995, 1, 1), "male", "sweden", null, "student", ["reading", "music"], 5, Today));
    }

    [Fact]
    public void EveryLessonResolves_ForAllCountriesOccupationsAndHobbies()
    {
        var profiles = new List<LearnerProfile>
        {
            SampleProfile(),
            SampleProfile(city: null, hobbies: ["coffee", "shopping"]),
        };
        profiles.AddRange(VocabLibrary.Countries.Keys.Select(c => SampleProfile(country: c)));
        profiles.AddRange(VocabLibrary.Occupations.Keys.Select(o => SampleProfile(occupation: o)));
        var hobbyKeys = VocabLibrary.Hobbies.Keys.ToList();
        for (var i = 0; i < hobbyKeys.Count; i++)
            profiles.Add(SampleProfile(hobbies: [hobbyKeys[i], hobbyKeys[(i + 1) % hobbyKeys.Count]]));

        foreach (var profile in profiles)
        {
            for (var i = 0; i < CurriculumCatalog.Lessons.Count; i++)
            {
                var lesson = CurriculumCatalog.Lessons[i];
                var content = LessonSessionGenerator.ResolveLessonContent(lesson, profile);
                Assert.Equal(lesson.Sentences.Count, content.Sentences.Count);
                foreach (var s in content.Sentences)
                {
                    Assert.DoesNotContain("{", s.English);
                    Assert.DoesNotContain("{", s.Literal ?? "");
                    Assert.True(s.Words.Count >= 2);
                }

                var steps = LessonSessionGenerator.BuildLessonSteps(i, profile, rng: new Random(42));
                Assert.Contains(steps, s => s.Phase == "test" && s.Graded);
                foreach (var step in steps)
                {
                    if (step.Type is "mcMeaning" or "mcPinyin" or "tone" or "mcSentence")
                    {
                        Assert.NotNull(step.Options);
                        Assert.Contains(step.Answer, step.Options!);
                        Assert.Equal(step.Options!.Count, step.Options.Distinct().Count());
                        Assert.True(step.Options.Count >= 3);
                    }
                    if (step.Type == "build")
                    {
                        var available = step.Tiles!.Select(t => t.Pinyin).ToList();
                        foreach (var expected in step.ExpectedOrder!)
                        {
                            var idx = available.IndexOf(expected);
                            Assert.True(idx >= 0, $"Tile '{expected}' missing in {lesson.Id}");
                            available.RemoveAt(idx);
                        }
                    }
                }
            }
        }
    }

    [Fact]
    public void SentencesNeverUseWordsBeforeTheyAreTaught()
    {
        var profile = SampleProfile();
        var known = new HashSet<string>();
        foreach (var lesson in CurriculumCatalog.Lessons)
        {
            var content = LessonSessionGenerator.ResolveLessonContent(lesson, profile);
            foreach (var item in content.NewItems.Concat(content.ReviewItems))
                known.Add(item.Id);

            foreach (var sentence in content.Sentences)
            {
                foreach (var w in sentence.Words)
                    Assert.True(known.Contains(w.Id!), $"{sentence.Id} uses '{w.Pinyin}' ({w.Id}) before it is taught");
            }
        }
    }

    [Fact]
    public void Personalization_HandlesToneSandhiArticlesAndFallbacks()
    {
        var swede = SampleProfile();
        var s = PersonalizationService.ResolveSentence(CurriculumCatalog.FindSentence("b1-l6-s4")!, swede)!;
        Assert.Equal("Wǒ bú shì Zhōngguórén.", s.Text);
        Assert.Equal("I'm not Chinese.", s.English);

        var chinese = SampleProfile(country: "china");
        var s2 = PersonalizationService.ResolveSentence(CurriculumCatalog.FindSentence("b1-l6-s4")!, chinese)!;
        Assert.Equal("Wǒ bú shì Měiguórén.", s2.Text);

        var eng = SampleProfile(occupation: "engineer");
        Assert.Equal("I'm an engineer.", PersonalizationService.ResolveSentence(CurriculumCatalog.FindSentence("b1-l7-s2")!, eng)!.English);

        var noCity = SampleProfile(city: null);
        Assert.Equal("Wǒ zhù zài Ruìdiǎn.", PersonalizationService.ResolveSentence(CurriculumCatalog.FindSentence("b1-l8-s2")!, noCity)!.Text);

        Assert.Equal(5, PersonalizationService.IntroductionLines(swede).Count);
    }

    [Fact]
    public void PinyinHelper_TonesAndVariants()
    {
        Assert.Equal([3, 3], PinyinHelper.GetToneNumbers("nǐ hǎo"));
        Assert.Equal("Ruidianren", PinyinHelper.StripTones("Ruìdiǎnrén"));
        Assert.Equal("lüshi", PinyinHelper.StripTones("lǜshī"));
        Assert.Empty(PinyinHelper.GenerateToneVariants("ma"));

        var variants = PinyinHelper.GenerateToneVariants("hǎo", 3, new Random(1));
        Assert.Equal(3, variants.Count);
        Assert.DoesNotContain("hǎo", variants);
        Assert.All(variants, v => Assert.Equal("hao", PinyinHelper.StripTones(v)));
    }

    [Fact]
    public void LearnerProgress_EnforcesUnlockPassThresholdAndDailyReviewGate()
    {
        var profile = SampleProfile();
        var progress = LearnerProgress.Create(profile.UserId);

        // Lesson 2 is locked until Lesson 1 passes
        Assert.False(progress.IsLessonUnlocked("b1-l2"));
        Assert.Throws<DomainException>(() => progress.EnsureCanStartLesson("b1-l2", Today));

        // Failing Lesson 1 (< 80%) does not unlock Lesson 2 or grant XP
        var fail = progress.CompleteLesson("b1-l1", 0.6, LessonSessionGenerator.SrsKeysForLesson(CurriculumCatalog.Lessons[0], profile), Today);
        Assert.False(fail.Passed);
        Assert.Equal(0, progress.Xp);
        Assert.False(progress.IsLessonUnlocked("b1-l2"));

        // Passing Part 1 of Lesson 1 enrolls SRS items and bumps streak, while Lesson 2 unlocks after 3/3 parts!
        var l1Keys = LessonSessionGenerator.SrsKeysForLesson(CurriculumCatalog.Lessons[0], profile);
        var part1 = progress.CompleteLesson("b1-l1", 0.9, l1Keys, Today);
        Assert.True(part1.Passed);
        Assert.True(part1.FirstTime);
        Assert.Equal(1, part1.PartsCompleted);
        Assert.Equal(3, part1.TotalParts);
        Assert.False(progress.IsLessonUnlocked("b1-l2"));
        Assert.Equal(1, progress.CurrentStreak(Today));
        Assert.False(progress.IsReviewRequired(Today));

        // Parts 2 & 3 complete the pod and unlock Lesson 2
        var part2 = progress.CompleteLesson("b1-l1", 0.95, l1Keys, Today);
        Assert.Equal(2, part2.PartsCompleted);
        Assert.False(progress.IsLessonUnlocked("b1-l2"));

        var part3 = progress.CompleteLesson("b1-l1", 1.0, l1Keys, Today);
        Assert.Equal(3, part3.PartsCompleted);
        Assert.True(progress.IsLessonCompleted("b1-l1"));
        Assert.True(progress.IsLessonUnlocked("b1-l2"));

        // Next day: review is required before starting Lesson 2
        var tomorrow = Today.AddDays(1);
        Assert.True(progress.IsReviewRequired(tomorrow));
        Assert.Throws<DomainException>(() => progress.EnsureCanStartLesson("b1-l2", tomorrow));

        // Completing daily review promotes items and unlocks Lesson 2
        var reviewSteps = LessonSessionGenerator.BuildDailyReviewSteps(profile, progress, tomorrow, rng: new Random(1));
        Assert.NotEmpty(reviewSteps);
        var answers = reviewSteps.Select((st, idx) => (st.SrsKey!, idx != 0, st.Type == "tone")).ToList();
        var reviewOutcome = progress.CompleteDailyReview(answers, tomorrow);
        Assert.Equal(reviewSteps.Count - 1, reviewOutcome.CorrectCount);
        Assert.False(progress.IsReviewRequired(tomorrow));
        Assert.Equal(2, progress.CurrentStreak(tomorrow));

        // Missed item resets to box 1 (due in 1 day); passed item moves to box 2 (due in 2 days)
        var missedItem = progress.ReviewItems.Single(r => r.ItemKey == answers[0].Item1);
        var passedItem = progress.ReviewItems.Single(r => r.ItemKey == answers[1].Item1);
        Assert.Equal(1, missedItem.LeitnerBox);
        Assert.Equal(tomorrow.AddDays(1), missedItem.DueOn);
        Assert.Equal(2, passedItem.LeitnerBox);
        Assert.Equal(tomorrow.AddDays(2), passedItem.DueOn);
    }

    [Fact]
    public void WeakWords_ExponentialDropoff_AndToneMissesExcluded()
    {
        var profile = SampleProfile();
        var progress = LearnerProgress.Create(profile.UserId);
        progress.CompleteLesson("b1-l1", 1.0, ["w:xiexie", "w:hao"], Today);

        // Tone-only miss must NOT flag as weak word
        progress.CompleteDailyReview([("w:hao", false, true)], Today.AddDays(1));
        var hao = progress.ReviewItems.Single(r => r.ItemKey == "w:hao");
        Assert.Equal(0, hao.WeakLevel);
        Assert.Equal(0, hao.MeaningWrongCount);

        // Meaning miss flags as weak level 1 (due immediately)
        progress.RecordMeaningSignals(["w:xiexie"], [], Today);
        var xiexie = progress.ReviewItems.Single(r => r.ItemKey == "w:xiexie");
        Assert.Equal(1, xiexie.WeakLevel);
        Assert.Equal(Today, xiexie.WeakDueOn);
        Assert.Contains(progress.DueWeakWordItems(Today), r => r.ItemKey == "w:xiexie");

        // Warmup is injected into Lesson 2
        var l2Steps = LessonSessionGenerator.BuildLessonSteps(1, profile, dueWeakWordKeys: ["w:xiexie"], rng: new Random(1));
        Assert.Contains(l2Steps, s => s.Phase == "warmup" && s.SrsKey == "w:xiexie");

        // Exponential dropoff: +1d -> +3d -> +7d -> graduated (0)
        progress.RecordMeaningSignals([], ["w:xiexie"], Today);
        Assert.Equal(2, xiexie.WeakLevel);
        Assert.Equal(Today.AddDays(1), xiexie.WeakDueOn);

        progress.RecordMeaningSignals([], ["w:xiexie"], Today.AddDays(1));
        Assert.Equal(3, xiexie.WeakLevel);
        Assert.Equal(Today.AddDays(4), xiexie.WeakDueOn);

        progress.RecordMeaningSignals([], ["w:xiexie"], Today.AddDays(4));
        Assert.Equal(4, xiexie.WeakLevel);
        Assert.Equal(Today.AddDays(11), xiexie.WeakDueOn);

        progress.RecordMeaningSignals([], ["w:xiexie"], Today.AddDays(11));
        Assert.Equal(0, xiexie.WeakLevel);
        Assert.Null(xiexie.WeakDueOn);
    }

    [Fact]
    public void ChineseNumberConverter_HandlesNumbersMonthsDaysAndBirthdays()
    {
        Assert.Equal("yī", ChineseNumberConverter.ToChinese(1).Pinyin);
        Assert.Equal("shí", ChineseNumberConverter.ToChinese(10).Pinyin);
        Assert.Equal("shí'èr", ChineseNumberConverter.ToChinese(12).Pinyin);
        Assert.Equal("èrshí", ChineseNumberConverter.ToChinese(20).Pinyin);
        Assert.Equal("sānshíyī", ChineseNumberConverter.ToChinese(31).Pinyin);
        Assert.Equal("jiǔshíjiǔ", ChineseNumberConverter.ToChinese(99).Pinyin);

        for (var n = 1; n <= 99; n++)
        {
            var res = ChineseNumberConverter.ToChinese(n);
            Assert.False(string.IsNullOrWhiteSpace(res.Pinyin));
            Assert.False(string.IsNullOrWhiteSpace(res.Hanzi));
        }

        var bday = ChineseNumberConverter.Birthday(new DateOnly(1995, 4, 12));
        Assert.Equal("sì yuè shí'èr hào", bday.Pinyin);
        Assert.Equal("四月十二号", bday.Hanzi);
        Assert.Equal("April 12", bday.English);

        // Verify Block 2 personalized sentences resolve with real age & birthday
        var profile = SampleProfile();
        var s = PersonalizationService.ResolveSentence(CurriculumCatalog.FindSentence("b2-l8-s4")!, profile)!;
        Assert.Equal("Wǒ shì Ruìdiǎnrén, wǒ de shēngrì shì sì yuè shí'èr hào.", s.Text);
        Assert.Equal("I'm Swedish, and my birthday is April 12.", s.English);
    }

    [Fact]
    public void DialoguesAndOlderWordRefreshers_ResolveCleanly()
    {
        var profile = SampleProfile();
        Assert.Equal(11, CurriculumCatalog.Blocks.Count);

        // All 11 blocks are playable (no coming soon blocks left)
        Assert.All(CurriculumCatalog.Blocks, b => Assert.False(b.ComingSoon));

        // Blocks 1–11 phrase & review lessons include guided dialogues
        foreach (var lessonId in new[]
        {
            "b1-l11", "b2-l8", "b3-l4", "b3-l6", "b4-l5", "b4-l6", "b5-l5", "b5-l6",
            "b6-l4", "b6-l5", "b7-l4", "b7-l5", "b8-l3", "b8-l4", "b9-l3", "b9-l4",
            "b10-l4", "b10-l5", "b11-l4"
        })
        {
            var idx = CurriculumCatalog.FindLessonIndex(lessonId);
            Assert.True(idx >= 0, $"Missing lesson {lessonId}");
            var steps = LessonSessionGenerator.BuildLessonSteps(idx, profile, rng: new Random(7));
            var dialogue = Assert.Single(steps, s => s.Type == "dialogue").Dialogue!;
            Assert.Contains(dialogue.Turns, t => t.Speaker == "partner");
            Assert.Contains(dialogue.Turns, t => t.Speaker == "user" && t.Tiles is { Count: > 0 });
        }

        // Older completed words are blended into future lessons as memory refreshers
        var b3Idx = CurriculumCatalog.FindLessonIndex("b3-l1");
        var stepsWithRefresh = LessonSessionGenerator.BuildLessonSteps(
            b3Idx, profile, refreshWordKeys: ["w:zaijian", "w:mingzi"], rng: new Random(3));
        Assert.Contains(stepsWithRefresh, s => s.Phase == "warmup" && (s.SrsKey == "w:zaijian" || s.SrsKey == "w:mingzi"));

        // Words lesson test checks BOTH directions: English -> Pinyin (mcPinyin) AND Pinyin -> English (mcMeaning)
        var l1Test = LessonSessionGenerator.BuildLessonSteps(0, profile, testOnly: true, rng: new Random(1));
        Assert.Contains(l1Test, s => s.Phase == "test" && s.Type == "mcPinyin");
        Assert.Contains(l1Test, s => s.Phase == "test" && s.Type == "mcMeaning");

        // Listening-only & tone-optional typed pinyin steps are mixed into practice
        var l3Full = LessonSessionGenerator.BuildLessonSteps(CurriculumCatalog.FindLessonIndex("b1-l3"), profile, rng: new Random(2));
        Assert.Contains(l3Full, s => s.Phase == "practice" && s.Type == "listenMeaning");
        Assert.Contains(l3Full, s => s.Phase == "practice" && s.Type == "typePinyin");

        // All 11 blocks include Deep-dive (Practice) lessons with brisk tests (<= 5 graded test steps)
        Assert.All(CurriculumCatalog.Blocks, b => Assert.Contains(b.Lessons, l => l.Kind == LessonKind.Practice));
        var practiceSteps = LessonSessionGenerator.BuildLessonSteps(CurriculumCatalog.FindLessonIndex("b1-l2p"), profile, rng: new Random(4));
        Assert.Contains(practiceSteps, s => s.Type == "match");
        Assert.Contains(practiceSteps, s => s.Type == "build");
        Assert.InRange(practiceSteps.Count(s => s.Phase == "test" && s.Graded), 3, 5);

        // Multi-part pods: Part 2 (Drill) & Part 3 (Mastery) skip learnWord and include typed pinyin + sentence typing + Pinyin->English
        var l2Idx = CurriculumCatalog.FindLessonIndex("b1-l2");
        var part2Steps = LessonSessionGenerator.BuildLessonSteps(l2Idx, profile, rng: new Random(5), part: 2);
        Assert.DoesNotContain(part2Steps, s => s.Type == "learnWord");
        Assert.Contains(part2Steps, s => s.Type == "mcMeaning");
        Assert.Contains(part2Steps, s => s.Type == "typePinyin");
        Assert.Contains(part2Steps, s => s.Type == "typePinyinSentence");

        var part3Steps = LessonSessionGenerator.BuildLessonSteps(l2Idx, profile, rng: new Random(6), part: 3);
        Assert.DoesNotContain(part3Steps, s => s.Type == "learnWord");
        Assert.Contains(part3Steps, s => s.Type == "typePinyin");
        Assert.Contains(part3Steps, s => s.Type == "typePinyinSentence");
        Assert.Contains(part3Steps, s => s.Phase == "test" && (s.Type == "typePinyin" || s.Type == "typePinyinSentence"));
    }

    [Fact]
    public void FrenchCurriculum_AllEightBlocksResolveWithValidFillBlanksAndNoMandarinLeak()
    {
        var profile = SampleProfile();
        Assert.Equal(8, CurriculumCatalog.FrenchBlocks.Count);
        Assert.Equal(32, CurriculumCatalog.FrenchLessons.Count);

        var known = new HashSet<string>();
        foreach (var lesson in CurriculumCatalog.FrenchLessons)
        {
            Assert.Equal(CourseIds.French, lesson.CourseId);
            var content = LessonSessionGenerator.ResolveLessonContent(lesson, profile);
            Assert.Equal(lesson.Sentences.Count, content.Sentences.Count);

            foreach (var item in content.NewItems.Concat(content.ReviewItems))
                known.Add(item.Id);

            foreach (var s in content.Sentences)
            {
                Assert.True(s.Words.Count >= 2, $"{s.Id} has fewer than 2 words");
                Assert.DoesNotContain("，", s.Hanzi);
                Assert.DoesNotContain("。", s.Hanzi);
                Assert.Equal(s.Text, s.Hanzi);
                foreach (var w in s.Words)
                    Assert.True(known.Contains(w.Id!), $"{s.Id} uses '{w.Pinyin}' ({w.Id}) before it is taught");
            }

            for (var part = 1; part <= lesson.TotalParts; part++)
            {
                var steps = LessonSessionGenerator.BuildLessonSteps(lesson.Id, profile, rng: new Random(100 + part), part: part);
                Assert.Contains(steps, s => s.Phase == "test" && s.Graded);
                Assert.DoesNotContain(steps, s => s.Type == "tone");

                foreach (var step in steps)
                {
                    if (step.OptionItems is not null)
                        Assert.All(step.OptionItems.Values, oi => Assert.StartsWith("fr:", oi.Id));

                    if (step.Type is "mcMeaning" or "mcPinyin" or "mcSentence")
                    {
                        Assert.NotNull(step.Options);
                        Assert.Contains(step.Answer, step.Options!);
                        Assert.Equal(step.Options!.Count, step.Options.Distinct().Count());
                        Assert.True(step.Options.Count >= 3);
                    }
                    if (step.Type == "fillBlank")
                    {
                        Assert.NotNull(step.FillBlank);
                        if (!step.FillBlank!.Typed)
                        {
                            Assert.NotNull(step.FillBlank.Options);
                            Assert.Contains(step.FillBlank.BlankAnswer, step.FillBlank.Options!);
                            Assert.Equal(step.FillBlank.Options!.Count, step.FillBlank.Options.Distinct().Count());
                        }
                    }
                    if (step.Type == "build")
                    {
                        var available = step.Tiles!.Select(t => t.Pinyin).ToList();
                        foreach (var expected in step.ExpectedOrder!)
                        {
                            var idx = available.IndexOf(expected);
                            Assert.True(idx >= 0, $"Tile '{expected}' missing in {lesson.Id}");
                            available.RemoveAt(idx);
                        }
                    }
                }
            }
        }

        // Verify Part 1 has choice fillBlank and Part 3 Mastery has typed fillBlank on fr-b2-l2
        var b2l2Part1 = LessonSessionGenerator.BuildLessonSteps("fr-b2-l2", profile, rng: new Random(1), part: 1);
        Assert.Contains(b2l2Part1, s => s.Type == "fillBlank" && s.FillBlank is { Typed: false });

        var b2l2Part3 = LessonSessionGenerator.BuildLessonSteps("fr-b2-l2", profile, rng: new Random(1), part: 3);
        Assert.Contains(b2l2Part3, s => s.Type == "fillBlank" && s.FillBlank is { Typed: true });
    }

    [Fact]
    public void FrenchAndMandarinProgress_StayIndependentWithSharedStreak()
    {
        var profile = SampleProfile();
        var progress = LearnerProgress.Create(profile.UserId);

        // Both first lessons unlock independently on day 1
        Assert.True(progress.IsLessonUnlocked("b1-l1"));
        Assert.True(progress.IsLessonUnlocked("fr-b1-l1"));
        Assert.False(progress.IsLessonUnlocked("fr-b1-l2"));

        // Complete Part 1 of French Lesson 1
        var frKeys = LessonSessionGenerator.SrsKeysForLesson(CurriculumCatalog.FindLesson("fr-b1-l1")!, profile);
        Assert.All(frKeys, k => Assert.StartsWith("fr:", k));
        var outcome = progress.CompleteLesson("fr-b1-l1", 1.0, frKeys, Today);
        Assert.True(outcome.Passed);
        Assert.Equal(1, progress.CurrentStreak(Today));

        // Tomorrow: French daily review is required, Mandarin daily review is NOT required!
        var tomorrow = Today.AddDays(1);
        Assert.True(progress.IsReviewRequired(tomorrow, CourseIds.French));
        Assert.False(progress.IsReviewRequired(tomorrow, CourseIds.Mandarin));

        // Can still start Mandarin lesson even when French review is due!
        progress.EnsureCanStartLesson("b1-l1", tomorrow);
        Assert.Throws<DomainException>(() => progress.EnsureCanStartLesson("fr-b1-l1", tomorrow));

        // French daily review builds French steps only (no tones, no Mandarin) and clears French gate
        var frReview = LessonSessionGenerator.BuildDailyReviewSteps(profile, progress, tomorrow, rng: new Random(2), course: CourseIds.French);
        Assert.NotEmpty(frReview);
        Assert.DoesNotContain(frReview, s => s.Type == "tone");
        Assert.All(frReview, s => Assert.StartsWith("fr:", s.SrsKey!));

        progress.CompleteDailyReview(frReview.Select(s => (s.SrsKey!, true, false)).ToList(), tomorrow, CourseIds.French);
        Assert.False(progress.IsReviewRequired(tomorrow, CourseIds.French));
        Assert.Equal(2, progress.CurrentStreak(tomorrow));
    }

    [Fact]
    public void DailyKnowledgeCatalogs_AreWellFormedAndSequenced()
    {
        // Swedish words: unique IDs, non-empty content
        Assert.True(SwedishWordsCatalog.All.Count >= 40);
        Assert.Equal(SwedishWordsCatalog.All.Count, SwedishWordsCatalog.All.Select(w => w.Id).Distinct().Count());
        Assert.All(SwedishWordsCatalog.All, w =>
        {
            Assert.False(string.IsNullOrWhiteSpace(w.Word));
            Assert.False(string.IsNullOrWhiteSpace(w.Meaning));
            Assert.False(string.IsNullOrWhiteSpace(w.Example));
        });

        // General facts: unique IDs, non-empty content
        Assert.True(GeneralFactsCatalog.All.Count >= 35);
        Assert.Equal(GeneralFactsCatalog.All.Count, GeneralFactsCatalog.All.Select(f => f.Id).Distinct().Count());
        Assert.All(GeneralFactsCatalog.All, f =>
        {
            Assert.False(string.IsNullOrWhiteSpace(f.Title));
            Assert.False(string.IsNullOrWhiteSpace(f.Body));
            Assert.False(string.IsNullOrWhiteSpace(f.Takeaway));
        });

        // ML & Statistics notes: sequential order 1..N, every BuildsOn reference points to an EARLIER concept!
        Assert.Equal(60, MlConceptsCatalog.All.Count);
        for (var i = 0; i < MlConceptsCatalog.All.Count; i++)
        {
            var c = MlConceptsCatalog.All[i];
            Assert.Equal(i + 1, c.Order);
            Assert.False(string.IsNullOrWhiteSpace(c.Intuition));
            Assert.False(string.IsNullOrWhiteSpace(c.MathModel));
            foreach (var dep in c.BuildsOnIds)
            {
                var depIdx = MlConceptsCatalog.FindIndex(dep);
                Assert.True(depIdx >= 0 && depIdx < i, $"Concept '{c.Id}' references '{dep}' which does not precede it.");
            }
        }

        // Reading progress bookmark advances cleanly on MarkRead
        var reading = KnowledgeReadingProgress.Create(Guid.NewGuid());
        Assert.Equal(0, reading.CurrentConceptIndex);
        reading.ToggleRead(MlConceptsCatalog.All[0].Id, true, MlConceptsCatalog.All.Count);
        Assert.Equal(1, reading.CurrentConceptIndex);
        Assert.Contains(MlConceptsCatalog.All[0].Id, reading.ParsedReadIds());
    }
}
