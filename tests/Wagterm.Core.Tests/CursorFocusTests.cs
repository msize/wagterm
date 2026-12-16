using System.Reflection;

namespace Wagterm.Core.Tests;

/// <summary>The built renderer's cursor policy: only the surface that takes keystrokes draws a cursor.
/// Reflects over the built wagterm assembly, as <see cref="UiaContextTests"/> does.</summary>
public class CursorFocusTests
{
    private static readonly MethodInfo ShowsCursor = LoadUi().GetType("Wagterm.Win32.Program", true)!
        .GetMethod("ShowsCursor", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)!;

    private static Assembly LoadUi()
    {
        string? root = AppContext.BaseDirectory;
        while (root is not null && !Directory.Exists(Path.Combine(root, "src", "Wagterm.Win32"))) root = Path.GetDirectoryName(root);
        return Assembly.LoadFrom(Directory.GetFiles(Path.Combine(root!, "src", "Wagterm.Win32", "bin"), "wagterm.dll", SearchOption.AllDirectories)
            .OrderByDescending(File.GetLastWriteTimeUtc).First());
    }

    private static bool Shows(bool windowActive, bool underCover, bool isInputTarget)
        => (bool)ShowsCursor.Invoke(null, [windowActive, underCover, isInputTarget])!;

    [Fact]
    public void OnlyTheFocusedPaneOfAFocusedWindowShowsACursor()
    {
        Assert.True(Shows(windowActive: true, underCover: false, isInputTarget: true));
        Assert.False(Shows(windowActive: true, underCover: false, isInputTarget: false));   // split sibling
    }

    [Fact]
    public void AnUnfocusedWindowShowsNoCursor()
    {
        Assert.False(Shows(windowActive: false, underCover: false, isInputTarget: true));
        Assert.False(Shows(windowActive: false, underCover: false, isInputTarget: false));
    }

    [Fact]
    public void APaneUnderACoverShowsNoCursor()
    {
        Assert.False(Shows(windowActive: true, underCover: true, isInputTarget: true));
    }
}
