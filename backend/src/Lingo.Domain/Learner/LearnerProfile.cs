using System.Text.RegularExpressions;
using Lingo.Domain.Common;
using Lingo.Domain.Curriculum;

namespace Lingo.Domain.Learner;

/// <summary>
/// Aggregate root representing a learner's personal attributes used to personalize lessons.
/// </summary>
public sealed partial class LearnerProfile
{
    public Guid UserId { get; private set; }
    public string FirstName { get; private set; } = string.Empty;
    public DateOnly Birthday { get; private set; }
    public string Gender { get; private set; } = string.Empty;
    public string CountryCode { get; private set; } = string.Empty;
    public string? City { get; private set; }
    public string OccupationCode { get; private set; } = string.Empty;
    public List<string> HobbyCodes { get; private set; } = [];
    public int DailyGoal { get; private set; } = 1;
    public string TimeZoneId { get; private set; } = DefaultTimeZoneId;
    public DateTimeOffset UpdatedAt { get; private set; }

    public const string DefaultTimeZoneId = "Europe/Stockholm";
    private static readonly HashSet<string> AllowedGenders = ["female", "male", "other", "unspecified"];

    private LearnerProfile() { } // EF Core

    public static LearnerProfile Create(
        Guid userId,
        string firstName,
        DateOnly birthday,
        string gender,
        string countryCode,
        string? city,
        string occupationCode,
        IEnumerable<string> hobbyCodes,
        int dailyGoal,
        DateOnly today)
    {
        var profile = new LearnerProfile { UserId = userId };
        profile.Update(firstName, birthday, gender, countryCode, city, occupationCode, hobbyCodes, dailyGoal, today);
        return profile;
    }

    public void Update(
        string firstName,
        DateOnly birthday,
        string gender,
        string countryCode,
        string? city,
        string occupationCode,
        IEnumerable<string> hobbyCodes,
        int dailyGoal,
        DateOnly today)
    {
        var cleanName = NormalizeSpaces(firstName);
        if (string.IsNullOrWhiteSpace(cleanName) || cleanName.Length > 30 || !NameRegex().IsMatch(cleanName))
            throw new DomainException("invalid_name", "First name must be 1–30 letters.");

        if (birthday < new DateOnly(1900, 1, 1) || birthday > today)
            throw new DomainException("invalid_birthday", "Birthday is out of valid range.");

        var normalizedGender = gender.Trim().ToLowerInvariant();
        if (!AllowedGenders.Contains(normalizedGender))
            throw new DomainException("invalid_gender", "Invalid gender selection.");

        var normalizedCountry = countryCode.Trim().ToLowerInvariant();
        if (!VocabLibrary.Countries.ContainsKey(normalizedCountry))
            throw new DomainException("invalid_country", $"Unknown country code '{countryCode}'.");

        string? cleanCity = null;
        if (!string.IsNullOrWhiteSpace(city))
        {
            cleanCity = NormalizeSpaces(city);
            if (cleanCity.Length > 40 || !CityRegex().IsMatch(cleanCity))
                throw new DomainException("invalid_city", "City name must contain letters only.");
        }

        var normalizedOccupation = occupationCode.Trim().ToLowerInvariant();
        if (!VocabLibrary.Occupations.ContainsKey(normalizedOccupation))
            throw new DomainException("invalid_occupation", $"Unknown occupation code '{occupationCode}'.");

        var hobbies = hobbyCodes
            .Select(h => h.Trim().ToLowerInvariant())
            .Where(VocabLibrary.Hobbies.ContainsKey)
            .Distinct()
            .ToList();

        if (hobbies.Count is < 2 or > 3)
            throw new DomainException("invalid_hobbies", "Choose between 2 and 3 hobbies.");

        if (dailyGoal is < 1 or > 3)
            throw new DomainException("invalid_daily_goal", "Daily goal must be between 1 and 3 lessons.");

        FirstName = cleanName;
        Birthday = birthday;
        Gender = normalizedGender;
        CountryCode = normalizedCountry;
        City = cleanCity;
        OccupationCode = normalizedOccupation;
        HobbyCodes = hobbies;
        DailyGoal = dailyGoal;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void SetTimeZone(string timeZoneId)
    {
        var clean = timeZoneId?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(clean) || clean.Length > 64 || !TimeZoneInfo.TryFindSystemTimeZoneById(clean, out _))
            throw new DomainException("invalid_timezone", "Invalid timezone identifier.");

        if (string.Equals(TimeZoneId, clean, StringComparison.Ordinal))
            return;

        TimeZoneId = clean;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public int? AgeOn(DateOnly today)
    {
        var age = today.Year - Birthday.Year;
        if (today.Month < Birthday.Month || (today.Month == Birthday.Month && today.Day < Birthday.Day))
            age--;
        return age is >= 0 and < 130 ? age : null;
    }

    private static string NormalizeSpaces(string input) =>
        WhitespaceRegex().Replace(input.Trim(), " ");

    [GeneratedRegex(@"^\p{L}[\p{L}\p{M}' -]*$")]
    private static partial Regex NameRegex();

    [GeneratedRegex(@"^\p{L}[\p{L}\p{M}' .-]*$")]
    private static partial Regex CityRegex();

    [GeneratedRegex(@"\s+")]
    private static partial Regex WhitespaceRegex();
}
