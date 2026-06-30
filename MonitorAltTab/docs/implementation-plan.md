# MonitorAltTab Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Create a tray app that cycles only windows on the current monitor when the user presses Alt+Tab.

**Architecture:** Keep Win32 interop isolated from deterministic selection logic. Test the filtering and cycling logic with a tiny console test runner, then compile the WinForms tray executable with `csc.exe`.

**Tech Stack:** C# 7.3, .NET Framework WinForms, Win32 P/Invoke, PowerShell build scripts.

---

### Task 1: Testable Window Selection Logic

**Files:**
- Create: `MonitorAltTab/tests/MonitorAltTab.Tests.cs`
- Create: `MonitorAltTab/src/WindowModels.cs`
- Create: `MonitorAltTab/src/WindowFilter.cs`
- Create: `MonitorAltTab/src/WindowCycler.cs`
- Create: `MonitorAltTab/build-tests.ps1`

- [ ] Write failing tests for monitor intersection and next/previous cycling.
- [ ] Run `powershell -ExecutionPolicy Bypass -File .\build-tests.ps1` and confirm failure before implementation.
- [ ] Implement minimal model, filter, and cycler classes.
- [ ] Run the tests again and confirm pass.

### Task 2: Win32 Tray App

**Files:**
- Create: `MonitorAltTab/src/Program.cs`
- Create: `MonitorAltTab/src/TrayAppContext.cs`
- Create: `MonitorAltTab/src/KeyboardHook.cs`
- Create: `MonitorAltTab/src/NativeMethods.cs`
- Create: `MonitorAltTab/src/WindowEnumerator.cs`
- Create: `MonitorAltTab/src/AltTabController.cs`
- Create: `MonitorAltTab/build.ps1`

- [ ] Add WinForms tray application entrypoint.
- [ ] Add low-level keyboard hook for Alt+Tab and Alt+Shift+Tab.
- [ ] Enumerate visible, normal top-level windows.
- [ ] Activate the next or previous window on the cursor monitor.
- [ ] Build `bin\MonitorAltTab.exe`.

### Task 3: Documentation

**Files:**
- Create: `MonitorAltTab/README.md`

- [ ] Document build and run commands.
- [ ] Document limitations and exit behavior.

### Task 4: Verification

- [ ] Run tests with `.\build-tests.ps1`.
- [ ] Run app build with `.\build.ps1`.
- [ ] Confirm expected output files exist.
