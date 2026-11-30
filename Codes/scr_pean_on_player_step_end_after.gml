function scr_pean_on_player_step_end_after()
{
    var playerInst = argument0;
    if (global.pean_pending_target == noone || global.pean_pending_uses_context || global.pean_pending_entry < 0)
    {
        return;
    }

    if (playerInst == noone
        || !instance_exists(playerInst)
        || !instance_exists(global.pean_pending_target)
        || scr_getAgredMobsCount(true) > 0)
    {
        scr_pean_clear_pending();
        return;
    }

    if (global.pean_ambient_walk_delay > 0)
    {
        return;
    }

    // If path finished before reaching a real-time moving critter (c_simpleAnimal), repath up to 4 times.
    if (playerInst.path == -1)
    {
        var simpleIdx = asset_get_index("c_simpleAnimal");
        var isSimple = (simpleIdx >= 0 && (global.pean_pending_target.object_index == simpleIdx || object_is_ancestor(global.pean_pending_target.object_index, simpleIdx)));
        if (isSimple && global.pean_ambient_repath_count < 4)
        {
            global.pean_ambient_repath_count++;
            global.pean_ambient_walk_delay = 1;
            return;
        }

        scr_pean_clear_pending();
    }
}
