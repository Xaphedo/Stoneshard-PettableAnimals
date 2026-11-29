using System;
using StoneForge;
using PettableAnimals.Localization;

namespace PettableAnimals.Config;

public sealed class ModConfig
{
    private readonly SliderSetting _dailySanity;
    private readonly SliderSetting _dailyMorale;
    private readonly SliderSetting _cooldownHours;
    private readonly ToggleSetting _allowAmbientProps;

    public ModConfig(ModSettings settings, PetLocalizer localizer)
    {
        _dailyMorale = settings.Slider(
            ModConstants.SettingDailyMorale,
            localizer.Get(ModConstants.LocSettingMoraleLabel),
            defaultValue: ModConstants.DefaultDailyMorale,
            min: 0,
            max: 30,
            step: 1,
            tooltip: localizer.Get(ModConstants.LocSettingMoraleTooltip));
        _dailyMorale.Format = v => $"+{(int)Math.Round(v)}%";

        _dailySanity = settings.Slider(
            ModConstants.SettingDailySanity,
            localizer.Get(ModConstants.LocSettingSanityLabel),
            defaultValue: ModConstants.DefaultDailySanity,
            min: 0,
            max: 30,
            step: 1,
            tooltip: localizer.Get(ModConstants.LocSettingSanityTooltip));
        _dailySanity.Format = v => $"+{(int)Math.Round(v)}%";

        _cooldownHours = settings.Slider(
            ModConstants.SettingCooldownHours,
            localizer.Get(ModConstants.LocSettingCooldownLabel),
            defaultValue: ModConstants.DefaultCooldownHours,
            min: 0,
            max: 48,
            step: 1,
            tooltip: localizer.Get(ModConstants.LocSettingCooldownTooltip));
        _cooldownHours.Format = v => $"{(int)Math.Round(v)}h";

        _allowAmbientProps = settings.Toggle(
            ModConstants.SettingAmbientProps,
            localizer.Get(ModConstants.LocSettingAmbientLabel),
            defaultValue: true,
            tooltip: localizer.Get(ModConstants.LocSettingAmbientTooltip));
    }

    public double DailySanity => Math.Max(0, Math.Round(_dailySanity.Value));
    public double DailyMorale => Math.Max(0, Math.Round(_dailyMorale.Value));
    public int CooldownHours => Math.Max(0, (int)Math.Round(_cooldownHours.Value));
    public bool AllowAmbientProps => _allowAmbientProps.Value;
}
