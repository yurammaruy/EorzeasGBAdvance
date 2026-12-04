<p align="center">
  <img src="../images/banner.gif" width="460" alt="Eorzeas GBAdvance">
</p>

<h1 align="center">Eorzeas GBAdvance</h1>

<p align="center"><img src="../images/icon.png" width="96" alt="icon"></p>

<p align="center"><b>Play Game Boy Advance on a TV inside Eorzea — a Dalamud plugin for Final Fantasy XIV</b></p>

<p align="center">
  <img src="https://img.shields.io/badge/Dalamud-plugin-8A2BE2?style=for-the-badge" alt="Dalamud">
  <img src="https://img.shields.io/badge/FFXIV-Final%20Fantasy%20XIV-1f6feb?style=for-the-badge" alt="FFXIV">
  <img src="https://img.shields.io/badge/mGBA-0.10.5-5b21b6?style=for-the-badge" alt="mGBA">
  <img src="https://img.shields.io/badge/license-MIT-2ea043?style=for-the-badge" alt="MIT">
  <a href="https://github.com/yurammaruy/EorzeasGBAdvance/releases"><img src="https://img.shields.io/github/v/release/yurammaruy/EorzeasGBAdvance?style=for-the-badge&color=f59e0b" alt="release"></a>
</p>

<p align="center"><a href="../README.md">Português</a> · <b>English</b> · <a href="README.ja.md">日本語</a> · <a href="README.de.md">Deutsch</a> · <a href="README.fr.md">Français</a></p>

---

> [!IMPORTANT]
> **The TV enters the game as a HUD** (an interface drawn on top of the game screen), **not as a solid object in the world**. It has no collision and the scenery does not truly hide it.

> [!TIP]
> **Recommendation (not a requirement):** use the plugin with your character in **first-person view**. It feels far more immersive, as if the TV were really in front of you.

## ✨ Features

| | |
|---|---|
| 📺 **HUD TV, 14", 17", 22" or 55"**<br>Appears in front of your character at a scale proportional to the game. The back side is a black panel. | ⏸️ **Silent pause with an icon**<br>ESC pauses and **mutes** the emulator, the TV disappears and a pixel-art icon shows up in the screen corner. Drag it anywhere; one click reopens the paused game. |
| ⌨️ **Same controls as mGBA**<br>The mod uses the exact same keys you configured in the emulator (Settings > Controls). Keyboard only. | 🔊 **Volume with + and −**<br>Changes only the emulator volume, without touching the rest of your computer. |
| 💬 **Chat while you play**<br>Click the chat and type: nothing you write is sent to the emulator. | 🌍 **5 languages**<br>Português (default), English, 日本語, Deutsch and Français — every FFXIV language. |
| 📁 **Its own ROM folder**<br>mGBA is bundled and installs itself. You only drop your games into the folder. | 🫥 **mGBA next to the clock**<br>The emulator stays hidden in the system tray while you play. |
| 🔁 **Alt+Tab switches games**<br>Saves the state and opens the next game in the folder, without reopening the emulator. | ⚙️ **Settings tab**<br>Change the ROM root folder, install the .NET 10 SDK with one click (optional) or reinstall everything. |

## 📸 See it in action

<p align="center">
  <img src="../images/screenshot_tv.jpg" width="640" alt="The TV inside FFXIV (Final Fantasy VI running on mGBA)."><br>
  <sub>The TV inside FFXIV (Final Fantasy VI running on mGBA).</sub>
</p>

## 📦 Installation

1. In game, type `/xlsettings`, open the **Experimental** tab and, under **Custom Plugin Repositories**, paste the address below, click **+**, tick the checkbox and click **Save and Close**:
   ```
   https://raw.githubusercontent.com/yurammaruy/EorzeasGBAdvance/main/repo.json
   ```
2. Type `/xlplugins`, find **Eorzeas GBAdvance** under *All Plugins* and click **Install**.
3. Type `/gba`, click **Open ROM folder** and copy your games (`.gba`, `.gb`, `.gbc` or `.zip`) there.
4. Pick the game and the screen size and click **Play**. mGBA opens.
5. **Script step (once every time the emulator opens):** in mGBA, go to *Tools > Scripting*, then *File > Load script*, paste the path (the mod already copied it: just press Ctrl+V) and confirm. The emulator hides next to the clock and the TV appears in the game.

## 🎮 Controls

The mod's controls are **the same ones configured in mGBA**. If you have not changed anything, mGBA's defaults apply:

| GBA button | Default key |
|---|---|
| D-pad | `Arrow keys` |
| A | `X` |
| B | `Z` |
| L | `A` |
| R | `S` |
| Start | `Enter` |
| Select | `Backspace` |

To change them, open mGBA > Settings > Controls (keyboard) and then click **Refresh controls** in the mod's *Play* tab.

Other shortcuts: **ESC** pauses · **Pause/Break** resumes · **+** and **−** change the volume · **Alt+Tab** switches game · commands `/gba`, `/gba play`, `/gba pause`, `/gba resume`, `/gba stop`.

## ⏸️ Silent pause

<p align="center"><img src="../images/pause_icon.png" width="120" alt="pause icon"></p>

1. Press **ESC**: the game is paused **and muted** (no more annoying static noise) and the controls go back to FFXIV.
2. The TV disappears and an **icon** shows up in the bottom-left corner of the screen. **Drag** it anywhere. It has a light animation, just to remind you the game is paused.
3. **One click** on the icon opens the paused game screen (dimmed). There you can **Resume** or **Minimize** back to the icon.
4. To keep playing: **Pause/Break**, the *Resume* button or `/gba resume`.

## 💬 Chatting while you play

Click the chat box with the mouse and type freely: while you type, the mod **sends no keys to the emulator** and does not block the chat.

## 🌍 Languages

In the **Language** tab you choose the mod language: **Português (default)**, English, 日本語, Deutsch or Français.

## ⚙️ Mod settings

- **ROM root folder:** pick another folder for your games.
- **Reinstall everything:** reinstalls the bundled mGBA and restores the basic settings of the mod and the emulator (your games, saves and save states are kept).
- **.NET 10 SDK (optional):** with one click, the mod opens the official installer (via winget) and installs it in the right place. You can install it **before** (`winget install --id Microsoft.DotNet.SDK.10 -e`) **or after**, from the mod itself — **installing from the mod is recommended**, since it uses the correct directory.

## ❓ FAQ

<details>
<summary><b>Can I play with a controller (gamepad)?</b></summary>

No. FFXIV always recognizes a connected controller and the mod cannot turn that off, so the mod works with the **keyboard only**.

</details>

<details>
<summary><b>Do I need the .NET 10 SDK?</b></summary>

To simply play, usually not (XIVLauncher/Dalamud already bring what the plugin needs). But if you want it, you can install it beforehand or from the mod (*Settings* tab).

</details>

<details>
<summary><b>Why does the TV go through objects?</b></summary>

Because it is a **HUD**, not a solid object in the world. Use first person for the best experience.

</details>

<details>
<summary><b>Why do I need to load a script in mGBA?</b></summary>

It is the way mGBA 0.10.5 offers to connect the emulator to the mod. It takes 10 seconds, once each time it opens. The mod already tries to load the script by itself if your mGBA accepts it (mGBA's change log indicates that development versions 0.11 and later will have that option).

</details>

## 💜 Thank you, mGBA

This plugin only exists thanks to **[mGBA](https://mgba.io)**, the free and open-source Game Boy Advance emulator created by **endrift (Vicki Pfau)** and maintained by all of its contributors. All the credit for the emulation is theirs: we only built a bridge. The plugin bundles mGBA 0.10.5 **unmodified**, under the MPL 2.0 license. mGBA source code: <https://github.com/mgba-emu/mgba>. See [CREDITS.md](../CREDITS.md).

## ⚖️ Notices

- Independent fan project. Not affiliated with Square Enix, Nintendo or the mGBA authors.
- No ROMs are included. Only use games you legally own.
- Dalamud plugins are not officially supported by Square Enix. Use at your own risk.

## 🛠️ Build from source

Install the .NET 10 SDK and run `dotnet build -c Release` inside the `EorzeasGBAdvance` folder. GitHub Actions also builds and publishes automatically for every version.

## 📜 License and author

Plugin code under the MIT license (see [LICENSE](../LICENSE)). mGBA keeps its own MPL 2.0 license. Made by **Lirou Chiken** ([@yurammaruy](https://github.com/yurammaruy)).
