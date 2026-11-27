using System.Diagnostics;
using System.Windows.Forms;
using YMH219.KeyEventLogger.Models;

namespace YMH219.KeyEventLogger.Services;

public sealed class KeyEventRecorder
{
    private readonly List<KeyEventEntry> _entries = [];
    private readonly HashSet<Keys> _heldKeys = [];
    private readonly Stopwatch _sessionClock = new();

    public IReadOnlyList<KeyEventEntry> Entries => _entries;
    public bool IsRecording { get; private set; }
    public TimeSpan Elapsed => _sessionClock.Elapsed;

    public event EventHandler<KeyEventEntry>? EntryAdded;

    public void Start()
    {
        _heldKeys.Clear();
        _sessionClock.Restart();
        IsRecording = true;
    }

    public void Stop()
    {
        IsRecording = false;
        _heldKeys.Clear();
        _sessionClock.Stop();
    }

    public bool TryRecord(Keys keyCode, Keys modifiers, DateTime timestamp)
    {
        if (!IsRecording || IsModifierKey(keyCode) || !_heldKeys.Add(keyCode))
        {
            return false;
        }

        var keyName = FormatKeyName(keyCode, modifiers);
        var entry = new KeyEventEntry(_entries.Count + 1, timestamp, keyName);
        _entries.Add(entry);
        EntryAdded?.Invoke(this, entry);
        return true;
    }

    public void Release(Keys keyCode) => _heldKeys.Remove(keyCode);

    public void ResetPressedKeys() => _heldKeys.Clear();

    public void Clear()
    {
        _entries.Clear();
        _heldKeys.Clear();
    }

    private static bool IsModifierKey(Keys keyCode) => keyCode is
        Keys.ShiftKey or Keys.ControlKey or Keys.Menu or Keys.LShiftKey or
        Keys.RShiftKey or Keys.LControlKey or Keys.RControlKey or
        Keys.LMenu or Keys.RMenu;

    private static string FormatKeyName(Keys keyCode, Keys modifiers)
    {
        var prefix = new List<string>(3);
        if (modifiers.HasFlag(Keys.Control)) prefix.Add("Ctrl");
        if (modifiers.HasFlag(Keys.Alt)) prefix.Add("Alt");
        if (modifiers.HasFlag(Keys.Shift)) prefix.Add("Shift");

        var key = keyCode switch
        {
            >= Keys.D0 and <= Keys.D9 => ((int)keyCode - (int)Keys.D0).ToString(),
            >= Keys.NumPad0 and <= Keys.NumPad9 => "Num " + ((int)keyCode - (int)Keys.NumPad0),
            Keys.OemPeriod => ".",
            Keys.Oemcomma => ",",
            Keys.OemMinus => "-",
            Keys.Oemplus => "+",
            Keys.OemQuestion => "/",
            Keys.OemSemicolon => ";",
            Keys.OemQuotes => "'",
            Keys.OemOpenBrackets => "[",
            Keys.OemCloseBrackets => "]",
            Keys.OemPipe => "\\",
            Keys.Oemtilde => "`",
            Keys.Back => "Backspace",
            Keys.Return => "Enter",
            Keys.Prior => "Page Up",
            Keys.Next => "Page Down",
            Keys.PrintScreen => "Print Screen",
            _ => keyCode.ToString()
        };

        prefix.Add(key);
        return string.Join(" + ", prefix);
    }
}
