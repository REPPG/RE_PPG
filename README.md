# RE_PPG (`v0.2.68`) — Restored C# Roslyn Mod Compiler for People Playground

**RE_PPG** (`AlibardaWasTaken/RE_PPG` **v0.2.68**) restores full C# script modding to **People Playground v1.27+** via **BepInEx 5.4.23.5** and an out-of-process **Microsoft Roslyn** compiler (`RE_PPG.Compiler.exe`) guarded by pre-compile AST safety inspection and an RSA-3072 signed updater.

<img width="524" height="522" alt="image" src="https://github.com/user-attachments/assets/7b024cda-0eb8-4b6b-91a0-ac2cefb12182" />

## Roslyn Compiler & AST Safety Guard

- **Out-of-Process C# Compilation**: Restores modern C# syntax (pattern matching, file-scoped namespaces, switch expressions) for community mods after the v1.27 built-in compiler removal.
- **Static AST Pre-Flight**: Inspects mod syntax trees before building, flagging restricted system-process launches, out-of-sandbox file paths, or raw network sockets behind an explicit **Trust & Run** prompt.
- **In-Game `F10` Overlay**: Displays compiled mod assemblies, build latency, warning logs, and manual/auto-install verification status directly inside the game.

<img width="1280" height="720" alt="images1" src="https://github.com/user-attachments/assets/ec79f74d-9050-437b-bf06-2f2ee2925bd4" />

## C# .NET 8 AST Policy Checker

```bash
dotnet run --project RePpgAudit.csproj -- --source ./Mods/PhysicsContraptions.cs --ppg 1.27
```
<img width="863" height="355" alt="image" src="https://github.com/user-attachments/assets/2504b9f3-da49-42b2-bc2a-79b8fe8577c2" />
