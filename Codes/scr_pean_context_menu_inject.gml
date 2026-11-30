function scr_pean_context_menu_inject()
{
    var menuInst = argument0;
    if (menuInst == noone || !instance_exists(menuInst))
    {
        return;
    }

    var target = menuInst.interact_id;
    if (target == noone || !instance_exists(target))
    {
        return;
    }

    var openedAmbient = (global.pean_opening_ambient != noone && target == global.pean_opening_ambient);
    var entryIdx = scr_pean_registry_match(target);

    if (openedAmbient)
    {
        // Strip the "Explore" placeholder pair used to pass vanilla scr_create_context_menu safety checks.
        var cName = menuInst.context_name;
        var cDesc = menuInst.context_desc;
        var pos = 0;
        while (pos + 1 < ds_list_size(cName))
        {
            if (ds_list_find_value(cName, pos) == "Explore")
            {
                ds_list_delete(cName, pos);
                ds_list_delete(cName, pos);
                if (pos + 1 < ds_list_size(cDesc))
                {
                    ds_list_delete(cDesc, pos);
                    ds_list_delete(cDesc, pos);
                }
            }
            else
            {
                pos += 2;
            }
        }
    }

    if (entryIdx < 0)
    {
        return;
    }

    var entry = global.pean_animals[entryIdx];
    if (entry[3] && !global.pean_petAmbientProps)
    {
        return;
    }

    if (!scr_pean_is_pettable_now(target, entryIdx))
    {
        return;
    }

    var inCombat = (instance_exists(o_player) && scr_getAgredMobsCount(true) > 0);
    var enabledVal = inCombat ? 0 : 1;
    var hoverVal = inCombat
        ? ds_map_find_value_ext(global.color_hovers_text, "pean_context_pet_combat_hover", "Cannot pet animals while in combat.")
        : 0;
    var petLabel = ds_map_find_value_ext(global.color_hovers_text, "pean_context_pet", "Pet");

    // Insert at index 0: context_name stores [func, label], context_desc stores [enabled, hover].
    ds_list_insert(menuInst.context_name, 0, petLabel);
    ds_list_insert(menuInst.context_name, 0, "PeAn_Pet");
    ds_list_insert(menuInst.context_desc, 0, hoverVal);
    ds_list_insert(menuInst.context_desc, 0, enabledVal);
}
