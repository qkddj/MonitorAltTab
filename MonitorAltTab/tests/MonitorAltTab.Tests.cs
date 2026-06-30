using System;
using System.Collections.Generic;
using MonitorAltTab;

internal static class MonitorAltTabTests
{
    private static int passed;
    private static int failed;

    public static int Main()
    {
        Run("WindowFilter includes windows that overlap the current monitor", WindowFilterIncludesOverlappingWindows);
        Run("WindowFilter excludes windows outside the current monitor", WindowFilterExcludesOutsideWindows);
        Run("WindowFilter excludes tiny border overlap from adjacent monitor", WindowFilterExcludesTinyBorderOverlap);
        Run("WindowBoundsSelector uses restore bounds for minimized windows", WindowBoundsSelectorUsesRestoreBoundsForMinimizedWindows);
        Run("WindowBoundsSelector keeps current bounds for normal windows", WindowBoundsSelectorKeepsCurrentBoundsForNormalWindows);
        Run("WindowCycler selects next window after current", WindowCyclerSelectsNextWindowAfterCurrent);
        Run("WindowCycler wraps when current window is last", WindowCyclerWrapsAtEnd);
        Run("WindowCycler selects previous window when shift is held", WindowCyclerSelectsPreviousWindow);
        Run("SwitchPlanner suppresses default Alt+Tab with fewer than two monitor windows", SwitchPlannerSuppressesDefaultWithSingleWindow);
        Run("SwitchPlanner handles hotkey when a different monitor window is available", SwitchPlannerHandlesAvailableWindow);
        Run("SwitchPlanner handles multiple next steps in one plan", SwitchPlannerHandlesMultipleNextSteps);
        Run("SwitchPlanner handles multiple previous steps in one plan", SwitchPlannerHandlesMultiplePreviousSteps);
        Run("AltTabSession starts with next window on the current monitor", AltTabSessionStartsWithNextWindow);
        Run("AltTabSession advances selection while Alt is held", AltTabSessionAdvancesSelection);
        Run("AltTabSession moves backward with Shift+Tab", AltTabSessionMovesBackward);
        Run("AltTabSession ignores windows from other monitors", AltTabSessionIgnoresOtherMonitorWindows);
        Run("AltTabSession shows overlay selection for a single monitor window", AltTabSessionShowsSingleWindow);

        Console.WriteLine("Passed: {0}, Failed: {1}", passed, failed);
        return failed == 0 ? 0 : 1;
    }

    private static void WindowFilterIncludesOverlappingWindows()
    {
        var monitor = new Rect(0, 0, 1920, 1080);
        var window = new WindowInfo(new IntPtr(1), "Editor", new Rect(100, 100, 700, 500));

        AssertTrue(WindowFilter.IsOnMonitor(window, monitor), "Expected overlapping window to be included.");
    }

    private static void WindowFilterExcludesOutsideWindows()
    {
        var monitor = new Rect(0, 0, 1920, 1080);
        var window = new WindowInfo(new IntPtr(2), "Browser", new Rect(2000, 100, 2600, 500));

        AssertFalse(WindowFilter.IsOnMonitor(window, monitor), "Expected outside window to be excluded.");
    }

    private static void WindowFilterExcludesTinyBorderOverlap()
    {
        var monitor = new Rect(0, 0, 1920, 1080);
        var adjacentWindow = new WindowInfo(new IntPtr(4), "Adjacent", new Rect(1912, 0, 3840, 1080));

        AssertFalse(WindowFilter.IsOnMonitor(adjacentWindow, monitor), "Expected tiny border overlap to be excluded.");
    }

    private static void WindowBoundsSelectorUsesRestoreBoundsForMinimizedWindows()
    {
        var minimizedBounds = new Rect(-32000, -32000, -31840, -31900);
        var restoreBounds = new Rect(100, 100, 900, 700);

        var selected = WindowBoundsSelector.Select(minimizedBounds, restoreBounds, true);

        AssertEqual(restoreBounds, selected, "Expected restore bounds for minimized windows.");
    }

    private static void WindowBoundsSelectorKeepsCurrentBoundsForNormalWindows()
    {
        var currentBounds = new Rect(100, 100, 900, 700);
        var restoreBounds = new Rect(300, 300, 1200, 900);

        var selected = WindowBoundsSelector.Select(currentBounds, restoreBounds, false);

        AssertEqual(currentBounds, selected, "Expected current bounds for non-minimized windows.");
    }

    private static void WindowCyclerSelectsNextWindowAfterCurrent()
    {
        var windows = new List<WindowInfo>
        {
            new WindowInfo(new IntPtr(1), "One", new Rect(0, 0, 500, 500)),
            new WindowInfo(new IntPtr(2), "Two", new Rect(0, 0, 500, 500)),
            new WindowInfo(new IntPtr(3), "Three", new Rect(0, 0, 500, 500))
        };

        var selected = WindowCycler.Select(windows, new IntPtr(1), Direction.Next);

        AssertEqual(new IntPtr(2), selected.Handle, "Expected next window after current.");
    }

    private static void WindowCyclerWrapsAtEnd()
    {
        var windows = new List<WindowInfo>
        {
            new WindowInfo(new IntPtr(1), "One", new Rect(0, 0, 500, 500)),
            new WindowInfo(new IntPtr(2), "Two", new Rect(0, 0, 500, 500))
        };

        var selected = WindowCycler.Select(windows, new IntPtr(2), Direction.Next);

        AssertEqual(new IntPtr(1), selected.Handle, "Expected next selection to wrap.");
    }

    private static void WindowCyclerSelectsPreviousWindow()
    {
        var windows = new List<WindowInfo>
        {
            new WindowInfo(new IntPtr(1), "One", new Rect(0, 0, 500, 500)),
            new WindowInfo(new IntPtr(2), "Two", new Rect(0, 0, 500, 500)),
            new WindowInfo(new IntPtr(3), "Three", new Rect(0, 0, 500, 500))
        };

        var selected = WindowCycler.Select(windows, new IntPtr(2), Direction.Previous);

        AssertEqual(new IntPtr(1), selected.Handle, "Expected previous window before current.");
    }

    private static void SwitchPlannerSuppressesDefaultWithSingleWindow()
    {
        var monitor = new Rect(0, 0, 1920, 1080);
        var windows = new List<WindowInfo>
        {
            new WindowInfo(new IntPtr(1), "Only", new Rect(100, 100, 700, 500))
        };

        var result = SwitchPlanner.Plan(windows, monitor, new IntPtr(1), Direction.Next);

        AssertTrue(result.SuppressDefault, "Expected hotkey to suppress Windows default Alt+Tab.");
        AssertFalse(result.HasTarget, "Expected no target when there is no other monitor-local window.");
        AssertEqual(IntPtr.Zero, result.TargetHandle, "Expected no target when the hotkey is not handled.");
    }

    private static void SwitchPlannerHandlesAvailableWindow()
    {
        var monitor = new Rect(0, 0, 1920, 1080);
        var windows = new List<WindowInfo>
        {
            new WindowInfo(new IntPtr(1), "One", new Rect(100, 100, 700, 500)),
            new WindowInfo(new IntPtr(2), "Two", new Rect(800, 100, 1400, 500)),
            new WindowInfo(new IntPtr(3), "Other monitor", new Rect(2000, 100, 2600, 500))
        };

        var result = SwitchPlanner.Plan(windows, monitor, new IntPtr(1), Direction.Next);

        AssertTrue(result.SuppressDefault, "Expected hotkey to suppress Windows default Alt+Tab.");
        AssertTrue(result.HasTarget, "Expected target on current monitor.");
        AssertEqual(new IntPtr(2), result.TargetHandle, "Expected target on current monitor.");
    }

    private static void SwitchPlannerHandlesMultipleNextSteps()
    {
        var monitor = new Rect(0, 0, 1920, 1080);
        var windows = new List<WindowInfo>
        {
            new WindowInfo(new IntPtr(1), "One", new Rect(100, 100, 500, 500)),
            new WindowInfo(new IntPtr(2), "Two", new Rect(600, 100, 1000, 500)),
            new WindowInfo(new IntPtr(3), "Three", new Rect(1100, 100, 1500, 500))
        };

        var result = SwitchPlanner.Plan(windows, monitor, new IntPtr(1), 2);

        AssertTrue(result.HasTarget, "Expected a target for multiple next steps.");
        AssertEqual(new IntPtr(3), result.TargetHandle, "Expected two next steps to select the third window.");
    }

    private static void SwitchPlannerHandlesMultiplePreviousSteps()
    {
        var monitor = new Rect(0, 0, 1920, 1080);
        var windows = new List<WindowInfo>
        {
            new WindowInfo(new IntPtr(1), "One", new Rect(100, 100, 500, 500)),
            new WindowInfo(new IntPtr(2), "Two", new Rect(600, 100, 1000, 500)),
            new WindowInfo(new IntPtr(3), "Three", new Rect(1100, 100, 1500, 500))
        };

        var result = SwitchPlanner.Plan(windows, monitor, new IntPtr(1), -1);

        AssertTrue(result.HasTarget, "Expected a target for previous steps.");
        AssertEqual(new IntPtr(3), result.TargetHandle, "Expected previous step from first window to wrap to third.");
    }

    private static void AltTabSessionStartsWithNextWindow()
    {
        var session = AltTabSession.Start(
            ThreeWindowList(),
            new Rect(0, 0, 1920, 1080),
            new IntPtr(1),
            Direction.Next);

        AssertTrue(session.HasSelection, "Expected initial selection.");
        AssertEqual(new IntPtr(2), session.Selected.Handle, "Expected next window to be selected first.");
    }

    private static void AltTabSessionAdvancesSelection()
    {
        var session = AltTabSession.Start(
            ThreeWindowList(),
            new Rect(0, 0, 1920, 1080),
            new IntPtr(1),
            Direction.Next);

        session.Advance(Direction.Next);

        AssertEqual(new IntPtr(3), session.Selected.Handle, "Expected second Tab press to select the third window.");
    }

    private static void AltTabSessionMovesBackward()
    {
        var session = AltTabSession.Start(
            ThreeWindowList(),
            new Rect(0, 0, 1920, 1080),
            new IntPtr(1),
            Direction.Previous);

        AssertEqual(new IntPtr(3), session.Selected.Handle, "Expected Shift+Tab from first window to wrap backward.");
    }

    private static void AltTabSessionIgnoresOtherMonitorWindows()
    {
        var windows = new List<WindowInfo>
        {
            new WindowInfo(new IntPtr(1), "One", new Rect(100, 100, 500, 500)),
            new WindowInfo(new IntPtr(2), "Two", new Rect(2000, 100, 2400, 500)),
            new WindowInfo(new IntPtr(3), "Three", new Rect(600, 100, 1000, 500))
        };

        var session = AltTabSession.Start(windows, new Rect(0, 0, 1920, 1080), new IntPtr(1), Direction.Next);

        AssertEqual(2, session.Windows.Count, "Expected only current monitor windows.");
        AssertEqual(new IntPtr(3), session.Selected.Handle, "Expected off-monitor window to be skipped.");
    }

    private static void AltTabSessionShowsSingleWindow()
    {
        var windows = new List<WindowInfo>
        {
            new WindowInfo(new IntPtr(1), "Only", new Rect(100, 100, 500, 500))
        };

        var session = AltTabSession.Start(windows, new Rect(0, 0, 1920, 1080), new IntPtr(1), Direction.Next);

        AssertTrue(session.HasSelection, "Expected one window to still be selectable for overlay display.");
        AssertEqual(1, session.Windows.Count, "Expected exactly one window in the overlay.");
        AssertEqual(new IntPtr(1), session.Selected.Handle, "Expected the only window to be selected.");
    }

    private static List<WindowInfo> ThreeWindowList()
    {
        return new List<WindowInfo>
        {
            new WindowInfo(new IntPtr(1), "One", new Rect(100, 100, 500, 500)),
            new WindowInfo(new IntPtr(2), "Two", new Rect(600, 100, 1000, 500)),
            new WindowInfo(new IntPtr(3), "Three", new Rect(1100, 100, 1500, 500))
        };
    }

    private static void Run(string name, Action test)
    {
        try
        {
            test();
            passed++;
            Console.WriteLine("PASS {0}", name);
        }
        catch (Exception ex)
        {
            failed++;
            Console.WriteLine("FAIL {0}: {1}", name, ex.Message);
        }
    }

    private static void AssertTrue(bool value, string message)
    {
        if (!value)
        {
            throw new InvalidOperationException(message);
        }
    }

    private static void AssertFalse(bool value, string message)
    {
        if (value)
        {
            throw new InvalidOperationException(message);
        }
    }

    private static void AssertEqual(IntPtr expected, IntPtr actual, string message)
    {
        if (expected != actual)
        {
            throw new InvalidOperationException(message + " Expected " + expected + ", got " + actual + ".");
        }
    }

    private static void AssertEqual(int expected, int actual, string message)
    {
        if (expected != actual)
        {
            throw new InvalidOperationException(message + " Expected " + expected + ", got " + actual + ".");
        }
    }

    private static void AssertEqual(Rect expected, Rect actual, string message)
    {
        if (expected.Left != actual.Left
            || expected.Top != actual.Top
            || expected.Right != actual.Right
            || expected.Bottom != actual.Bottom)
        {
            throw new InvalidOperationException(
                message
                + " Expected ["
                + expected.Left + "," + expected.Top + "," + expected.Right + "," + expected.Bottom
                + "], got ["
                + actual.Left + "," + actual.Top + "," + actual.Right + "," + actual.Bottom
                + "].");
        }
    }
}
