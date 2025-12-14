using SubGame.Core.Commands;
using SubGame.Core.Entities;

namespace SubGame.Core.Equipment
{
    /// <summary>
    /// Equipment for navigation hardpoints - required for any movement.
    /// </summary>
    public class NavigationEquipment : Equipment
    {
        public NavigationEquipment(string name, string description, int crewRequired)
            : base(name, description, HardpointType.Navigation, crewRequired)
        {
        }

        protected override bool OnActivate(IGameState state, IEntity owner)
        {
            // Navigation is passive - enables movement when operational
            return true;
        }
    }

    /// <summary>
    /// Factory for creating navigation equipment.
    /// </summary>
    public static class NavigationFactory
    {
        public static NavigationEquipment StandardNavigation()
        {
            return new NavigationEquipment(
                "Navigation Console",
                "Standard navigation system",
                crewRequired: 1
            );
        }

        public static NavigationEquipment AdvancedNavigation()
        {
            return new NavigationEquipment(
                "Advanced Navigation",
                "Enhanced navigation with better pathfinding",
                crewRequired: 1
            );
        }
    }
}
