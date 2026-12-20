# Offset Guide — PUBG Visuals ESP

Every PUBG patch shifts the entity layout. The offset table lives in
`offsets.local.json` and must be refreshed before the ESP will render
anything sensible.

## Fields

| Key             | Meaning                                         |
|-----------------|-------------------------------------------------|
| `localPlayer`   | Base address of the local player's UWorld proxy |
| `actorList`     | Pointer to the actor pointer array              |
| `actorCount`    | Length of the actor array (fixed per patch)     |
| `worldPosition` | Offset from actor -> world position (Vec3)      |
| `headPosition`  | Offset from actor -> head bone                  |
| `health`        | Float health current                            |
| `viewAngles`    | Float pitch/yaw                                 |
| `teamId`        | Int32 team id                                   |
| `isVisible`     | Byte, non-zero when line of sight is clear      |
| `downed`        | Byte, non-zero when knocked                     |

## Refreshing

1. Launch PUBG.
2. Run `scripts/dump-offsets.ps1`.
3. Commit the new `offsets.local.json` to a fork (do **not** submit to upstream).
4. Re-run the ESP.

If a field stops returning sane values, the offset drifted — re-dump.