using System;
using System.Collections.Generic;

namespace Clicket.Core;

/// <summary>
/// Which modifiers the user holds, and which hotkey a press means. Windows' key state mixes the user's keys with those a
/// running macro sends, so it is believed only for keys Clicket has not touched since the user last did.
/// Used on the hook thread only: no locks, no allocation per event.
/// </summary>
public sealed class HotkeyMatcher
{
    private enum Sent : byte { Nothing, Down, Up }

    private static readonly int[] Sided = { Vk.LShift, Vk.RShift, Vk.LControl, Vk.RControl, Vk.LMenu, Vk.RMenu, Vk.LWin, Vk.RWin };
    private static readonly int[] All = { Vk.LShift, Vk.RShift, Vk.LControl, Vk.RControl, Vk.LMenu, Vk.RMenu, Vk.LWin, Vk.RWin, Vk.Shift, Vk.Control, Vk.Menu };
    private static readonly HashSet<Hotkey> None = new HashSet<Hotkey>();

    private readonly bool[] _down = new bool[256];
    private readonly bool[] _unsure = new bool[256];
    private readonly Sent[] _sent = new Sent[256];
    private Modifiers _sure;
    private volatile HashSet<Hotkey> _triggers = None;
    private volatile StopKey _stop = new StopKey(default);
    private volatile bool _macroRunning;

    /// <summary>The modifiers the user holds now.</summary>
    public Modifiers Held { get; private set; }

    /// <summary>The hotkeys to report. The set is replaced, never changed, so the hook thread reads it without a lock.</summary>
    public void SetTriggers(HashSet<Hotkey> triggers, Hotkey stop)
    {
        _stop = new StopKey(stop);
        _triggers = triggers;
    }

    /// <summary>While a macro runs, the stop hotkey also matches with extra modifiers held.</summary>
    public bool MacroRunning
    {
        get => _macroRunning;
        set => _macroRunning = value;
    }

    /// <summary>A key event that did not come from Clicket.</summary>
    public void OnUserKey(int vk, bool down)
    {
        if (!Vk.IsModifier(vk)) return;
        _down[vk] = down;
        _sent[vk] = Sent.Nothing;
        _unsure[vk] = false;
        Recompute();
    }

    /// <summary>A key event Clicket sent. It never changes what the user holds, only how far Windows' state can be believed.</summary>
    public void OnOwnKey(int vk, bool down)
    {
        if (Vk.IsModifier(vk)) _sent[vk] = down ? Sent.Down : Sent.Up;
    }

    /// <summary>
    /// Catches up with presses and releases no hook saw (before the hook started, or on the secure desktop).
    /// Called before matching a press.
    /// </summary>
    public void Reconcile(Func<int, bool> isDown)
    {
        foreach (var vk in Sided)
        {
            if (_sent[vk] == Sent.Down) continue;
            var down = isDown(vk);
            if (_sent[vk] == Sent.Up)
            {
                // Released by Clicket: the user may still hold it, or have let go unseen. Once both agree it is up, Windows'
                // state is the user's again.
                _unsure[vk] = _down[vk] && !down;
                if (down || _down[vk]) continue;
                _sent[vk] = Sent.Nothing;
            }
            _down[vk] = down;
        }
        Recompute();
    }

    /// <summary>
    /// After a gap in which no event was seen (hook start, session unlock, resume): Windows' state is the only witness,
    /// except for keys a running macro holds down.
    /// </summary>
    public void Restart(Func<int, bool> isDown)
    {
        foreach (var vk in Sided)
        {
            var sentDown = _sent[vk] == Sent.Down;
            _down[vk] = !sentDown && isDown(vk);
            _unsure[vk] = false;
            if (!sentDown) _sent[vk] = Sent.Nothing;
        }
        _down[Vk.Shift] = _down[Vk.Control] = _down[Vk.Menu] = false;
        Recompute();
    }

    /// <summary>
    /// The hotkey a press of <paramref name="vk"/> means. Hotkeys match their exact modifiers, with those a macro released
    /// from under the user counted as held first and then as not; the stop hotkey, while a macro runs, needs only its own
    /// modifiers among those held.
    /// </summary>
    public bool TryMatch(int vk, out Hotkey hotkey)
    {
        hotkey = new Hotkey(vk, Held);
        if (_triggers.Contains(hotkey)) return true;
        if (_sure != Held)
        {
            hotkey = new Hotkey(vk, _sure);
            if (_triggers.Contains(hotkey)) return true;
        }
        var stop = _stop.Hotkey;
        if (!_macroRunning || stop.IsEmpty || stop.Key != vk || (Held & stop.Modifiers) != stop.Modifiers) return false;
        hotkey = stop;
        return true;
    }

    private void Recompute()
    {
        Modifiers held = Modifiers.None, sure = Modifiers.None;
        foreach (var vk in All)
        {
            if (!_down[vk]) continue;
            held |= Vk.ModifierOf(vk);
            if (!_unsure[vk]) sure |= Vk.ModifierOf(vk);
        }
        Held = held;
        _sure = sure;
    }

    /// <summary>A reference, so the pair (key, modifiers) is swapped whole between threads.</summary>
    private sealed class StopKey
    {
        public StopKey(Hotkey hotkey) => Hotkey = hotkey;
        public Hotkey Hotkey { get; }
    }
}
