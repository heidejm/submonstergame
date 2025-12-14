using System;
using System.Collections.Generic;
using System.Linq;
using SubGame.Core.Commands;
using SubGame.Core.Entities;

namespace SubGame.Core.Equipment
{
    /// <summary>
    /// Complete hardpoint and crew system for a submarine.
    /// Manages all slots, equipment, and crew assignment.
    /// </summary>
    public class HardpointSystem
    {
        private readonly List<HardpointSlot> _slots = new List<HardpointSlot>();
        private readonly CrewManager _crewManager;

        /// <summary>
        /// All hardpoint slots on this submarine.
        /// </summary>
        public IReadOnlyList<HardpointSlot> Slots => _slots;

        /// <summary>
        /// The crew manager for this system.
        /// </summary>
        public CrewManager Crew => _crewManager;

        /// <summary>
        /// Whether the submarine can move (has operational navigation and engine).
        /// </summary>
        public bool CanMove
        {
            get
            {
                bool hasNavigation = _slots.Any(s =>
                    s.Type == HardpointType.Navigation && s.IsOperational);
                bool hasEngine = _slots.Any(s =>
                    s.Type == HardpointType.Engine && s.IsOperational);
                return hasNavigation && hasEngine;
            }
        }

        /// <summary>
        /// Total stat modifiers from all operational equipment.
        /// </summary>
        public EquipmentStats TotalStats
        {
            get
            {
                var stats = EquipmentStats.Zero;
                foreach (var slot in _slots.Where(s => s.IsOperational))
                {
                    stats = stats + slot.InstalledEquipment.GetStatModifiers();
                }
                return stats;
            }
        }

        /// <summary>
        /// Event fired when the system's capabilities change.
        /// </summary>
        public event Action OnCapabilitiesChanged;

        public HardpointSystem(int crewCapacity, Random random = null)
        {
            _crewManager = new CrewManager(crewCapacity, _slots, random);

            // Subscribe to crew manager events
            _crewManager.OnStationLostCrew += slot => OnCapabilitiesChanged?.Invoke();
        }

        /// <summary>
        /// Adds a hardpoint slot to this system.
        /// </summary>
        public HardpointSlot AddSlot(string name, HardpointType type)
        {
            var slot = new HardpointSlot(name, type);
            slot.OnOperationalChanged += (s, op) => OnCapabilitiesChanged?.Invoke();
            _slots.Add(slot);
            return slot;
        }

        /// <summary>
        /// Gets all slots of a specific type.
        /// </summary>
        public IEnumerable<HardpointSlot> GetSlots(HardpointType type)
        {
            return _slots.Where(s => s.Type == type);
        }

        /// <summary>
        /// Gets all weapon slots that are ready to fire.
        /// </summary>
        public IEnumerable<HardpointSlot> GetReadyWeapons()
        {
            return _slots.Where(s =>
                s.Type == HardpointType.Weapon &&
                s.IsOperational &&
                s.InstalledEquipment is WeaponEquipment weapon &&
                weapon.IsReady);
        }

        /// <summary>
        /// Fires a weapon at a target.
        /// </summary>
        /// <param name="slot">Weapon slot to fire</param>
        /// <param name="target">Target entity</param>
        /// <param name="state">Game state</param>
        /// <param name="owner">Owner entity</param>
        /// <returns>True if weapon fired successfully</returns>
        public bool FireWeapon(HardpointSlot slot, IEntity target, IGameState state, IEntity owner)
        {
            if (slot.InstalledEquipment is WeaponEquipment weapon)
            {
                weapon.Target = target;
                return weapon.Activate(state, owner);
            }
            return false;
        }

        /// <summary>
        /// Ticks cooldowns on all weapons. Call at start of turn.
        /// </summary>
        public void TickWeaponCooldowns()
        {
            foreach (var slot in _slots.Where(s => s.Type == HardpointType.Weapon))
            {
                if (slot.InstalledEquipment is WeaponEquipment weapon)
                {
                    weapon.TickCooldown();
                }
            }
        }

        /// <summary>
        /// Processes damage and crew casualties.
        /// </summary>
        /// <param name="damage">Damage taken</param>
        /// <returns>Number of crew killed</returns>
        public int ProcessDamage(int damage)
        {
            return _crewManager.ProcessDamage(damage);
        }

        /// <summary>
        /// Calculates effective movement range based on equipment.
        /// </summary>
        /// <param name="baseMovement">Base movement from entity stats</param>
        public int GetEffectiveMovement(int baseMovement)
        {
            if (!CanMove)
            {
                return 0;
            }

            return baseMovement + TotalStats.MovementBonus;
        }
    }

    /// <summary>
    /// Builder for creating submarine hardpoint configurations.
    /// </summary>
    public class HardpointSystemBuilder
    {
        private readonly HardpointSystem _system;
        private readonly List<(HardpointSlot slot, Equipment equipment, int crew)> _assignments
            = new List<(HardpointSlot, Equipment, int)>();

        public HardpointSystemBuilder(int crewCapacity)
        {
            _system = new HardpointSystem(crewCapacity);
        }

        public HardpointSystemBuilder AddWeaponSlot(string name, Equipment weapon = null, int crew = 0)
        {
            var slot = _system.AddSlot(name, HardpointType.Weapon);
            if (weapon != null)
            {
                _assignments.Add((slot, weapon, crew));
            }
            return this;
        }

        public HardpointSystemBuilder AddEngineSlot(string name, Equipment engine = null, int crew = 0)
        {
            var slot = _system.AddSlot(name, HardpointType.Engine);
            if (engine != null)
            {
                _assignments.Add((slot, engine, crew));
            }
            return this;
        }

        public HardpointSystemBuilder AddNavigationSlot(string name, Equipment nav = null, int crew = 0)
        {
            var slot = _system.AddSlot(name, HardpointType.Navigation);
            if (nav != null)
            {
                _assignments.Add((slot, nav, crew));
            }
            return this;
        }

        public HardpointSystemBuilder AddShieldSlot(string name, Equipment shield = null, int crew = 0)
        {
            var slot = _system.AddSlot(name, HardpointType.Shield);
            if (shield != null)
            {
                _assignments.Add((slot, shield, crew));
            }
            return this;
        }

        public HardpointSystemBuilder AddUtilitySlot(string name, Equipment utility = null, int crew = 0)
        {
            var slot = _system.AddSlot(name, HardpointType.Utility);
            if (utility != null)
            {
                _assignments.Add((slot, utility, crew));
            }
            return this;
        }

        public HardpointSystem Build()
        {
            // Install equipment and assign crew
            foreach (var (slot, equipment, crew) in _assignments)
            {
                slot.InstallEquipment(equipment);
                if (crew > 0)
                {
                    _system.Crew.AssignCrewToSlot(slot, crew);
                }
            }

            return _system;
        }
    }
}
