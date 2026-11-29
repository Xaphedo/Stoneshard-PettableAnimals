using System;
using System.Collections.Generic;
using StoneForge;
using PettableAnimals.Core;

namespace PettableAnimals.Hooks;

/// <summary>
/// Plays both vanilla GML sound assets and cached sandboxed custom .ogg streams from Assets/Audio/.
/// </summary>
internal sealed class AnimalSoundPlayer
{
    private readonly ModContext _context;
    private readonly Dictionary<string, int> _customStreamCache = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, int> _vanillaSoundCache = new(StringComparer.Ordinal);
    private readonly HashSet<string> _warnedMissing = new(StringComparer.OrdinalIgnoreCase);

    private int _activeSoundInstance = -1;
    private double _activeSoundDeadlineMs;

    public AnimalSoundPlayer(ModContext context)
    {
        _context = context;
    }

    public bool IsBusy()
    {
        if (_activeSoundInstance < 0)
            return false;

        if (Gm.CurrentTime >= _activeSoundDeadlineMs)
        {
            _activeSoundInstance = -1;
            return false;
        }

        try
        {
            if (Game.CallBuiltin("audio_is_playing", _activeSoundInstance).AsBool)
                return true;
        }
        catch
        {
            // Fall through and clear lock
        }

        _activeSoundInstance = -1;
        return false;
    }

    public void PlayForAnimal(Instance target, AnimalDefinition animal, IReadOnlyList<string> defaultSounds)
    {
        int soundId = ResolveRandomSound(animal.Sounds);
        if (soundId < 0)
            soundId = ResolveRandomSound(defaultSounds);

        if (soundId < 0)
            return;

        try
        {
            double x = target.Exists ? target.Get(VanillaSymbols.VarX).AsReal : 0;
            double y = target.Exists ? target.Get(VanillaSymbols.VarY).AsReal : 0;
            if (x == 0 && y == 0 && Player.Instance is { IsNone: false } player && player.Exists)
            {
                x = player.Get(VanillaSymbols.VarX).AsReal;
                y = player.Get(VanillaSymbols.VarY).AsReal;
            }

            // Match vanilla scr_audio_play_at falloff (ref=52, max=390, factor=1, loop=false, priority=10)
            int played = Game.CallBuiltin("audio_play_sound_at", soundId, x, y, 0, 52, 390, 1, false, 10).AsInt;
            if (played >= 0)
            {
                double lengthSec = 2.0;
                try
                {
                    double rawLen = Game.CallBuiltin("audio_sound_length", soundId).AsReal;
                    if (rawLen > 0.05)
                        lengthSec = Math.Min(rawLen, ModConstants.MaxSoundLockSeconds);
                }
                catch
                {
                    // Keep default lock length
                }

                _activeSoundInstance = played;
                _activeSoundDeadlineMs = Gm.CurrentTime + (lengthSec * 1000.0);
            }
        }
        catch (Exception e)
        {
            _context.Log($"Failed to play petting sound (id={soundId}): {e.Message}");
        }
    }

    public void Reset()
    {
        _activeSoundInstance = -1;
        _activeSoundDeadlineMs = 0;
        _customStreamCache.Clear();
        _vanillaSoundCache.Clear();
        _warnedMissing.Clear();
    }

    private int ResolveRandomSound(IReadOnlyList<string> candidates)
    {
        if (candidates.Count == 0)
            return -1;

        int start = Random.Shared.Next(candidates.Count);
        for (int offset = 0; offset < candidates.Count; offset++)
        {
            string spec = candidates[(start + offset) % candidates.Count];
            int id = ResolveSound(spec);
            if (id >= 0)
                return id;
        }

        return -1;
    }

    private int ResolveSound(string spec)
    {
        if (string.IsNullOrWhiteSpace(spec))
            return -1;

        if (PetCooldownLogic.IsCustomOggPath(spec))
            return ResolveCustomOgg(spec);

        return ResolveVanillaSound(spec);
    }

    private int ResolveCustomOgg(string relativePath)
    {
        if (_customStreamCache.TryGetValue(relativePath, out int cached))
            return cached;

        int loaded = -1;
        try
        {
            // ModContext.LoadSound loads .ogg files from <ModFolder>/Assets/ in sandboxed mode
            // and destroys them automatically on mod unload. We cache so each file opens only one stream.
            int id = _context.LoadSound(relativePath);
            if (id >= 0 && Game.CallBuiltin("audio_exists", id).AsBool)
                loaded = id;
        }
        catch (Exception e)
        {
            WarnOnce(relativePath, $"Failed to load custom audio \"{relativePath}\": {e.Message}");
        }

        if (loaded < 0)
            WarnOnce(relativePath, $"Custom audio file not found or invalid in Assets/: \"{relativePath}\"");

        _customStreamCache[relativePath] = loaded;
        return loaded;
    }

    private int ResolveVanillaSound(string assetName)
    {
        if (_vanillaSoundCache.TryGetValue(assetName, out int cached))
            return cached;

        int loaded = -1;
        try
        {
            int id = Gm.AssetGetIndex(assetName);
            if (id >= 0 && Game.CallBuiltin("audio_exists", id).AsBool)
                loaded = id;
        }
        catch (Exception e)
        {
            WarnOnce(assetName, $"Failed to resolve vanilla sound \"{assetName}\": {e.Message}");
        }

        if (loaded < 0)
            WarnOnce(assetName, $"Vanilla sound asset not found: \"{assetName}\"");

        _vanillaSoundCache[assetName] = loaded;
        return loaded;
    }

    private void WarnOnce(string key, string message)
    {
        if (_warnedMissing.Add(key))
            _context.Log(message);
    }
}
