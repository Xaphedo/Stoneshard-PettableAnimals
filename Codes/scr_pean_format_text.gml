function scr_pean_format_text()
{
    var locKey = argument[0];
    var text = ds_map_find_value_ext(global.color_hovers_text, locKey, locKey);
    if (text == locKey)
    {
        return text;
    }

    if (argument_count > 1 && !is_undefined(argument[1]))
    {
        text = string_replace_all(text, "{0}", string(argument[1]));
    }
    if (argument_count > 2 && !is_undefined(argument[2]))
    {
        text = string_replace_all(text, "{1}", string(argument[2]));
    }
    if (argument_count > 3 && !is_undefined(argument[3]))
    {
        text = string_replace_all(text, "{2}", string(argument[3]));
    }

    var doGender = false;
    if (argument_count > 4)
    {
        doGender = argument[4];
    }

    if (doGender && variable_global_exists("language") && global.language == 6)
    {
        if (string_pos(" / ", text) > 0 || string_pos("[", text) > 0)
        {
            var resolved = scr_dialog_text_choose_gender(text);
            if (is_string(resolved) && string_length(resolved) > 0)
            {
                return resolved;
            }
        }
    }

    return text;
}
