# Vanilla Outposts Expanded: Land On Outposts

A RimWorld 1.6 and 1.7 mod that lets aerial vehicles from Vehicle Framework land on your Vanilla Outposts Expanded outposts. Landing forms a caravan on the outpost tile so you can collect its resources.

Outposts normally offer an aerial vehicle no arrival option. This mod adds a **Land at outpost** option whenever the target tile holds one of your outposts and nothing else already provides one. It uses Vehicle Framework's own land-to-caravan action, the same one used when forming a caravan on an empty tile.

## Dependencies

- [Harmony](https://steamcommunity.com/sharedfiles/filedetails/?id=2009463077)
- [Vehicle Framework](https://steamcommunity.com/sharedfiles/filedetails/?id=3014915404)
- [Vanilla Outposts Expanded](https://steamcommunity.com/sharedfiles/filedetails/?id=2688941031)

## Project layout

```
About/              Mod metadata.
LoadFolders.xml     Maps each game version to its folder.
1.6/Assemblies/     Frozen 1.6 release (net48 DLL); no longer built from source.
1.7/Assemblies/     Current release.
Source/             C# source (csproj + one .cs file).
```

## Building from source

1. Open `Source/LandOnOutposts.csproj` in Rider or Visual Studio. Requires the .NET 10 SDK.
2. Game and Harmony references restore from NuGet (`Krafs.Rimworld.Ref`, `Lib.Harmony.Ref`).
3. Vehicle Framework is referenced from its Steam Workshop folder. If yours is elsewhere, pass `-p:VehicleFrameworkDir=<path to its 1.7\Assemblies>`.
4. Build. Output goes to `1.7/Assemblies/`.

Vanilla Outposts Expanded is found by type name at startup, so it is not a compile-time reference.
