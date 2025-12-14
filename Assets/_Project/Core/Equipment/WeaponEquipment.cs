using SubGame.Core.Commands;
using SubGame.Core.Entities;

namespace SubGame.Core.Equipment
{
    /// <summary>
    /// Equipment for weapon hardpoints - torpedoes, harpoons, etc.
    /// </summary>
    public class WeaponEquipment : Equipment
    {
        /// <summary>
        /// Base damage dealt by this weapon.
        /// </summary>
        public int Damage { get; }

        /// <summary>
        /// Attack range in grid cells.
        /// </summary>
        public int Range { get; }

        /// <summary>
        /// Turns between uses (0 = can use every turn).
        /// </summary>
        public int Cooldown { get; }

        /// <summary>
        /// Current cooldown remaining (0 = ready to fire).
        /// </summary>
        public int CurrentCooldown { get; private set; }

        /// <summary>
        /// Whether this weapon is ready to fire.
        /// </summary>
        public bool IsReady => CurrentCooldown == 0 && IsOperational;

        /// <summary>
        /// The target for the next attack, set before activation.
        /// </summary>
        public IEntity Target { get; set; }

        public WeaponEquipment(string name, string description, int damage, int range, int cooldown, int crewRequired)
            : base(name, description, HardpointType.Weapon, crewRequired)
        {
            Damage = damage;
            Range = range;
            Cooldown = cooldown;
        }

        protected override bool OnActivate(IGameState state, IEntity owner)
        {
            if (!IsReady)
            {
                return false;
            }

            if (Target == null || !Target.IsAlive)
            {
                return false;
            }

            // Check range
            int distance = state.GetDistanceBetweenEntities(owner, Target);
            if (distance > Range)
            {
                return false;
            }

            // Deal damage
            state.ApplyDamage(Target, Damage);

            // Start cooldown
            CurrentCooldown = Cooldown;

            // Clear target
            Target = null;

            return true;
        }

        /// <summary>
        /// Reduces cooldown by 1 turn. Call at start of owner's turn.
        /// </summary>
        public void TickCooldown()
        {
            if (CurrentCooldown > 0)
            {
                CurrentCooldown--;
            }
        }

        /// <summary>
        /// Resets cooldown to 0 (ready to fire).
        /// </summary>
        public void ResetCooldown()
        {
            CurrentCooldown = 0;
        }

        public override EquipmentStats GetStatModifiers()
        {
            return new EquipmentStats
            {
                AttackBonus = Damage,
                RangeBonus = Range
            };
        }
    }

    /// <summary>
    /// Factory for creating common weapon types.
    /// </summary>
    public static class WeaponFactory
    {
        public static WeaponEquipment TorpedoLauncher()
        {
            return new WeaponEquipment(
                "Torpedo Launcher",
                "High damage, slow reload torpedo system",
                damage: 15,
                range: 4,
                cooldown: 2,
                crewRequired: 2
            );
        }

        public static WeaponEquipment HarpoonGun()
        {
            return new WeaponEquipment(
                "Harpoon Gun",
                "Fast-firing short range weapon",
                damage: 8,
                range: 2,
                cooldown: 0,
                crewRequired: 1
            );
        }

        public static WeaponEquipment DepthCharge()
        {
            return new WeaponEquipment(
                "Depth Charges",
                "Drop explosives below the sub",
                damage: 12,
                range: 1,
                cooldown: 1,
                crewRequired: 1
            );
        }

        public static WeaponEquipment ElectricDischarge()
        {
            return new WeaponEquipment(
                "Electric Discharge",
                "Short range electrical attack",
                damage: 6,
                range: 1,
                cooldown: 0,
                crewRequired: 1
            );
        }
    }
}
