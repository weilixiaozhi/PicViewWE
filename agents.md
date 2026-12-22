# PicView Development Guidelines

## Build & Configuration

- **Solution**: `PicView.slnx` in the `src/` root.
- **Target framework**: `net11.0` (with `net11.0-windows10.0.22621` for Win32 project). Language version set to `preview`.
- **Platforms**: `x64` and `arm64` only — the app and test projects specify `<Platforms>x64;arm64</Platforms>`.
- **AOT**: `PicView.Core` is configured for Native AOT (`PublishAot`, `Trimming=full`, `IsAotCompatible`). Keep code AOT-compatible (no reflection-heavy patterns).
- **Directory.Build.props** (solution root) sets shared properties: `Nullable=enable`, and version info.
- **Linux W.I.P** Linux version has not been released nor tested yet.

### Building the test project only (recommended on Windows)

```powershell
cd src
dotnet build PicView.Tests\PicView.Tests.csproj
```

## Testing

### Framework & Setup

- **Framework**: xUnit.v3 with `Microsoft.NET.Test.Sdk`.
- **Avalonia UI tests**: `Avalonia.Headless` is used through the custom `[AvaloniaFact]` and `[AvaloniaTheory]` attributes in `AvaloniaFactAttribute.cs`; the `Avalonia.Headless.XUnit` package's attributes fail discovery on xunit.v3 4.x.
- **Test project**: `PicView.Tests/PicView.Tests.csproj` — references `PicView.Core`, `PicView.Avalonia`, `PicView.Avalonia.MacOS` (plus `PicView.Core.WindowsNT` on Windows or `PicView.Core.MacOS` on macOS).
- **Global usings** (`GlobalUsings.cs`): `Xunit`, `SettingsManager` (static), `System.Collections.Generic`, `System`.
- **InternalsVisibleTo**: `PicView.Core` exposes internals to `PicView.Tests`.

### Running Tests

- **Agent Guideline**: When running `dotnet test`, never schedule polling/timeout timers (`schedule`). Allow background execution to complete indefinitely and rely on reactive task completion notifications.

Run all tests:

```powershell
cd src
dotnet test PicView.Tests\PicView.Tests.csproj
```

Run a specific test by fully qualified name:

```powershell
dotnet test PicView.Tests\PicView.Tests.csproj --filter "FullyQualifiedName=PicView.Tests.Sizing.InterfaceVisibilityTests.For_SameInputs_AreEqual"
```

Run tests in a specific class:

```powershell
dotnet test PicView.Tests\PicView.Tests.csproj --filter "FullyQualifiedName~PicView.Tests.Navigation.SharedImageCacheTests"
```

Run the input allocation tests in Release. A Debug build makes every async state machine a class that allocates, so they skip themselves there (`-p:Optimize=true` does not help, since an incremental build does not recompile for it):

```powershell
dotnet test PicView.Tests\PicView.Tests.csproj -c Release --filter "FullyQualifiedName~PicView.Tests.Input.InputAllocationTests"
```

Tests that use Debug-only members (such as `UpdateManager.ForceUpdate`) go inside `#if DEBUG`, so the test project still builds in Release.

### Adding New Tests

1. Create a `.cs` file in `PicView.Tests/` (or a subdirectory for organization, e.g., `Navigation/`).
2. Use file-scoped namespace `PicView.Tests` (or `PicView.Tests.SubFolder`).
3. No need to import `Xunit` — it's in `GlobalUsings.cs`.
4. Use `[Fact]` for simple tests, `[Theory]` with `[InlineData]` for parameterized tests.
5. If settings are needed, call `SetDefaults()` in the constructor.

Example test:

```csharp
using PicView.Core.Sizing;

namespace PicView.Tests.Sizing;

public class InterfaceVisibilityTests
{
    [Fact]
    public void For_SameInputs_AreEqual()
    {
        Assert.Equal(InterfaceVisibility.For(true, false, true, WindowMode.Normal),
            InterfaceVisibility.For(true, false, true, WindowMode.Normal));
    }
}
```

## Code Style
For coding conventions and best practices or code-reviews, refer to `docs/CodeStyle.md`.

## Project Structure

| Project | Purpose                                                                                                                        |
|--|--------------------------------------------------------------------------------------------------------------------------------|
| `PicView.Core`            | Platform-independent core logic (navigation, config, file handling, image models). AOT-compatible.                             |
| `PicView.Avalonia`        | Shared Avalonia UI layer (views, controls, themes).                                                                            |
| `PicView.Avalonia.Win32`  | Windows-specific UI and platform services.                                                                                     |
| `PicView.Avalonia.Linux`  | Linux-specific UI and platform services.                                                                                       |
| `PicView.Avalonia.MacOS`  | macOS-specific UI.                                                                                                             |
| `PicView.Core.WindowsNT`  | Windows-specific core utilities.                                                                                               |
| `PicView.Core.Linux`      | Linux-specific core utilities.                                                                                                 |
| `PicView.Core.MacOS`      | macOS-specific core utilities.                                                                                                 |
| `PicView.Benchmarks`      | BenchmarkDotNet performance benchmarks.                                                                                        |
| `PicView.Tests`           | xUnit.v3 test project.                                                                                                         |

__PicView uses custom made theme located in the `PicViewTheme` directory.__

## Architecture Decision Records

`docs/adr/` holds Architecture Decision Records: the lasting architectural rules (module ownership, state owners, project seams), each with its considered options and consequences. Before changing an area, read the ADRs and `GLOSSARY.md` entries that touch it and follow the rules they establish; use the glossary's vocabulary in names and prose.

Do not write an ADR for routine changes (bug fixes, UI tweaks, adding or removing a setting). Write a new numbered record (`NNNN-kebab-title.md`, next free number) only when a change settles or alters a lasting architectural rule. If a change contradicts an existing ADR, surface the conflict instead of silently overriding it, and when it supersedes a record in part, add a `Superseded in part by ADR-NNNN` (or `Updated ...`) note to that record, as the existing ones do.
