function scr_pean_on_pet_clicked()
{
    var target = argument0;
    if (!instance_exists(o_player) || target == noone || !instance_exists(target))
    {
        return;
    }

    if (scr_getAgredMobsCount(true) > 0)
    {
        return;
    }

    var playerInst = o_player.id;
    var entryIdx = scr_pean_registry_match(target);
    if (entryIdx < 0 || !scr_pean_is_pettable_now(target, entryIdx))
    {
        return;
    }

    if (scr_pean_is_adjacent(playerInst, target))
    {
        scr_pean_clear_pending();
        scr_pean_execute_pet(playerInst, target, entryIdx);
        return;
    }

    scr_pean_clear_pending();

    var supportsVanillaDelay = variable_instance_exists(target, "placelist") && variable_instance_exists(target, "in_grid");
    if (supportsVanillaDelay)
    {
        // Prevent vanilla o_player_Other_17 from firing a stale Dialog/Trade event_user on arrival.
        target.interract_event = -4;
        with (target)
        {
            scr_delay_move_grid();
        }

        global.pean_pending_target = target;
        global.pean_pending_entry = entryIdx;
        global.pean_pending_uses_context = true;
        global.pean_pending_room = room;
        return;
    }

    // Ambient props / minimal modded objects lack placelist/in_grid:
    // keep context_target_id = -4 and defer scr_player_move by 2 frames until o_gui_context / o_gui_no_click close.
    playerInst.context_target_id = -4;
    global.pean_pending_target = target;
    global.pean_pending_entry = entryIdx;
    global.pean_pending_uses_context = false;
    global.pean_pending_room = room;
    global.pean_ambient_walk_delay = 2;
    global.pean_ambient_repath_count = 0;
    global.pean_fallback_has_goal = false;
}
