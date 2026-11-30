<p align="center">
  <img src="../images/banner.gif" width="460" alt="Eorzeas GBAdvance">
</p>

<h1 align="center">Eorzeas GBAdvance</h1>

<p align="center"><img src="../images/icon.png" width="96" alt="icon"></p>

<p align="center"><b>Play Game Boy Advance on a TV inside Eorzea. A Dalamud plugin for Final Fantasy XIV.</b></p>

<p align="center"><a href="../README.md">Português</a> · <b>English</b> · <a href="README.ja.md">日本語</a> · <a href="README.de.md">Deutsch</a> · <a href="README.fr.md">Français</a></p>

## Features

- A 3D TV in the game world, in front of your character: **14, 17, 22 or 55 inches**.
- Your character is locked while you play. **ESC pauses** and gives the controls back (the TV dims).
- **Its own ROM folder**, and mGBA is bundled: it installs itself the first time.
- **Alt+Tab switches games**; the state is saved when pausing, switching and closing.
- Volume with the **+** and **-** keys (only the emulator's volume changes).
- Keyboard and **Xbox controller** (XInput) support.
- Automatic `/tomescroll` emote while you play (optional).
- mGBA stays **hidden in the system tray**, next to the clock.
- Thanks and credits to mGBA in Portuguese, English, Japanese, German and French.

## Installation

1. In game, type `/xlsettings`, open **Experimental** and, under **Custom Plugin Repositories**, paste the address below, click **+**, then **Save and Close**:
   ```
   https://github.com/yurammaruy/EorzeasGBAdvance/releases/latest/download/repo.json
   ```
2. Type `/xlplugins`, find **Eorzeas GBAdvance** under *All Plugins* and click **Install**.
3. Type `/gba`, click **Open ROM folder** (**Abrir pasta de ROMs**) and copy your games (`.gba`, `.gb`, `.gbc` or `.zip`) there.
4. Pick a game in the window and click **Play** (**Jogar**). mGBA opens.
5. **Script step (once every time the emulator opens):** in mGBA, go to *Tools > Scripting*, then *File > Load script*, paste the path (the plugin already copied it for you, just press Ctrl+V) and confirm. The emulator hides in the tray and the TV appears in the game.

## Controls

| Action | Keyboard | Controller |
|---|---|---|
| D-pad | Arrow keys | D-pad / left stick |
| A / B | X / Z | B,Y / A,X |
| L / R | Q / E | LB,LT / RB,RT |
| Start / Select | Enter / Backspace | Start / Back |
| Pause | ESC | Back + Start |
| Resume | Pause/Break | Back + Start |
| Volume | + / - | — |
| Next game | Alt+Tab | — |

Commands: `/gba` (window), `/gba play`, `/gba pause`, `/gba resume`, `/gba stop` (saves and closes).

## Thank you, mGBA

This plugin only exists thanks to **[mGBA](https://mgba.io)**, the free and open-source Game Boy Advance emulator created by **endrift (Vicki Pfau)** and maintained by all of its contributors. All the credit for the emulation is theirs: we only built a bridge. The plugin bundles mGBA 0.10.5 **unmodified**, under the MPL 2.0 license. mGBA source code: <https://github.com/mgba-emu/mgba>. See [CREDITS.md](../CREDITS.md).

## Notices

- Independent fan project. Not affiliated with Square Enix, Nintendo or the mGBA authors.
- No ROMs are included. Only use games you legally own.
- Dalamud plugins are not officially supported by Square Enix. Use at your own risk.

## Build from source

Install the .NET 10 SDK and run `dotnet build -c Release` inside the `EorzeasGBAdvance` folder.

## License and author

Plugin code under the MIT license (see [LICENSE](../LICENSE)). mGBA keeps its own MPL 2.0 license. Made by **Lirou Chiken** ([@yurammaruy](https://github.com/yurammaruy)).
