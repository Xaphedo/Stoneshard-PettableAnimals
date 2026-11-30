function scr_pean_catalog_load()
{
    var clearStreams = false;
    if (argument_count > 0)
    {
        clearStreams = argument[0];
    }

    if (clearStreams)
    {
        scr_pean_cleanup_streams();
    }

    if (variable_global_exists("pean_match_cache") && ds_exists(global.pean_match_cache, ds_type_map))
    {
        ds_map_clear(global.pean_match_cache);
    }

    var configPath = "";
    var relPath = "mods/PettableAnimals/Config/animals.json";
    var progPath = program_directory + relPath;
    if (file_exists(relPath))
    {
        configPath = relPath;
    }
    else if (file_exists(progPath))
    {
        configPath = progPath;
    }

    if (configPath != "")
    {
        var fh = file_text_open_read(configPath);
        if (fh != -1)
        {
            var rawJson = "";
            while (!file_text_eof(fh))
            {
                rawJson += file_text_readln(fh);
            }
            file_text_close(fh);

            // Strip UTF-8 BOM if present
            if (string_length(rawJson) > 0 && ord(string_char_at(rawJson, 1)) == 65279)
            {
                rawJson = string_delete(rawJson, 1, 1);
            }

            if (string_length(string_trim(rawJson)) > 0)
            {
                // json_decode safely returns -1 on malformed JSON instead of throwing an uncaught exception.
                var rootMap = json_decode(rawJson);
                if (rootMap != -1 && ds_exists(rootMap, ds_type_map))
                {
                    var loadedDefaults = [];
                    if (ds_map_exists(rootMap, "defaultSounds"))
                    {
                        var defList = ds_map_find_value(rootMap, "defaultSounds");
                        if (is_real(defList) && ds_exists(defList, ds_type_list))
                        {
                            var defLen = ds_list_size(defList);
                            for (var d = 0; d < defLen; d++)
                            {
                                var dsVal = ds_list_find_value(defList, d);
                                if (is_string(dsVal) && string_length(string_trim(dsVal)) > 0)
                                {
                                    array_push(loadedDefaults, string_trim(dsVal));
                                }
                            }
                        }
                    }

                    var loadedAnimals = [];
                    if (ds_map_exists(rootMap, "animals"))
                    {
                        var animList = ds_map_find_value(rootMap, "animals");
                        if (is_real(animList) && ds_exists(animList, ds_type_list))
                        {
                            var animLen = ds_list_size(animList);
                            for (var i = 0; i < animLen; i++)
                            {
                                var itemMap = ds_list_find_value(animList, i);
                                if (!is_real(itemMap) || !ds_exists(itemMap, ds_type_map))
                                {
                                    continue;
                                }
                                if (!ds_map_exists(itemMap, "object"))
                                {
                                    continue;
                                }

                                var objVal = ds_map_find_value(itemMap, "object");
                                if (!is_string(objVal))
                                {
                                    continue;
                                }
                                var objName = string_trim(objVal);
                                if (objName == "")
                                {
                                    continue;
                                }

                                var incChildren = true;
                                if (ds_map_exists(itemMap, "includeChildren"))
                                {
                                    var icv = ds_map_find_value(itemMap, "includeChildren");
                                    if (is_bool(icv) || is_real(icv))
                                    {
                                        incChildren = (icv != 0);
                                    }
                                }

                                var reqNeutral = true;
                                if (ds_map_exists(itemMap, "requireNeutral"))
                                {
                                    var rnv = ds_map_find_value(itemMap, "requireNeutral");
                                    if (is_bool(rnv) || is_real(rnv))
                                    {
                                        reqNeutral = (rnv != 0);
                                    }
                                }

                                var isAmb = false;
                                if (ds_map_exists(itemMap, "isAmbientProp"))
                                {
                                    var iav = ds_map_find_value(itemMap, "isAmbientProp");
                                    if (is_bool(iav) || is_real(iav))
                                    {
                                        isAmb = (iav != 0);
                                    }
                                }

                                var nameKey = "";
                                if (ds_map_exists(itemMap, "nameKey"))
                                {
                                    var nkv = ds_map_find_value(itemMap, "nameKey");
                                    if (is_string(nkv))
                                    {
                                        nameKey = string_trim(nkv);
                                    }
                                }

                                var sndArr = [];
                                if (ds_map_exists(itemMap, "sounds"))
                                {
                                    var sList = ds_map_find_value(itemMap, "sounds");
                                    if (is_real(sList) && ds_exists(sList, ds_type_list))
                                    {
                                        var sLen = ds_list_size(sList);
                                        for (var k = 0; k < sLen; k++)
                                        {
                                            var sv = ds_list_find_value(sList, k);
                                            if (is_string(sv) && string_length(string_trim(sv)) > 0)
                                            {
                                                array_push(sndArr, string_trim(sv));
                                            }
                                        }
                                    }
                                }

                                array_push(loadedAnimals, [objName, incChildren, reqNeutral, isAmb, nameKey, sndArr, -2]);
                            }
                        }
                    }

                    ds_map_destroy(rootMap);

                    if (array_length(loadedAnimals) > 0)
                    {
                        global.pean_default_sounds = loadedDefaults;
                        global.pean_animals = loadedAnimals;
                        global.pean_catalog_source = "file";
                        return true;
                    }
                }
            }
        }
    }

    scr_pean_catalog_baked();
    global.pean_catalog_source = "default";
    return false;
}
