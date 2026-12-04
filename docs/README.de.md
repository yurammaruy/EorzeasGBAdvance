<p align="center">
  <img src="../images/banner.gif" width="460" alt="Eorzeas GBAdvance">
</p>

<h1 align="center">Eorzeas GBAdvance</h1>

<p align="center"><img src="../images/icon.png" width="96" alt="icon"></p>

<p align="center"><b>Spiele Game Boy Advance auf einem Fernseher in Eorzea — ein Dalamud-Plugin für Final Fantasy XIV</b></p>

<p align="center">
  <img src="https://img.shields.io/badge/Dalamud-plugin-8A2BE2?style=for-the-badge" alt="Dalamud">
  <img src="https://img.shields.io/badge/FFXIV-Final%20Fantasy%20XIV-1f6feb?style=for-the-badge" alt="FFXIV">
  <img src="https://img.shields.io/badge/mGBA-0.10.5-5b21b6?style=for-the-badge" alt="mGBA">
  <img src="https://img.shields.io/badge/license-MIT-2ea043?style=for-the-badge" alt="MIT">
  <a href="https://github.com/yurammaruy/EorzeasGBAdvance/releases"><img src="https://img.shields.io/github/v/release/yurammaruy/EorzeasGBAdvance?style=for-the-badge&color=f59e0b" alt="release"></a>
</p>

<p align="center"><a href="../README.md">Português</a> · <a href="README.en.md">English</a> · <a href="README.ja.md">日本語</a> · <b>Deutsch</b> · <a href="README.fr.md">Français</a></p>

---

> [!IMPORTANT]
> **Der Fernseher erscheint im Spiel als HUD** (eine über das Spielbild gezeichnete Oberfläche), **nicht als festes Objekt in der Welt**. Er hat keine Kollision und die Umgebung verdeckt ihn nicht wirklich.

> [!TIP]
> **Empfehlung (keine Pflicht):** Nutze das Plugin mit deiner Figur in der **Ego-Perspektive**. Das wirkt viel immersiver, als stünde der Fernseher wirklich vor dir.

## ✨ Funktionen

| | |
|---|---|
| 📺 **HUD-Fernseher, 14", 17", 22" oder 55"**<br>Erscheint vor deiner Figur im passenden Maßstab zum Spiel. Die Rückseite ist ein schwarzes Panel. | ⏸️ **Lautlose Pause mit Symbol**<br>ESC pausiert und **schaltet den Emulator stumm**, der Fernseher verschwindet und ein Pixel-Art-Symbol erscheint in der Bildschirmecke. Frei verschiebbar; ein Klick öffnet das pausierte Spiel. |
| ⌨️ **Dieselbe Steuerung wie in mGBA**<br>Der Mod nutzt genau die Tasten, die du im Emulator eingestellt hast (Einstellungen > Steuerung). Nur Tastatur. | 🔊 **Lautstärke mit + und −**<br>Ändert nur die Lautstärke des Emulators. |
| 💬 **Chatten beim Spielen**<br>Klicke in den Chat und tippe: Nichts davon wird an den Emulator gesendet. | 🌍 **5 Sprachen**<br>Português (Standard), English, 日本語, Deutsch und Français — alle FFXIV-Sprachen. |
| 📁 **Eigener ROM-Ordner**<br>mGBA ist enthalten und installiert sich selbst. Du legst nur deine Spiele in den Ordner. | 🫥 **mGBA neben der Uhr**<br>Der Emulator bleibt beim Spielen im Infobereich der Taskleiste versteckt. |
| 🔁 **Alt+Tab wechselt das Spiel**<br>Sichert den Zustand und öffnet das nächste Spiel im Ordner, ohne den Emulator neu zu starten. | ⚙️ **Einstellungs-Tab**<br>ROM-Stammordner ändern, das .NET 10 SDK mit einem Klick installieren (optional) oder alles neu installieren. |

## 📸 In Aktion

<p align="center">
  <img src="../images/screenshot_tv.jpg" width="640" alt="Der Fernseher in FFXIV (Final Fantasy VI läuft in mGBA)."><br>
  <sub>Der Fernseher in FFXIV (Final Fantasy VI läuft in mGBA).</sub>
</p>

## 📦 Installation

1. Gib im Spiel `/xlsettings` ein, öffne den Tab **Experimental** und füge unter **Custom Plugin Repositories** die folgende Adresse ein, klicke auf **+**, setze den Haken und klicke auf **Save and Close**:
   ```
   https://raw.githubusercontent.com/yurammaruy/EorzeasGBAdvance/main/repo.json
   ```
2. Gib `/xlplugins` ein, suche unter *All Plugins* nach **Eorzeas GBAdvance** und klicke auf **Install**.
3. Gib `/gba` ein, klicke auf den Knopf für den ROM-Ordner und kopiere deine Spiele (`.gba`, `.gb`, `.gbc` oder `.zip`) hinein.
4. Wähle Spiel und Bildschirmgröße und klicke auf **Spielen**. mGBA öffnet sich.
5. **Skript-Schritt (einmal bei jedem Start des Emulators):** Gehe in mGBA auf *Tools > Scripting*, dann *File > Load script*, füge den Pfad ein (der Mod hat ihn bereits kopiert: einfach Strg+V) und bestätige. Der Emulator versteckt sich neben der Uhr und der Fernseher erscheint im Spiel.

## 🎮 Steuerung

Die Steuerung des Mods ist **dieselbe wie in mGBA eingestellt**. Hast du nichts geändert, gelten die mGBA-Standardwerte:

| GBA-Taste | Standardtaste |
|---|---|
| Steuerkreuz | `Pfeiltasten` |
| A | `X` |
| B | `Z` |
| L | `A` |
| R | `S` |
| Start | `Enter` |
| Select | `Rücktaste` |

Zum Ändern öffne mGBA > Einstellungen > Steuerung (Tastatur) und klicke danach im Tab *Spielen* des Mods auf **Steuerung aktualisieren**.

Weitere Kürzel: **ESC** pausiert · **Pause/Break** setzt fort · **+** und **−** ändern die Lautstärke · **Alt+Tab** wechselt das Spiel · Befehle `/gba`, `/gba play`, `/gba pause`, `/gba resume`, `/gba stop`.

## ⏸️ Lautlose Pause

<p align="center"><img src="../images/pause_icon.png" width="120" alt="pause icon"></p>

1. Drücke **ESC**: Das Spiel wird pausiert **und stummgeschaltet** (kein nerviges Rauschen mehr) und die Steuerung geht zurück an FFXIV.
2. Der Fernseher verschwindet und unten links erscheint ein **Symbol**. **Ziehe** es, wohin du willst. Es hat eine dezente Animation, die dich nur daran erinnert, dass das Spiel pausiert ist.
3. **Ein Klick** auf das Symbol öffnet das pausierte Spiel (abgedunkelt). Dort kannst du **Fortsetzen** oder wieder zum Symbol **minimieren**.
4. Zum Weiterspielen: **Pause/Break**, der Knopf *Fortsetzen* oder `/gba resume`.

## 💬 Chatten beim Spielen

Klicke mit der Maus in das Chatfeld und tippe frei: Beim Tippen **sendet der Mod keine Tasten an den Emulator** und blockiert den Chat nicht.

## 🌍 Sprachen

Im Tab **Sprache** wählst du die Sprache des Mods: **Português (Standard)**, English, 日本語, Deutsch oder Français.

## ⚙️ Mod-Einstellungen

- **ROM-Stammordner:** Wähle einen anderen Ordner für deine Spiele.
- **Alles neu installieren:** Installiert das mitgelieferte mGBA neu und stellt die Grundeinstellungen von Mod und Emulator wieder her (Spiele, Spielstände und gespeicherte Zustände bleiben erhalten).
- **.NET 10 SDK (optional):** Mit einem Klick öffnet der Mod das offizielle Installationsprogramm (über winget) und installiert es am richtigen Ort. Du kannst es **vorher** (`winget install --id Microsoft.DotNet.SDK.10 -e`) **oder nachher** über den Mod installieren — **empfohlen ist die Installation über den Mod**, da er das richtige Verzeichnis nutzt.

## ❓ Häufige Fragen

<details>
<summary><b>Kann ich mit einem Controller (Gamepad) spielen?</b></summary>

Nein. FFXIV erkennt einen angeschlossenen Controller immer und der Mod kann das nicht abschalten, daher funktioniert der Mod **nur mit der Tastatur**.

</details>

<details>
<summary><b>Brauche ich das .NET 10 SDK?</b></summary>

Zum bloßen Spielen normalerweise nicht (XIVLauncher/Dalamud bringen alles Nötige mit). Auf Wunsch kannst du es vorher oder über den Mod (Tab *Einstellungen*) installieren.

</details>

<details>
<summary><b>Warum geht der Fernseher durch Objekte hindurch?</b></summary>

Weil er ein **HUD** ist, kein festes Objekt der Welt. Nutze die Ego-Perspektive für das beste Erlebnis.

</details>

<details>
<summary><b>Warum muss ich ein Skript in mGBA laden?</b></summary>

So bietet mGBA 0.10.5 die Verbindung zwischen Emulator und Mod an. Es dauert 10 Sekunden, einmal bei jedem Start. Der Mod versucht bereits, das Skript selbst zu laden, falls dein mGBA das unterstützt (laut mGBA-Änderungsprotokoll sollen Entwicklungsversionen ab 0.11 diese Option haben).

</details>

## 💜 Danke, mGBA

Dieses Plugin existiert nur dank **[mGBA](https://mgba.io)**, dem kostenlosen Open-Source-Game-Boy-Advance-Emulator von **endrift (Vicki Pfau)**, der von allen Mitwirkenden gepflegt wird. Das gesamte Verdienst für die Emulation gebührt ihnen: Wir haben lediglich eine Brücke gebaut. Das Plugin enthält mGBA 0.10.5 **unverändert** unter der Lizenz MPL 2.0. mGBA-Quellcode: <https://github.com/mgba-emu/mgba>. Siehe [CREDITS.md](../CREDITS.md).

## ⚖️ Hinweise

- Unabhängiges Fan-Projekt. Keine Verbindung zu Square Enix, Nintendo oder den mGBA-Autoren.
- Es sind keine ROMs enthalten. Verwende nur Spiele, die du rechtmäßig besitzt.
- Dalamud-Plugins werden von Square Enix nicht offiziell unterstützt. Nutzung auf eigene Gefahr.

## 🛠️ Aus dem Quellcode bauen

Installiere das .NET 10 SDK und führe im Ordner `EorzeasGBAdvance` `dotnet build -c Release` aus. GitHub Actions baut und veröffentlicht außerdem automatisch jede Version.

## 📜 Lizenz und Autor

Plugin-Code unter der MIT-Lizenz (siehe [LICENSE](../LICENSE)). mGBA behält seine eigene MPL-2.0-Lizenz. Erstellt von **Lirou Chiken** ([@yurammaruy](https://github.com/yurammaruy)).
