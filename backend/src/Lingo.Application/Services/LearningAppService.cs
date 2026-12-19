using Lingo.Application.Abstractions;
using Lingo.Application.Contracts;
using Lingo.Domain.Common;
using Lingo.Domain.Curriculum;
using Lingo.Domain.Learner;
using Lingo.Domain.Learning;

namespace Lingo.Application.Services;

public sealed class LearningAppService(ILearnerRepository repo, IClock clock)
{
    public static ProfileOptionsResponse GetProfileOptions()
    {
        var countries = VocabLibrary.Countries
            .OrderBy(kv => kv.Value.English.Replace("the ", ""))
            .Select(kv => new CatalogOptionDto(kv.Key, kv.Value.English.Replace("the ", "")))
            .ToList();

        var occupations = VocabLibrary.Occupations
            .Select(kv => new CatalogOptionDto(kv.Key, Capitalize(kv.Value.English)))
            .ToList();

        var hobbies = VocabLibrary.Hobbies
            .Select(kv => new CatalogOptionDto(kv.Key, Capitalize(kv.Value.English), kv.Value.Emoji))
            .ToList();

        return new ProfileOptionsResponse(countries, occupations, hobbies);
    }

    public async Task<ProfileDto?> GetProfileAsync(Guid userId, CancellationToken ct = default)
    {
        var p = await repo.GetProfileAsync(userId, ct);
        return p is null ? null : ToDto(p);
    }

    public async Task<ProfileDto> SaveProfileAsync(Guid userId, ProfileDto dto, CancellationToken ct = default)
    {
        var existing = await repo.GetProfileAsync(userId, ct);
        var today = clock.TodayIn(dto.TimeZoneId ?? existing?.TimeZoneId);
        if (existing is null)
        {
            var created = LearnerProfile.Create(
                userId, dto.FirstName, dto.Birthday, dto.Gender,
                dto.CountryCode, dto.City, dto.OccupationCode,
                dto.HobbyCodes, dto.DailyGoal, today);
            if (!string.IsNullOrWhiteSpace(dto.TimeZoneId))
                created.SetTimeZone(dto.TimeZoneId);
            await repo.UpsertProfileAsync(created, ct);
            await repo.SaveChangesAsync(ct);
            return ToDto(created);
        }

        existing.Update(
            dto.FirstName, dto.Birthday, dto.Gender,
            dto.CountryCode, dto.City, dto.OccupationCode,
            dto.HobbyCodes, dto.DailyGoal, today);
        if (!string.IsNullOrWhiteSpace(dto.TimeZoneId))
            existing.SetTimeZone(dto.TimeZoneId);
        await repo.SaveChangesAsync(ct);
        return ToDto(existing);
    }

    public async Task<string> UpdateTimeZoneAsync(Guid userId, string timeZoneId, CancellationToken ct = default)
    {
        var profile = await RequireProfileAsync(userId, ct);
        profile.SetTimeZone(timeZoneId);
        await repo.SaveChangesAsync(ct);
        return profile.TimeZoneId;
    }

    public async Task<PathResponse> GetPathAsync(Guid userId, string? course = null, CancellationToken ct = default)
    {
        var courseId = CourseIds.Normalize(course);
        var audioLang = CourseIds.AudioLang(courseId);
        var courseBlocks = CurriculumCatalog.BlocksFor(courseId);
        var courseLessons = CurriculumCatalog.LessonsFor(courseId);
        var reviewKey = CourseIds.ReviewSessionKey(courseId);

        var profile = await RequireProfileAsync(userId, ct);
        var progress = await repo.GetOrCreateProgressAsync(userId, ct);
        var activeSessions = (await repo.GetActiveSessionsAsync(userId, ct))
            .ToDictionary(s => s.LessonId);
        var today = clock.TodayIn(profile.TimeZoneId);

        var completionMap = progress.Completions.ToDictionary(c => c.LessonId);
        var nextLesson = courseLessons.FirstOrDefault(l => !progress.IsLessonCompleted(l.Id));

        var blocks = courseBlocks.Select(block =>
        {
            if (block.ComingSoon)
            {
                var desc = block.TeaserFactory?.Invoke(profile, today) ?? block.Description;
                return new BlockDto(block.Id, block.Title, block.Emoji, desc, true, 0, 0, []);
            }

            var nodes = block.Lessons.Select(l =>
            {
                var done = progress.IsLessonCompleted(l.Id);
                var partsDone = progress.PartsCompletedFor(l.Id);
                completionMap.TryGetValue(l.Id, out var comp);
                var status = done
                    ? "done"
                    : nextLesson?.Id == l.Id
                        ? "current"
                        : partsDone > 0
                            ? "in_progress"
                            : "locked";
                var paused = activeSessions.TryGetValue(l.Id, out var sess);
                return new LessonNodeDto(
                    l.Id, l.Title, l.Kind.ToString().ToLowerInvariant(), status, comp?.BestScore,
                    paused, paused ? sess!.CurrentIndex : null, paused ? sess!.TotalSteps : null,
                    partsDone, l.TotalParts);
            }).ToList();

            var doneCount = nodes.Count(n => n.Status == "done");
            return new BlockDto(block.Id, block.Title, block.Emoji, block.Description, false, doneCount, nodes.Count, nodes);
        }).ToList();

        return new PathResponse(
            FirstName: profile.FirstName,
            Streak: progress.CurrentStreak(today),
            Xp: progress.Xp,
            DailyGoal: profile.DailyGoal,
            LessonsToday: progress.LessonsCompletedToday(today),
            DueReviewCount: progress.DueReviewItems(today, courseId).Count,
            ReviewRequired: progress.IsReviewRequired(today, courseId),
            ReviewedToday: progress.LastReviewDateFor(courseId) == today,
            Block1Complete: courseId == CourseIds.Mandarin && progress.IsLessonCompleted("b1-l11"),
            WeakWordCount: progress.DueWeakWordItems(today, courseId).Count,
            HasPausedReview: activeSessions.ContainsKey(reviewKey),
            NextLessonId: nextLesson?.Id,
            NextLessonTitle: nextLesson?.Title,
            NextLessonKind: nextLesson?.Kind.ToString().ToLowerInvariant(),
            Blocks: blocks,
            CourseId: courseId,
            AudioLang: audioLang);
    }

    public async Task<SessionResponse> StartLessonAsync(Guid userId, string lessonId, bool testOnly, CancellationToken ct = default)
    {
        var profile = await RequireProfileAsync(userId, ct);
        var idx = CurriculumCatalog.FindCourseLessonIndex(lessonId, out var courseId);
        if (idx < 0)
            throw new DomainException("lesson_not_found", $"Lesson '{lessonId}' does not exist.");

        var progress = await repo.GetOrCreateProgressAsync(userId, ct);
        var today = clock.TodayIn(profile.TimeZoneId);
        progress.EnsureCanStartLesson(lessonId, today);

        var lesson = CurriculumCatalog.LessonsFor(courseId)[idx];
        var partsDone = progress.PartsCompletedFor(lessonId);
        var part = partsDone < lesson.TotalParts ? partsDone + 1 : lesson.TotalParts;
        var dueWeakKeys = progress.DueWeakWordItems(today, courseId).Select(r => r.ItemKey).ToList();
        var refreshKeys = progress.OlderRefreshWordItems(course: courseId).Select(r => r.ItemKey).ToList();
        var steps = LessonSessionGenerator.BuildLessonSteps(lessonId, profile, testOnly, dueWeakKeys, refreshKeys, part: part);
        return new SessionResponse(
            lesson.Title, "lesson", lesson.Id, lesson.IsIntroSummary, steps, part, lesson.TotalParts,
            courseId, CourseIds.AudioLang(courseId));
    }

    public async Task<CompleteLessonResponse> CompleteLessonAsync(
        Guid userId,
        string lessonId,
        CompleteLessonRequest req,
        CancellationToken ct = default)
    {
        var profile = await RequireProfileAsync(userId, ct);
        var lesson = CurriculumCatalog.FindLesson(lessonId)
            ?? throw new DomainException("lesson_not_found", $"Lesson '{lessonId}' does not exist.");

        var progress = await repo.GetOrCreateProgressAsync(userId, ct);
        var today = clock.TodayIn(profile.TimeZoneId);
        var srsKeys = LessonSessionGenerator.SrsKeysForLesson(lesson, profile);
        var outcome = progress.CompleteLesson(lessonId, req.Score, srsKeys, today);

        progress.RecordMeaningSignals(
            req.MeaningMissedKeys ?? [],
            req.MeaningSucceededKeys ?? [],
            today);

        if (outcome.Passed)
            await repo.DeleteActiveSessionAsync(userId, lessonId, ct);

        await repo.SaveChangesAsync(ct);

        var content = LessonSessionGenerator.ResolveLessonContent(lesson, profile);
        return new CompleteLessonResponse(
            outcome.Passed, outcome.Score, outcome.XpEarned, outcome.FirstTime,
            lesson.IsIntroSummary, content.NewItems, outcome.PartsCompleted, outcome.TotalParts);
    }

    public async Task<SessionResponse> StartDailyReviewAsync(Guid userId, string? course = null, CancellationToken ct = default)
    {
        var courseId = CourseIds.Normalize(course);
        var profile = await RequireProfileAsync(userId, ct);
        var progress = await repo.GetOrCreateProgressAsync(userId, ct);
        var today = clock.TodayIn(profile.TimeZoneId);
        var steps = LessonSessionGenerator.BuildDailyReviewSteps(profile, progress, today, course: courseId);
        return new SessionResponse(
            courseId == CourseIds.French ? "French daily review" : "Daily review",
            "review", null, false, steps, 1, 1, courseId, CourseIds.AudioLang(courseId));
    }

    public async Task<CompleteReviewResponse> CompleteDailyReviewAsync(
        Guid userId, CompleteReviewRequest req, string? course = null, CancellationToken ct = default)
    {
        var courseId = CourseIds.Normalize(course);
        var profile = await repo.GetProfileAsync(userId, ct);
        var today = clock.TodayIn(profile?.TimeZoneId);
        var progress = await repo.GetOrCreateProgressAsync(userId, ct);
        var outcome = progress.CompleteDailyReview(
            req.Answers.Select(a => (a.SrsKey, a.Correct, a.IsToneOnly)).ToList(),
            today,
            courseId);
        if (req.ExtraMeaningMissedKeys is { Count: > 0 })
            progress.RecordMeaningSignals(req.ExtraMeaningMissedKeys, [], today);
        await repo.DeleteActiveSessionAsync(userId, CourseIds.ReviewSessionKey(courseId), ct);
        await repo.SaveChangesAsync(ct);
        return new CompleteReviewResponse(outcome.CorrectCount, outcome.TotalCount, outcome.XpEarned);
    }

    public async Task<SavedSessionDto?> GetSavedSessionAsync(Guid userId, string lessonId, CancellationToken ct = default)
    {
        var s = await repo.GetActiveSessionAsync(userId, lessonId, ct);
        return s is null
            ? null
            : new SavedSessionDto(s.LessonId, s.Mode, s.Title, s.IsIntroSummary, s.CurrentIndex, s.TotalSteps, s.QueueJson, s.ResultsJson);
    }

    public async Task SaveSessionAsync(Guid userId, string lessonId, SaveSessionRequest req, CancellationToken ct = default)
    {
        var existing = await repo.GetActiveSessionAsync(userId, lessonId, ct);
        if (existing is null)
        {
            var created = ActiveSession.Create(
                userId, lessonId, req.Mode, req.Title, req.IsIntroSummary,
                req.CurrentIndex, req.TotalSteps, req.QueueJson, req.ResultsJson);
            await repo.UpsertActiveSessionAsync(created, ct);
        }
        else
        {
            existing.Update(req.CurrentIndex, req.TotalSteps, req.QueueJson, req.ResultsJson);
        }
        await repo.SaveChangesAsync(ct);
    }

    public async Task DiscardSessionAsync(Guid userId, string lessonId, CancellationToken ct = default)
    {
        await repo.DeleteActiveSessionAsync(userId, lessonId, ct);
        await repo.SaveChangesAsync(ct);
    }

    public async Task<IntroductionResponse> GetIntroductionAsync(Guid userId, CancellationToken ct = default)
    {
        var profile = await RequireProfileAsync(userId, ct);
        return new IntroductionResponse(PersonalizationService.IntroductionLines(profile));
    }

    public async Task<CheatSheetResponse> GetCheatSheetAsync(Guid userId, string lessonId, CancellationToken ct = default)
    {
        var profile = await RequireProfileAsync(userId, ct);
        var lesson = CurriculumCatalog.FindLesson(lessonId)
            ?? throw new DomainException("lesson_not_found", $"Lesson '{lessonId}' does not exist.");

        var progress = await repo.GetOrCreateProgressAsync(userId, ct);
        if (!progress.IsLessonUnlocked(lessonId))
            throw new DomainException("lesson_locked", "Finish the previous lesson first.");

        var content = LessonSessionGenerator.ResolveLessonContent(lesson, profile);
        var words = content.NewItems.Count > 0
            ? content.NewItems
            : content.ReviewItems;

        var courseId = lesson.CourseId;
        return new CheatSheetResponse(
            lesson.Id,
            lesson.Title,
            lesson.Kind.ToString().ToLowerInvariant(),
            progress.IsLessonCompleted(lessonId),
            words,
            content.Sentences,
            lesson.Tips ?? [],
            courseId,
            CourseIds.AudioLang(courseId));
    }

    public async Task<WordsResponse> GetLearnedWordsAsync(Guid userId, string? course = null, CancellationToken ct = default)
    {
        var courseId = CourseIds.Normalize(course);
        var profile = await RequireProfileAsync(userId, ct);
        var progress = await repo.GetOrCreateProgressAsync(userId, ct);
        var reviewMap = progress.ReviewItems
            .Where(r => CourseIds.IsWordKeyForCourse(r.ItemKey, courseId))
            .Select(r => (Id: CourseIds.ExtractWordItemId(r.ItemKey), Item: r))
            .Where(x => x.Id is not null)
            .ToDictionary(x => x.Id!, x => x.Item);

        var seen = new HashSet<string>();
        var list = new List<LearnedWordDto>();

        foreach (var lesson in CurriculumCatalog.LessonsFor(courseId))
        {
            if (progress.PartsCompletedFor(lesson.Id) == 0) continue;
            var content = LessonSessionGenerator.ResolveLessonContent(lesson, profile);
            foreach (var item in content.NewItems)
            {
                if (!seen.Add(item.Id)) continue;
                reviewMap.TryGetValue(item.Id, out var r);
                list.Add(new LearnedWordDto(
                    item.Id,
                    item.Pinyin,
                    item.Hanzi,
                    item.English,
                    item.Personal,
                    item.Note,
                    item.Emoji,
                    r?.LeitnerBox ?? 1,
                    r is not null && r.WeakLevel > 0,
                    r?.CorrectCount ?? 0,
                    r?.WrongCount ?? 0));
            }
        }

        return new WordsResponse(list, courseId, CourseIds.AudioLang(courseId));
    }

    public async Task<StatsResponse> GetStatsAsync(Guid userId, string? course = null, CancellationToken ct = default)
    {
        var courseId = CourseIds.Normalize(course);
        var courseLessons = CurriculumCatalog.LessonsFor(courseId);
        var profile = await repo.GetProfileAsync(userId, ct);
        var today = clock.TodayIn(profile?.TimeZoneId);
        var progress = await repo.GetOrCreateProgressAsync(userId, ct);
        var wordReviews = progress.ReviewItems
            .Where(r => CourseIds.IsWordKeyForCourse(r.ItemKey, courseId))
            .ToList();

        return new StatsResponse(
            LessonsCompleted: courseLessons.Count(l => progress.IsLessonCompleted(l.Id)),
            TotalLessons: courseLessons.Count,
            WordsLearned: wordReviews.Count,
            WordsMastered: wordReviews.Count(r => r.LeitnerBox >= 4 && r.WeakLevel == 0),
            WeakWords: wordReviews.Count(r => r.WeakLevel > 0),
            CurrentStreak: progress.CurrentStreak(today),
            Xp: progress.Xp,
            CourseId: courseId);
    }

    public async Task ResetProgressAsync(Guid userId, CancellationToken ct = default)
    {
        var progress = await repo.GetOrCreateProgressAsync(userId, ct);
        progress.Reset();
        await repo.DeleteAllActiveSessionsAsync(userId, ct);
        await repo.SaveChangesAsync(ct);
    }

    private async Task<LearnerProfile> RequireProfileAsync(Guid userId, CancellationToken ct) =>
        await repo.GetProfileAsync(userId, ct)
        ?? throw new DomainException("profile_required", "Complete onboarding first.");

    private static ProfileDto ToDto(LearnerProfile p) =>
        new(p.FirstName, p.Birthday, p.Gender, p.CountryCode, p.City, p.OccupationCode, p.HobbyCodes, p.DailyGoal, p.TimeZoneId);

    private static string Capitalize(string s) =>
        string.IsNullOrEmpty(s) ? s : char.ToUpperInvariant(s[0]) + s[1..];
}
