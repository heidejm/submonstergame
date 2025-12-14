using System;

namespace SubGame.Core.Equipment
{
    /// <summary>
    /// Represents a single hardpoint slot on a submarine.
    /// Can hold one piece of equipment and tracks crew assignment.
    /// </summary>
    public class HardpointSlot
    {
        /// <summary>
        /// Unique identifier for this slot.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// Display name for this slot (e.g., "Forward Weapon Bay").
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Type of equipment this slot accepts.
        /// </summary>
        public HardpointType Type { get; }

        /// <summary>
        /// Currently installed equipment, or null if empty.
        /// </summary>
        public Equipment InstalledEquipment { get; private set; }

        /// <summary>
        /// Number of crew currently assigned to this slot.
        /// </summary>
        public int AssignedCrew { get; private set; }

        /// <summary>
        /// Number of crew required for the installed equipment to function.
        /// Returns 0 if no equipment is installed.
        /// </summary>
        public int RequiredCrew => InstalledEquipment?.CrewRequired ?? 0;

        /// <summary>
        /// Whether this slot has enough crew to operate the installed equipment.
        /// </summary>
        public bool IsOperational => InstalledEquipment != null && AssignedCrew >= RequiredCrew;

        /// <summary>
        /// Whether this slot has equipment installed.
        /// </summary>
        public bool HasEquipment => InstalledEquipment != null;

        /// <summary>
        /// Event fired when operational status changes.
        /// </summary>
        public event Action<HardpointSlot, bool> OnOperationalChanged;

        /// <summary>
        /// Event fired when crew assignment changes.
        /// </summary>
        public event Action<HardpointSlot, int, int> OnCrewChanged;

        public HardpointSlot(string name, HardpointType type)
        {
            Id = Guid.NewGuid();
            Name = name;
            Type = type;
        }

        /// <summary>
        /// Installs equipment into this slot.
        /// </summary>
        /// <param name="equipment">Equipment to install</param>
        /// <returns>True if installation was successful</returns>
        public bool InstallEquipment(Equipment equipment)
        {
            if (equipment == null)
            {
                return false;
            }

            if (equipment.SlotType != Type)
            {
                return false; // Wrong slot type
            }

            // Remove existing equipment first
            if (InstalledEquipment != null)
            {
                UninstallEquipment();
            }

            InstalledEquipment = equipment;
            UpdateOperationalStatus();

            return true;
        }

        /// <summary>
        /// Removes equipment from this slot.
        /// </summary>
        /// <returns>The removed equipment, or null if slot was empty</returns>
        public Equipment UninstallEquipment()
        {
            var removed = InstalledEquipment;

            if (removed != null)
            {
                removed.IsOperational = false;
            }

            InstalledEquipment = null;
            UpdateOperationalStatus();

            return removed;
        }

        /// <summary>
        /// Assigns crew to this slot.
        /// </summary>
        /// <param name="count">Number of crew to assign</param>
        public void AssignCrew(int count)
        {
            if (count < 0) count = 0;

            int oldCount = AssignedCrew;
            AssignedCrew = count;

            if (oldCount != count)
            {
                OnCrewChanged?.Invoke(this, oldCount, count);
                UpdateOperationalStatus();
            }
        }

        /// <summary>
        /// Adds crew to this slot.
        /// </summary>
        /// <param name="count">Number of crew to add</param>
        public void AddCrew(int count)
        {
            AssignCrew(AssignedCrew + count);
        }

        /// <summary>
        /// Removes crew from this slot.
        /// </summary>
        /// <param name="count">Number of crew to remove</param>
        /// <returns>Actual number of crew removed</returns>
        public int RemoveCrew(int count)
        {
            int toRemove = Math.Min(count, AssignedCrew);
            AssignCrew(AssignedCrew - toRemove);
            return toRemove;
        }

        private void UpdateOperationalStatus()
        {
            bool wasOperational = InstalledEquipment?.IsOperational ?? false;
            bool isNowOperational = IsOperational;

            if (InstalledEquipment != null)
            {
                InstalledEquipment.IsOperational = isNowOperational;
            }

            if (wasOperational != isNowOperational)
            {
                OnOperationalChanged?.Invoke(this, isNowOperational);
            }
        }
    }
}
