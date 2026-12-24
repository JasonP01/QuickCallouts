# Quick Callouts

A Barotrauma mod that sends a chat message of your choice when you press a key. It has 12 slots, each with its own message and key.

By default the number pad calls out where an enemy is, as on a clock around the submarine:

| Key | Message | Key | Message | Key | Message |
| --- | --- | --- | --- | --- | --- |
| NumPad 7 | Enemy at 10/11 | NumPad 8 | Enemy at 12 | NumPad 9 | Enemy at 1/2 |
| NumPad 4 | Enemy at 9 | NumPad 5 | Enemy inside the sub! | NumPad 6 | Enemy at 3 |
| NumPad 1 | Enemy at 7/8 | NumPad 2 | Enemy at 6 | NumPad 3 | Enemy at 4/5 |

Slots 10 to 12 are empty, for your own messages.

## Install

It needs [LuaCsForBarotrauma](https://steamcommunity.com/sharedfiles/filedetails/?id=2559634234) with C# support. It runs on your own game only, and works in multiplayer.

- **Steam:** subscribe on the [Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3856614436).
- **By hand:** click **Code → Download ZIP** on this page, unpack it into the `LocalMods` folder of the game and enable **QuickCallouts** in the mod list, below LuaCsForBarotrauma.

LuaCsForBarotrauma is set as a required mod, so the game doesn't load this mod without it.

## Settings

Change the messages and keys in the mod's settings:

- **Message:** what is sent to chat. Leave it empty to turn the slot off.
- **Shortcut:** the name of a key, such as `A`–`Z`, `D0`–`D9` (the top row numbers), `NumPad0`–`NumPad9`, `F1`–`F12`, `Space`, `Tab` or `Up`. `None` turns the slot off.

Nothing is sent while you're typing in a text box.

## Code

The game compiles the mod itself, so there is nothing to build. Everything is in [Plugin.cs](CSharp/Client/Plugin.cs), and the default messages are in [Settings.xml](Config/Settings.xml).

## Licence

[MIT](LICENSE)
