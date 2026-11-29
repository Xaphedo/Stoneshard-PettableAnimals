using System;
using System.Collections.Generic;
using StoneForge;
using PettableAnimals.Core;

namespace PettableAnimals.Hooks;

/// <summary>
/// Lazily resolves vanilla and third-party modded animal object names to live GML object indices at runtime.
/// </summary>
internal sealed class AnimalRegistry
{
    private sealed class EntryState
    {
        public EntryState(AnimalDefinition definition) => Definition = definition;
        public AnimalDefinition Definition { get; }
        public int ResolvedIndex { get; set; } = -2; // -2: not looked up yet; -1: not found
    }

    private readonly AnimalCatalog _catalog;
    private readonly List<EntryState> _entries = new();
    private readonly Dictionary<int, AnimalDefinition?> _matchCache = new();
    private readonly Action<string> _log;

    public AnimalRegistry(AnimalCatalog catalog, Action<string> log)
    {
        _catalog = catalog;
        _log = log;
        foreach (var animal in catalog.Animals)
            _entries.Add(new EntryState(animal));
    }

    public IReadOnlyList<string> DefaultSounds => _catalog.DefaultSounds;

    public AnimalDefinition? Match(Instance target)
    {
        if (target.IsNone || !target.Exists)
            return null;

        GmValue objVal = target.Get(VanillaSymbols.VarObjectIndex);
        if (objVal.Kind != GmKind.Real)
            return null;

        int objIndex = objVal.AsInt;
        if (objIndex < 0)
            return null;

        if (_matchCache.TryGetValue(objIndex, out var cached))
            return cached;

        string? objName = null;
        try { objName = Gm.ObjectGetName(objIndex); }
        catch { /* ignore invalid indices */ }

        AnimalDefinition? matched = null;
        foreach (var entry in _entries)
        {
            int entryIdx = ResolveIndex(entry);

            if (entryIdx >= 0 && objIndex == entryIdx)
            {
                matched = entry.Definition;
                break;
            }

            if (objName != null && string.Equals(objName, entry.Definition.ObjectName, StringComparison.Ordinal))
            {
                entry.ResolvedIndex = objIndex;
                matched = entry.Definition;
                break;
            }

            if (entry.Definition.IncludeChildren && entryIdx >= 0 && Gm.ObjectIsAncestor(objIndex, entryIdx))
            {
                matched = entry.Definition;
                break;
            }
        }

        _matchCache[objIndex] = matched;
        return matched;
    }

    public IEnumerable<(int ObjectIndex, AnimalDefinition Definition)> GetResolvedAmbientEntries()
    {
        foreach (var entry in _entries)
        {
            if (!entry.Definition.IsAmbientProp)
                continue;

            int idx = ResolveIndex(entry);
            if (idx >= 0)
                yield return (idx, entry.Definition);
        }
    }

    public void Reset()
    {
        _matchCache.Clear();
        foreach (var entry in _entries)
            entry.ResolvedIndex = -2;
    }

    private int ResolveIndex(EntryState entry)
    {
        if (entry.ResolvedIndex >= 0)
            return entry.ResolvedIndex;

        // Re-probe unresolved entries lazily so third-party mod objects defined after Game.Running are picked up.
        int idx = Gm.AssetGetIndex(entry.Definition.ObjectName);
        if (idx >= 0)
        {
            entry.ResolvedIndex = idx;
            return idx;
        }

        if (entry.ResolvedIndex == -2)
        {
            entry.ResolvedIndex = -1;
            _log($"Animal object \"{entry.Definition.ObjectName}\" is not loaded in this session (will retry if encountered).");
        }

        return -1;
    }
}
