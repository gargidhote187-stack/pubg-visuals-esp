# ESP Presets

The renderer reads `config/user.config.json`. Presets let you switch
between a "soft" (distance-only) ESP and a full box + skeleton layout.

## Example

```json
{
  "esp": {
    "name": "competitive",
    "drawBoxes": true,
    "drawSkeleton": true,
    "drawDistance": true,
    "drawHealthBar": true,
    "drawNames": false,
    "drawSnapLines": false,
    "maxDistanceMeters": 450,
    "visibleColor": "#FF3B3B",
    "occludedColor": "#FFD24A"
  },
  "aim": {
    "enabled": false,
    "smoothing": 4.5,
    "fov": 55.0
  }
}
```

## Color codes

Hex, `#RRGGBB`. Visible = clear line of sight, occluded = behind cover.
Bots are rendered with the same preset; only team filtering changes.