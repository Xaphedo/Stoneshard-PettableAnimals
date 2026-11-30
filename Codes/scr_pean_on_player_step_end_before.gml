function scr_pean_on_player_step_end_before()
{
    var playerInst = argument0;
    if (global.pean_pending_target == noone || global.pean_pending_entry < 0)
    {
        return;
    }

    if (room != global.pean_pending_room
        || playerInst == noone
        || !instance_exists(playerInst)
        || !instance_exists(global.pean_pending_target)
        || scr_getAgredMobsCount(true) > 0)
    {
        scr_pean_clear_pending();
        return;
    }

    if (global.pean_pending_uses_context)
    {
        if (playerInst.context_target_id != global.pean_pending_target)
        {
            scr_pean_clear_pending();
            return;
        }
    }

    if (!scr_pean_is_adjacent(playerInst, global.pean_pending_target))
    {
        return;
    }

    var target = global.pean_pending_target;
    var entryIdx = global.pean_pending_entry;
    var clearVanillaTarget = global.pean_pending_uses_context;
    scr_pean_clear_pending();

    with (playerInst)
    {
        scr_stop_player();
        if (clearVanillaTarget)
        {
            context_target_id = -4;
        }
    }

    scr_pean_execute_pet(playerInst, target, entryIdx);
}
