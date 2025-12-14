using System;
using System.Collections.Generic;
using System.Linq;

namespace SubGame.Core.Equipment
{
    /// <summary>
    /// Manages crew assignment and survival for a submarine.
    /// </summary>
    public class CrewManager
    {
        private readonly List<HardpointSlot> _slots;
        private readonly Random _random;

        /// <summary>
        /// Maximum crew capacity.
        /// </summary>
        public int Capacity { get; }

        /// <summary>
        /// Current number of living crew.
        /// </summary>
        public int CurrentCrew { get; private set; }

        /// <summary>
        /// Number of crew currently assigned to stations.
        /// </summary>
        public int AssignedCrew => _slots.Sum(s => s.AssignedCrew);

        /// <summary>
        /// Number of crew not assigned to any station.
        /// </summary>
        public int UnassignedCrew => CurrentCrew - AssignedCrew;

        /// <summary>
        /// Event fired when crew die.
        /// Parameters: number of casualties
        /// </summary>
        public event Action<int> OnCrewDied;

        /// <summary>
        /// Event fired when a station becomes inoperable due to crew loss.
        /// </summary>
        public event Action<HardpointSlot> OnStationLostCrew;

        public CrewManager(int capacity, List<HardpointSlot> slots, Random random = null)
        {
            Capacity = capacity;
            CurrentCrew = capacity; // Start with full crew
            _slots = slots ?? new List<HardpointSlot>();
            _random = random ?? new Random();
        }

        /// <summary>
        /// Assigns crew from the unassigned pool to a slot.
        /// </summary>
        /// <param name="slot">The slot to assign crew to</param>
        /// <param name="count">Number of crew to assign</param>
        /// <returns>Actual number of crew assigned</returns>
        public int AssignCrewToSlot(HardpointSlot slot, int count)
        {
            if (!_slots.Contains(slot))
            {
                return 0;
            }

            int available = UnassignedCrew;
            int toAssign = Math.Min(count, available);

            if (toAssign > 0)
            {
                slot.AddCrew(toAssign);
            }

            return toAssign;
        }

        /// <summary>
        /// Removes crew from a slot, returning them to the unassigned pool.
        /// </summary>
        /// <param name="slot">The slot to remove crew from</param>
        /// <param name="count">Number of crew to remove</param>
        /// <returns>Actual number of crew removed</returns>
        public int RemoveCrewFromSlot(HardpointSlot slot, int count)
        {
            if (!_slots.Contains(slot))
            {
                return 0;
            }

            return slot.RemoveCrew(count);
        }

        /// <summary>
        /// Reassigns crew from one slot to another.
        /// </summary>
        public int ReassignCrew(HardpointSlot from, HardpointSlot to, int count)
        {
            int removed = RemoveCrewFromSlot(from, count);
            if (removed > 0)
            {
                to.AddCrew(removed);
            }
            return removed;
        }

        /// <summary>
        /// Processes crew casualties from damage taken.
        /// Bigger hits have worse survival odds.
        /// </summary>
        /// <param name="damage">Amount of damage taken</param>
        /// <returns>Number of crew killed</returns>
        public int ProcessDamage(int damage)
        {
            if (CurrentCrew == 0 || damage <= 0)
            {
                return 0;
            }

            int casualties = 0;

            // Calculate survival chance per crew member
            // Higher damage = lower survival chance
            // Base survival: 90% at 1 damage, decreasing with more damage
            float baseSurvivalChance = 0.95f;
            float damageMultiplier = 0.02f; // Each point of damage reduces survival by 2%
            float survivalChance = Math.Max(0.1f, baseSurvivalChance - (damage * damageMultiplier));

            // Roll for each crew member
            // We need to track which slots lose crew
            var slotsWithCrew = _slots.Where(s => s.AssignedCrew > 0).ToList();

            // First, determine total casualties
            int potentialCasualties = 0;
            for (int i = 0; i < CurrentCrew; i++)
            {
                if (_random.NextDouble() > survivalChance)
                {
                    potentialCasualties++;
                }
            }

            if (potentialCasualties == 0)
            {
                return 0;
            }

            // Distribute casualties - prioritize unassigned crew first, then random slots
            int unassignedDeaths = Math.Min(potentialCasualties, UnassignedCrew);
            casualties += unassignedDeaths;
            CurrentCrew -= unassignedDeaths;
            potentialCasualties -= unassignedDeaths;

            // Remaining casualties come from assigned crew
            while (potentialCasualties > 0 && slotsWithCrew.Count > 0)
            {
                // Pick a random slot that has crew
                int index = _random.Next(slotsWithCrew.Count);
                var slot = slotsWithCrew[index];

                bool wasOperational = slot.IsOperational;
                slot.RemoveCrew(1);
                CurrentCrew--;
                casualties++;
                potentialCasualties--;

                // Check if slot lost operational status
                if (wasOperational && !slot.IsOperational)
                {
                    OnStationLostCrew?.Invoke(slot);
                }

                // Remove from list if no more crew
                if (slot.AssignedCrew == 0)
                {
                    slotsWithCrew.RemoveAt(index);
                }
            }

            if (casualties > 0)
            {
                OnCrewDied?.Invoke(casualties);
            }

            return casualties;
        }

        /// <summary>
        /// Auto-assigns unassigned crew to understaffed critical systems.
        /// Priority: Navigation, Engine, Weapons.
        /// </summary>
        public void AutoAssignCrew()
        {
            if (UnassignedCrew == 0)
            {
                return;
            }

            // Priority order for auto-assignment
            var priorityOrder = new[]
            {
                HardpointType.Navigation,
                HardpointType.Engine,
                HardpointType.Weapon,
                HardpointType.Shield,
                HardpointType.Utility
            };

            foreach (var type in priorityOrder)
            {
                var understaffedSlots = _slots
                    .Where(s => s.Type == type && s.HasEquipment && s.AssignedCrew < s.RequiredCrew)
                    .OrderBy(s => s.RequiredCrew - s.AssignedCrew); // Fill almost-full slots first

                foreach (var slot in understaffedSlots)
                {
                    int needed = slot.RequiredCrew - slot.AssignedCrew;
                    AssignCrewToSlot(slot, needed);

                    if (UnassignedCrew == 0)
                    {
                        return;
                    }
                }
            }
        }

        /// <summary>
        /// Gets all slots that are currently inoperable due to lack of crew.
        /// </summary>
        public IEnumerable<HardpointSlot> GetInoperableSlots()
        {
            return _slots.Where(s => s.HasEquipment && !s.IsOperational);
        }

        /// <summary>
        /// Gets all operational slots.
        /// </summary>
        public IEnumerable<HardpointSlot> GetOperationalSlots()
        {
            return _slots.Where(s => s.IsOperational);
        }
    }
}
