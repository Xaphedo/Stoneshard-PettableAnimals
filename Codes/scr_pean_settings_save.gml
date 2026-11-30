function scr_pean_settings_save()
{
    var moraleVal = __PEAN_DEFAULT_MORALE__;
    var sanityVal = __PEAN_DEFAULT_SANITY__;
    var cooldownVal = __PEAN_DEFAULT_COOLDOWN__;
    var ambientVal = __PEAN_DEFAULT_AMBIENT__;

    if (variable_global_exists("pean_dailyMorale"))
    {
        moraleVal = clamp(round(global.pean_dailyMorale), 0, 30);
    }
    if (variable_global_exists("pean_dailySanity"))
    {
        sanityVal = clamp(round(global.pean_dailySanity), 0, 30);
    }
    if (variable_global_exists("pean_cooldownHours"))
    {
        cooldownVal = clamp(round(global.pean_cooldownHours), 0, 48);
    }
    if (variable_global_exists("pean_petAmbientProps"))
    {
        ambientVal = global.pean_petAmbientProps ? 1 : 0;
    }

    global.pean_dailyMorale = moraleVal;
    global.pean_dailySanity = sanityVal;
    global.pean_cooldownHours = cooldownVal;
    global.pean_petAmbientProps = (ambientVal != 0);

    ini_open(__PEAN_INI_FILE__);
    ini_write_real(__PEAN_INI_SECTION__, "pean_dailyMorale", moraleVal);
    ini_write_real(__PEAN_INI_SECTION__, "pean_dailySanity", sanityVal);
    ini_write_real(__PEAN_INI_SECTION__, "pean_cooldownHours", cooldownVal);
    ini_write_real(__PEAN_INI_SECTION__, "pean_petAmbientProps", ambientVal);
    ini_close();
}
