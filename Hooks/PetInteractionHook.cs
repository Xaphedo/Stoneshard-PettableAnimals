using System;
using System.Collections.Generic;
using StoneForge;
using PettableAnimals.Config;
using PettableAnimals.Core;
using PettableAnimals.Localization;

namespace PettableAnimals.Hooks;

/// <summary>
/// Hooks Stoneshard's right-click context menu for all configured animals, supports right-clicking
/// ambient animal props (such as o_horse_animated and c_simpleAnimal), and handles walk-to-pet
/// without assembly patching or custom GML user events.
/// </summary>
internal sealed class PetInteractionHook
{
    private readonly ModContext _context;
    private readonly ModConfig _config;
    private readonly PetLocalizer _localizer;
    private readonly AnimalRegistry _registry;
    private readonly PetActionExecutor _executor;

    private const int AmbientWalkDelayFrames = 2;
    private const int MaxAmbientRepaths = 4;

    private Instance _pendingTarget;
    private AnimalDefinition? _pendingAnimal;
    private bool _pendingUsesContextTarget;
    private int _pendingRoom = -1;
    private int _ambientWalkDelay;
    private int _ambientRepathCount;
    private Cell? _pendingFallbackGoalCell;

    private Instance _openingAmbientTarget;

    private int _guiContextObj = -2;
    private int _guiNoClickObj = -2;
    private int _guiParentObj = -2;
    private int _horseAnimatedObj = -2;
    private int _simpleAnimalObj = -2;
    private int _controllerObj = -2;
    private int _tradeInvObj = -2;
    private int _stashInvObj = -2;
    private int _openBookObj = -2;
    private int _repairMasterObj = -2;

    public PetInteractionHook(
        ModContext context,
        ModConfig config,
        PetLocalizer localizer,
        AnimalRegistry registry,
        PetActionExecutor executor)
    {
        _context = context;
        _config = config;
        _localizer = localizer;
        _registry = registry;
        _executor = executor;

        ContextMenus.OnOpen(context, OnContextMenuOpen);
        context.OnCode(VanillaSymbols.CodePlayerMouse54, before: OnPlayerGlobalRightPress);
        context.OnCode(VanillaSymbols.CodeFloorTargetMouse53, before: OnFloorTargetLeftPress);
        context.OnCode(VanillaSymbols.CodePlayerOther17, before: OnPlayerStepEndBefore, after: OnPlayerStepEndAfter);
    }

    public void Tick()
    {
        if (_pendingTarget.IsNone)
            return;

        if (!Gm.InGame || Gm.InMainMenu || Gm.Room != _pendingRoom || !Player.Exists || !_pendingTarget.Exists || Player.InCombat)
        {
            ClearPending();
            return;
        }

        // Wait until o_gui_context and o_gui_no_click are destroyed (matching vanilla o_delayed_move_grid's
        // alarm[0] = 2) before issuing scr_player_move, which requires is_allow_actions() (no o_gui_no_click).
        if (!_pendingUsesContextTarget && _ambientWalkDelay > 0 && _pendingAnimal != null)
        {
            if (IsContextMenuOpen() || InstanceExistsCached(ref _guiNoClickObj, VanillaSymbols.ObjGuiNoClick))
                return;

            _ambientWalkDelay--;
            if (_ambientWalkDelay > 0)
                return;

            Instance player = Player.Instance;
            if (IsAdjacent(player, _pendingTarget, _pendingAnimal))
            {
                Instance target = _pendingTarget;
                AnimalDefinition animal = _pendingAnimal;
                ClearPending();
                _executor.Execute(player, target, animal);
                return;
            }

            if (!TryWalkToAmbientTarget(player, _pendingTarget, _pendingAnimal))
                ClearPending();
        }
    }

    public void Reset()
    {
        ClearPending();
        _openingAmbientTarget = default;
        _guiContextObj = -2;
        _guiNoClickObj = -2;
        _guiParentObj = -2;
        _horseAnimatedObj = -2;
        _simpleAnimalObj = -2;
        _controllerObj = -2;
        _tradeInvObj = -2;
        _stashInvObj = -2;
        _openBookObj = -2;
        _repairMasterObj = -2;
    }

    private bool OnFloorTargetLeftPress(Instance floorTarget, Instance other)
    {
        // A manual left-click cancels any pending ambient-animal walk or butterfly chase immediately.
        if (!_pendingTarget.IsNone && !_pendingUsesContextTarget && !IsContextMenuOpen() && !Mouse.OverModUI)
            ClearPending();
        return false;
    }

    private void OnContextMenuOpen(ContextMenu menu)
    {
        Instance target = menu.Target;
        if (target.IsNone || !target.Exists)
            return;

        bool openedAmbient = !_openingAmbientTarget.IsNone && target.Equals(_openingAmbientTarget);

        AnimalDefinition? animal = _registry.Match(target);
        if (animal == null || (animal.IsAmbientProp && !_config.AllowAmbientProps) || !IsPettableNow(target, animal))
        {
            if (openedAmbient)
                menu.Remove(VanillaSymbols.ContextExplore);
            return;
        }

        if (openedAmbient)
            menu.Remove(VanillaSymbols.ContextExplore);

        bool enabled = !Player.InCombat;
        string? hover = enabled ? null : _localizer.Get(ModConstants.LocContextPetCombatHover);
        string label = _localizer.Get(ModConstants.LocContextPet);

        menu.Add(label, OnPetClicked, index: 0, enabled: enabled, hover: hover);
    }

    private void OnPetClicked(Instance target)
    {
        if (!Player.Exists || target.IsNone || !target.Exists || Player.InCombat)
            return;

        Instance player = Player.Instance;
        AnimalDefinition? animal = _registry.Match(target);
        if (animal == null || !IsPettableNow(target, animal))
            return;

        if (IsAdjacent(player, target, animal))
        {
            ClearPending();
            _executor.Execute(player, target, animal);
            return;
        }

        BeginWalkToTarget(player, target, animal);
    }

    private void BeginWalkToTarget(Instance player, Instance target, AnimalDefinition animal)
    {
        ClearPending();

        bool supportsVanillaDelayMove = HasVar(target, VanillaSymbols.VarPlacelist)
            && HasVar(target, VanillaSymbols.VarInGrid);

        if (supportsVanillaDelayMove)
        {
            try
            {
                // Prevent vanilla o_player_Other_17 from firing a stale Dialog/Trade event_user on arrival.
                target[VanillaSymbols.VarInterractEvent] = -4;
                Game.CallScript(VanillaSymbols.ScriptDelayMoveGrid, target);

                _pendingTarget = target.Persist();
                _pendingAnimal = animal;
                _pendingUsesContextTarget = true;
                _pendingRoom = Gm.Room;
                return;
            }
            catch (Exception e)
            {
                _context.Log($"scr_delay_move_grid failed for \"{animal.ObjectName}\", falling back to pathing: {e.Message}");
            }
        }

        // Ambient props (e.g. o_horse_animated, c_simpleAnimal) or minimal modded objects lack placelist/in_grid:
        // keep context_target_id = -4 so vanilla Other_17 never calls scr_can_interract_posgrid on them, and defer
        // scr_player_move by 2 frames until o_gui_context / o_gui_no_click are destroyed (same as o_delayed_move_grid).
        player[VanillaSymbols.VarContextTargetId] = -4;

        _pendingTarget = target.Persist();
        _pendingAnimal = animal;
        _pendingUsesContextTarget = false;
        _pendingRoom = Gm.Room;
        _ambientWalkDelay = AmbientWalkDelayFrames;
        _ambientRepathCount = 0;
        _pendingFallbackGoalCell = null;
    }

    private bool OnPlayerStepEndBefore(Instance player, Instance other)
    {
        if (_pendingTarget.IsNone || _pendingAnimal == null)
            return false;

        if (Gm.Room != _pendingRoom || player.IsNone || !player.Exists || !_pendingTarget.Exists || Player.InCombat)
        {
            ClearPending();
            return false;
        }

        if (_pendingUsesContextTarget)
        {
            Instance currentContextTarget = Instance.Of(player.Get(VanillaSymbols.VarContextTargetId));
            if (!currentContextTarget.Equals(_pendingTarget))
            {
                ClearPending();
                return false;
            }
        }

        if (!IsAdjacent(player, _pendingTarget, _pendingAnimal))
            return false;

        Instance target = _pendingTarget;
        AnimalDefinition animal = _pendingAnimal;
        bool clearVanillaTarget = _pendingUsesContextTarget;
        ClearPending();

        try
        {
            Game.CallScript(VanillaSymbols.ScriptStopPlayer, player);
            if (clearVanillaTarget)
                player[VanillaSymbols.VarContextTargetId] = -4;
        }
        catch (Exception e)
        {
            _context.Log($"Failed to stop player before petting: {e.Message}");
        }

        _executor.Execute(player, target, animal);
        return false;
    }

    private void OnPlayerStepEndAfter(Instance player, Instance other)
    {
        if (_pendingTarget.IsNone || _pendingUsesContextTarget || _pendingAnimal == null)
            return;

        if (player.IsNone || !player.Exists || !_pendingTarget.Exists || Player.InCombat)
        {
            ClearPending();
            return;
        }

        // Wait if a delayed ambient walk/repath hasn't fired yet.
        if (_ambientWalkDelay > 0)
            return;

        // If the player's path finished before reaching a real-time moving critter (butterfly/frog/crab),
        // re-path up to MaxAmbientRepaths times so we catch up to where it fluttered/hopped.
        if (player.Get(VanillaSymbols.VarPath).AsInt == -1)
        {
            if (IsSimpleAnimal(_pendingTarget) && _ambientRepathCount < MaxAmbientRepaths)
            {
                _ambientRepathCount++;
                _ambientWalkDelay = 1;
                return;
            }

            ClearPending();
        }
    }

    private bool IsPettableNow(Instance target, AnimalDefinition animal)
    {
        if (animal.IsAmbientProp)
            return true;

        if (HasVar(target, VanillaSymbols.VarState))
        {
            string state = target.Get(VanillaSymbols.VarState).AsString ?? "";
            if (string.Equals(state, VanillaSymbols.StateKo, StringComparison.OrdinalIgnoreCase)
                || string.Equals(state, VanillaSymbols.StateAttack, StringComparison.OrdinalIgnoreCase)
                || string.Equals(state, VanillaSymbols.StateAlarm, StringComparison.OrdinalIgnoreCase)
                || string.Equals(state, VanillaSymbols.StateFlee, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }
        }

        if (HasVar(target, VanillaSymbols.VarHp) && target.Get(VanillaSymbols.VarHp).AsReal < 1)
            return false;

        if (animal.RequireNeutral && HasVar(target, VanillaSymbols.VarIsNeutral) && !target.Get(VanillaSymbols.VarIsNeutral).AsBool)
            return false;

        return true;
    }

    private bool IsAdjacent(Instance player, Instance target, AnimalDefinition animal)
    {
        if (HasVar(target, VanillaSymbols.VarPlacelist))
        {
            try
            {
                double tileDist = Game.CallScript(VanillaSymbols.ScriptTileDistanceMin, default, player, target).AsReal;
                return tileDist <= 1.0;
            }
            catch
            {
                // Fall through to cell distance check
            }
        }

        Cell playerCell = Cell.At(player.Get(VanillaSymbols.VarX).AsReal, player.Get(VanillaSymbols.VarY).AsReal);
        foreach (Cell occupied in GetOccupiedCells(target))
        {
            if (playerCell.DistanceTo(occupied) <= 1)
                return true;
        }

        // Recessed ambient props (e.g. a stable horse behind a fence/trough) may have no walkable distance-1 tile;
        // reaching the closest reachable ring-2 cell in front of them counts as in-range.
        if (_pendingFallbackGoalCell is { } fallbackGoal && target.Equals(_pendingTarget) && playerCell.Equals(fallbackGoal))
            return true;

        // Tiny ambient critters (c_simpleAnimal) use pixel proximity in vanilla (Mouse_4 uses <= 35px).
        if (IsSimpleAnimal(target))
        {
            double dx = player.Get(VanillaSymbols.VarX).AsReal - target.Get(VanillaSymbols.VarX).AsReal;
            double dy = player.Get(VanillaSymbols.VarY).AsReal - target.Get(VanillaSymbols.VarY).AsReal;
            if ((dx * dx) + (dy * dy) <= 40.0 * 40.0)
                return true;
        }

        return false;
    }

    private bool TryWalkToAmbientTarget(Instance player, Instance target, AnimalDefinition animal)
    {
        try
        {
            int controllerIdx = GetCachedAsset(ref _controllerObj, VanillaSymbols.ObjController);
            if (controllerIdx < 0)
                return false;

            Instance controller = Instance.Of(Game.CallBuiltin("instance_find", controllerIdx, 0));
            if (controller.IsNone || !controller.Exists)
                return false;

            GmValue newGrid = controller.Get(VanillaSymbols.VarNewGrid);
            double px = player.Get(VanillaSymbols.VarX).AsReal;
            double py = player.Get(VanillaSymbols.VarY).AsReal;

            var occupiedCells = new List<Cell>(GetOccupiedCells(target));
            var ring1 = new HashSet<Cell>();
            bool canStandOnTarget = IsSimpleAnimal(target);
            foreach (Cell occupied in occupiedCells)
            {
                if (canStandOnTarget)
                    ring1.Add(occupied);
                foreach (Cell n in occupied.Neighbours)
                    ring1.Add(n);
            }

            // First try distance-0/1 cells around the animal.
            if (TryFindShortestPathToAny(newGrid, px, py, ring1, out int bestPath, out _))
            {
                _pendingFallbackGoalCell = null;
                return MovePlayerAlongPath(player, bestPath);
            }

            // Fallback for recessed ambient props embedded inside non-walkable tiles (e.g. stable horses behind
            // stall rails or water troughs, or butterflies currently fluttering over obstacles): try distance-2 cells.
            var ring2 = new HashSet<Cell>();
            foreach (Cell c in ring1)
            {
                foreach (Cell n in c.Neighbours)
                {
                    if (!ring1.Contains(n))
                        ring2.Add(n);
                }
            }

            if (TryFindShortestPathToAny(newGrid, px, py, ring2, out bestPath, out Cell fallbackGoal))
            {
                // For recessed static props (like stable horses behind a trough), allow petting once on this tile.
                _pendingFallbackGoalCell = canStandOnTarget ? null : fallbackGoal;

                if (!canStandOnTarget && Cell.At(px, py).Equals(fallbackGoal))
                {
                    if (Game.CallBuiltin("path_exists", bestPath).AsBool)
                        Game.CallBuiltin("path_delete", bestPath);
                    ClearPending();
                    _executor.Execute(player, target, animal);
                    return true;
                }

                return MovePlayerAlongPath(player, bestPath);
            }

            return false;
        }
        catch (Exception e)
        {
            _context.Log($"Failed to path to ambient animal \"{animal.ObjectName}\": {e.Message}");
            return false;
        }
    }

    private bool TryFindShortestPathToAny(
        GmValue newGrid,
        double px,
        double py,
        IEnumerable<Cell> candidates,
        out int bestPath,
        out Cell bestCell)
    {
        bestPath = -1;
        bestCell = default;
        int bestSteps = int.MaxValue;

        foreach (Cell dest in candidates)
        {
            // Fast walkability check before allocating a path (astar_get_cell returns 0 for walkable, -1 for blocked).
            if (Game.CallScript(VanillaSymbols.ScriptAstarGetCell, default, newGrid, dest.X, dest.Y).AsInt != 0)
                continue;

            int testPath = Game.CallBuiltin("path_add").AsInt;
            if (testPath < 0)
                continue;

            bool found;
            try
            {
                Point center = dest.Center;
                found = Game.CallScript(VanillaSymbols.ScriptGridPathPlayer, default, newGrid, testPath, px, py, center.X, center.Y, true).AsBool;
            }
            catch
            {
                found = false;
            }

            if (found)
            {
                int steps = Game.CallBuiltin("path_get_number", testPath).AsInt;
                if (steps > 0 && steps < bestSteps)
                {
                    if (bestPath >= 0)
                        Game.CallBuiltin("path_delete", bestPath);
                    bestPath = testPath;
                    bestCell = dest;
                    bestSteps = steps;
                    continue;
                }
            }

            Game.CallBuiltin("path_delete", testPath);
        }

        return bestPath >= 0;
    }

    private static bool MovePlayerAlongPath(Instance player, int bestPath)
    {
        try
        {
            double destX = Game.CallBuiltin("path_get_x", bestPath, 1).AsReal;
            double destY = Game.CallBuiltin("path_get_y", bestPath, 1).AsReal;
            Game.CallScript(VanillaSymbols.ScriptPlayerMove, player, destX, destY);
            return true;
        }
        finally
        {
            if (Game.CallBuiltin("path_exists", bestPath).AsBool)
                Game.CallBuiltin("path_delete", bestPath);
        }
    }

    /// <summary>
    /// Runs during GameMaker's Global Right Pressed event (Mouse_54) on o_player, strictly after all local
    /// Mouse_5 events (o_player_Mouse_5, o_NPC_Mouse_5, etc.) and strictly before o_context_button_close
    /// dismisses an already-open context menu in Step. Avoids Tick-time Mouse.ClickedWorld/instance_position_list.
    /// </summary>
    private bool OnPlayerGlobalRightPress(Instance player, Instance other)
    {
        if (!_config.AllowAmbientProps || player.IsNone || !player.Exists)
            return false;

        // If any Mouse_5 handler just opened a menu, or a menu is already open, bail immediately.
        if (IsContextMenuOpen() || Mouse.OverModUI || IsMouseOverGameGui())
            return false;

        if (Game.Global[VanillaSymbols.GlobalSkillActivate].AsBool
            || InstanceExistsCached(ref _tradeInvObj, VanillaSymbols.ObjTradeInventory)
            || InstanceExistsCached(ref _stashInvObj, VanillaSymbols.ObjStashInventory)
            || InstanceExistsCached(ref _openBookObj, VanillaSymbols.ObjOpenBook)
            || InstanceExistsCached(ref _repairMasterObj, VanillaSymbols.ObjSkillRepairItemMaster))
        {
            return false;
        }

        double worldX = Mouse.WorldX;
        double worldY = Mouse.WorldY;

        Instance hit = FindAmbientAnimalAt(worldX, worldY);
        if (hit.IsNone || !hit.Exists)
            return false;

        _openingAmbientTarget = hit.Persist();
        try
        {
            // Pass vanilla's side-effect-free "Explore" placeholder so scr_create_context_menu keeps o_gui_context
            // alive (empty menus self-destroy before ContextMenus.OnOpen runs) and runs all vanilla safety checks
            // (fog, cutscene, can_press, is_allow_actions, c_GUI) with self = hit. OnContextMenuOpen swaps it for "Pet".
            Game.CallScript(VanillaSymbols.ScriptCreateContextMenu, hit, VanillaSymbols.ContextExplore);
        }
        catch (Exception e)
        {
            _context.Log($"Failed to open context menu on ambient animal: {e.Message}");
        }
        finally
        {
            _openingAmbientTarget = default;
        }

        // If our ambient menu opened, skip o_player_Mouse_54's water-drink check (e.g. frogs/crabs near water).
        return IsContextMenuOpen();
    }

    private bool IsMouseOverGameGui()
    {
        int cGui = GetCachedAsset(ref _guiParentObj, VanillaSymbols.ObjGuiParent);
        if (cGui < 0)
            return false;

        // Matches vanilla o_player_Mouse_5 / o_floor_target_Step_0 fast non-precise bounding-box check.
        GmValue hit = Game.CallBuiltin(
            "collision_point",
            Game.Global[VanillaSymbols.GlobalGuiMouseX],
            Game.Global[VanillaSymbols.GlobalGuiMouseY],
            cGui,
            false,
            false);
        return !Instance.Of(hit).IsNone;
    }

    private Instance FindAmbientAnimalAt(double worldX, double worldY)
    {
        const int MaxFallbackScan = 64;

        foreach (var (objIndex, _) in _registry.GetResolvedAmbientEntries())
        {
            int count = Game.CallBuiltin("instance_number", objIndex).AsInt;
            if (count <= 0)
                continue;

            // First try GameMaker's mask hit test.
            GmValue found = Game.CallBuiltin("instance_position", worldX, worldY, objIndex);
            if (found.Kind == GmKind.Instance || (found.Kind == GmKind.Real && found.AsInt >= 0))
            {
                Instance inst = Instance.Of(found);
                if (!inst.IsNone && inst.Exists && inst.Get(VanillaSymbols.VarVisible).AsBool)
                    return inst;
            }

            // Fallback: check sprite bounding box for decorative props whose collision mask may be tiny/empty.
            int limit = Math.Min(count, MaxFallbackScan);
            for (int i = 0; i < limit; i++)
            {
                Instance inst = Instance.Of(Game.CallBuiltin("instance_find", objIndex, i));
                if (inst.IsNone || !inst.Exists || !inst.Get(VanillaSymbols.VarVisible).AsBool)
                    continue;

                double left = inst.Get(VanillaSymbols.VarBboxLeft).AsReal;
                double right = inst.Get(VanillaSymbols.VarBboxRight).AsReal;
                double top = inst.Get(VanillaSymbols.VarBboxTop).AsReal;
                double bottom = inst.Get(VanillaSymbols.VarBboxBottom).AsReal;

                if (right > left && bottom > top)
                {
                    if (worldX >= left && worldX <= right && worldY >= top && worldY <= bottom)
                        return inst;
                }
                else
                {
                    double dx = worldX - inst.Get(VanillaSymbols.VarX).AsReal;
                    double dy = worldY - inst.Get(VanillaSymbols.VarY).AsReal;
                    if ((dx * dx) + (dy * dy) <= 18.0 * 18.0)
                        return inst;
                }
            }
        }

        return default;
    }

    private IEnumerable<Cell> GetOccupiedCells(Instance target)
    {
        Cell baseCell = Cell.At(target.Get(VanillaSymbols.VarX).AsReal, target.Get(VanillaSymbols.VarY).AsReal);
        yield return baseCell;

        // o_horse_animated adds collision at (floor(x/26), floor(y/26)) and (floor(x/26) - 1, floor(y/26)).
        if (IsHorseAnimated(target))
            yield return baseCell.Offset(-1, 0);
    }

    private bool IsHorseAnimated(Instance target)
    {
        int horseAnim = GetCachedAsset(ref _horseAnimatedObj, VanillaSymbols.ObjHorseAnimated);
        if (horseAnim < 0)
            return false;

        int idx = target.Get(VanillaSymbols.VarObjectIndex).AsInt;
        return idx == horseAnim || Gm.ObjectIsAncestor(idx, horseAnim);
    }

    private bool IsSimpleAnimal(Instance target)
    {
        int simple = GetCachedAsset(ref _simpleAnimalObj, VanillaSymbols.ObjSimpleAnimal);
        if (simple < 0)
            return false;

        int idx = target.Get(VanillaSymbols.VarObjectIndex).AsInt;
        return idx == simple || Gm.ObjectIsAncestor(idx, simple);
    }

    private bool IsContextMenuOpen() => InstanceExistsCached(ref _guiContextObj, VanillaSymbols.ObjGuiContext);

    private bool InstanceExistsCached(ref int cache, string assetName)
    {
        int idx = GetCachedAsset(ref cache, assetName);
        return idx >= 0 && Game.CallBuiltin("instance_exists", idx).AsBool;
    }

    private static int GetCachedAsset(ref int cache, string assetName)
    {
        if (cache == -2)
            cache = Gm.AssetGetIndex(assetName);
        return cache;
    }

    private static bool HasVar(Instance instance, string variableName)
        => !instance.IsNone && instance.Exists && Game.CallBuiltin("variable_instance_exists", instance, variableName).AsBool;

    private void ClearPending()
    {
        _pendingTarget = default;
        _pendingAnimal = null;
        _pendingUsesContextTarget = false;
        _pendingRoom = -1;
        _ambientWalkDelay = 0;
        _ambientRepathCount = 0;
        _pendingFallbackGoalCell = null;
    }
}
