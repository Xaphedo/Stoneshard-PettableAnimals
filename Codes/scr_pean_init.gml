function scr_pean_init()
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

    global.pean_opening_ambient = noone;
    global.pean_active_snd_inst = -1;
    global.pean_active_snd_deadline = 0;
    global.pean_fallback_last_buff_ts = -1;
    global.pean_catalog_source = "default";
    global.pean_reload_status_inst = noone;

    if (!variable_global_exists("pean_match_cache") || !ds_exists(global.pean_match_cache, ds_type_map))
    {
        global.pean_match_cache = ds_map_create();
    }
    else
    {
        ds_map_clear(global.pean_match_cache);
    }

    if (!variable_global_exists("pean_stream_cache") || !ds_exists(global.pean_stream_cache, ds_type_map))
    {
        global.pean_stream_cache = ds_map_create();
    }
    else
    {
        scr_pean_cleanup_streams();
    }

    if (!variable_global_exists("pean_vanilla_snd_cache") || !ds_exists(global.pean_vanilla_snd_cache, ds_type_map))
    {
        global.pean_vanilla_snd_cache = ds_map_create();
    }
    else
    {
        ds_map_clear(global.pean_vanilla_snd_cache);
    }

    scr_pean_settings_load();
    scr_pean_catalog_load(false);

    if (!instance_exists(o_pean_controller))
    {
        instance_create_depth(0, 0, 0, o_pean_controller);
    }
}
