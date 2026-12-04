namespace AL.SocketClient.Model;

/// <summary>
///     Represents all of the queued actions that can be taken.
/// </summary>
public sealed record QueuedActionInfo
{
    /// <summary>
    ///     If populated, the compound action is being taken.
    ///     <br />
    ///     This object holds information about when it will finish.
    /// </summary>
    public QueuedAction? Compound { get; init; }

    /// <summary>
    ///     If populated, the exchange action is being taken.
    ///     <br />
    ///     This object holds information about when it will finish.
    /// </summary>
    public QueuedAction? Exchange { get; init; }

    /// <summary>
    ///     If populated, the upgrade action is being taken.
    ///     <br />
    ///     This object holds information about when it will finish.
    /// </summary>
    public QueuedAction? Upgrade { get; init; }

    /// <summary>
    ///     If populated, a slots pull is spinning. The outcome is already decided and rides along with the timer.
    /// </summary>
    public QueuedAction? Slots { get; init; }

    /// <summary>
    ///     If populated, a wheel spin is running. The outcome is already decided and rides along with the timer.
    /// </summary>
    public QueuedAction? Wheel { get; init; }
}