using System;
using SubGame.Core.Config;
using SubGame.Core.Equipment;
using SubGame.Core.Grid;

namespace SubGame.Core.Entities
{
    /// <summary>
    /// Represents a player-controlled submarine entity.
    /// Submarines have hardpoint slots for equipment and crew to operate them.
    /// </summary>
    public class Submarine : Entity
    {
        /// <inheritdoc/>
        public override EntityType EntityType => EntityType.Submarine;

        /// <summary>
        /// The hardpoint and crew system for this submarine.
        /// </summary>
        public HardpointSystem Hardpoints { get; }

        /// <summary>
        /// Effective movement range accounting for equipment and crew.
        /// </summary>
        public override int MovementRange
        {
            get
            {
                if (!Hardpoints.CanMove)
                {
                    return 0;
                }
                return Hardpoints.GetEffectiveMovement(base.MovementRange);
            }
        }

        /// <summary>
        /// Creates a new submarine at the specified position with default configuration.
        /// </summary>
        /// <param name="position">Starting position on the grid</param>
        public Submarine(GridCoordinate position)
            : this(Guid.NewGuid(), position, new SubmarineConfig())
        {
        }

        /// <summary>
        /// Creates a new submarine at the specified position with a custom name.
        /// </summary>
        /// <param name="position">Starting position on the grid</param>
        /// <param name="name">Display name for this submarine</param>
        public Submarine(GridCoordinate position, string name)
            : this(Guid.NewGuid(), position, new SubmarineConfig(name))
        {
        }

        /// <summary>
        /// Creates a new submarine at the specified position with custom configuration.
        /// </summary>
        /// <param name="position">Starting position on the grid</param>
        /// <param name="config">Configuration defining submarine stats</param>
        public Submarine(GridCoordinate position, SubmarineConfig config)
            : this(Guid.NewGuid(), position, config)
        {
        }

        /// <summary>
        /// Creates a new submarine with a specific ID (useful for deserialization/networking).
        /// </summary>
        /// <param name="id">Unique identifier for this submarine</param>
        /// <param name="position">Starting position on the grid</param>
        /// <param name="config">Configuration defining submarine stats</param>
        /// <exception cref="ArgumentNullException">Thrown if config is null</exception>
        /// <exception cref="ArgumentException">Thrown if config is invalid</exception>
        public Submarine(Guid id, GridCoordinate position, SubmarineConfig config)
            : base(
                id,
                config?.Name ?? throw new ArgumentNullException(nameof(config)),
                position,
                config.MaxHealth,
                config.MovementRange,
                config.AttackRange,
                config.AttackDamage,
                config.Size)
        {
            if (!config.IsValid())
            {
                throw new ArgumentException("Configuration is invalid", nameof(config));
            }

            // Initialize hardpoint system
            Hardpoints = CreateHardpointSystem(config);

            // Wire up damage to crew casualties
            OnDamageTaken += (entity, damage) => Hardpoints.ProcessDamage(damage);
        }

        private HardpointSystem CreateHardpointSystem(SubmarineConfig config)
        {
            var builder = new HardpointSystemBuilder(config.CrewCapacity);

            // Add navigation (always 1)
            builder.AddNavigationSlot("Navigation Console", NavigationFactory.StandardNavigation(), 1);

            // Add engine slots
            for (int i = 0; i < config.EngineSlots; i++)
            {
                builder.AddEngineSlot($"Engine {i + 1}", EngineFactory.StandardEngine(), 1);
            }

            // Add weapon slots
            for (int i = 0; i < config.WeaponSlots; i++)
            {
                // Default: first weapon is harpoon, second is torpedo
                var weapon = i == 0 ? WeaponFactory.HarpoonGun() : WeaponFactory.TorpedoLauncher();
                int crew = weapon.CrewRequired;
                builder.AddWeaponSlot($"Weapon Bay {i + 1}", weapon, crew);
            }

            // Add utility slots
            for (int i = 0; i < config.UtilitySlots; i++)
            {
                builder.AddUtilitySlot($"Utility Bay {i + 1}");
            }

            return builder.Build();
        }
    }
}
