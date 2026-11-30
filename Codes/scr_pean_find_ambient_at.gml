function scr_pean_find_ambient_at()
{
    var wx = argument0;
    var wy = argument1;
    var maxScan = 64;
    var count = array_length(global.pean_animals);

    for (var i = 0; i < count; i++)
    {
        var entry = global.pean_animals[i];
        // isAmbientProp
        if (!entry[3])
        {
            continue;
        }

        var objIdx = scr_pean_resolve_entry_index(i);
        if (objIdx < 0)
        {
            continue;
        }

        var instCount = instance_number(objIdx);
        if (instCount <= 0)
        {
            continue;
        }

        // First try GameMaker's mask hit test.
        var hit = instance_position(wx, wy, objIdx);
        if (hit != noone && instance_exists(hit) && hit.visible)
        {
            return hit;
        }

        // Fallback: check sprite bounding box for decorative props with tiny/empty collision masks.
        var limit = min(instCount, maxScan);
        for (var j = 0; j < limit; j++)
        {
            var inst = instance_find(objIdx, j);
            if (inst == noone || !instance_exists(inst) || !inst.visible)
            {
                continue;
            }

            var bLeft = inst.bbox_left;
            var bRight = inst.bbox_right;
            var bTop = inst.bbox_top;
            var bBottom = inst.bbox_bottom;

            if (bRight > bLeft && bBottom > bTop)
            {
                if (wx >= bLeft && wx <= bRight && wy >= bTop && wy <= bBottom)
                {
                    return inst;
                }
            }
            else
            {
                var dx = wx - inst.x;
                var dy = wy - inst.y;
                if ((dx * dx) + (dy * dy) <= 324)
                {
                    return inst;
                }
            }
        }
    }

    return noone;
}
