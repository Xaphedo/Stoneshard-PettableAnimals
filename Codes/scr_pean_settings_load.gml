function scr_pean_settings_load()
{
    var moraleVal = __PEAN_DEFAULT_MORALE__;
    var sanityVal = __PEAN_DEFAULT_SANITY__;
    var cooldownVal = __PEAN_DEFAULT_COOLDOWN__;
    var ambientVal = __PEAN_DEFAULT_AMBIENT__;

    ini_open(__PEAN_INI_FILE__);
    moraleVal = floor(ini_read_real(__PEAN_INI_SECTION__, "pean_dailyMorale", __PEAN_DEFAULT_MORALE__));
    sanityVal = floor(ini_read_real(__PEAN_INI_SECTION__, "pean_dailySanity", __PEAN_DEFAULT_SANITY__));
    cooldownVal = floor(ini_read_real(__PEAN_INI_SECTION__, "pean_cooldownHours", __PEAN_DEFAULT_COOLDOWN__));
    ambientVal = floor(ini_read_real(__PEAN_INI_SECTION__, "pean_petAmbientProps", __PEAN_DEFAULT_AMBIENT__));
    ini_close();

    global.pean_dailyMorale = clamp(moraleVal, 0, 30);
    global.pean_dailySanity = clamp(sanityVal, 0, 30);
    global.pean_cooldownHours = clamp(cooldownVal, 0, 48);
    global.pean_petAmbientProps = (ambientVal != 0);
}
