function scr_pean_on_floor_left_press()
{
    if (global.pean_pending_target != noone && !global.pean_pending_uses_context && !instance_exists(o_gui_context))
    {
        scr_pean_clear_pending();
    }
}
