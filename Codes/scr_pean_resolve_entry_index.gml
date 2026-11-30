function scr_pean_resolve_entry_index()
{
    var idx = argument0;
    var entry = global.pean_animals[idx];
    var resolved = entry[6];
    if (resolved >= 0)
    {
        return resolved;
    }

    // Re-probe lazily so third-party modded objects are picked up once loaded.
    var found = asset_get_index(entry[0]);
    if (found >= 0 && object_exists(found))
    {
        entry[6] = found;
        global.pean_animals[idx] = entry;
        return found;
    }

    entry[6] = -1;
    global.pean_animals[idx] = entry;
    return -1;
}
