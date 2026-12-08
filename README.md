# tcd_trainer

Rebuilt version of the `mc5_tainerv2` trainer. The original binary was a .NET 8 single-file executable that also contained a hidden crypto miner. This repository keeps the trainer overlay and removes the miner payload.

## Changes from the original

- Removed the `btc2` miner: `MiningManager`, `MinerLocator`, `HardwareDetector`, `HardwareProfile`, `AppSettings` and `AutoStartManager`, plus all references in `Program.cs`.
- No miner downloads, hidden processes, startup batch file or mining command-line flags.
- Renamed the executable, assembly, window title and console title to `tcd_trainer`. The single-instance mutex is `TCD_Trainer_Mutex`.
- Added a startup welcome dialog that explains the rebuild and the miner removal.
- Replaced the ImGui theme with a midnight-blue style.
- Updater now checks `TheCodingDad-TisonK/tcd_trainer` releases instead of the original repository.

## Requirements

- Windows x64
- .NET 8 SDK
- NuGet access for the packages in `src/mc5_tainerv2/tcd_trainer.csproj`

## Build

Run:

```bat
build.bat
```

The script restores, builds in Release for `win-x64`, and copies the output to `dist\tcd_trainer\`. `tcd_trainer.exe` needs the other files in that folder to run.

## Repository layout

| Path | Contents |
| --- | --- |
| `src/mc5_tainerv2/` | Reconstructed C# source and project file |
| `artifacts/` | Extracted original assembly, dependency manifest, runtime config and assets |
| `installer/` | Inno Setup script used to build the installer |
| `.github/workflows/release.yml` | Release workflow |
| `docs/REVERSE-ENGINEERING.md` | Evidence and analysis notes |

## Releases

`.github/workflows/release.yml` runs when a GitHub release is published. It builds the project, compiles `tcd_trainer_setup.exe` from `installer/tcd_trainer.iss`, creates `tcd_trainer_portable.zip`, and attaches both files to the release. The workflow can also be run manually through `workflow_dispatch`; in that case the files are uploaded as workflow artifacts.

The updater reads the GitHub releases API and picks the first Windows `.exe`, `.msi` or `.zip` asset. Publishing a release with the installer attached is enough for the updater to find it.

## Notes

- `artifacts/mc5_tainerv2.dll` is the extracted original assembly and is kept only for comparison. Do not edit it.
- `SixLabors.ImageSharp` 3.0.2 is the version used by the original build and has published advisories. NuGet reports them as warnings.
- `InputSimulator` 1.0.4 targets .NET Framework, so NuGet reports a compatibility warning.
- The obfuscated original needed source-level repairs to compile; these are listed in `docs/REVERSE-ENGINEERING.md`.

Use this code only on software you own or are authorized to modify.
