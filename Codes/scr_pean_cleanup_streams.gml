function scr_pean_cleanup_streams()
{
    if (variable_global_exists("pean_stream_cache") && ds_exists(global.pean_stream_cache, ds_type_map))
    {
        var key = ds_map_find_first(global.pean_stream_cache);
        while (!is_undefined(key))
        {
            var sndId = ds_map_find_value(global.pean_stream_cache, key);
            if (is_real(sndId) && sndId >= 0)
            {
                audio_destroy_stream(sndId);
            }
            key = ds_map_find_next(global.pean_stream_cache, key);
        }
        ds_map_clear(global.pean_stream_cache);
    }
    global.pean_active_snd_inst = -1;
    global.pean_active_snd_deadline = 0;
}
