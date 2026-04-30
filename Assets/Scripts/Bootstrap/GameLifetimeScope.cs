using VContainer;
using VContainer.Unity;
using Valhail.Combat;
using Valhail.Core;
using Valhail.Entity;
using Valhail.Inventory;
using Valhail.Player;
using Valhail.UI;

namespace Valhail.Bootstrap
{
    // Place this component on a GameObject in SampleScene (not Bootstrap scene).
    // VContainer uses RegisterComponentInHierarchy to find scene-present components,
    // so the scope must live in the same scene as the player and UI.
    public class GameLifetimeScope : LifetimeScope
    {
        protected override void Awake()
        {
            base.Awake();
            ServiceLocator.Provide(Container.Resolve<EventBus>());
        }

        protected override void Configure(IContainerBuilder builder)
        {
            // Core services
            builder.Register<EventBus>(Lifetime.Singleton);

            // Player components
            builder.RegisterComponentInHierarchy<PlayerController>();
            builder.RegisterComponentInHierarchy<StatsComponent>();
            builder.RegisterComponentInHierarchy<CombatComponent>();
            builder.RegisterComponentInHierarchy<InventoryComponent>();
            builder.RegisterComponentInHierarchy<HotbarComponent>();
            builder.RegisterComponentInHierarchy<EquipmentComponent>();
            builder.RegisterComponentInHierarchy<WeaponHolder>();

            // UI
            builder.RegisterComponentInHierarchy<InventoryUI>();
            builder.RegisterComponentInHierarchy<HotbarUI>();
            builder.RegisterComponentInHierarchy<PlayerStatsUI>();

            // Future services:
            // builder.Register<CraftingService>(Lifetime.Singleton);
            // builder.Register<BuildManager>(Lifetime.Singleton);
            // builder.Register<ChunkManager>(Lifetime.Singleton);
        }
    }
}
