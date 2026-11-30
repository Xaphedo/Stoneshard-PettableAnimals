function scr_pean_sound_is_busy()
{
    if (global.pean_active_snd_inst < 0)
    {
        return false;
    }

    if (current_time >= global.pean_active_snd_deadline)
    {
        global.pean_active_snd_inst = -1;
        return false;
    }

    if (audio_is_playing(global.pean_active_snd_inst))
    {
        return true;
    }

    global.pean_active_snd_inst = -1;
    return false;
}
