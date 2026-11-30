function scr_pean_get_reload_status()
{
    var count = 0;
    if (variable_global_exists("pean_animals") && is_array(global.pean_animals))
    {
        count = array_length(global.pean_animals);
    }

    if (variable_global_exists("pean_catalog_source") && global.pean_catalog_source == "file")
    {
        return scr_pean_format_text("pean_setting_reload_status_file", string(count), undefined, undefined, false);
    }

    return scr_pean_format_text("pean_setting_reload_status_default", string(count), undefined, undefined, false);
}
