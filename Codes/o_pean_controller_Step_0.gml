if (global.pean_pending_target == noone)
{
    exit;
}

if (room == global.mainMenuRoom
    || room != global.pean_pending_room
    || !instance_exists(o_player)
    || !instance_exists(global.pean_pending_target)
    || scr_getAgredMobsCount(true) > 0)
{
    scr_pean_clear_pending();
    exit;
}

// Wait until o_gui_context and o_gui_no_click are destroyed (matching vanilla o_delayed_move_grid's alarm[0] = 2)
// before issuing scr_player_move, which requires is_allow_actions().
if (!global.pean_pending_uses_context && global.pean_ambient_walk_delay > 0 && global.pean_pending_entry >= 0)
{
    if (instance_exists(o_gui_context) || instance_exists(o_gui_no_click))
    {
        exit;
    }

    global.pean_ambient_walk_delay--;
    if (global.pean_ambient_walk_delay > 0)
    {
        exit;
    }

    var playerInst = o_player.id;
    if (scr_pean_is_adjacent(playerInst, global.pean_pending_target))
    {
        var target = global.pean_pending_target;
        var entryIdx = global.pean_pending_entry;
        scr_pean_clear_pending();
        scr_pean_execute_pet(playerInst, target, entryIdx);
        exit;
    }

    if (!scr_pean_walk_ambient(playerInst, global.pean_pending_target, global.pean_pending_entry))
    {
        scr_pean_clear_pending();
    }
}
