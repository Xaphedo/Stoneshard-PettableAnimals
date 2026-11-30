function scr_pean_try_shortest_path()
{
    var newGrid = argument0;
    var px = argument1;
    var py = argument2;
    var candX = argument3;
    var candY = argument4;

    var bestPath = -1;
    var bestX = 0;
    var bestY = 0;
    var bestSteps = 999999;

    var len = array_length(candX);
    for (var i = 0; i < len; i++)
    {
        var cx = candX[i];
        var cy = candY[i];

        if (astar_get_cell(newGrid, cx, cy) != 0)
        {
            continue;
        }

        var testPath = path_add();
        if (testPath < 0)
        {
            continue;
        }

        var found = scr_grid_path_player(newGrid, testPath, px, py, (cx * 26) + 13, (cy * 26) + 13, true);
        if (found)
        {
            var steps = path_get_number(testPath);
            if (steps > 0 && steps < bestSteps)
            {
                if (bestPath >= 0 && path_exists(bestPath))
                {
                    path_delete(bestPath);
                }
                bestPath = testPath;
                bestX = cx;
                bestY = cy;
                bestSteps = steps;
                continue;
            }
        }

        if (path_exists(testPath))
        {
            path_delete(testPath);
        }
    }

    return [bestPath, bestX, bestY];
}
