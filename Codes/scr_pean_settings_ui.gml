function scr_pean_settings_ui()
{
    var parentContainer = argument0;
    var headerWidth = argument1;
    var uiDepth = argument2;

    var sectionContainer = scr_guiCreateContainer(parentContainer, o_guiContainerEmpty, uiDepth, 0, 0, 2);
    var headerInst = scr_guiCreateSimple(sectionContainer, o_settings_menu_header, uiDepth - 1);
    headerInst.text = "Pettable Animals";
    headerInst.image_xscale = headerWidth;
    headerInst.image_yscale = 26;
    scr_guiSizeUpdate(headerInst, headerInst.image_xscale, headerInst.image_yscale);

    var buttonsContainer = scr_guiCreateContainer(sectionContainer, o_guiContainerEmpty, uiDepth, 0, 0, 2);
    scr_guiContainerSpaceUpdate(buttonsContainer, 5, 4, 0, 4);
    scr_guiContainerChildrenSpaceUpdate(buttonsContainer, 0, 10);

    var labelColor = make_colour_rgb(149, 121, 106);

    // 1. Situational Morale boost slider (0..30, +X%)
    var moraleLabel = ds_map_find_value_ext(global.color_hovers_text, "pean_setting_morale_label", "Situational Morale boost");
    var moraleTip = ds_map_find_value_ext(global.color_hovers_text, "pean_setting_morale_tooltip", "");
    var moraleGroup = scr_guiCreateContainer(buttonsContainer, o_guiContainerEmpty, uiDepth, 0, 0, 2);
    scr_guiContainerChildrenSpaceUpdate(moraleGroup, 0, 4);
    scr_guiCreateText(moraleGroup, uiDepth - 1, 0, 0, moraleLabel, labelColor);
    var moraleBarRow = scr_guiCreateContainer(moraleGroup, o_guiContainerEmpty, uiDepth, 0, 0);
    scr_guiSizeUpdate(moraleBarRow, headerWidth, 16);
    var moraleBar = scr_guiCreateContainer(moraleBarRow, o_music_bar, uiDepth - 1, 0, 3);
    var moraleSlider = scr_guiCreateInteractive(moraleBar, o_slider_pean_setting, uiDepth - 2);
    moraleBar.slider = moraleSlider;
    moraleSlider.settingKind = 0;
    moraleSlider.valueMin = 0;
    moraleSlider.valueMax = 30;
    moraleSlider.fixed = true;
    moraleSlider.fixedSteps = 30;
    moraleSlider.simpleHoverText = moraleTip;
    moraleSlider.positionPercent = clamp(global.pean_dailyMorale, 0, 30) / 30;
    with (moraleSlider)
    {
        event_user(1);
        peanReady = true;
    }

    // 2. Lifestyle Sanity boost slider (0..30, +X%)
    var sanityLabel = ds_map_find_value_ext(global.color_hovers_text, "pean_setting_sanity_label", "Lifestyle Sanity boost");
    var sanityTip = ds_map_find_value_ext(global.color_hovers_text, "pean_setting_sanity_tooltip", "");
    var sanityGroup = scr_guiCreateContainer(buttonsContainer, o_guiContainerEmpty, uiDepth, 0, 0, 2);
    scr_guiContainerChildrenSpaceUpdate(sanityGroup, 0, 4);
    scr_guiCreateText(sanityGroup, uiDepth - 1, 0, 0, sanityLabel, labelColor);
    var sanityBarRow = scr_guiCreateContainer(sanityGroup, o_guiContainerEmpty, uiDepth, 0, 0);
    scr_guiSizeUpdate(sanityBarRow, headerWidth, 16);
    var sanityBar = scr_guiCreateContainer(sanityBarRow, o_music_bar, uiDepth - 1, 0, 3);
    var sanitySlider = scr_guiCreateInteractive(sanityBar, o_slider_pean_setting, uiDepth - 2);
    sanityBar.slider = sanitySlider;
    sanitySlider.settingKind = 1;
    sanitySlider.valueMin = 0;
    sanitySlider.valueMax = 30;
    sanitySlider.fixed = true;
    sanitySlider.fixedSteps = 30;
    sanitySlider.simpleHoverText = sanityTip;
    sanitySlider.positionPercent = clamp(global.pean_dailySanity, 0, 30) / 30;
    with (sanitySlider)
    {
        event_user(1);
        peanReady = true;
    }

    // 3. Boost cooldown slider (0..48, Xh)
    var cdLabel = ds_map_find_value_ext(global.color_hovers_text, "pean_setting_cooldown_label", "Boost cooldown (hours)");
    var cdTip = ds_map_find_value_ext(global.color_hovers_text, "pean_setting_cooldown_tooltip", "");
    var cdGroup = scr_guiCreateContainer(buttonsContainer, o_guiContainerEmpty, uiDepth, 0, 0, 2);
    scr_guiContainerChildrenSpaceUpdate(cdGroup, 0, 4);
    scr_guiCreateText(cdGroup, uiDepth - 1, 0, 0, cdLabel, labelColor);
    var cdBarRow = scr_guiCreateContainer(cdGroup, o_guiContainerEmpty, uiDepth, 0, 0);
    scr_guiSizeUpdate(cdBarRow, headerWidth, 16);
    var cdBar = scr_guiCreateContainer(cdBarRow, o_music_bar, uiDepth - 1, 0, 3);
    var cdSlider = scr_guiCreateInteractive(cdBar, o_slider_pean_setting, uiDepth - 2);
    cdBar.slider = cdSlider;
    cdSlider.settingKind = 2;
    cdSlider.valueMin = 0;
    cdSlider.valueMax = 48;
    cdSlider.fixed = true;
    cdSlider.fixedSteps = 48;
    cdSlider.simpleHoverText = cdTip;
    cdSlider.positionPercent = clamp(global.pean_cooldownHours, 0, 48) / 48;
    with (cdSlider)
    {
        event_user(1);
        peanReady = true;
    }

    // 4. Pettable ambient animals checkbox
    scr_guiCreateCheckbox(buttonsContainer, o_checkbox_pean_ambient, uiDepth - 1);

    // 5. Live reload animals.json button + status line
    var reloadGroup = scr_guiCreateContainer(buttonsContainer, o_guiContainerEmpty, uiDepth, 0, 0, 2);
    scr_guiContainerSpaceUpdate(reloadGroup, 0, 2, 0, 0);
    scr_guiContainerChildrenSpaceUpdate(reloadGroup, 0, 4);
    var reloadBtn = scr_guiCreateInteractive(reloadGroup, o_button_pean_reload, uiDepth - 1, 0, 0);
    var statusInst = scr_guiCreateSimple(reloadGroup, o_text_pean_status, uiDepth - 1, 0, 0);
    statusInst.statusText = scr_pean_get_reload_status();
    reloadBtn.statusInst = statusInst;
}
