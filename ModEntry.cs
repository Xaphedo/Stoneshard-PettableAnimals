using StoneForge;
using PettableAnimals.Config;
using PettableAnimals.Hooks;
using PettableAnimals.Localization;

namespace PettableAnimals;

public sealed class ModEntry : IStoneMod, ITickable
{
    private AnimalRegistry? _registry;
    private AnimalSoundPlayer? _soundPlayer;
    private PetActionExecutor? _executor;
    private PetInteractionHook? _interactionHook;

    public void Load(ModContext context)
    {
        var localizer = new PetLocalizer(context);
        var config = new ModConfig(context.Settings, localizer);
        var catalog = AnimalConfigLoader.Load(context);

        _registry = new AnimalRegistry(catalog, context.Log);
        _soundPlayer = new AnimalSoundPlayer(context);
        _executor = new PetActionExecutor(context, config, localizer, _registry, _soundPlayer);
        _interactionHook = new PetInteractionHook(context, config, localizer, _registry, _executor);

        context.Log($"Loaded {context.Manifest.Name} {context.Manifest.Version} (tag: {ModConstants.ModTag}).");
    }

    public void Tick(double deltaTime)
    {
        _interactionHook?.Tick();
    }

    public void Unload()
    {
        _interactionHook?.Reset();
        _soundPlayer?.Reset();
        _executor?.Reset();
        _registry?.Reset();

        _interactionHook = null;
        _executor = null;
        _soundPlayer = null;
        _registry = null;
    }
}
