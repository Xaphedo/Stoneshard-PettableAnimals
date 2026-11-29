using System;

namespace PettableAnimals.Core;

public enum PetCooldownPhraseKind
{
    None,
    ThisHour,
    Daily,
    Hours,
}

public readonly record struct PetBuffOutcome(
    bool BuffGranted,
    double MoraleDelta,
    double SanityDelta,
    long? NewLastBuffTimestamp);

/// <summary>
/// Pure C# evaluation of the periodic petting morale/sanity buff cooldown.
/// </summary>
public static class PetCooldownLogic
{
    public const long MinutesPerHour = 60;

    public static PetCooldownPhraseKind GetPhraseKind(int cooldownHours)
    {
        if (cooldownHours <= 0)
            return PetCooldownPhraseKind.None;
        if (cooldownHours == 1)
            return PetCooldownPhraseKind.ThisHour;
        if (cooldownHours >= 16 && cooldownHours <= 30)
            return PetCooldownPhraseKind.Daily;
        return PetCooldownPhraseKind.Hours;
    }

    /// <summary>
    /// Returns the Slavic-compatible plural key for hour counts >= 2.
    /// Non-Slavic locales map all three keys to their plural form since 1 hour uses ThisHour.
    /// </summary>
    public static string GetHourPluralKey(int hours)
    {
        int abs = Math.Abs(hours);
        int mod100 = abs % 100;
        int mod10 = abs % 10;

        if (mod10 == 1 && mod100 != 11)
            return ModConstants.LocHourOne;
        if (mod10 >= 2 && mod10 <= 4 && (mod100 < 12 || mod100 > 14))
            return ModConstants.LocHourFew;
        return ModConstants.LocHourMany;
    }

    public static PetBuffOutcome Evaluate(
        long currentTimestampMinutes,
        long? lastBuffTimestampMinutes,
        int cooldownHours,
        double moraleAmount,
        double sanityAmount)
    {
        double clampedMorale = Math.Max(0, moraleAmount);
        double clampedSanity = Math.Max(0, sanityAmount);
        if (clampedMorale <= 0 && clampedSanity <= 0)
            return new PetBuffOutcome(false, 0, 0, lastBuffTimestampMinutes);

        long cooldownMinutes = Math.Max(0, cooldownHours) * MinutesPerHour;
        bool ready = !lastBuffTimestampMinutes.HasValue
            || currentTimestampMinutes < lastBuffTimestampMinutes.Value
            || (currentTimestampMinutes - lastBuffTimestampMinutes.Value) >= cooldownMinutes;

        if (!ready)
            return new PetBuffOutcome(false, 0, 0, lastBuffTimestampMinutes);

        return new PetBuffOutcome(true, clampedMorale, clampedSanity, currentTimestampMinutes);
    }

    public static bool IsCustomOggPath(string soundSpec)
        => soundSpec.EndsWith(".ogg", StringComparison.OrdinalIgnoreCase);

    public static string? PickRandomSound(System.Collections.Generic.IReadOnlyList<string> primary, System.Collections.Generic.IReadOnlyList<string> fallback)
    {
        var source = primary.Count > 0 ? primary : fallback;
        if (source.Count == 0)
            return null;

        return source[Random.Shared.Next(source.Count)];
    }
}
