function scr_pean_resolve_sound()
{
    var spec = argument0;
    if (!is_string(spec))
    {
        return [-1, false];
    }

    spec = string_trim(spec);
    if (spec == "")
    {
        return [-1, false];
    }

    var specLower = string_lower(spec);
    var specLen = string_length(specLower);
    var isOgg = (specLen > 4 && string_copy(specLower, specLen - 3, 4) == ".ogg");

    if (isOgg)
    {
        // Normalize slashes and extract basename + stem
        var normalized = string_replace_all(spec, "\\", "/");
        var baseName = normalized;
        var lastSlash = 0;
        for (var i = 1; i <= string_length(normalized); i++)
        {
            if (string_char_at(normalized, i) == "/")
            {
                lastSlash = i;
            }
        }
        if (lastSlash > 0)
        {
            baseName = string_delete(normalized, 1, lastSlash);
        }

        // 1. Check external runtime override / custom .ogg in mods/PettableAnimals/Assets/Sounds/ or Assets/<spec>
        var extPath = "";
        var cand1 = "mods/PettableAnimals/Assets/Sounds/" + baseName;
        var cand2 = program_directory + cand1;
        var cand3 = "mods/PettableAnimals/Assets/" + normalized;
        var cand4 = program_directory + cand3;

        if (file_exists(cand1))
        {
            extPath = cand1;
        }
        else if (file_exists(cand2))
        {
            extPath = cand2;
        }
        else if (file_exists(cand3))
        {
            extPath = cand3;
        }
        else if (file_exists(cand4))
        {
            extPath = cand4;
        }

        if (extPath != "")
        {
            var cacheKey = string_lower(extPath);
            if (ds_map_exists(global.pean_stream_cache, cacheKey))
            {
                var cachedStream = ds_map_find_value(global.pean_stream_cache, cacheKey);
                if (cachedStream >= 0 && audio_exists(cachedStream))
                {
                    return [cachedStream, true];
                }
            }

            var loadedStream = audio_create_stream(extPath);
            if (loadedStream >= 0 && audio_exists(loadedStream))
            {
                ds_map_replace(global.pean_stream_cache, cacheKey, loadedStream);
                return [loadedStream, true];
            }
            else
            {
                ds_map_replace(global.pean_stream_cache, cacheKey, -1);
            }
        }

        // 2. Fallback to MSLE embedded SFX asset (Sounds/SFX/<file>.ogg -> snd_PettableAnimals_<stem>)
        var stem = string_copy(baseName, 1, string_length(baseName) - 4);
        var embeddedName = "snd_PettableAnimals_" + stem;
        var embId = asset_get_index(embeddedName);
        if (embId >= 0 && audio_exists(embId))
        {
            return [embId, false];
        }

        return [-1, false];
    }

    // 3. Vanilla sound asset
    if (ds_map_exists(global.pean_vanilla_snd_cache, spec))
    {
        var cachedVanilla = ds_map_find_value(global.pean_vanilla_snd_cache, spec);
        return [cachedVanilla, false];
    }

    var vanillaId = asset_get_index(spec);
    if (vanillaId >= 0 && audio_exists(vanillaId))
    {
        ds_map_replace(global.pean_vanilla_snd_cache, spec, vanillaId);
        return [vanillaId, false];
    }

    ds_map_replace(global.pean_vanilla_snd_cache, spec, -1);
    return [-1, false];
}
