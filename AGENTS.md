# Repository Guidelines

## Project Structure & Module Organization

This is a MonoGame DesktopGL game targeting `netcoreapp3.1`.

- `ACoZ/` contains the game executable: gameplay, screens, players, NPCs, weapons, levels, and shared helpers.
- `ACoZ/Content/` contains MonoGame assets and build metadata (`Content.mgcb`), including sprites, fonts, sounds, tiles, and data files.
- `Desktop.Base/` contains reusable desktop UI controls, screen-system helpers, and virtual input components.
- `Extras/` contains archived font/asset source packages; do not treat it as runtime content.
- `ACoZ.DesktopGL.sln` is the top-level solution. Keep generated `bin/` and `obj/` output out of commits.

## Build, Test, and Development Commands

From the repository root, use the .NET CLI:

```powershell
dotnet restore ACoZ.DesktopGL.sln
dotnet build ACoZ.DesktopGL.sln
dotnet run --project ACoZ/ACoZ.csproj
```

`restore` fetches the pinned MonoGame 3.8 packages, `build` compiles both projects and builds content, and `run` starts the DesktopGL game. The solution defines `Debug` and `Release` configurations; use `dotnet build -c Release` for a release build.

There is currently no automated test project. Validate gameplay changes by building successfully and manually exercising the affected screen, input path, or asset in a local run.

## Coding Style & Naming Conventions

Follow the existing C# style: four-space indentation, braces on their own lines, explicit namespaces, and one public type per file where practical. Use PascalCase for types, methods, and public members; camelCase for private fields and locals. Group related code into the existing folders and preserve the `ACoZ` or `Desktop.Base` namespace matching its project. Keep MonoGame content paths and asset names consistent with their current case and folder naming.

## Testing Guidelines

No test framework or coverage threshold is configured. For changes to gameplay, rendering, input, save data, or content, include a concise manual verification note in the pull request describing the scenario tested.

## Commit & Pull Request Guidelines

Use short, imperative commit subjects, consistent with the history (for example, `Update readme.md` or `Add project files`). Keep commits focused. Pull requests should explain the user-visible or technical change, identify affected areas, mention build/manual test results, and include screenshots or a short recording for visual or gameplay changes. Link an issue when one exists.

## Assets, Licensing & Configuration

Review `LICENSE` before redistributing code. The README states that code is GPL-licensed while graphics and other `Content/` assets remain copyrighted. Do not replace or publish assets without confirming their provenance and license. Keep machine-specific settings and generated files out of source control.


## Visual Debugging

Use a `Debug` build to inspect collision geometry. `ACoZ/Players/Player.cs` draws the player bounds in red and the knife/attack bounds in green; `ACoZ/Npc/Enemies/Enemy.cs` draws enemy bounds in blue and the vision rectangle in yellow. These are compile-time `#if DEBUG && !IPHONE` overlays, not a runtime toggle. `Release` builds omit them.
