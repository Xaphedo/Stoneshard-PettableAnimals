function scr_pean_clear_pending()
{
    global.pean_pending_target = noone;
    global.pean_pending_entry = -1;
    global.pean_pending_uses_context = false;
    global.pean_pending_room = -1;
    global.pean_ambient_walk_delay = 0;
    global.pean_ambient_repath_count = 0;
    global.pean_fallback_has_goal = false;
    global.pean_fallback_goal_x = 0;
    global.pean_fallback_goal_y = 0;
}
