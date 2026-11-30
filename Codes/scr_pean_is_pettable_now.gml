function scr_pean_is_pettable_now()
{
    var target = argument0;
    var entryIdx = argument1;
    if (target == noone || !instance_exists(target) || entryIdx < 0)
    {
        return false;
    }

    var entry = global.pean_animals[entryIdx];
    // isAmbientProp
    if (entry[3])
    {
        return true;
    }

    if (variable_instance_exists(target, "state"))
    {
        var st = target.state;
        if (is_string(st))
        {
            var stLower = string_lower(st);
            if (stLower == "ko" || stLower == "attack" || stLower == "alarm" || stLower == "flee")
            {
                return false;
            }
        }
    }

    if (variable_instance_exists(target, "HP"))
    {
        var hpVal = target.HP;
        if (is_real(hpVal) && hpVal < 1)
        {
            return false;
        }
    }

    // requireNeutral
    if (entry[2] && variable_instance_exists(target, "is_neutral"))
    {
        if (!target.is_neutral)
        {
            return false;
        }
    }

    return true;
}
