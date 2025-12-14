using SubGame.Core.Commands;
using SubGame.Core.Entities;

namespace SubGame.Core.Equipment
{
    /// <summary>
    /// Equipment for engine hardpoints - affects movement capabilities.
    /// </summary>
    public class EngineEquipment : Equipment
    {
        /// <summary>
        /// Bonus to movement range.
        /// </summary>
        public int MovementBonus { get; }

        public EngineEquipment(string name, string description, int movementBonus, int crewRequired)
            : base(name, description, HardpointType.Engine, crewRequired)
        {
            MovementBonus = movementBonus;
        }

        protected override bool OnActivate(IGameState state, IEntity owner)
        {
            // Engines are passive - they provide bonuses when operational
            // No active ability
            return true;
        }

        public override EquipmentStats GetStatModifiers()
        {
            return new EquipmentStats
            {
                MovementBonus = MovementBonus
            };
        }
    }

    /// <summary>
    /// Factory for creating common engine types.
    /// </summary>
    public static class EngineFactory
    {
        public static EngineEquipment StandardEngine()
        {
            return new EngineEquipment(
                "Standard Engine",
                "Basic propulsion system",
                movementBonus: 0,
                crewRequired: 1
            );
        }

        public static EngineEquipment TurbineEngine()
        {
            return new EngineEquipment(
                "Turbine Engine",
                "High-speed propulsion requiring extra crew",
                movementBonus: 2,
                crewRequired: 2
            );
        }

        public static EngineEquipment SilentRunning()
        {
            return new EngineEquipment(
                "Silent Running",
                "Quiet engine for stealth operations",
                movementBonus: 0,
                crewRequired: 1
            );
        }
    }
}
