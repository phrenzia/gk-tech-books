# GK Tech Books (Graveyard Keeper mod)

A BepInEx 5 plugin that makes the red, green and blue tech books (and the "Great book" versions) drop their points as orbs when you use them.

Normally a book adds its points straight to your total, and the game's "collect 1000 / 3000 points" achievements ignore them. Those achievements count orbs you pick up, so with this mod points from books count too. You get the same number of points either way.

The orbs fly to you when you're close. Any left on the ground are kept in your save.

Books you used before installing the mod aren't counted.

## Settings

`BepInEx/config/gktechbooks.books.cfg`: `Enabled` (default on).

## Install

1. Install [BepInEx 5](https://github.com/BepInEx/BepInEx/releases) (x64) into the Graveyard Keeper folder and run the game once.
2. Build with `dotnet build -c Release` (set `GameDir` if your game isn't in the default Steam folder). The build copies `GKTechBooks.dll` into `BepInEx/plugins/GKTechBooks`.
