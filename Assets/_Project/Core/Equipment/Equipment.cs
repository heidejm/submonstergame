using SubGame.Core.Commands;
using SubGame.Core.Entities;

namespace SubGame.Core.Equipment
{
    /// <summary>
    /// Base class for all equipment that can be installed in hardpoint slots.
    /// </summary>
    public abstract class Equipment
    {
        /// <summary>
        /// Display name of this equipment.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Description of what this equipment does.
        /// </summary>
        public string Description { get; }

        /// <summary>
        /// The type of hardpoint slot this equipment requires.
        /// </summary>
        public HardpointType SlotType { get; }

        /// <summary>
        /// Number of crew required to operate this equipment.
        /// </summary>
        public int CrewRequired { get; }

        /// <summary>
        /// Whether this equipment is currently operational (has enough crew).
        /// Set by the HardpointSlot that contains this equipment.
        /// </summary>
        public bool IsOperational { get; internal set; }

        protected Equipment(string name, string description, HardpointType slotType, int crewRequired)
        {
            Name = name;
            Description = description;
            SlotType = slotType;
            CrewRequired = crewRequired;
        }

        /// <summary>
        /// Called when this equipment is activated/used.
        /// Only works if IsOperational is true.
        /// </summary>
        /// <param name="state">Current game state</param>
        /// <param name="owner">Entity that owns this equipment</param>
        /// <returns>True if activation was successful</returns>
        public virtual bool Activate(IGameState state, IEntity owner)
        {
            if (!IsOperational)
            {
                return false;
            }

            return OnActivate(state, owner);
        }

        /// <summary>
        /// Override this to implement equipment-specific activation logic.
        /// </summary>
        protected abstract bool OnActivate(IGameState state, IEntity owner);

        /// <summary>
        /// Gets stat modifiers this equipment provides when installed.
        /// </summary>
        public virtual EquipmentStats GetStatModifiers()
        {
            return EquipmentStats.Zero;
        }
    }

    /// <summary>
    /// Stat modifiers that equipment can provide.
    /// </summary>
    public struct EquipmentStats
    {
        public int MovementBonus;
        public int AttackBonus;
        public int DefenseBonus;
        public int RangeBonus;
        public int MaxHealthBonus;

        public static readonly EquipmentStats Zero = new EquipmentStats();

        public static EquipmentStats operator +(EquipmentStats a, EquipmentStats b)
        {
            return new EquipmentStats
            {
                MovementBonus = a.MovementBonus + b.MovementBonus,
                AttackBonus = a.AttackBonus + b.AttackBonus,
                DefenseBonus = a.DefenseBonus + b.DefenseBonus,
                RangeBonus = a.RangeBonus + b.RangeBonus,
                MaxHealthBonus = a.MaxHealthBonus + b.MaxHealthBonus
            };
        }
    }
}
