function scr_pean_execute_pet()
{
    var playerInst = argument0;
    var target = argument1;
    var entryIdx = argument2;

    if (playerInst == noone || !instance_exists(playerInst) || target == noone || !instance_exists(target) || entryIdx < 0)
    {
        return;
    }

    // Anti-spam guard: ignore repeat clicks while previous pet sound is still playing.
    if (scr_pean_sound_is_busy())
    {
        return;
    }

    // Face the animal
    with (playerInst)
    {
        scr_setside(target);
    }

    var playerName = scr_id_get_name(playerInst);
    if (!is_string(playerName) || string_length(string_trim(playerName)) == 0)
    {
        playerName = "Mercenary";
    }

    var animalName = scr_pean_resolve_animal_name(target, entryIdx);
    var petLog = scr_pean_format_text("pean_log_pet", playerName, animalName, undefined, true);
    if (is_string(petLog) && string_length(string_trim(petLog)) > 0)
    {
        scr_actionsLogUpdate(petLog);
    }

    // Periodic MoraleSituational + SanityLifestyle boost
    if (variable_global_exists("timeDataMap") && ds_exists(global.timeDataMap, ds_type_map))
    {
        var moraleAmt = max(0, round(global.pean_dailyMorale));
        var sanityAmt = max(0, round(global.pean_dailySanity));
        var cooldownHrs = max(0, round(global.pean_cooldownHours));

        if (moraleAmt > 0 || sanityAmt > 0)
        {
            var nowTs = scr_timeGetTimestamp();
            var lastTs = scr_pean_read_last_buff_ts();
            var cooldownMins = cooldownHrs * 60;
            var ready = (lastTs < 0) || (nowTs < lastTs) || ((nowTs - lastTs) >= cooldownMins);

            if (ready)
            {
                if (moraleAmt > 0)
                {
                    scr_psy_change("MoraleSituational", moraleAmt, "pean_pet");
                }
                if (sanityAmt > 0)
                {
                    scr_psy_change("SanityLifestyle", sanityAmt, "pean_pet");
                }
                scr_pean_write_last_buff_ts(nowTs);

                var boostKey = "";
                if (moraleAmt > 0 && sanityAmt > 0)
                {
                    boostKey = "pean_log_pet_boost_both";
                }
                else if (moraleAmt > 0)
                {
                    boostKey = "pean_log_pet_boost_morale";
                }
                else if (sanityAmt > 0)
                {
                    boostKey = "pean_log_pet_boost_sanity";
                }

                if (boostKey != "")
                {
                    var boostLine = scr_pean_format_text(boostKey, playerName, undefined, undefined, true);
                    var prefix = "";
                    if (cooldownHrs == 1)
                    {
                        prefix = scr_pean_format_text("pean_log_pet_first_hour", playerName, undefined, undefined, true);
                    }
                    else if (cooldownHrs >= 16 && cooldownHrs <= 30)
                    {
                        prefix = scr_pean_format_text("pean_log_pet_first_daily", playerName, undefined, undefined, true);
                    }
                    else if (cooldownHrs > 0)
                    {
                        var pluralKey = scr_pean_hour_plural_key(cooldownHrs);
                        var pluralWord = ds_map_find_value_ext(global.color_hovers_text, pluralKey, "hours");
                        prefix = scr_pean_format_text("pean_log_pet_first_hours", playerName, string(cooldownHrs), pluralWord, true);
                    }

                    var finalLog = boostLine;
                    if (prefix != "")
                    {
                        finalLog = scr_pean_format_text("pean_log_pet_boost_join", prefix, boostLine, undefined, false);
                    }
                    if (is_string(finalLog) && string_length(string_trim(finalLog)) > 0)
                    {
                        scr_actionsLogUpdate(finalLog);
                    }
                }
            }
        }
    }

    scr_pean_play_sound(target, entryIdx);
}
