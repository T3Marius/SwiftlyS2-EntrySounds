# EntrySounds

A simple `SwiftlyS2` plugin that plays a sound when a player joins the server.

## Features

- Play custom join sounds on player connect
- Match entries by `SteamID64`
- Match entries by permission flags
- Set a custom volume per sound entry
- Lightweight JSON config

## How it works

When a player fully connects, the plugin checks each configured entry:

- if the player's `SteamID` matches, the sound is played
- or if the player has the configured permission flags, the sound is played

The matched sound is then sent to all valid players.

## Config

Example `config.jsonc`:

```jsonc
{
  "Main": {
    "EntrySounds": [
      {
        "SteamID": 76561198000000000,
        "Flags": [],
        "Sound": "sounds/custom/entry/admin_join.vsnd_c",
        "Volume": 1.0,
      },
      {
        "SteamID": 0,
        "Flags": ["@css/root"],
        "Sound": "sounds/custom/entry/staff_join.vsnd_c",
        "Volume": 0.8,
      },
    ],
  },
}
```

## Config fields

| Field     | Type           | Description                        |
| --------- | -------------- | ---------------------------------- |
| `SteamID` | `ulong`        | Specific player SteamID64 to match |
| `Flags`   | `List<string>` | Permission flags for access        |
| `Sound`   | `string`       | Sound path to play                 |
| `Volume`  | `float`        | Playback volume                    |

## Notes

- Use a valid server sound path for `Sound`
- You can target one player, a permission group, or both
- If multiple entries match, multiple sounds can be triggered
