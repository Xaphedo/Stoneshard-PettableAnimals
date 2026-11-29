namespace PettableAnimals;

public static class ModConstants
{
    public const string ModTag = "PeAn";
    public const string ModTagLower = "pean";

    // Relative mod file paths
    public const string AnimalsConfigPath = "Config/animals.json";

    // Settings keys (collision-safe)
    public const string SettingDailySanity = "pean_dailySanity";
    public const string SettingDailyMorale = "pean_dailyMorale";
    public const string SettingCooldownHours = "pean_cooldownHours";
    public const string SettingAmbientProps = "pean_petAmbientProps";

    // SaveData.ModData keys (stored under global.saveDataMap["stoneforge_mods"], ignored by vanilla if uninstalled)
    public const string SaveKeyLastBuffTimestamp = "pean_lastBuffTimestamp";

    // Localization keys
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

    public const string LocAnimalGeneric = "pean_animal_generic";

    // Audio defaults
    public const int DefaultCooldownHours = 20;
    public const double DefaultDailySanity = 3.0;
    public const double DefaultDailyMorale = 5.0;
    public const double MaxSoundLockSeconds = 4.0;
}

/// <summary>
/// Vanilla Stoneshard symbol names verified against references/vanilla_gml/CodeEntries/ and GameData/objects.tsv.
/// </summary>
public static class VanillaSymbols
{
    // Objects & code events
    public const string ObjGuiContext = "o_gui_context";
    public const string ObjGuiNoClick = "o_gui_no_click";
    public const string ObjGuiParent = "c_GUI";
    public const string ObjController = "o_controller";
    public const string ObjTradeInventory = "o_trade_inventory";
    public const string ObjStashInventory = "o_stash_inventory";
    public const string ObjOpenBook = "o_open_book";
    public const string ObjSkillRepairItemMaster = "o_skill_repair_item_master";
    public const string ObjHorseAnimated = "o_horse_animated";
    public const string ObjSimpleAnimal = "c_simpleAnimal";

    public const string CodePlayerOther17 = "gml_Object_o_player_Other_17";
    public const string CodePlayerMouse54 = "gml_Object_o_player_Mouse_54";
    public const string CodeFloorTargetMouse53 = "gml_Object_o_floor_target_Mouse_53";

    // Context menu action keys
    public const string ContextExplore = "Explore";

    // Scripts
    public const string ScriptCreateContextMenu = "scr_create_context_menu";
    public const string ScriptDelayMoveGrid = "scr_delay_move_grid";
    public const string ScriptTileDistanceMin = "scr_tile_distance_min";
    public const string ScriptStopPlayer = "scr_stop_player";
    public const string ScriptSetSide = "scr_setside";
    public const string ScriptActionsLogUpdate = "scr_actionsLogUpdate";
    public const string ScriptIdGetName = "scr_id_get_name";
    public const string ScriptDialogTextChooseGender = "scr_dialog_text_choose_gender";
    public const string ScriptIsInFog = "scr_isInFog";
    public const string ScriptIsCutscene = "scr_is_cutscene";
    public const string ScriptIsAllowActions = "is_allow_actions";
    public const string ScriptCanPress = "can_press";
    public const string ScriptGridPathPlayer = "scr_grid_path_player";
    public const string ScriptAstarGetCell = "astar_get_cell";
    public const string ScriptPlayerMove = "scr_player_move";
    public const string ScriptAudioPlayAt = "scr_audio_play_at";

    // Psyche bucket keys (scr_psy_change)
    public const string PsyMoraleSituational = "MoraleSituational";
    public const string PsySanityLifestyle = "SanityLifestyle";

    // Instance variables
    public const string VarObjectIndex = "object_index";
    public const string VarContextTargetId = "context_target_id";
    public const string VarInterractEvent = "interract_event";
    public const string VarPlacelist = "placelist";
    public const string VarInGrid = "in_grid";
    public const string VarIsNeutral = "is_neutral";
    public const string VarState = "state";
    public const string VarHp = "HP";
    public const string VarVisible = "visible";
    public const string VarName = "name";
    public const string VarX = "x";
    public const string VarY = "y";
    public const string VarGridX = "grid_x";
    public const string VarGridY = "grid_y";
    public const string VarPath = "path";
    public const string VarNewGrid = "newgrid";
    public const string VarBboxLeft = "bbox_left";
    public const string VarBboxRight = "bbox_right";
    public const string VarBboxTop = "bbox_top";
    public const string VarBboxBottom = "bbox_bottom";

    // Globals
    public const string GlobalSkillActivate = "skill_activate";
    public const string GlobalLanguage = "language";
    public const string GlobalGuiMouseX = "guiMouseX";
    public const string GlobalGuiMouseY = "guiMouseY";

    // State values
    public const string StateKo = "KO";
    public const string StateAttack = "attack";
    public const string StateAlarm = "alarm";
    public const string StateFlee = "flee";
}
