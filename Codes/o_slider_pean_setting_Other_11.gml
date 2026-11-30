event_inherited();
var intVal = clamp(round(value), valueMin, valueMax);
var formatted = string(intVal);

if (settingKind == 0)
{
    global.pean_dailyMorale = intVal;
    formatted = "+" + string(intVal) + "%";
}
else if (settingKind == 1)
{
    global.pean_dailySanity = intVal;
    formatted = "+" + string(intVal) + "%";
}
else if (settingKind == 2)
{
    global.pean_cooldownHours = intVal;
    formatted = string(intVal) + "h";
}

if (instance_exists(guiParent))
{
    guiParent.valueLeftDraw = false;
    guiParent.valueRightDraw = true;
    guiParent.valueRight = formatted;
}

if (peanReady)
{
    scr_pean_settings_save();
}
