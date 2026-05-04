using UnityEngine;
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
            if (Container.TryResolve<EventBus>(out var bus))
            {
                ServiceLocator.Provide(bus);
            }
        }

        protected override void Configure(IContainerBuilder builder)
        {
            // Core services
            builder.Register<EventBus>(Lifetime.Singleton);

            // Find the player object specifically to avoid ambiguity with AI/Entities
            var playerController = Object.FindAnyObjectByType<PlayerController>();
            if (playerController != null)
            {
                var playerGO = playerController.gameObject;
                builder.RegisterComponent(playerGO.GetComponent<PlayerController>());
                builder.RegisterComponent(playerGO.GetComponent<StatsComponent>());
                builder.RegisterComponent(playerGO.GetComponent<CombatComponent>());
                builder.RegisterComponent(playerGO.GetComponent<InventoryComponent>());
                builder.RegisterComponent(playerGO.GetComponent<HotbarComponent>());
                builder.RegisterComponent(playerGO.GetComponent<EquipmentComponent>());
                builder.RegisterComponent(playerGO.GetComponent<WeaponHolder>());
            }

            // UI
            builder.RegisterComponentInHierarchy<InventoryUI>();
            builder.RegisterComponentInHierarchy<HotbarUI>();
            builder.RegisterComponentInHierarchy<PlayerStatsUI>();
        }
    }
}
