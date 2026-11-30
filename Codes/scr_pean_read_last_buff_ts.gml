function scr_pean_read_last_buff_ts()
{
    if (variable_global_exists("saveDataMap") && ds_exists(global.saveDataMap, ds_type_map))
    {
        // Primary MSLE scalar key (ignored safely by vanilla if mod is removed)
        if (ds_map_exists(global.saveDataMap, __PEAN_SAVE_KEY__))
        {
            var val = ds_map_find_value(global.saveDataMap, __PEAN_SAVE_KEY__);
            if (is_real(val))
            {
                return round(val);
            }
        }

        // Read-only fallback for saves migrated from StoneForge (stoneforge_mods -> pettableanimals)
        if (ds_map_exists(global.saveDataMap, "stoneforge_mods"))
        {
            var sfMods = ds_map_find_value(global.saveDataMap, "stoneforge_mods");
            if (is_real(sfMods) && ds_exists(sfMods, ds_type_map) && ds_map_exists(sfMods, "pettableanimals"))
            {
                var peanMap = ds_map_find_value(sfMods, "pettableanimals");
                if (is_real(peanMap) && ds_exists(peanMap, ds_type_map) && ds_map_exists(peanMap, __PEAN_SAVE_KEY__))
                {
                    var sfVal = ds_map_find_value(peanMap, __PEAN_SAVE_KEY__);
                    if (is_real(sfVal))
                    {
                        return round(sfVal);
                    }
                }
            }
        }

        return -1;
    }

    return global.pean_fallback_last_buff_ts;
}
