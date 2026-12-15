using System.Text;
using Wagterm.Core;

namespace Wagterm.Core.Tests;

public class ScrollAnchorTests
{
    private const int Cols = 10, Rows = 3;

    private static void Feed(TerminalEmulator t, string s) => t.Feed(Encoding.ASCII.GetBytes(s));

    /// <summary>The top visible row of a viewport scrolled back by <paramref name="off"/> lines.</summary>
    private static string TopRow(TerminalEmulator t, int off)
    {
        int vi = t.HistoryCount - off;
        var sb = new StringBuilder();
        for (int c = 0; c < Cols; c++)
            sb.Append((char)(vi < t.HistoryCount ? t.GetHistoryCell(vi, c) : t.Screen[vi - t.HistoryCount, c]).Rune);
        return sb.ToString().TrimEnd();
    }

    /// <summary>What the pane does on each output chunk: follow the scroll generation.</summary>
    private static int FeedAnchored(TerminalEmulator t, int off, int from, int to)
    {
        for (int i = from; i <= to; i++)
        {
            long gen = t.ScrollGeneration;
            Feed(t, $"L{i}\r\n");
            off = ScrollAnchor.Follow(off, t.ScrollGeneration - gen, t.HistoryCount);
        }
        return off;
    }

    [Fact]
    public void ScrolledBackView_KeepsItsTextWhileOutputArrives()
    {
        var t = new TerminalEmulator(Cols, Rows);
        for (int i = 1; i <= 50; i++) Feed(t, $"L{i}\r\n");
        int off = 20;
        string top = TopRow(t, off);

        off = FeedAnchored(t, off, 51, 120);

        Assert.Equal(top, TopRow(t, off));
        Assert.Equal(90, off);
    }

    [Fact]
    public void ScrolledBackView_KeepsItsTextAcrossEviction()
    {
        var t = new TerminalEmulator(Cols, Rows) { ScrollbackMax = 100 };
        // Fill history up to the batched-trim threshold, so the next few lines drop hundreds of rows
        // from the front while the viewed text (a few lines up from the bottom) survives.
        const int threshold = 100 + 512;
        int n = 0;
        while (t.HistoryCount < threshold && n < 2 * threshold) Feed(t, $"L{++n}\r\n");
        Assert.Equal(threshold, t.HistoryCount);   // the trim threshold moved: update this setup
        int off = 5;
        string top = TopRow(t, off);
        long gen0 = t.ScrollGeneration; int hist0 = t.HistoryCount;

        off = FeedAnchored(t, off, n + 1, n + 20);

        Assert.True((t.ScrollGeneration - gen0) - (t.HistoryCount - hist0) > 0, "nothing was evicted");
        Assert.Equal(top, TopRow(t, off));
    }

    [Fact]
    public void EvictedAnchor_StopsAtTheOldestLine()
    {
        Assert.Equal(40, ScrollAnchor.Follow(30, 25, 40));
    }

    [Fact]
    public void LiveBottom_FollowsTheOutput()
    {
        var t = new TerminalEmulator(Cols, Rows);
        for (int i = 1; i <= 10; i++) Feed(t, $"L{i}\r\n");
        Assert.Equal(0, FeedAnchored(t, 0, 11, 40));
    }

    [Fact]
    public void InPlaceRepaint_LeavesTheOffsetAlone()
    {
        Assert.Equal(7, ScrollAnchor.Follow(7, 0, 100));
    }
}
