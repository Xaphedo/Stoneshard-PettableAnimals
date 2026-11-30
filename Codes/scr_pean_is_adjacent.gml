function scr_pean_is_adjacent()
{
    var playerInst = argument0;
    var target = argument1;

    if (!instance_exists(playerInst) || !instance_exists(target))
    {
        return false;
    }

    if (variable_instance_exists(target, "placelist"))
    {
        var tileDist = scr_tile_distance_min(playerInst, target);
        return (tileDist <= 1);
    }

    var pxCell = floor(playerInst.x / 26);
    var pyCell = floor(playerInst.y / 26);
    var txCell = floor(target.x / 26);
    var tyCell = floor(target.y / 26);

    if (max(abs(pxCell - txCell), abs(pyCell - tyCell)) <= 1)
    {
        return true;
    }

    // o_horse_animated occupies (gx, gy) and (gx - 1, gy).
    var horseAnimIdx = asset_get_index("o_horse_animated");
    if (horseAnimIdx >= 0 && (target.object_index == horseAnimIdx || object_is_ancestor(target.object_index, horseAnimIdx)))
    {
        if (max(abs(pxCell - (txCell - 1)), abs(pyCell - tyCell)) <= 1)
        {
            return true;
        }
    }

    // Recessed ambient props (e.g. a stable horse behind a fence/trough) allow petting on the closest reachable ring-2 cell.
    if (global.pean_fallback_has_goal && target == global.pean_pending_target)
    {
        if (pxCell == global.pean_fallback_goal_x && pyCell == global.pean_fallback_goal_y)
        {
            return true;
        }
    }

    // Tiny ambient critters (c_simpleAnimal) use pixel proximity in vanilla (Mouse_4 uses <= 35px; StoneForge uses <= 40px).
    var simpleIdx = asset_get_index("c_simpleAnimal");
    if (simpleIdx >= 0 && (target.object_index == simpleIdx || object_is_ancestor(target.object_index, simpleIdx)))
    {
        var dx = playerInst.x - target.x;
        var dy = playerInst.y - target.y;
        if ((dx * dx) + (dy * dy) <= 1600)
        {
            return true;
        }
    }

    return false;
}
