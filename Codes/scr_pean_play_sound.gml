function scr_pean_play_sound()
{
    var target = argument0;
    var entryIdx = argument1;
    if (entryIdx < 0)
    {
        return;
    }

    var entry = global.pean_animals[entryIdx];
    var candidates = entry[5];
    var resolvedPair = [-1, false];

    var candCount = array_length(candidates);
    if (candCount > 0)
    {
        var startIdx = irandom(candCount - 1);
        for (var offset = 0; offset < candCount; offset++)
        {
            var spec = candidates[(startIdx + offset) mod candCount];
            var pair = scr_pean_resolve_sound(spec);
            if (pair[0] >= 0)
            {
                resolvedPair = pair;
                break;
            }
        }
    }

    if (resolvedPair[0] < 0)
    {
        var defaults = global.pean_default_sounds;
        var defCount = array_length(defaults);
        if (defCount > 0)
        {
            var defStart = irandom(defCount - 1);
            for (var dOff = 0; dOff < defCount; dOff++)
            {
                var defSpec = defaults[(defStart + dOff) mod defCount];
                var defPair = scr_pean_resolve_sound(defSpec);
                if (defPair[0] >= 0)
                {
                    resolvedPair = defPair;
                    break;
                }
            }
        }
    }

    var sndId = resolvedPair[0];
    var isStream = resolvedPair[1];
    if (sndId < 0 || !audio_exists(sndId))
    {
        return;
    }

    var tx = 0;
    var ty = 0;
    if (target != noone && instance_exists(target))
    {
        tx = target.x;
        ty = target.y;
    }
    if (tx == 0 && ty == 0 && instance_exists(o_player))
    {
        tx = o_player.x;
        ty = o_player.y;
    }

    // Match vanilla scr_audio_play_at falloff (ref=52, max=390, factor=1, loop=false, priority=10)
    var played = audio_play_sound_at(sndId, tx, ty, 0, 52, 390, 1, false, 10);
    if (played >= 0)
    {
        // External audio_create_stream bypasses audio groups, so scale by Master * SFX volume sliders.
        if (isStream)
        {
            var masterGain = variable_global_exists("gain") ? global.gain : 1;
            var sfxGain = variable_global_exists("gain_sfx") ? global.gain_sfx : 1;
            audio_sound_gain(played, clamp(masterGain * sfxGain, 0, 1), 0);
        }

        var lockSec = 2.0;
        var rawLen = audio_sound_length(sndId);
        if (is_real(rawLen) && rawLen > 0.05)
        {
            lockSec = min(rawLen, __PEAN_MAX_SOUND_LOCK__);
        }

        global.pean_active_snd_inst = played;
        global.pean_active_snd_deadline = current_time + (lockSec * 1000);
    }
}
