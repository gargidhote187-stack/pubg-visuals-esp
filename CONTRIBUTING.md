# Contributing to pubg-visuals-esp

This is a hobbyist, educational PUBG overlay project. Contributions are welcome,
but please read the rules.

## Scope

- ESP rendering (box, skeleton, distance, health bar, snap lines, names)
- Aim assist module (opt-in, off by default)
- Offset dumper / offset table maintenance
- Process memory driver improvements (read-only — no kernel driver)

Out of scope: any kernel-mode driver, anti-cheat bypass, HWID spoofer, or
anything that modifies PUBG memory. PRs that add writes will be closed.

## Workflow

1. Fork, branch from `main`.
2. Run `scripts/dump-offsets.ps1` against a live PUBG instance to get fresh
   offsets — never commit stale offsets to upstream.
3. Build: `dotnet build pubg-visuals-esp.sln -c Release`.
4. Test: `dotnet test tests\PubgVisuals.Tests.csproj`.
5. Open a PR describing which PUBG build you tested against.

## Style

- C# 12, nullable enabled, `file-scoped` namespaces.
- No third-party dependencies in `Core` — keep it portable.
- New render modules implement `IOverlayModule` and register in `Bootstrap`.

## Testing against PUBG

You must own a legal copy of PUBG. Use a training match. Do not run this in
ranked lobbies — it is an educational project, not a cheat distribution.