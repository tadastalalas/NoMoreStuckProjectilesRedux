# No More Stuck Projectiles Redux

A mod for Mount & Blade II: Bannerlord. Limits how many arrows, bolts, throwing axes, throwing knives and javelins stay stuck in bodies and shields. The rest bounce off and drop to the ground. The idea and the original code are by Menschweinhorn ([No more stuck projectiles](https://www.nexusmods.com/mountandblade2bannerlord/mods/4355)).

The mod saves nothing, so it can be added or removed anytime.

- **Download:** [Nexus Mods](https://www.nexusmods.com/mountandblade2bannerlord/mods/10760)
- **Game version:** 1.5.8
- **Required:** [Harmony](https://www.nexusmods.com/mountandblade2bannerlord/mods/2006)
- **Optional:** [Mod Configuration Menu](https://www.nexusmods.com/mountandblade2bannerlord/mods/612), for changing the settings in game

## Features

All features are described on the [Nexus page](https://www.nexusmods.com/mountandblade2bannerlord/mods/10760).

## Building

Create a file `supported-game-versions.txt` one folder above this one, with the single line `v1.5.8`. Then:

```
dotnet build NoMoreStuckProjectilesRedux.csproj -c Release
```

## License

The permissions of the original mod by Menschweinhorn, see [LICENSE.txt](_Module/LICENSE.txt).
