function scr_pean_walk_ambient()
{
    var playerInst = argument0;
    var target = argument1;
    var entryIdx = argument2;

    if (!instance_exists(o_controller) || !instance_exists(playerInst) || !instance_exists(target))
    {
        return false;
    }

    var newGrid = o_controller.newgrid;
    var px = playerInst.x;
    var py = playerInst.y;

    var txCell = floor(target.x / 26);
    var tyCell = floor(target.y / 26);
    var occX = [txCell];
    var occY = [tyCell];

    var horseAnimIdx = asset_get_index("o_horse_animated");
    if (horseAnimIdx >= 0 && (target.object_index == horseAnimIdx || object_is_ancestor(target.object_index, horseAnimIdx)))
    {
        array_push(occX, txCell - 1);
        array_push(occY, tyCell);
    }

    var simpleIdx = asset_get_index("c_simpleAnimal");
    var canStandOnTarget = (simpleIdx >= 0 && (target.object_index == simpleIdx || object_is_ancestor(target.object_index, simpleIdx)));

    // Build ring-1 unique candidate cells
    var ring1Set = ds_map_create();
    var ring1X = [];
    var ring1Y = [];
    var occLen = array_length(occX);

    for (var o = 0; o < occLen; o++)
    {
        var ox = occX[o];
        var oy = occY[o];
        if (canStandOnTarget)
        {
            var selfKey = string(ox) + "," + string(oy);
            if (!ds_map_exists(ring1Set, selfKey))
            {
                ds_map_add(ring1Set, selfKey, 1);
                array_push(ring1X, ox);
                array_push(ring1Y, oy);
            }
        }

        for (var dx = -1; dx <= 1; dx++)
        {
            for (var dy = -1; dy <= 1; dy++)
            {
                if (dx == 0 && dy == 0)
                {
                    continue;
                }
                var nx = ox + dx;
                var ny = oy + dy;
                var nKey = string(nx) + "," + string(ny);
                if (!ds_map_exists(ring1Set, nKey))
                {
                    ds_map_add(ring1Set, nKey, 1);
                    array_push(ring1X, nx);
                    array_push(ring1Y, ny);
                }
            }
        }
    }

    var res1 = scr_pean_try_shortest_path(newGrid, px, py, ring1X, ring1Y);
    var bestPath = res1[0];
    if (bestPath >= 0)
    {
        ds_map_destroy(ring1Set);
        global.pean_fallback_has_goal = false;
        var d1x = path_get_x(bestPath, 1);
        var d1y = path_get_y(bestPath, 1);
        if (path_exists(bestPath))
        {
            path_delete(bestPath);
        }
        with (playerInst)
        {
            scr_player_move(d1x, d1y);
        }
        return true;
    }

    // Fallback ring-2 for recessed ambient props (stable horses behind troughs/rails or fluttering critters)
    var ring2Set = ds_map_create();
    var ring2X = [];
    var ring2Y = [];
    var r1Len = array_length(ring1X);

    for (var r = 0; r < r1Len; r++)
    {
        var rx = ring1X[r];
        var ry = ring1Y[r];
        for (var dx2 = -1; dx2 <= 1; dx2++)
        {
            for (var dy2 = -1; dy2 <= 1; dy2++)
            {
                if (dx2 == 0 && dy2 == 0)
                {
                    continue;
                }
                var nx2 = rx + dx2;
                var ny2 = ry + dy2;
                var k2 = string(nx2) + "," + string(ny2);
                if (!ds_map_exists(ring1Set, k2) && !ds_map_exists(ring2Set, k2))
                {
                    ds_map_add(ring2Set, k2, 1);
                    array_push(ring2X, nx2);
                    array_push(ring2Y, ny2);
                }
            }
        }
    }

    ds_map_destroy(ring1Set);
    ds_map_destroy(ring2Set);

    var res2 = scr_pean_try_shortest_path(newGrid, px, py, ring2X, ring2Y);
    var bestPath2 = res2[0];
    if (bestPath2 >= 0)
    {
        var goalX = res2[1];
        var goalY = res2[2];

        if (!canStandOnTarget)
        {
            global.pean_fallback_has_goal = true;
            global.pean_fallback_goal_x = goalX;
            global.pean_fallback_goal_y = goalY;

            if (floor(px / 26) == goalX && floor(py / 26) == goalY)
            {
                if (path_exists(bestPath2))
                {
                    path_delete(bestPath2);
                }
                scr_pean_clear_pending();
                scr_pean_execute_pet(playerInst, target, entryIdx);
                return true;
            }
        }
        else
        {
            global.pean_fallback_has_goal = false;
        }

        var d2x = path_get_x(bestPath2, 1);
        var d2y = path_get_y(bestPath2, 1);
        if (path_exists(bestPath2))
        {
            path_delete(bestPath2);
        }
        with (playerInst)
        {
            scr_player_move(d2x, d2y);
        }
        return true;
    }

    return false;
}
