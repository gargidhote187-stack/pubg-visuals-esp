<p align="center"><img src="docs/screenshots/pubg-visuals-esp-main.png" alt="pubg-visuals-esp — Overlay Menu" width="100%" /></p>
<p align="center"><sub>[ ] Player ESP  color: health  range: 800m / [ ] Skeleton  width: 1px  bones: 20 / [ ] Item labels  radius: 150m  vehicles: on / [ ] Radar window  scale: 0.5  r</sub></p>

# Pubg Visuals Esp

**pubg-visuals-esp** is a standalone Windows overlay tool for PUBG: Battlegrounds that draws ESP boxes, skeleton markers, item labels, and a live radar from memory reads of the game process. It runs as a single `.exe`, renders with an external overlay window, and does not modify game files on disk. The project is free and open-source, with builds published on the releases page.

![Platform](https://img.shields.io/badge/platform-Windows-blue)
![License](https://img.shields.io/badge/license-MIT-lightgrey)
![Status](https://img.shields.io/badge/status-active-brightgreen)

- [Download](#download)
- [Features](#features)
- [Requirements](#requirements)
- [Installation](#installation)
- [Usage](#usage)
- [Configuration](#configuration)
- [Links](#links)
- [Building from source](#building-from-source)
- [Roadmap](#roadmap)
- [Disclaimer](#disclaimer)
- [License](#license)
- [Contributing](#contributing)

## Download

All builds are published on the official releases page.

**../../releases/latest**

1. Open the releases page linked above.
2. Click the newest release and download the attached archive.
3. Extract the archive to a folder and run the `.exe` as administrator.

> [!NOTE]
> The releases page always points to the latest stable build. Mirrors and reuploads from other sites are not maintained here and may be unsafe.

**[Download the latest version](../../releases/latest)**

## Features

- **Player ESP boxes** — draws a 2D box around each player with distance text above the box, color-coded by health.
- **Skeleton overlay** — line segments between tracked bone indices read from the player entity, drawn with a 1px pen by default.
- **Item and vehicle labels** — reads the ground item list and prints name and distance for loot within a set radius.
- **Radar window** — a separate always-on-top window showing player positions relative to the local player, refreshed at 60 Hz.
- **Aimbot with FOV circle** — target selection by angle to crosshair, with a configurable FOV radius and smooth factor; keybind defaults to right mouse button.
- **Recoil and spread control** — scales down the recoil curve during autofire using values read from the weapon entity.
- **Bone dumper** — writes a list of entity bone offsets to `bones.txt` next to the executable, used when a game patch changes the skeleton layout.
- **Spoofer helper** — resets the HWID-related registry keys under `HKLM\SOFTWARE\Microsoft\Cryptography` after the game is closed; off by default.
- **Injector mode** — loads the overlay module into the game process by thread hijack, or attaches as a separate overlay if the `external` flag is set.
- Web UI is not part of this build; everything renders through the DirectX overlay or the radar window.
- Logs process attach status and read failures to `esp.log` in the executable folder.

> [!WARNING]
> Use of this tool violates the PUBG Terms of Service and can result in a permanent ban on your account. Use it only on your own accounts and at your own risk.

## Requirements

- Windows 10 or Windows 11, 64-bit.
- Administrator rights to attach to the game process and open the overlay.
- .NET Desktop Runtime 8.0 for the overlay UI.
- A copy of PUBG: Battlegrounds installed and running before the `.exe` is started.
- DirectX 11 capable GPU for the overlay renderer.

## Installation

1. Open the releases page: ../../releases/latest.
2. Download the archive for the current release.
3. Extract it to a folder you can write to, such as `C:\esp`.
4. Right-click the `.exe` and choose **Run as administrator**.
5. Accept the overlay prompts for the game window and, if asked, the firewall rule for the radar window.

## Usage

1. Start PUBG and enter the lobby or a match.
2. Run the `.exe` as administrator. It attaches to the game process and opens the overlay.
3. Press `Insert` to toggle the overlay menu, or `End` to hide everything.
4. Adjust ESP, aimbot, and FOV settings in the overlay menu. Changes apply on the next frame.
5. Press `F9` to reload `config.json` from disk without restarting.
6. Close the overlay with `Delete`; the process exits and does not persist in the game.

```text
[ ] Player ESP         color: health   range: 800m
[ ] Skeleton           width: 1px      bones: 20
[ ] Item labels        radius: 150m    vehicles: on
[ ] Radar window       scale: 0.5      refresh: 60Hz
[ ] Aimbot             key: RMB         fov: 120px    smooth: 12
[ ] Recoil control     strength: 0.7
[ ] Spoofer            HKLM Cryptography reset

   [ Apply ]   [ Reload config ]
```

## Configuration

Settings are stored in `config.json` next to the executable.

```json
{
  "esp_enabled": true,
  "esp_range_m": 800,
  "skeleton_width": 1,
  "aimbot_key": "RMB",
  "aimbot_fov_px": 120,
  "aimbot_smooth": 12,
  "external_overlay": false,
  "spoofer_on_exit": false
}
```

## Links

- Downloads: ../../releases/latest
- Source code: https://github.com/gargidhote187-stack/pubg-visuals-esp
- Issue tracker: https://github.com/gargidhote187-stack/pubg-visuals-esp/issues

## Building from source

Source is published for transparency and for reading the memory offset tables; end users should use the ready build.

```bash
git clone https://github.com/gargidhote187-stack/pubg-visuals-esp.git
cd pubg-visuals-esp
dotnet build -c Release
```

The output lands in `bin/Release/net8.0-windows/`. Offsets for the current game patch are in `src/offsets.h`; update them before building against a new patch.

## Roadmap

- [x] ESP boxes and skeleton overlay
- [x] Item and vehicle label reading
- [x] Aimbot with FOV circle and smooth factor
- [ ] Per-weapon recoil tables instead of a single strength value
- [ ] Overlay on multi-monitor setups where the game window is not primary
- [ ] Bone offset auto-update from the game's network dump
- [ ] Not planned: kernel-mode driver or DMA card support. The tool is external-only.
- [ ] Known issue: the radar window flickers under fullscreen exclusive; use windowed borderless.

## Disclaimer

This software is provided as is, with no warranty of any kind. The author is not responsible for account bans, hardware bans, or any other consequences of using the tool. It is published for educational and research purposes, and you are responsible for how you use it.

## License

MIT License — see the LICENSE file.

**[Download the latest version](../../releases/latest)**

## Contributing

Open an issue before sending a pull request so the offset or feature change can be discussed. Match the existing code style and keep changes small.