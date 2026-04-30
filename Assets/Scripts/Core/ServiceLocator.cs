namespace Valhail.Core
{
    // Populated by GameLifetimeScope after the VContainer build.
    // Use only in components that cannot be injected (e.g. scene-placed entities
    // of which multiple instances exist and are not registered with VContainer).
    public static class ServiceLocator
    {
        public static EventBus EventBus { get; private set; }

        public static void Provide(EventBus bus) => EventBus = bus;
    }
}
