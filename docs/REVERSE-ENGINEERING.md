# Reverse-engineering notes — mc5_tainerv2

## Artifact identity

| Item | Value |
| --- | --- |
| Original executable | `C:\Users\tison\OneDrive\Desktop\mc5_tainerv2.exe` |
| Original SHA-256 | `d43d6327ac4de2bbcaf4dd8477a297672678d4c475aae7c9eb3033495c1e8ecc` |
| Size | 14,861,909 bytes |
| PE | x86-64, image base `0x140000000`, export DLL name `singlefilehost.exe` |
| Embedded bundle | .NET single-file, version 6.0, bundle ID `hv1hz2sg.owr`, offset `14,858,883`, 58 entries |
| Embedded assembly | `artifacts/mc5_tainerv2.dll` |
| Assembly SHA-256 | `bf42f8a6eb3e97e29a0fd3406f16227d3b39d7230108e940337d96310dccffb3` |
| Assembly identity | `mc5_tainerv2`, version `1.0.0.0`, IL-only, `net8.0`, win-x64 |

## How the source was recovered

1. REA/Ghidra analysis of the original PE found 15,133 functions and 7,224 strings.
   The strings and exports identified a .NET single-file host; the native code was
   runtime/host code, not the application itself. Evidence:
   - `ev_371b6b1afd49200947f59e3d839412afa17ba1b8960326fc15023f4b3058362f` (overview)
   - `ev_514d88efe4c8aa3c3c949bc3a6f8530c3b59e8e0d789c52ece4f6fac817efbc1` (functions)
   - `ev_31d4cdc35122fdb3681aed845cf54ae9d14a22944471fb49e6f62f0f6257a987` (strings)
   - `ev_a58cc462065c557b67145dc67082ec5bc7ffc9c3dbc5038e5b3c011fe80a3125`
     (function referencing the bound DLL name `mc5_tainerv2.dll`)
2. The single-file bundle was unpacked with `dotnet-sce`, producing 58 files.
   The application assembly, dependency manifest, runtime config and artwork are in `artifacts/`.
3. `mc5_tainerv2.dll` was inspected with REA managed-code tools:
   - `ev_ed8e94c4fd5f46903da757529c38968651910849832be0a730f444239ed44db0` (PE/CLI identity)
   - `ev_8555c0489c97fb24c2655a9c2a160439d4eba90b23d33f91bcc88416d06b9e78` (members)
   - 76 TypeDef rows, 575 fields, 423 methods, 484 member refs, 506 user strings.
   - Main type: `mc5.Program` (123 methods) with nested types such as `RECT`, `WindowInfo`,
     lambda display classes and a renamed generic helper `I75stuaJyGSNCd8TD37\`1`.

## Observations and limitations

- The managed metadata is partially malformed/obfuscated: two `Module` rows, two
  `Assembly` rows, an out-of-range GUID heap index, and `#US` string terminal flags of
  `0` instead of `1`. REA therefore reports `coverage.state: partial`.
- Static inspection never loaded or executed the assembly; it does not establish runtime behavior.
- The original manifest requests `requireAdministrator` (`asInvoker` comments present).
- Native libraries bundled alongside the app: `cimgui.dll`, `swed64.dll`,
  `Vortice.Direct3D11.dll`, `Vortice.DXGI.dll`, `Vortice.D3DCompiler.dll`.
- UI dependencies: `ClickableTransparentOverlay` 9.1.0, `ImGui.NET`,
  `SixLabors.ImageSharp`, `WindowsInput`/`InputSimulator` 1.0.4.

## Exact package versions (from `artifacts/mc5_tainerv2.deps.json`)

- `ClickableTransparentOverlay` 9.1.0
- `InputSimulator` 1.0.4
- `Microsoft.NET.ILLink.Tasks` 8.0.20
- `System.Management` 8.0.0
- `swed64` 1.0.5
- runtime pack `Microsoft.NETCore.App.Runtime.win-x64` 8.0.20

## Removed payload (not part of the rebuild)

Decompilation exposed a hidden cryptomining subsystem in namespace `btc2`:

- `MiningManager.StartAdaptiveMining` selected CPU (XMRig/RandomX), GPU (Rigel,
  Etchash/Kawpow) or dual mining, then launched the miner with
  `UseShellExecute = false`, `CreateNoWindow = true`, `WindowStyle.Hidden` and
  `BelowNormal` priority. Evidence:
  `ev_a58cc462065c557b67145dc67082ec5bc7ffc9c3dbc5038e5b3c011fe80a3125`
  is the host-side function that reports the bound managed DLL;
  the managed methods are in `ev_8555c0489c97fb24c2655a9c2a160439d4eba90b23d33f91bcc88416d06b9e78`.
- `MinerLocator` downloaded:
  - `https://github.com/xmrig/xmrig/releases/download/v6.26.0/xmrig-6.26.0-windows-x64.zip`
  - `https://github.com/rigelminer/rigel/releases/download/1.23.2/rigel-1.23.2-win.zip`
- `AppSettings` hard-coded wallet `125A7KPVv3534A2vh5KckHGCekpDkUwRbM`,
  referral `e4wd-1ndd`, and pools at `*.unmineable.com:3333`.
- `AutoStartManager` wrote `BTCDualMiner_Startup.bat` into the Startup folder
  with `--mining-only`.
- `Program.Main` used mutex `MC5_MiningDaemon_Mutex` and arguments
  `--mining-only`, `--autostart`, `--background`, `-m`.

All `btc2` files and every reference to them were removed from the reconstructed
source. The single-instance mutex was renamed `MC5_Trainer_Mutex`, and the
rebuilt `dist\mc5_tainerv2\mc5_tainerv2.dll` was byte-scanned: none of
`xmrig`, `rigel`, `unmineable`, `BTCDualMiner`, the wallet address,
`mining-only`, or `MiningManager` are present.

## Reconstruction repairs

The obfuscated assembly needed these source-level repairs to compile:

- 12 compiler-generated async state machines were missing
  `IAsyncStateMachine.SetStateMachine`; it was added.
- `base._002Ector()` calls were removed (implicit base constructors suffice).
- Mangled lambda parameter `_0020` renamed to `P_0` to match lambda bodies.
- Obfuscated literal `++`/`--` expressions rewritten as arithmetic and wrapped
  in `unchecked` where constant overflow occurred.
- Three obfuscator singleton classes were marked `static` by ILSpy but used as
  return types; changed to non-static classes.
- One `out Point` parameter actually behaved as `ref`; corrected.
- `catch (object)` and `throw obj` changed to `Exception`.
- Project switched from extracted runtime DLL references to the exact NuGet
  versions declared in `mc5_tainerv2.deps.json`.

## Target

A 1:1 source rebuild: decompiled C# should compile to `mc5_tainerv2.dll` with the same
public surface, literals and CIL structure as the artifact above. Differences caused by
compiler version must be checked, not assumed.
