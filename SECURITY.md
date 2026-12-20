# Security & Responsible Use

## What this repo is

`pubg-visuals-esp` is an **educational, hobbyist** PUBG overlay that reads
process memory (read-only) and renders ESP boxes/skeletons/aim assist on top
of the game window. It is published for learning reverse engineering, game
memory layouts, and overlay rendering.

## What this repo is NOT

- It does **not** write to PUBG memory.
- It does **not** include a kernel driver, HWID spoofer, or anti-cheat bypass.
- It does **not** distribute offsets for any specific anti-cheat build.
- Using it in ranked lobbies violates PUBG's Terms of Service and may get
  your account banned. **You are responsible for your own account.**

## Reporting

If you find a security issue in our process-memory or overlay code, open a
private issue or email the maintainers listed in `SECURITY.md` (PRs welcome).
Do not open public issues for exploits against our own code.

## Offset dumps

Offset files are generated locally with `scripts/dump-offsets.ps1`. Do not
submit offset dumps for other people's binaries or anti-cheat builds.
</Project>