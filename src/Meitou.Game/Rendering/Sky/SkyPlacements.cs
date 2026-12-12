using Meitou.Data.World;

namespace Meitou.Game.Rendering.Sky;

/// <summary>
/// The code mods' placed skies (docs/modding.md "Sky"): each mod holds at most one, and the one set last of all the mods holding one is drawn
/// (<see cref="SkyRenderer.Placement"/>, laid on before each world frame). Set from the host's thread and read on it; the lock keeps a mod that
/// sets from another thread from tearing the list.
/// </summary>
sealed class SkyPlacements
{
    /// <summary>
    /// The held skies, the one set last at the end.
    /// </summary>
    readonly List<(string Mod, SkyPlacement Sky)> _held = [];

    /// <summary>
    /// Guards <see cref="_held"/>.
    /// </summary>
    readonly Lock _gate = new();

    /// <summary>
    /// The sky to draw: the one set last, or null for the game's.
    /// </summary>
    public SkyPlacement? Current
    {
        get
        {
            lock (_gate) return _held.Count > 0 ? _held[^1].Sky : null;
        }
    }

    /// <summary>
    /// Makes <paramref name="sky"/> the mod's placed sky and the one drawn; false, with nothing changed, for a sky that is not
    /// <see cref="SkyPlacement.IsValid"/>.
    /// </summary>
    public bool Set(string mod, SkyPlacement sky)
    {
        if (!sky.IsValid) return false;

        lock (_gate)
        {
            _held.RemoveAll(h => h.Mod == mod);
            _held.Add((mod, sky));
        }
        return true;
    }

    /// <summary>
    /// The sky the mod holds, or null.
    /// </summary>
    public SkyPlacement? Of(string mod)
    {
        lock (_gate) return _held.FindLast(h => h.Mod == mod).Sky;
    }

    /// <summary>
    /// Ends the mod's placed sky; false when it held none.
    /// </summary>
    public bool Drop(string mod)
    {
        lock (_gate) return _held.RemoveAll(h => h.Mod == mod) > 0;
    }
}
