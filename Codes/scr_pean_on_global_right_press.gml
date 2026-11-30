function scr_pean_on_global_right_press()
{
    var playerInst = argument0;
    if (!global.pean_petAmbientProps || playerInst == noone || !instance_exists(playerInst))
    {
        return false;
    }

    if (instance_exists(o_gui_context))
    {
        return false;
    }

    if (collision_point(global.guiMouseX, global.guiMouseY, c_GUI, false, false) != noone)
    {
        return false;
    }

    if (global.skill_activate
        || instance_exists(o_trade_inventory)
        || instance_exists(o_stash_inventory)
        || instance_exists(o_open_book)
        || instance_exists(o_skill_repair_item_master))
    {
        return false;
    }

    var hit = scr_pean_find_ambient_at(mouse_x, mouse_y);
    if (hit == noone || !instance_exists(hit))
    {
        return false;
    }

    global.pean_opening_ambient = hit;
    with (hit)
    {
        scr_create_context_menu("Explore");
    }
    global.pean_opening_ambient = noone;

    // Suppress o_player_Mouse_54's water-drink menu when our ambient pet menu opened (e.g. frogs/crabs near water).
    return instance_exists(o_gui_context);
}
