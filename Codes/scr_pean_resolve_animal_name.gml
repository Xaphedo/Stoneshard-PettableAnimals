function scr_pean_resolve_animal_name()
{
    var target = argument0;
    var entryIdx = argument1;

    if (target != noone && instance_exists(target) && variable_instance_exists(target, "name"))
    {
        var raw = target.name;
        if (is_string(raw))
        {
            var s = string_trim(raw);
            var sLower = string_lower(s);
            if (string_length(s) > 0
                && sLower != "n/a"
                && sLower != "name[n/a]"
                && string_copy(s, 1, 2) != "o_")
            {
                return s;
            }
        }
    }

    if (entryIdx >= 0)
    {
        var entry = global.pean_animals[entryIdx];
        var nameKey = entry[4];
        if (is_string(nameKey) && nameKey != "")
        {
            var localized = ds_map_find_value_ext(global.color_hovers_text, nameKey, nameKey);
            if (localized != nameKey)
            {
                return localized;
            }
        }
    }

    return ds_map_find_value_ext(global.color_hovers_text, "pean_animal_generic", "Animal");
}
