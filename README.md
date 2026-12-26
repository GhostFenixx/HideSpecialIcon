# HideSpecialIcon
A little plugin for SPT to hide inventories of special slots.
Initially made my Nexus4880, integrated into Greed later by GhostFenixx.

This version targets SPT 5.0 (IL2CPP, BepInEx 6).

To build (needs the .NET 10 SDK):

    dotnet build -c Release

Copy `bin/Release/net10.0/HideSpecialIconGrids.dll` to `BepInEx/plugins/HideSpecialIconGrids/`.
Remove the old 4.x or 3.x dll if it is there.
