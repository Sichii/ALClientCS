#region
using AL.SocketClient.Model;
#endregion

namespace AL.Client.Model;

/// <summary>
///     Represents the death of a monster this client could see.
/// </summary>
/// <param name="Monster">
///     The monster as the client last saw it, handed over as it leaves the client's monster list.
/// </param>
/// <param name="Points">
///     For a cooperative boss, the server's final tally of points by character name, everyone included; null for any other
///     monster.
/// </param>
public sealed record MonsterDeathData(Monster Monster, IReadOnlyDictionary<string, float>? Points = null);
