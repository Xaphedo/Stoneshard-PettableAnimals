using System;
using System.Collections.Generic;

namespace PettableAnimals.Core;

public sealed class AnimalDefinition
{
    public AnimalDefinition(
        string objectName,
        bool includeChildren,
        bool requireNeutral,
        bool isAmbientProp,
        string? nameKey,
        IReadOnlyList<string> sounds)
    {
        ObjectName = objectName ?? throw new ArgumentNullException(nameof(objectName));
        IncludeChildren = includeChildren;
        RequireNeutral = requireNeutral;
        IsAmbientProp = isAmbientProp;
        NameKey = string.IsNullOrWhiteSpace(nameKey) ? null : nameKey.Trim();
        Sounds = sounds ?? Array.Empty<string>();
    }

    public string ObjectName { get; }
    public bool IncludeChildren { get; }
    public bool RequireNeutral { get; }
    public bool IsAmbientProp { get; }
    public string? NameKey { get; }
    public IReadOnlyList<string> Sounds { get; }
}

public sealed class AnimalCatalog
{
    public AnimalCatalog(IReadOnlyList<string> defaultSounds, IReadOnlyList<AnimalDefinition> animals)
    {
        DefaultSounds = defaultSounds ?? Array.Empty<string>();
        Animals = animals ?? Array.Empty<AnimalDefinition>();
    }

    public IReadOnlyList<string> DefaultSounds { get; }
    public IReadOnlyList<AnimalDefinition> Animals { get; }
}
