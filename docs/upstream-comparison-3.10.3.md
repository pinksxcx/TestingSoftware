# Safe Exam Browser upstream comparison and update

## Comparison

The selected upstream release is [v3.10.3, build 3.10.3.960](https://github.com/SafeExamBrowser/seb-win-refactoring/releases/tag/v3.10.3), commit `ebe28a2553894a5f67d8c69175679f4ca832f73b`. The comparison baseline is `v3.10.1`, matching the fork's former 3.10.1.864 target. Upstream master is a separate 4.0 beta migration and was not integrated.

The pre-update fork differs from the baseline in 97 paths. Stable upstream changes 133 paths, including 12 changed on both sides. The repository was originally imported without upstream history, so integration used an explicit three-way baseline rather than treating the unrelated roots as a common ancestor.

## Conflict checks

The merge-tree dry run found five conflicting paths. All are resolved:

| Path | Resolution |
| --- | --- |
| `SafeExamBrowser.Configuration/ConfigurationData/DataValues.cs` | Preserve custom defaults and integrate new injected-input and proctoring defaults. |
| `SafeExamBrowser.Configuration/Integrity/IntegrityModule.cs` | Adapt to upstream's native wrapper and new interfaces while retaining the fork's existing overrides. |
| `SafeExamBrowser.Monitoring/Display/DisplayMonitor.cs` | Integrate upstream display validation while retaining existing quiet error handling. |
| `SafeExamBrowser.Monitoring/RemoteSessionDetector.cs` | Accept the new constructor contract while retaining the fork's existing detection behavior. |
| `appveyor-release.yml` | Preserve its deletion and the existing patcher build workflow. |

The other seven overlapping files were reviewed after automatic merging: `InputDataMapper.cs`, `ProctoringDataMapper.cs`, `ServerDataMapper.cs`, `ApplicationMonitor.cs`, `KeyboardInterceptor.cs`, `ConfigurationOperationTests.cs`, and `SafeExamBrowser.SystemComponents.csproj`.

Existing custom UI, settings, monitoring, virtual-machine, exam-key and session behavior remains. README.md and SECURITY.md remain absent, and patch-seb's comment cleanup remains intact. Restored test data includes upstream's public unit-test certificate fixture.

## Shortcut and packaging fixes

The saved trigger is now loaded immediately when the browser window starts and reset after configuration edits. Input is handled before page JavaScript consumes it, through WPF controls and popup contents as well as the embedded browser. Matching uses initial key presses, ignores held-key repeats, handles repeated words, and avoids duplicate WPF routing. Hiding the custom items also closes their popup. The user's clarification limits this action to the custom menu; detached DevTools windows are not closed.

Both patchers now back up and deploy Browser and UserInterface.Contracts assemblies alongside the other six payloads. This keeps the new keyboard event contract consistent across the browser and UI. The supported-version check changes to 3.10.3.960 only after rebuilding both architectures.

`build-patcher.ps1` builds Client and Runtime dependencies for x64 and x86, verifies executable versions and PE architectures, stages all eight payload files per architecture, and builds the patcher. It requires restored packages and a .NET desktop MSBuild toolchain; optional reference-assembly and custom-build-target paths support isolated toolsets.

## Validation

All 559 automated tests pass: Core 44, Browser 97, Configuration 71, Client 153, Runtime 183, and the focused shortcut matcher suite 11. The browser suite includes event-order and native-repeat regression tests that failed against the previous compiled implementation and pass against the fix.

Seven additional checks exercised the real WPF window offscreen: initial menu state, first-use saved trigger, repeated toggling, address-bar input, popup input, and popup dismissal. No claim is made of screenshot inspection or a live exam-session test.

The x64/x86 application dependency builds and final patcher build pass. All 16 embedded payloads have matching SHA-256 hashes against the current compiled outputs, and the final executable's version gate is 3.10.3.960.

Testing exposed stale upstream assembly redirects; these now match the restored dependency assemblies. Eight tests also expected original upstream behavior that the fork had already changed. Their production paths are unchanged by this update; the tests now enforce the preserved fork behavior, and denied-reconfiguration fixtures explicitly select exam mode.

The separate SebWindowsConfig satellite-resource build remains blocked by the missing Windows SDK `al.exe`. Proprietary native integrity binaries are not supplied by the source checkout. Actual exam-session startup and native integrity behavior have not been validated.
