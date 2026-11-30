#nullable enable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using PettableAnimals.Localization;

namespace PettableAnimals.Config;

// Pure-BCL recursive JSON parser (no Newtonsoft.Json or System.Text.Json dependency,
// because MSLE's UtilsPacker only passes ModShardLauncher, UndertaleModLib, and 6 core BCL DLLs to Roslyn).
internal static class SimpleJsonParser
{
    public static object? Parse(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return null;

        int i = 0;
        int len = json.Length;
        SkipWhitespace(json, ref i, len);
        return ReadValue(json, ref i, len);
    }

    public static Dictionary<string, string> ParseFlatStringObject(string json)
    {
        var result = new Dictionary<string, string>(StringComparer.Ordinal);
        if (Parse(json) is not Dictionary<string, object?> obj)
            return result;

        foreach (KeyValuePair<string, object?> kv in obj)
        {
            if (kv.Value is string s)
                result[kv.Key] = s;
            else if (kv.Value != null)
                result[kv.Key] = Convert.ToString(kv.Value, CultureInfo.InvariantCulture) ?? string.Empty;
        }
        return result;
    }

    private static object? ReadValue(string s, ref int i, int len)
    {
        SkipWhitespace(s, ref i, len);
        if (i >= len)
            throw new FormatException("[PeAn] Unexpected end of JSON.");

        char c = s[i];
        if (c == '{')
            return ReadObject(s, ref i, len);
        if (c == '[')
            return ReadArray(s, ref i, len);
        if (c == '"')
            return ReadString(s, ref i, len);
        if (c == 't' && i + 4 <= len && s.Substring(i, 4) == "true")
        {
            i += 4;
            return true;
        }
        if (c == 'f' && i + 5 <= len && s.Substring(i, 5) == "false")
        {
            i += 5;
            return false;
        }
        if (c == 'n' && i + 4 <= len && s.Substring(i, 4) == "null")
        {
            i += 4;
            return null;
        }

        return ReadNumber(s, ref i, len);
    }

    private static Dictionary<string, object?> ReadObject(string s, ref int i, int len)
    {
        var obj = new Dictionary<string, object?>(StringComparer.Ordinal);
        i++; // skip '{'

        while (true)
        {
            SkipWhitespace(s, ref i, len);
            if (i >= len)
                throw new FormatException("[PeAn] Unterminated JSON object.");
            if (s[i] == '}')
            {
                i++;
                return obj;
            }

            string key = ReadString(s, ref i, len);
            SkipWhitespace(s, ref i, len);
            if (i >= len || s[i] != ':')
                throw new FormatException($"[PeAn] Expected ':' after key '{key}'.");
            i++;

            object? value = ReadValue(s, ref i, len);
            obj[key] = value;

            SkipWhitespace(s, ref i, len);
            if (i < len && s[i] == ',')
            {
                i++;
                continue;
            }
            if (i < len && s[i] == '}')
            {
                i++;
                return obj;
            }

            throw new FormatException($"[PeAn] Expected ',' or '}}' after value for key '{key}'.");
        }
    }

    private static List<object?> ReadArray(string s, ref int i, int len)
    {
        var list = new List<object?>();
        i++; // skip '['

        while (true)
        {
            SkipWhitespace(s, ref i, len);
            if (i >= len)
                throw new FormatException("[PeAn] Unterminated JSON array.");
            if (s[i] == ']')
            {
                i++;
                return list;
            }

            list.Add(ReadValue(s, ref i, len));

            SkipWhitespace(s, ref i, len);
            if (i < len && s[i] == ',')
            {
                i++;
                continue;
            }
            if (i < len && s[i] == ']')
            {
                i++;
                return list;
            }

            throw new FormatException("[PeAn] Expected ',' or ']' in JSON array.");
        }
    }

    private static string ReadString(string s, ref int i, int len)
    {
        if (i >= len || s[i] != '"')
            throw new FormatException($"[PeAn] Expected '\"' at index {i}.");
        i++;

        var sb = new StringBuilder();
        while (i < len)
        {
            char c = s[i++];
            if (c == '"')
                return sb.ToString();
            if (c == '\\')
            {
                if (i >= len)
                    throw new FormatException("[PeAn] Unterminated escape sequence in JSON string.");
                char esc = s[i++];
                switch (esc)
                {
                    case '"': sb.Append('"'); break;
                    case '\\': sb.Append('\\'); break;
                    case '/': sb.Append('/'); break;
                    case 'b': sb.Append('\b'); break;
                    case 'f': sb.Append('\f'); break;
                    case 'n': sb.Append('\n'); break;
                    case 'r': sb.Append('\r'); break;
                    case 't': sb.Append('\t'); break;
                    case 'u':
                        if (i + 4 > len)
                            throw new FormatException("[PeAn] Incomplete \\u escape in JSON string.");
                        int codePoint = int.Parse(s.Substring(i, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                        sb.Append((char)codePoint);
                        i += 4;
                        break;
                    default:
                        sb.Append(esc);
                        break;
                }
            }
            else
            {
                sb.Append(c);
            }
        }

        throw new FormatException("[PeAn] Unterminated JSON string.");
    }

    private static double ReadNumber(string s, ref int i, int len)
    {
        int start = i;
        while (i < len)
        {
            char c = s[i];
            if ((c >= '0' && c <= '9') || c == '-' || c == '+' || c == '.' || c == 'e' || c == 'E')
                i++;
            else
                break;
        }
        string token = s.Substring(start, i - start);
        if (!double.TryParse(token, NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
            throw new FormatException($"[PeAn] Invalid JSON number '{token}'.");
        return value;
    }

    private static void SkipWhitespace(string s, ref int i, int len)
    {
        while (i < len && char.IsWhiteSpace(s[i]))
            i++;
    }
}

internal sealed class AnimalDefinition
{
    public AnimalDefinition(
        string objectName,
        bool includeChildren,
        bool requireNeutral,
        bool isAmbientProp,
        string nameKey,
        List<string> sounds)
    {
        ObjectName = objectName;
        IncludeChildren = includeChildren;
        RequireNeutral = requireNeutral;
        IsAmbientProp = isAmbientProp;
        NameKey = nameKey;
        Sounds = sounds;
    }

    public string ObjectName { get; }
    public bool IncludeChildren { get; }
    public bool RequireNeutral { get; }
    public bool IsAmbientProp { get; }
    public string NameKey { get; }
    public List<string> Sounds { get; }
}

internal sealed class AnimalCatalog
{
    public AnimalCatalog(List<string> defaultSounds, List<AnimalDefinition> animals)
    {
        DefaultSounds = defaultSounds;
        Animals = animals;
    }

    public List<string> DefaultSounds { get; }
    public List<AnimalDefinition> Animals { get; }

    public static AnimalCatalog Load(string? overrideRootDir)
    {
        string json = EmbeddedJsonPayloads.DefaultAnimalsJson;
        if (!string.IsNullOrEmpty(overrideRootDir))
        {
            string overridePath = Path.Combine(overrideRootDir, "Config", "animals.json");
            if (File.Exists(overridePath))
            {
                try
                {
                    json = File.ReadAllText(overridePath);
                }
                catch
                {
                    // Fall back to embedded default animals.json if override cannot be read.
                }
            }
        }

        try
        {
            AnimalCatalog? parsed = ParseCatalog(json);
            if (parsed != null && parsed.Animals.Count > 0)
                return parsed;
        }
        catch
        {
            // Fall through to embedded default catalog.
        }

        return ParseCatalog(EmbeddedJsonPayloads.DefaultAnimalsJson)
            ?? new AnimalCatalog(new List<string> { "Audio/snd_genericpet_short.ogg" }, new List<AnimalDefinition>());
    }

    private static AnimalCatalog? ParseCatalog(string json)
    {
        if (SimpleJsonParser.Parse(json) is not Dictionary<string, object?> root)
            return null;

        List<string> defaultSounds = ReadStringList(root, "defaultSounds");
        var animals = new List<AnimalDefinition>();

        if (root.TryGetValue("animals", out object? animalsObj) && animalsObj is List<object?> list)
        {
            foreach (object? itemObj in list)
            {
                if (itemObj is not Dictionary<string, object?> item)
                    continue;

                string? objectName = ReadString(item, "object");
                if (string.IsNullOrWhiteSpace(objectName))
                    continue;

                bool includeChildren = ReadBool(item, "includeChildren", true);
                bool requireNeutral = ReadBool(item, "requireNeutral", true);
                bool isAmbientProp = ReadBool(item, "isAmbientProp", false);
                string nameKey = ReadString(item, "nameKey") ?? string.Empty;
                List<string> sounds = ReadStringList(item, "sounds");

                animals.Add(new AnimalDefinition(
                    objectName.Trim(),
                    includeChildren,
                    requireNeutral,
                    isAmbientProp,
                    nameKey.Trim(),
                    sounds));
            }
        }

        return new AnimalCatalog(defaultSounds, animals);
    }

    public string BuildBakedGmlAssignments()
    {
        var sb = new StringBuilder();
        sb.Append("    global.pean_default_sounds = ");
        AppendGmlStringArray(sb, DefaultSounds);
        sb.AppendLine(";");
        sb.AppendLine("    global.pean_animals = [];");

        for (int i = 0; i < Animals.Count; i++)
        {
            AnimalDefinition a = Animals[i];
            sb.Append("    array_push(global.pean_animals, [");
            sb.Append(ToGmlStringLiteral(a.ObjectName));
            sb.Append(", ");
            sb.Append(a.IncludeChildren ? "true" : "false");
            sb.Append(", ");
            sb.Append(a.RequireNeutral ? "true" : "false");
            sb.Append(", ");
            sb.Append(a.IsAmbientProp ? "true" : "false");
            sb.Append(", ");
            sb.Append(ToGmlStringLiteral(a.NameKey));
            sb.Append(", ");
            AppendGmlStringArray(sb, a.Sounds);
            sb.AppendLine(", -2]);");
        }

        return sb.ToString();
    }

    public string ApplyTemplate(string gmlCode)
    {
        return gmlCode
            .Replace("__PEAN_BAKED_CATALOG__", BuildBakedGmlAssignments())
            .Replace("__PEAN_DEFAULT_MORALE__", ModConstants.DefaultDailyMorale.ToString(CultureInfo.InvariantCulture))
            .Replace("__PEAN_DEFAULT_SANITY__", ModConstants.DefaultDailySanity.ToString(CultureInfo.InvariantCulture))
            .Replace("__PEAN_DEFAULT_COOLDOWN__", ModConstants.DefaultCooldownHours.ToString(CultureInfo.InvariantCulture))
            .Replace("__PEAN_DEFAULT_AMBIENT__", ModConstants.DefaultAmbientProps.ToString(CultureInfo.InvariantCulture))
            .Replace("__PEAN_INI_FILE__", ToGmlStringLiteral(ModConstants.SettingsIniFile))
            .Replace("__PEAN_INI_SECTION__", ToGmlStringLiteral(ModConstants.SettingsIniSection))
            .Replace("__PEAN_SAVE_KEY__", ToGmlStringLiteral(ModConstants.SaveKeyLastBuffTimestamp))
            .Replace("__PEAN_MAX_SOUND_LOCK__", ModConstants.MaxSoundLockSeconds.ToString("0.###", CultureInfo.InvariantCulture));
    }

    private static void AppendGmlStringArray(StringBuilder sb, List<string> values)
    {
        sb.Append('[');
        for (int i = 0; i < values.Count; i++)
        {
            if (i > 0)
                sb.Append(", ");
            sb.Append(ToGmlStringLiteral(values[i]));
        }
        sb.Append(']');
    }

    public static string ToGmlStringLiteral(string value)
    {
        string escaped = value
            .Replace("\\", "\\\\")
            .Replace("\"", "\\\"")
            .Replace("\r", string.Empty)
            .Replace("\n", string.Empty);
        return "\"" + escaped + "\"";
    }

    private static string? ReadString(Dictionary<string, object?> obj, string key)
    {
        if (obj.TryGetValue(key, out object? val) && val is string s)
            return s;
        return null;
    }

    private static bool ReadBool(Dictionary<string, object?> obj, string key, bool defaultValue)
    {
        if (obj.TryGetValue(key, out object? val) && val is bool b)
            return b;
        return defaultValue;
    }

    private static List<string> ReadStringList(Dictionary<string, object?> obj, string key)
    {
        var result = new List<string>();
        if (!obj.TryGetValue(key, out object? val) || val is not List<object?> list)
            return result;

        foreach (object? entry in list)
        {
            if (entry is string s && !string.IsNullOrWhiteSpace(s))
                result.Add(s.Trim());
        }
        return result;
    }
}

internal sealed class LocalizationBundle
{
    private readonly Dictionary<string, Dictionary<string, string>> _byLocale;

    private LocalizationBundle(Dictionary<string, Dictionary<string, string>> byLocale)
    {
        _byLocale = byLocale;
    }

    public static LocalizationBundle Load(string? overrideRootDir)
    {
        var result = new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);

        foreach (string locale in ModConstants.StoneshardLocaleOrder)
        {
            string? json = null;
            if (!string.IsNullOrEmpty(overrideRootDir))
            {
                string overridePath = Path.Combine(overrideRootDir, "Localization", locale + ".json");
                if (File.Exists(overridePath))
                {
                    try
                    {
                        json = File.ReadAllText(overridePath);
                    }
                    catch
                    {
                        // Fall back to embedded locale JSON if override cannot be read.
                    }
                }
            }

            if (json == null && EmbeddedJsonPayloads.LocaleJson.TryGetValue(locale, out string? embedded))
                json = embedded;

            Dictionary<string, string> parsed = json != null
                ? SimpleJsonParser.ParseFlatStringObject(json)
                : new Dictionary<string, string>(StringComparer.Ordinal);
            result[locale] = parsed;
        }

        return new LocalizationBundle(result);
    }

    public string BuildTableRow(string key, string[] headerColumns, bool hasTrailingDelimiter)
    {
        int totalParts = headerColumns.Length;
        var cells = new string[totalParts];
        cells[0] = SanitizeTableCell(key);

        int lastContentCol = hasTrailingDelimiter ? totalParts - 2 : totalParts - 1;
        for (int col = 1; col <= lastContentCol; col++)
        {
            string? locale = ResolveLocaleForHeader(headerColumns[col], col);
            if (locale == null)
            {
                cells[col] = string.Empty;
            }
            else
            {
                cells[col] = SanitizeTableCell(GetValueWithFallback(locale, key));
            }
        }

        if (hasTrailingDelimiter && totalParts > 1)
        {
            cells[totalParts - 1] = string.Empty;
        }

        return string.Join(";", cells);
    }

    private static string? ResolveLocaleForHeader(string rawHeader, int colIndex)
    {
        string h = rawHeader.Trim();
        if (h.Length == 0)
        {
            // Blank column beyond the standard 12 languages (e.g. extra spreadsheet columns) stays empty.
            if (colIndex >= 1 && colIndex <= ModConstants.StoneshardLocaleOrder.Length)
                return ModConstants.StoneshardLocaleOrder[colIndex - 1];
            return null;
        }

        if (h.IndexOf("Русский", StringComparison.OrdinalIgnoreCase) >= 0
            || h.IndexOf("Russian", StringComparison.OrdinalIgnoreCase) >= 0)
            return "ru-RU";
        if (h.IndexOf("English", StringComparison.OrdinalIgnoreCase) >= 0)
            return "en-US";
        if (h.IndexOf("中文", StringComparison.OrdinalIgnoreCase) >= 0
            || h.IndexOf("Chinese", StringComparison.OrdinalIgnoreCase) >= 0)
            return "zh-CN";
        if (h.IndexOf("Deutsch", StringComparison.OrdinalIgnoreCase) >= 0
            || h.IndexOf("German", StringComparison.OrdinalIgnoreCase) >= 0)
            return "de-DE";
        if (h.IndexOf("Español", StringComparison.OrdinalIgnoreCase) >= 0
            || h.IndexOf("Spanish", StringComparison.OrdinalIgnoreCase) >= 0)
            return "es-419";
        if (h.IndexOf("Français", StringComparison.OrdinalIgnoreCase) >= 0
            || h.IndexOf("French", StringComparison.OrdinalIgnoreCase) >= 0)
            return "fr-FR";
        if (h.IndexOf("Italiano", StringComparison.OrdinalIgnoreCase) >= 0
            || h.IndexOf("Italian", StringComparison.OrdinalIgnoreCase) >= 0)
            return "it-IT";
        if (h.IndexOf("Português", StringComparison.OrdinalIgnoreCase) >= 0
            || h.IndexOf("Portuguese", StringComparison.OrdinalIgnoreCase) >= 0)
            return "pt-BR";
        if (h.IndexOf("Polski", StringComparison.OrdinalIgnoreCase) >= 0
            || h.IndexOf("Polish", StringComparison.OrdinalIgnoreCase) >= 0)
            return "pl-PL";
        if (h.IndexOf("Türkçe", StringComparison.OrdinalIgnoreCase) >= 0
            || h.IndexOf("Turkish", StringComparison.OrdinalIgnoreCase) >= 0)
            return "tr-TR";
        if (h.IndexOf("日本語", StringComparison.OrdinalIgnoreCase) >= 0
            || h.IndexOf("Japanese", StringComparison.OrdinalIgnoreCase) >= 0)
            return "ja-JP";
        if (h.IndexOf("한국어", StringComparison.OrdinalIgnoreCase) >= 0
            || h.IndexOf("Korean", StringComparison.OrdinalIgnoreCase) >= 0)
            return "ko-KR";

        // Any newly added or unrecognized non-empty language header falls back cleanly to English.
        return "en-US";
    }

    private string GetValueWithFallback(string locale, string key)
    {
        if (_byLocale.TryGetValue(locale, out Dictionary<string, string>? dict)
            && dict.TryGetValue(key, out string? val)
            && !string.IsNullOrEmpty(val))
        {
            return val;
        }

        if (_byLocale.TryGetValue("en-US", out Dictionary<string, string>? enDict)
            && enDict.TryGetValue(key, out string? enVal)
            && !string.IsNullOrEmpty(enVal))
        {
            return enVal;
        }

        return key;
    }

    private static string SanitizeTableCell(string value)
    {
        return value
            .Replace("\r", string.Empty)
            .Replace("\n", "#")
            .Replace(";", ",");
    }
}
