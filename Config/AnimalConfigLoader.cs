using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Nodes;
using StoneForge;
using PettableAnimals.Core;

namespace PettableAnimals.Config;

public static class AnimalConfigLoader
{
    public static AnimalCatalog Load(ModContext context)
    {
        if (!context.Files.Exists(ModConstants.AnimalsConfigPath))
        {
            context.Log($"Config file \"{ModConstants.AnimalsConfigPath}\" not found; using built-in fallback catalog.");
            return CreateFallbackCatalog();
        }

        try
        {
            string json = context.Files.ReadAllText(ModConstants.AnimalsConfigPath);
            JsonNode? rootNode = JsonNode.Parse(json);
            if (rootNode is not JsonObject root)
            {
                context.Log($"\"{ModConstants.AnimalsConfigPath}\" root must be a JSON object; using built-in fallback.");
                return CreateFallbackCatalog();
            }

            var defaultSounds = ReadStringList(root, "defaultSounds");
            var animals = new List<AnimalDefinition>();

            if (root["animals"] is JsonArray animalsArray)
            {
                foreach (JsonNode? entryNode in animalsArray)
                {
                    if (entryNode is not JsonObject item)
                        continue;

                    string? objectName = ReadString(item, "object");
                    if (string.IsNullOrWhiteSpace(objectName))
                        continue;

                    bool includeChildren = ReadBool(item, "includeChildren", defaultValue: true);
                    bool requireNeutral = ReadBool(item, "requireNeutral", defaultValue: true);
                    bool isAmbientProp = ReadBool(item, "isAmbientProp", defaultValue: false);
                    string? nameKey = ReadString(item, "nameKey");
                    var sounds = ReadStringList(item, "sounds");

                    animals.Add(new AnimalDefinition(
                        objectName.Trim(),
                        includeChildren,
                        requireNeutral,
                        isAmbientProp,
                        nameKey,
                        sounds));
                }
            }

            context.Log($"Loaded {animals.Count} animal definitions from {ModConstants.AnimalsConfigPath}.");
            return new AnimalCatalog(defaultSounds, animals);
        }
        catch (Exception e)
        {
            context.Log($"Failed to parse {ModConstants.AnimalsConfigPath} ({e.Message}); using built-in fallback.");
            return CreateFallbackCatalog();
        }
    }

    private static string? ReadString(JsonObject obj, string property)
    {
        if (obj[property] is JsonValue val && val.TryGetValue<string>(out string? s))
            return s;
        return null;
    }

    private static bool ReadBool(JsonObject obj, string property, bool defaultValue)
    {
        if (obj[property] is JsonValue val && val.TryGetValue<bool>(out bool b))
            return b;
        return defaultValue;
    }

    private static List<string> ReadStringList(JsonObject obj, string property)
    {
        var list = new List<string>();
        if (obj[property] is not JsonArray arr)
            return list;

        foreach (JsonNode? entry in arr)
        {
            if (entry is JsonValue val && val.TryGetValue<string>(out string? s) && !string.IsNullOrWhiteSpace(s))
                list.Add(s.Trim());
        }
        return list;
    }

    private static AnimalCatalog CreateFallbackCatalog()
    {
        var defaults = new[] { "Audio/snd_genericpet_short.ogg" };
        var animals = new List<AnimalDefinition>
        {
            new("o_cat_sleep", true, true, false, "pean_animal_cat", new[]
            {
                "Audio/snd_catpurr_short_1.ogg",
                "Audio/snd_catpurr_short_2.ogg",
                "Audio/snd_catmeow_short_1.ogg",
                "Audio/snd_catmeow_short_2.ogg",
            }),
            new("o_npc_miller_dog", true, true, false, "pean_animal_dog", new[] { "snd_milldog01_idle01", "snd_milldog01_idle02" }),
            new("o_npc_hunter_dogRW", true, true, false, "pean_animal_dog", new[] { "snd_milldog01_idle01", "snd_milldog01_idle02" }),
            new("o_horse", true, true, false, "pean_animal_horse", new[] { "Audio/snd_horsesnort_short_1.ogg", "Audio/snd_horsesnort_short_2.ogg", "Audio/snd_horsesnort_short_3.ogg" }),
            new("o_horse_animated", true, false, true, "pean_animal_horse", new[] { "Audio/snd_horsesnort_short_1.ogg", "Audio/snd_horsesnort_short_2.ogg", "Audio/snd_horsesnort_short_3.ogg" }),
            new("o_cow_parent", true, true, false, "pean_animal_cow", new[] { "snd_cow_1", "snd_cow_2", "snd_cow_3", "snd_cow_4", "snd_cow_5" }),
            new("o_pig_parent", true, true, false, "pean_animal_pig", new[] { "Audio/snd_piggrunt_short_1.ogg", "Audio/snd_piggrunt_short_2.ogg", "Audio/snd_piggrunt_short_3.ogg" }),
            new("o_sheep_parent", true, true, false, "pean_animal_sheep", new[] { "Audio/snd_sheepbleat_short_1.ogg", "Audio/snd_sheepbleat_short_2.ogg", "Audio/snd_sheepbleat_short_3.ogg" }),
            new("o_villagechicken", true, true, false, "pean_animal_chicken", new[] { "Audio/snd_chickencluck_short_1.ogg", "Audio/snd_chickencluck_short_2.ogg", "Audio/snd_chickencluck_short_3.ogg" }),
            new("o_villagechicken2", true, true, false, "pean_animal_chicken", new[] { "Audio/snd_chickencluck_short_1.ogg", "Audio/snd_chickencluck_short_2.ogg", "Audio/snd_chickencluck_short_3.ogg" }),
            new("o_stupid_beast", true, true, false, "pean_animal_generic", defaults),
        };
        return new AnimalCatalog(defaults, animals);
    }
}
