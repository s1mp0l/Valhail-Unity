using VContainer;
using VContainer.Unity;
using Valhail.Combat;
using Valhail.Core;
using Valhail.Entity;
using Valhail.Inventory;
using Valhail.Player;

namespace Valhail.Bootstrap
{
    // Place this component on a GameObject in SampleScene (not Bootstrap scene).
    // VContainer uses RegisterComponentInHierarchy to find scene-present components,
    // so the scope must live in the same scene as the player.
    public class GameLifetimeScope : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            // Core services
            builder.Register<EventBus>(Lifetime.Singleton);

            // Player components — found automatically in this scene's hierarchy
            builder.RegisterComponentInHierarchy<PlayerController>();
            builder.RegisterComponentInHierarchy<StatsComponent>();
            builder.RegisterComponentInHierarchy<CombatComponent>();
            builder.RegisterComponentInHierarchy<InventoryComponent>();

            // Future services added here as phases progress:
            // builder.Register<CraftingService>(Lifetime.Singleton);
            // builder.Register<BuildManager>(Lifetime.Singleton);
            // builder.Register<ChunkManager>(Lifetime.Singleton);
        }
    }
}
