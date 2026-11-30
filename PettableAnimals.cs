#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using ModShardLauncher;
using ModShardLauncher.Mods;
using PettableAnimals.Config;
using UndertaleModLib.Models;

namespace PettableAnimals;

public class PettableAnimals : Mod
{
    public override string Author => "Xaphedo";
    public override string Name => "Pettable Animals";
    public override string Description => "Right-click friendly animals to pet them and gain a small periodic Situational Morale and Lifestyle Sanity boost.";
    public override string ShortDesc => "Pet friendly animals for a periodic Morale and Sanity boost.";
    public override string Version => "2.0.0.0";
    public override string TargetVersion => "0.9.3.14";

    public override void PatchMod()
    {
        string? overrideDir = ResolveOverrideDirectory();
        AnimalCatalog catalog = AnimalCatalog.Load(overrideDir);
        LocalizationBundle localization = LocalizationBundle.Load(overrideDir);

        // 1. Inject all localized PettableAnimals strings into table_gui (global.color_hovers_text).
        PatchLocalizationTables(localization);

        // 2. Register custom objects before GML functions that reference them.
        UndertaleGameObject controllerObj = RegisterCustomObjects();

        // 3. Register PeAn-tagged GML functions (one function per .gml file, leaf helpers first).
        RegisterGmlFunctions(catalog);

        // 4. Attach events that invoke scr_pean_* scripts now that all functions exist.
        Msl.AddNewEvent(controllerObj, ModFiles.GetCode("o_pean_controller_Step_0.gml"), EventType.Step, 0);
        Msl.AddNewEvent(controllerObj, ModFiles.GetCode("o_pean_controller_CleanUp_0.gml"), EventType.CleanUp, 0);
        Msl.AddNewEvent("o_slider_pean_setting", ModFiles.GetCode("o_slider_pean_setting_Other_10.gml"), EventType.Other, 10);
        Msl.AddNewEvent("o_slider_pean_setting", ModFiles.GetCode("o_slider_pean_setting_Other_11.gml"), EventType.Other, 11);
        Msl.AddNewEvent("o_checkbox_pean_ambient", ModFiles.GetCode("o_checkbox_pean_ambient_Other_11.gml"), EventType.Other, 11);
        Msl.AddNewEvent("o_button_pean_reload", ModFiles.GetCode("o_button_pean_reload_Other_10.gml"), EventType.Other, 10);

        // 5. Patch vanilla hooks cleanly via Msl.LoadGML + verified MatchFrom/MatchAll anchors (zero raw assembly iterators).
        PatchVanillaHooks();
    }

    private string? ResolveOverrideDirectory()
    {
        // Optional patch-time override folder next to the .sml (e.g. Mods/PettableAnimals/)
        if (ModFiles != null && !string.IsNullOrEmpty(ModFiles.Path))
        {
            string? modDir = Path.GetDirectoryName(ModFiles.Path);
            if (!string.IsNullOrEmpty(modDir))
            {
                string sidecarDir = Path.Combine(modDir, "PettableAnimals");
                if (Directory.Exists(sidecarDir))
                    return sidecarDir;
            }
        }

        // Fall back to ModSources/PettableAnimals when patching locally during development.
        if (!string.IsNullOrEmpty(ModLoader.ModSourcesPath))
        {
            string sourceDir = Path.Combine(ModLoader.ModSourcesPath, "PettableAnimals");
            if (Directory.Exists(sourceDir))
                return sourceDir;
        }

        return null;
    }

    private static void PatchLocalizationTables(LocalizationBundle localization)
    {
        InjectIntoTextSection(VanillaSymbols.TableGui, localization, ModConstants.AllLocalizationKeys);
    }

    private static void InjectIntoTextSection(string tableScriptName, LocalizationBundle localization, string[] keysToInsert)
    {
        List<string> table = ModLoader.GetTable(tableScriptName)
            ?? throw new InvalidOperationException($"[PeAn] Failed to load vanilla table '{tableScriptName}'.");

        if (table.Count == 0)
        {
            throw new InvalidOperationException($"[PeAn] Vanilla table '{tableScriptName}' is empty.");
        }

        string headerRow = table[0];
        int headerSemis = CountChar(headerRow, ';');
        if (headerSemis < 2)
        {
            throw new InvalidOperationException(
                $"[PeAn] Invalid header in '{tableScriptName}': expected at least 2 semicolons, found {headerSemis}.");
        }

        string[] headerColumns = headerRow.Split(';');
        bool hasTrailingDelimiter = headerRow.EndsWith(";", StringComparison.Ordinal);

        var rowsToInsert = new List<string>(keysToInsert.Length);
        foreach (string key in keysToInsert)
        {
            rowsToInsert.Add(localization.BuildTableRow(key, headerColumns, hasTrailingDelimiter));
        }

        // Remove any previously injected PeAn rows to stay idempotent.
        table.RemoveAll(row => row.StartsWith(ModConstants.ModTagLower + "_", StringComparison.Ordinal));

        int endIndex = table.FindIndex(row => row.StartsWith(VanillaSymbols.TableTextEndMarker, StringComparison.Ordinal));
        if (endIndex < 0)
        {
            throw new InvalidOperationException(
                $"[PeAn] Could not find '{VanillaSymbols.TableTextEndMarker}' marker in '{tableScriptName}'.");
        }

        table.InsertRange(endIndex, rowsToInsert);
        ModLoader.SetTable(table, tableScriptName);
    }

    private UndertaleGameObject RegisterCustomObjects()
    {
        UndertaleGameObject controllerObj = Msl.AddObject("o_pean_controller", isVisible: false, isPersistent: true, isAwake: true);

        UndertaleGameObject sliderObj = Msl.AddObject("o_slider_pean_setting", "s_music_slide", "o_slider", isVisible: true, isPersistent: false, isAwake: true);
        Msl.AddNewEvent(sliderObj, ModFiles.GetCode("o_slider_pean_setting_Create_0.gml"), EventType.Create, 0);
        Msl.AddNewEvent(sliderObj, ModFiles.GetCode("o_slider_pean_setting_Step_0.gml"), EventType.Step, 0);
        Msl.AddNewEvent(sliderObj, ModFiles.GetCode("o_slider_pean_setting_CleanUp_0.gml"), EventType.CleanUp, 0);

        UndertaleGameObject ambientCheckbox = Msl.AddObject("o_checkbox_pean_ambient", "s_point", "o_checkbox", isVisible: true, isPersistent: false, isAwake: true);
        Msl.AddNewEvent(ambientCheckbox, ModFiles.GetCode("o_checkbox_pean_ambient_Create_0.gml"), EventType.Create, 0);

        UndertaleGameObject reloadBtn = Msl.AddObject("o_button_pean_reload", "s_point", "o_button", isVisible: true, isPersistent: false, isAwake: true);
        Msl.AddNewEvent(reloadBtn, ModFiles.GetCode("o_button_pean_reload_Create_0.gml"), EventType.Create, 0);
        Msl.AddNewEvent(reloadBtn, ModFiles.GetCode("o_button_pean_reload_Draw_0.gml"), EventType.Draw, 0);
        Msl.AddNewEvent(reloadBtn, ModFiles.GetCode("o_button_pean_reload_Step_0.gml"), EventType.Step, 0);
        Msl.AddNewEvent(reloadBtn, ModFiles.GetCode("o_button_pean_reload_CleanUp_0.gml"), EventType.CleanUp, 0);

        UndertaleGameObject statusText = Msl.AddObject("o_text_pean_status", "s_point", "o_guiSimple", isVisible: true, isPersistent: false, isAwake: true);
        Msl.AddNewEvent(statusText, ModFiles.GetCode("o_text_pean_status_Create_0.gml"), EventType.Create, 0);
        Msl.AddNewEvent(statusText, ModFiles.GetCode("o_text_pean_status_Draw_0.gml"), EventType.Draw, 0);

        return controllerObj;
    }

    private void RegisterGmlFunctions(AnimalCatalog catalog)
    {
        // Order: leaf helpers first, then callers.
        AddTemplatedFunction("scr_pean_settings_load.gml", "scr_pean_settings_load", catalog);
        AddTemplatedFunction("scr_pean_settings_save.gml", "scr_pean_settings_save", catalog);
        AddTemplatedFunction("scr_pean_settings_reset.gml", "scr_pean_settings_reset", catalog);
        AddPlainFunction("scr_pean_cleanup_streams.gml", "scr_pean_cleanup_streams");
        AddTemplatedFunction("scr_pean_catalog_baked.gml", "scr_pean_catalog_baked", catalog);
        AddPlainFunction("scr_pean_catalog_load.gml", "scr_pean_catalog_load");
        AddPlainFunction("scr_pean_init.gml", "scr_pean_init");

        AddPlainFunction("scr_pean_format_text.gml", "scr_pean_format_text");
        AddPlainFunction("scr_pean_hour_plural_key.gml", "scr_pean_hour_plural_key");
        AddPlainFunction("scr_pean_get_reload_status.gml", "scr_pean_get_reload_status");

        AddPlainFunction("scr_pean_resolve_entry_index.gml", "scr_pean_resolve_entry_index");
        AddPlainFunction("scr_pean_registry_match.gml", "scr_pean_registry_match");
        AddPlainFunction("scr_pean_is_pettable_now.gml", "scr_pean_is_pettable_now");
        AddPlainFunction("scr_pean_is_adjacent.gml", "scr_pean_is_adjacent");
        AddPlainFunction("scr_pean_clear_pending.gml", "scr_pean_clear_pending");

        AddPlainFunction("scr_pean_sound_is_busy.gml", "scr_pean_sound_is_busy");
        AddPlainFunction("scr_pean_resolve_sound.gml", "scr_pean_resolve_sound");
        AddTemplatedFunction("scr_pean_play_sound.gml", "scr_pean_play_sound", catalog);

        AddTemplatedFunction("scr_pean_read_last_buff_ts.gml", "scr_pean_read_last_buff_ts", catalog);
        AddTemplatedFunction("scr_pean_write_last_buff_ts.gml", "scr_pean_write_last_buff_ts", catalog);
        AddPlainFunction("scr_pean_resolve_animal_name.gml", "scr_pean_resolve_animal_name");
        AddPlainFunction("scr_pean_execute_pet.gml", "scr_pean_execute_pet");

        AddPlainFunction("scr_pean_try_shortest_path.gml", "scr_pean_try_shortest_path");
        AddPlainFunction("scr_pean_walk_ambient.gml", "scr_pean_walk_ambient");
        AddPlainFunction("scr_pean_find_ambient_at.gml", "scr_pean_find_ambient_at");

        AddPlainFunction("scr_pean_context_menu_inject.gml", "scr_pean_context_menu_inject");
        AddPlainFunction("scr_pean_on_pet_clicked.gml", "scr_pean_on_pet_clicked");
        AddPlainFunction("scr_pean_on_global_right_press.gml", "scr_pean_on_global_right_press");
        AddPlainFunction("scr_pean_on_floor_left_press.gml", "scr_pean_on_floor_left_press");
        AddPlainFunction("scr_pean_on_player_step_end_before.gml", "scr_pean_on_player_step_end_before");
        AddPlainFunction("scr_pean_on_player_step_end_after.gml", "scr_pean_on_player_step_end_after");

        AddPlainFunction("scr_pean_settings_ui.gml", "scr_pean_settings_ui");
    }

    private void AddPlainFunction(string gmlFileName, string functionName)
    {
        Msl.AddFunction(ModFiles.GetCode(gmlFileName), functionName);
    }

    private void AddTemplatedFunction(string gmlFileName, string functionName, AnimalCatalog catalog)
    {
        string gml = catalog.ApplyTemplate(ModFiles.GetCode(gmlFileName));
        Msl.AddFunction(gml, functionName);
    }

    private static void PatchVanillaHooks()
    {
        // 1. Boot initialization in o_dataLoader_Other_10 (right before instance_destroy()).
        Msl.LoadGML(VanillaSymbols.ObjectDataLoaderOther10)
            .MatchFrom("texture_prefetch(\"GUI\")")
            .InsertBelow("scr_pean_init();")
            .Save();

        // 2. Context menu injection in scr_create_context_menu (right before empty-check & width calculation).
        Msl.LoadGML(VanillaSymbols.ScriptCreateContextMenu)
            .MatchFrom("_size = ds_list_size(context_name)")
            .InsertAbove("scr_pean_context_menu_inject(id);")
            .Save();

        // 3. Context button click dispatch in o_context_button_Mouse_4 (inside if (is_activate && instance_exists(interact_id)), right before closing guiParent).
        Msl.LoadGML(VanillaSymbols.ObjectContextButtonMouse4)
            .MatchFrom("with (guiParent)")
            .InsertAbove("if (func == \"PeAn_Pet\")\n{\n    scr_pean_on_pet_clicked(interact_id);\n}")
            .Save();

        // 4. Ambient animal right-click detection in o_player_Mouse_54 (before vanilla water-drink check).
        Msl.LoadGML(VanillaSymbols.ObjectPlayerMouse54)
            .MatchAll()
            .InsertAbove("if (scr_pean_on_global_right_press(id))\n{\n    exit;\n}")
            .Save();

        // 5. Walk-to-pet arrival & moving critter repath hooks in o_player_Other_17.
        Msl.LoadGML(VanillaSymbols.ObjectPlayerOther17)
            .MatchAll()
            .InsertAbove("scr_pean_on_player_step_end_before(id);")
            .MatchFrom("force_stop = false")
            .InsertBelow("scr_pean_on_player_step_end_after(id);")
            .Save();

        // 6. Cancel pending ambient walk on manual left-click in o_floor_target_Mouse_53.
        Msl.LoadGML(VanillaSymbols.ObjectFloorTargetMouse53)
            .MatchAll()
            .InsertAbove("scr_pean_on_floor_left_press();")
            .Save();

        // 7. Settings -> MODS tab UI and Defaults reset (hooked via o_settings_tab so it works even though MSLE creates o_msl_menu_mod after PatchMod).
        Msl.LoadGML(VanillaSymbols.ObjectSettingsTabOther10)
            .MatchFrom("global.settingsMenuTab = object_index")
            .InsertBelow("if (object_get_name(object_index) == \"o_msl_menu_mod\")\n{\n    scr_pean_settings_ui(guiParent.rightContainer, guiParent.rightContainerWidth - 10, guiParent.depth);\n}")
            .Save();

        Msl.LoadGML(VanillaSymbols.ObjectSettingsTabOther11)
            .MatchAll()
            .InsertBelow("if (object_get_name(object_index) == \"o_msl_menu_mod\")\n{\n    scr_pean_settings_reset();\n}")
            .Save();
    }

    private static int CountChar(string text, char c)
    {
        int count = 0;
        for (int i = 0; i < text.Length; i++)
        {
            if (text[i] == c)
                count++;
        }
        return count;
    }
}
