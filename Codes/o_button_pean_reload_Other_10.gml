scr_pean_catalog_load(true);
audio_play_sound(snd_gui_accept_choose_click, 2, false);
if (statusInst != noone && instance_exists(statusInst))
{
    statusInst.statusText = scr_pean_get_reload_status();
}
