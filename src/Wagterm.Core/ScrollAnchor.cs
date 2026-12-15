namespace Wagterm.Core;

/// <summary>Keeps a scrolled-back viewport on the text it shows while output keeps arriving.
///
/// A pane's scroll offset counts lines up from the live bottom. Every line that scrolls into history
/// moves the text one line further from the bottom, so a fixed offset would slide the view along with
/// the output. Each scrolled line either stays in history or evicts the oldest row; both shift the
/// viewport's top line by exactly one relative to the bottom, so the offset grows by the change in
/// <see cref="ITerminalCore.ScrollGeneration"/>, whatever the eviction did. A viewport at the live
/// bottom (offset 0) stays there and follows the output.</summary>
public static class ScrollAnchor
{
    /// <summary>The offset that keeps the same text on screen after <paramref name="scrolledLines"/>
    /// lines scrolled into history. <paramref name="history"/> is the history size after them; when
    /// the anchored text itself was evicted, the view stops at the oldest line.</summary>
    public static int Follow(int offset, long scrolledLines, int history)
    {
        if (offset <= 0 || scrolledLines <= 0) return offset;
        return (int)Math.Clamp(offset + scrolledLines, 0, Math.Max(0, history));
    }
}
