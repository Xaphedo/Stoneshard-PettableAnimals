event_inherited();
text = ds_map_find_value_ext(global.color_hovers_text, "pean_setting_ambient_label", "Pettable ambient animals");
selected = !(variable_global_exists("pean_petAmbientProps") && !global.pean_petAmbientProps);
simpleHoverText = ds_map_find_value_ext(global.color_hovers_text, "pean_setting_ambient_tooltip", "");
drawHover = (simpleHoverText != "");
