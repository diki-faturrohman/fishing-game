namespace FishingPanic
{
    /// <summary>
    /// State machine memancing sesuai TDD Bagian II, Section 4.
    /// Idle -> Casting -> Waiting -> Bite -> Reeling -> Caught / Escaped -> Idle
    /// </summary>
    public enum FishingState
    {
        Idle,
        Casting,
        Waiting,
        Bite,
        Reeling,
        Caught,
        Escaped
    }
}