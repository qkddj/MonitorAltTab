# MonitorAltTab Design

## Goal

Build a small Windows tray app that replaces the practical use of Alt+Tab with monitor-local window cycling.

## Scope

The first version intercepts `Alt+Tab` and `Alt+Shift+Tab`, finds the monitor that currently contains the mouse cursor, filters normal top-level windows to that monitor, and activates the next or previous matching window.

## Non-goals

- Thumbnail Alt+Tab overlay UI.
- UAC, secure desktop, or full-screen game control.
- Switching elevated windows from a non-elevated app.
- Installer packaging.

## Architecture

- `TrayAppContext` owns the tray icon, pause/resume menu, and app lifetime.
- `KeyboardHook` installs a low-level keyboard hook and raises hotkey events.
- `WindowEnumerator` reads top-level windows through Win32 APIs.
- `AltTabController` combines monitor detection, window filtering, and activation.
- `WindowFilter` and `WindowCycler` contain deterministic logic covered by tests.

## Build

The machine has the .NET runtime but no .NET SDK. The app targets .NET Framework WinForms and builds with the Windows-provided `csc.exe`.
