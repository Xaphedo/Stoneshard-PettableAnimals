#nullable enable
namespace PettableAnimals;

public static class ModConstants
{
    public const string ModTag = "PeAn";
    public const string ModTagLower = "pean";

    // Runtime settings INI (stored in %LOCALAPPDATA%\StoneShard\pean_settings.ini)
    public const string SettingsIniFile = "pean_settings.ini";
    public const string SettingsIniSection = "PettableAnimals";

    // Settings keys (collision-safe)
    public const string SettingDailySanity = "pean_dailySanity";
    public const string SettingDailyMorale = "pean_dailyMorale";
    public const string SettingCooldownHours = "pean_cooldownHours";
    public const string SettingAmbientProps = "pean_petAmbientProps";

    // SaveData key in global.saveDataMap (scalar real, ignored by vanilla if mod is removed)
    public const string SaveKeyLastBuffTimestamp = "pean_lastBuffTimestamp";

    // Default gameplay settings
    public const int DefaultDailyMorale = 5;
    public const int DefaultDailySanity = 3;
    public const int DefaultCooldownHours = 20;
    public const int DefaultAmbientProps = 1;
    public const double MaxSoundLockSeconds = 4.0;

    // Localization keys (injected into table_gui -> global.color_hovers_text)
    public const string LocContextPet = "pean_context_pet";
    public const string LocContextPetCombatHover = "pean_context_pet_combat_hover";
    public const string LocLogPet = "pean_log_pet";
    public const string LocLogPetFirstDaily = "pean_log_pet_first_daily";
    public const string LocLogPetFirstHour = "pean_log_pet_first_hour";
    public const string LocLogPetFirstHours = "pean_log_pet_first_hours";
    public const string LocHourOne = "pean_hour_one";
    public const string LocHourFew = "pean_hour_few";
    public const string LocHourMany = "pean_hour_many";
    public const string LocLogPetBoostJoin = "pean_log_pet_boost_join";
    public const string LocLogPetBoostBoth = "pean_log_pet_boost_both";
    public const string LocLogPetBoostMorale = "pean_log_pet_boost_morale";
    public const string LocLogPetBoostSanity = "pean_log_pet_boost_sanity";

    public const string LocSettingSanityLabel = "pean_setting_sanity_label";
    public const string LocSettingSanityTooltip = "pean_setting_sanity_tooltip";
    public const string LocSettingMoraleLabel = "pean_setting_morale_label";
    public const string LocSettingMoraleTooltip = "pean_setting_morale_tooltip";
    public const string LocSettingCooldownLabel = "pean_setting_cooldown_label";
    public const string LocSettingCooldownTooltip = "pean_setting_cooldown_tooltip";
    public const string LocSettingAmbientLabel = "pean_setting_ambient_label";
    public const string LocSettingAmbientTooltip = "pean_setting_ambient_tooltip";
    public const string LocSettingReloadLabel = "pean_setting_reload_label";
    public const string LocSettingReloadTooltip = "pean_setting_reload_tooltip";
    public const string LocSettingReloadStatusFile = "pean_setting_reload_status_file";
    public const string LocSettingReloadStatusDefault = "pean_setting_reload_status_default";

    public const string LocAnimalGeneric = "pean_animal_generic";
    public const string LocAnimalCat = "pean_animal_cat";
    public const string LocAnimalDog = "pean_animal_dog";
    public const string LocAnimalHorse = "pean_animal_horse";
    public const string LocAnimalCow = "pean_animal_cow";
    public const string LocAnimalPig = "pean_animal_pig";
    public const string LocAnimalSheep = "pean_animal_sheep";
    public const string LocAnimalChicken = "pean_animal_chicken";
    public const string LocAnimalFrog = "pean_animal_frog";
    public const string LocAnimalCrab = "pean_animal_crab";
    public const string LocAnimalButterfly = "pean_animal_butterfly";

    public static readonly string[] AllLocalizationKeys =
    {
        LocContextPet,
        LocContextPetCombatHover,
        LocLogPet,
        LocLogPetFirstDaily,
        LocLogPetFirstHour,
        LocLogPetFirstHours,
        LocHourOne,
        LocHourFew,
        LocHourMany,
        LocLogPetBoostJoin,
        LocLogPetBoostBoth,
        LocLogPetBoostMorale,
        LocLogPetBoostSanity,
        LocSettingSanityLabel,
        LocSettingSanityTooltip,
        LocSettingMoraleLabel,
        LocSettingMoraleTooltip,
        LocSettingCooldownLabel,
        LocSettingCooldownTooltip,
        LocSettingAmbientLabel,
        LocSettingAmbientTooltip,
        LocSettingReloadLabel,
        LocSettingReloadTooltip,
        LocSettingReloadStatusFile,
        LocSettingReloadStatusDefault,
        LocAnimalGeneric,
        LocAnimalCat,
        LocAnimalDog,
        LocAnimalHorse,
        LocAnimalCow,
        LocAnimalPig,
        LocAnimalSheep,
        LocAnimalChicken,
        LocAnimalFrog,
        LocAnimalCrab,
        LocAnimalButterfly,
    };

    // Stoneshard table column order verified verbatim against table_gui:
    // ;Русский;English;中文;Deutsch;Español (LATAM);Français;Italiano;Português;Polski;Türkçe;日本語;한국어;
    public static readonly string[] StoneshardLocaleOrder =
    {
        "ru-RU",
        "en-US",
        "zh-CN",
        "de-DE",
        "es-419",
        "fr-FR",
        "it-IT",
        "pt-BR",
        "pl-PL",
        "tr-TR",
        "ja-JP",
        "ko-KR",
    };

    public const int ExpectedTableColumns = 13; // id + 12 languages, with trailing ';'
}

public static class VanillaSymbols
{
    public const string TableGui = "gml_GlobalScript_table_gui";
    public const string TableTextEndMarker = ";text_end;";

    public const string ObjectDataLoaderOther10 = "gml_Object_o_dataLoader_Other_10";
    public const string ScriptCreateContextMenu = "gml_GlobalScript_scr_create_context_menu";
    public const string ObjectContextButtonMouse4 = "gml_Object_o_context_button_Mouse_4";
    public const string ObjectPlayerMouse54 = "gml_Object_o_player_Mouse_54";
    public const string ObjectPlayerOther17 = "gml_Object_o_player_Other_17";
    public const string ObjectFloorTargetMouse53 = "gml_Object_o_floor_target_Mouse_53";
    public const string ObjectSettingsTabOther10 = "gml_Object_o_settings_tab_Other_10";
    public const string ObjectSettingsTabOther11 = "gml_Object_o_settings_tab_Other_11";
}
