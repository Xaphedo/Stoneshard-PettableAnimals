if (enter && simpleHoverText != "")
{
    if (hoverID == -4)
    {
        hoverID = scr_hoverCreate(id, id, o_hoverSimple, hoverPlacementsArray);
    }
}
else if (hoverID != -4)
{
    hoverID = scr_hoverDestroy(hoverID);
}
