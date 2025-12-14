namespace SubGame.Core.Equipment
{
    /// <summary>
    /// Types of hardpoint slots available on submarines.
    /// </summary>
    public enum HardpointType
    {
        /// <summary>
        /// Weapon hardpoint - torpedoes, harpoons, etc.
        /// </summary>
        Weapon,

        /// <summary>
        /// Engine hardpoint - propulsion systems affecting movement.
        /// </summary>
        Engine,

        /// <summary>
        /// Navigation hardpoint - required for any movement.
        /// </summary>
        Navigation,

        /// <summary>
        /// Shield hardpoint - damage reduction/absorption.
        /// </summary>
        Shield,

        /// <summary>
        /// Utility hardpoint - sonar, repairs, flares, etc.
        /// </summary>
        Utility
    }
}
