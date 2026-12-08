# tcd_trainer — revamped mc5_tainerv2 rebuild

Private development repository for a revamped source-level rebuild of the `mc5_tainerv2` plugin, renamed to `tcd_trainer`.

The original shipped as a .NET 8 single-file Windows executable (`mc5_tainerv2.exe`).
The real application code is an embedded managed assembly, `mc5_tainerv2.dll`, which was
recovered from the single-file bundle and decompiled. This repository holds the
reconstructed source, the original extracted artifacts for verification, and the build
script.

## Status

- [x] Bundle unpacked; original managed assembly recovered (`artifacts/mc5_tainerv2.dll`)
- [x] Dependency versions recovered from `mc5_tainerv2.deps.json`
- [x] Decompiled source imported, miner subsystem removed, and building cleanly
- [x] Verified rebuilt DLL contains no miner strings or miner types
- [ ] Output compared instruction-by-instruction against the original assembly

## Layout

| Path | Purpose |
| --- | --- |
| `src/mc5_tainerv2/` | Reconstructed C# source and project file |
| `artifacts/` | Original extracted DLL, dependency manifest, runtime config and assets (do not edit) |
| `docs/REVERSE-ENGINEERING.md` | Evidence and analysis notes |
| `build.bat` | One-command Release build; copies the plugin to `dist/tcd_trainer/` |

## Prerequisites

- Windows x64
- .NET SDK 8.0 (the original targets `net8.0`, `win-x64`)
- NuGet access for the package versions listed in `src/mc5_tainerv2/tcd_trainer.csproj`

## Build

```bat
build.bat
```

The script restores/builds the project in Release mode and writes the resulting
`tcd_trainer.dll` to `dist\tcd_trainer\`.

## Verification

The original managed assembly SHA-256 is recorded in `docs/REVERSE-ENGINEERING.md`.
Keep `artifacts/mc5_tainerv2.dll` unchanged so the reconstruction can be compared
against it.

## Revamp

- Startup welcome dialog explaining the revamp and miner removal.
- New midnight-blue ImGui menu style.
- Trainer renamed to `tcd_trainer` (exe, window title, console title and mutex).
- The built-in updater now targets `TheCodingDad-TisonK/tcd_trainer` GitHub releases.
- `.github/workflows/release.yml` builds the project, compiles an Inno Setup installer
  (`tcd_trainer_setup.exe`) and a portable ZIP, and attaches both to a published GitHub release.
  The installer is generated from `installer\tcd_trainer.iss`.

## Removal of bundled miner

The original binary contained a hidden crypto-miner in the `btc2` namespace:
`MiningManager`, `MinerLocator`, `HardwareDetector`, `HardwareProfile`,
`AppSettings` and `AutoStartManager`. It downloaded XMRig/Rigel, launched them
hidden with `CreateNoWindow`, and created `BTCDualMiner_Startup.bat` in the
Windows Startup folder. All of that code was removed from the reconstructed
source; the overlay/trainer UI and memory features are retained. See
`docs/REVERSE-ENGINEERING.md` for details and evidence.

## Build notes

- `SixLabors.ImageSharp` 3.0.2 (the original version) has known advisories; the build reports them as warnings.
- `InputSimulator` 1.0.4 targets .NET Framework, so NuGet reports a compatibility warning.
- The generated async state machines and a few obfuscated helper types required small repairs to compile.

## Scope

This repository is for lawful research, interoperability and preservation of software
you are authorized to examine. Do not use it to distribute or modify software you do not
own or are not licensed to change.
