function scr_pean_registry_match()
{
    var target = argument0;
    if (target == noone || !instance_exists(target))
    {
        return -1;
    }

    var objIdx = target.object_index;
    if (objIdx < 0)
    {
        return -1;
    }

    if (ds_map_exists(global.pean_match_cache, objIdx))
    {
        return ds_map_find_value(global.pean_match_cache, objIdx);
    }

    var objName = object_get_name(objIdx);
    var matchedIdx = -1;
    var count = array_length(global.pean_animals);

    for (var i = 0; i < count; i++)
    {
        var entry = global.pean_animals[i];
        var entryObjIdx = scr_pean_resolve_entry_index(i);

        if (entryObjIdx >= 0 && objIdx == entryObjIdx)
        {
            matchedIdx = i;
            break;
        }

        if (is_string(objName) && objName == entry[0])
        {
            entry[6] = objIdx;
            global.pean_animals[i] = entry;
            matchedIdx = i;
            break;
        }

        if (entry[1] && entryObjIdx >= 0 && object_is_ancestor(objIdx, entryObjIdx))
        {
            matchedIdx = i;
            break;
        }
    }

    ds_map_replace(global.pean_match_cache, objIdx, matchedIdx);
    return matchedIdx;
}
