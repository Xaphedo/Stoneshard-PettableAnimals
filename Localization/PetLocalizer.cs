using System;
using StoneForge;

namespace PettableAnimals.Localization;

public sealed class PetLocalizer
{
    private readonly ModLocalization _localization;
    private readonly Action<string> _log;

    public PetLocalizer(ModContext context)
    {
        _localization = context.Localization;
        _log = context.Log;
    }

    public string Get(string key, params object?[] arguments) => _localization.Get(key, arguments);

    public string FormatActionLog(string key, params object?[] arguments)
    {
        string text = _localization.Get(key, arguments);
        if (string.Equals(text, key, StringComparison.Ordinal))
            return text;

        if (Game.Global[VanillaSymbols.GlobalLanguage].AsInt == 6
            && (text.Contains(" / ", StringComparison.Ordinal) || text.Contains('[')))
        {
            try
            {
                GmValue resolved = Game.CallScript(VanillaSymbols.ScriptDialogTextChooseGender, default, text);
                if (resolved.Kind == GmKind.String && resolved.AsString.Length > 0)
                    return resolved.AsString;
            }
            catch (Exception e)
            {
                _log($"Gender resolution failed for \"{key}\": {e.Message}");
            }
        }

        return text;
    }
}
