#region
using AL.SocketClient.Model;
using AL.SocketClient.SocketModel;
#endregion

namespace AL.Client.Model;

/// <summary>
///     Represents a hit on an entity, with both ends resolved before the client applied its consequences.
/// </summary>
/// <param name="Hit">The frame as the server sent it.</param>
/// <param name="Target">
///     The entity that was hit, as the client held it. A monster a killing hit removed is still named here. Null when the
///     client could not see it.
/// </param>
/// <param name="Attacker">
///     The entity that dealt the hit, as the client held it. Null when the client could not see it. On a burn tick of a
///     monster, <c>hid</c> is the burner's name, which is a visible player's id but a monster's display name, so a monster
///     burner resolves to null; a burn tick of a player carries the burner's id.
/// </param>
public sealed record EntityHitData(HitData Hit, EntityBase? Target, EntityBase? Attacker);