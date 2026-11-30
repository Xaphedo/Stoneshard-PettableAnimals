function scr_pean_settings_reset()
{
    ini_open(__PEAN_INI_FILE__);
    ini_section_delete(__PEAN_INI_SECTION__);
    ini_close();

    global.pean_dailyMorale = __PEAN_DEFAULT_MORALE__;
    global.pean_dailySanity = __PEAN_DEFAULT_SANITY__;
    global.pean_cooldownHours = __PEAN_DEFAULT_COOLDOWN__;
    global.pean_petAmbientProps = (__PEAN_DEFAULT_AMBIENT__ != 0);
}
