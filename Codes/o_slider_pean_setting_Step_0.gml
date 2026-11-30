var isHovered = false;
if (!select && simpleHoverText != "")
{
    if (position_meeting(global.guiMouseX, global.guiMouseY, id))
    {
        isHovered = true;
    }
    else if (instance_exists(guiParent) && position_meeting(global.guiMouseX, global.guiMouseY, guiParent))
    {
        isHovered = true;
    }
}

if (isHovered)
{
    if (hoverID == -4)
    {
        var anchorInst = instance_exists(guiParent) ? guiParent : id;
        hoverID = scr_hoverCreate(anchorInst, id, o_hoverSimple, hoverPlacementsArray);
    }
}
else if (hoverID != -4)
{
    hoverID = scr_hoverDestroy(hoverID);
}
