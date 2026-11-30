scr_pean_cleanup_streams();
if (variable_global_exists("pean_match_cache") && ds_exists(global.pean_match_cache, ds_type_map))
{
    ds_map_destroy(global.pean_match_cache);
}
if (variable_global_exists("pean_stream_cache") && ds_exists(global.pean_stream_cache, ds_type_map))
{
    ds_map_destroy(global.pean_stream_cache);
}
if (variable_global_exists("pean_vanilla_snd_cache") && ds_exists(global.pean_vanilla_snd_cache, ds_type_map))
{
    ds_map_destroy(global.pean_vanilla_snd_cache);
}
