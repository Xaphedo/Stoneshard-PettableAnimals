function scr_pean_write_last_buff_ts()
{
    var ts = round(argument0);
    global.pean_fallback_last_buff_ts = ts;

    if (variable_global_exists("saveDataMap") && ds_exists(global.saveDataMap, ds_type_map))
    {
        ds_map_replace(global.saveDataMap, __PEAN_SAVE_KEY__, ts);
    }
}
