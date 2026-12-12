using Meitou.Data.World;
using Meitou.Game.Rendering.Sky;

namespace Meitou.Modding;

/// <summary>
/// A mod's hold on the sky (docs/modding.md "Sky"), from <see cref="ModContext.Sky"/>: it places the sun and the two planets where it wants
/// them (a simulated solar system, a cutscene's staged sky) until <see cref="Release"/>, over the game's fixed sky. Engine API, not in the
/// original.
/// </summary>
public sealed class ModSky
{
    /// <summary>
    /// Every mod's placed skies.
    /// </summary>
    readonly SkyPlacements _store;

    /// <summary>
    /// The mod this handle places for.
    /// </summary>
    readonly string _modId;

    /// <summary>
    /// A mod's handle on the sky.
    /// </summary>
    internal ModSky(SkyPlacements store, string modId) => (_store, _modId) = (store, modId);

    /// <summary>
    /// The sky this mod places, or null.
    /// </summary>
    public SkyPlacement? Placed => _store.Of(_modId);

    /// <summary>
    /// The sky drawn from the next world frame: this mod's or, when another mod placed one later, that one; null for the game's.
    /// </summary>
    public SkyPlacement? Drawn => _store.Current;

    /// <summary>
    /// Draws <paramref name="sky"/> from the next world frame until <see cref="Release"/> (over the game's sky and over an earlier mod's).
    /// False, with nothing changed, for a sky that is not <see cref="SkyPlacement.IsValid"/>. Call it as often as the sky moves, a frame
    /// callback for one that moves every frame.
    /// </summary>
    public bool Place(SkyPlacement sky) => _store.Set(_modId, sky);

    /// <summary>
    /// Ends this mod's placed sky; false when it held none.
    /// </summary>
    public bool Release() => _store.Drop(_modId);
}
