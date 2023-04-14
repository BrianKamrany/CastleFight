Dear map maker,

I released this project's source code for two reasons:
1. So that others may take it as example (although far from perfect) on how to develop maps using C#.
2. So that Castle Fight (Corrupted) may be improved and developed further, while I don't have the time for it.

~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

The following license applies to this content:
Attribution-NonCommercial-ShareAlike 4.0 International (CC BY-NC-SA 4.0)
https://creativecommons.org/licenses/by-nc-sa/4.0/

So feel free to create new versions and distribute them, but with proper credits (in MapInit.cs). You may remove the URL of my website from the map description (MapInfo.cs).

~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

Some useful links:

https://www.hiveworkshop.com/threads/castle-fight-corrupted-beta.337182/
https://www.hiveworkshop.com/threads/c-mapmaking-in-csharp.317839/
https://github.com/Drake53/War3Net

~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

Some notes about the code:
1. In the beginning I did not plan on releasing this and parts of the implementation are just lazily coded or optimized for speed, ignoring some basic principles like encapsulation and using redundant code. This of course makes it hard for you (or me, in two years) to change something, without breaking another thing. So good luck with that.
2. There is a quite fragile unit management system, which stores additional data for units. It is tightly coupled to the Sync system and some other code. The order of execution is very important for it to function. Best you don't touch that.
3. Very very rarely a "script error" message may occur while playing. This is nothing to worry about. It probably just results in a dead unit not being able to revive or turn into a usable corpse. The game is currently very stable and efficient.