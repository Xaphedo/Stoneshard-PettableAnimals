using System;
using StoneForge;
using PettableAnimals.Config;
using PettableAnimals.Core;
using PettableAnimals.Localization;

namespace PettableAnimals.Hooks;

/// <summary>
/// Performs the petting action: faces animal, writes localized action logs, applies periodic
/// MoraleSituational + SanityLifestyle boost (stored safely in SaveData.ModData), and plays audio.
/// </summary>
internal sealed class PetActionExecutor
{
    private readonly ModContext _context;
    private readonly ModConfig _config;
    private readonly PetLocalizer _localizer;
    private readonly AnimalRegistry _registry;
    private readonly AnimalSoundPlayer _soundPlayer;

    private long? _fallbackLastBuffTimestamp;

    public PetActionExecutor(
        ModContext context,
        ModConfig config,
        PetLocalizer localizer,
        AnimalRegistry registry,
        AnimalSoundPlayer soundPlayer)
    {
        _context = context;
        _config = config;
        _localizer = localizer;
        _registry = registry;
        _soundPlayer = soundPlayer;
    }

    public void Execute(Instance player, Instance target, AnimalDefinition animal)
    {
        if (player.IsNone || !player.Exists || target.IsNone || !target.Exists)
            return;

        // Parity with 2024 anti-spam guard: ignore repeat clicks while previous pet sound is still playing.
        if (_soundPlayer.IsBusy())
            return;

        try
        {
            FaceTarget(player, target);

            string playerName = ResolvePlayerName(player);
            string animalName = ResolveAnimalName(target, animal);

            string petLog = _localizer.FormatActionLog(ModConstants.LocLogPet, playerName, animalName);
            WriteLogLine(petLog);

            TryApplyPeriodicBuff(playerName);

            _soundPlayer.PlayForAnimal(target, animal, _registry.DefaultSounds);
        }
        catch (Exception e)
        {
            _context.Log($"Error while petting \"{animal.ObjectName}\": {e.Message}");
        }
    }

    public void Reset()
    {
        _fallbackLastBuffTimestamp = null;
    }

    private void FaceTarget(Instance player, Instance target)
    {
        try
        {
            Game.CallScript(VanillaSymbols.ScriptSetSide, player, target);
        }
        catch
        {
            // Non-critical visual facing
        }
    }

    private void TryApplyPeriodicBuff(string playerName)
    {
        if (!Time.Available)
            return;

        long now = Time.Timestamp;
        long? last = ReadLastBuffTimestamp();

        var outcome = PetCooldownLogic.Evaluate(
            now,
            last,
            _config.CooldownHours,
            _config.DailyMorale,
            _config.DailySanity);

        if (!outcome.BuffGranted)
            return;

        if (outcome.MoraleDelta > 0)
            Player.ChangePsyche(VanillaSymbols.PsyMoraleSituational, outcome.MoraleDelta, "pean_pet");

        if (outcome.SanityDelta > 0)
            Player.ChangePsyche(VanillaSymbols.PsySanityLifestyle, outcome.SanityDelta, "pean_pet");

        if (outcome.NewLastBuffTimestamp.HasValue)
            WriteLastBuffTimestamp(outcome.NewLastBuffTimestamp.Value);

        string? boostKey = (outcome.MoraleDelta > 0, outcome.SanityDelta > 0) switch
        {
            (true, true) => ModConstants.LocLogPetBoostBoth,
            (true, false) => ModConstants.LocLogPetBoostMorale,
            (false, true) => ModConstants.LocLogPetBoostSanity,
            _ => null,
        };

        if (boostKey == null)
            return;

        string boostLine = _localizer.FormatActionLog(boostKey, playerName);
        int cooldownHours = _config.CooldownHours;
        string? prefix = PetCooldownLogic.GetPhraseKind(cooldownHours) switch
        {
            PetCooldownPhraseKind.None => null,
            PetCooldownPhraseKind.ThisHour => _localizer.FormatActionLog(ModConstants.LocLogPetFirstHour, playerName),
            PetCooldownPhraseKind.Daily => _localizer.FormatActionLog(ModConstants.LocLogPetFirstDaily, playerName),
            PetCooldownPhraseKind.Hours => _localizer.FormatActionLog(
                ModConstants.LocLogPetFirstHours,
                playerName,
                cooldownHours,
                _localizer.Get(PetCooldownLogic.GetHourPluralKey(cooldownHours))),
            _ => null,
        };

        string finalLog = string.IsNullOrEmpty(prefix)
            ? boostLine
            : _localizer.Get(ModConstants.LocLogPetBoostJoin, prefix, boostLine);
        WriteLogLine(finalLog);
    }

    private long? ReadLastBuffTimestamp()
    {
        if (SaveData.Available)
        {
            try
            {
                var data = SaveData.ModData(_context);
                GmValue saved = data[ModConstants.SaveKeyLastBuffTimestamp];
                if (saved.Kind == GmKind.Real)
                    return (long)Math.Round(saved.AsReal);
                return null;
            }
            catch (Exception e)
            {
                _context.Log($"Reading save cooldown failed: {e.Message}");
            }
        }

        return _fallbackLastBuffTimestamp;
    }

    private void WriteLastBuffTimestamp(long timestamp)
    {
        _fallbackLastBuffTimestamp = timestamp;
        if (!SaveData.Available)
            return;

        try
        {
            // Stored in global.saveDataMap["stoneforge_mods"], which vanilla ignores if the mod is removed.
            var data = SaveData.ModData(_context);
            data[ModConstants.SaveKeyLastBuffTimestamp] = (double)timestamp;
        }
        catch (Exception e)
        {
            _context.Log($"Saving cooldown failed: {e.Message}");
        }
    }

    private string ResolvePlayerName(Instance player)
    {
        try
        {
            GmValue nameVal = Game.CallScript(VanillaSymbols.ScriptIdGetName, default, player);
            if (nameVal.Kind == GmKind.String && !string.IsNullOrWhiteSpace(nameVal.AsString))
                return nameVal.AsString;
        }
        catch
        {
            // Fallback below
        }

        return "Mercenary";
    }

    private string ResolveAnimalName(Instance target, AnimalDefinition animal)
    {
        try
        {
            if (Game.CallBuiltin("variable_instance_exists", target, VanillaSymbols.VarName).AsBool)
            {
                GmValue raw = target.Get(VanillaSymbols.VarName);
                if (raw.Kind == GmKind.String)
                {
                    string s = raw.AsString.Trim();
                    if (s.Length > 0
                        && !string.Equals(s, "N/A", StringComparison.OrdinalIgnoreCase)
                        && !string.Equals(s, "name[N/A]", StringComparison.OrdinalIgnoreCase)
                        && !s.StartsWith("o_", StringComparison.Ordinal))
                    {
                        return s;
                    }
                }
            }
        }
        catch
        {
            // Fallback to localized nameKey
        }

        if (animal.NameKey != null)
        {
            string localized = _localizer.Get(animal.NameKey);
            if (!string.Equals(localized, animal.NameKey, StringComparison.Ordinal))
                return localized;
        }

        return _localizer.Get(ModConstants.LocAnimalGeneric);
    }

    private void WriteLogLine(string message)
    {
        if (string.IsNullOrWhiteSpace(message))
            return;

        try
        {
            Game.CallScript(VanillaSymbols.ScriptActionsLogUpdate, default, message);
        }
        catch (Exception e)
        {
            _context.Log($"Failed to write action log: {e.Message}");
        }
    }
}
