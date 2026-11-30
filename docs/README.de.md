<p align="center">
  <img src="../images/banner.gif" width="460" alt="Eorzeas GBAdvance">
</p>

<h1 align="center">Eorzeas GBAdvance</h1>

<p align="center"><img src="../images/icon.png" width="96" alt="icon"></p>

<p align="center"><b>Spiele Game Boy Advance auf einem Fernseher in Eorzea. Ein Dalamud-Plugin für Final Fantasy XIV.</b></p>

<p align="center"><a href="../README.md">Português</a> · <a href="README.en.md">English</a> · <a href="README.ja.md">日本語</a> · <b>Deutsch</b> · <a href="README.fr.md">Français</a></p>

## Funktionen

- Ein 3D-Fernseher in der Spielwelt vor deiner Figur: **14, 17, 22 oder 55 Zoll**.
- Deine Figur ist gesperrt, solange du spielst. **ESC pausiert** und gibt die Steuerung zurück (der Fernseher wird abgedunkelt).
- **Eigener ROM-Ordner**, und mGBA ist enthalten: Es installiert sich beim ersten Start von selbst.
- **Alt+Tab wechselt das Spiel**; der Spielstand wird beim Pausieren, Wechseln und Schließen gesichert.
- Lautstärke mit den Tasten **+** und **-** (nur die Lautstärke des Emulators).
- Tastatur und **Xbox-Controller** (XInput).
- Automatisches Emote `/tomescroll` während des Spielens (optional).
- mGBA bleibt **im Infobereich der Taskleiste versteckt**, neben der Uhr.
- Dank und Quellenangaben an mGBA auf Portugiesisch, Englisch, Japanisch, Deutsch und Französisch.

## Installation

1. Gib im Spiel `/xlsettings` ein, öffne **Experimental** und füge unter **Custom Plugin Repositories** die folgende Adresse ein, klicke auf **+** und dann auf **Save and Close**:
   ```
   https://github.com/yurammaruy/EorzeasGBAdvance/releases/latest/download/repo.json
   ```
2. Gib `/xlplugins` ein, suche unter *All Plugins* nach **Eorzeas GBAdvance** und klicke auf **Install**.
3. Gib `/gba` ein, klicke auf den Knopf für den ROM-Ordner (**Abrir pasta de ROMs**) und kopiere deine Spiele (`.gba`, `.gb`, `.gbc` oder `.zip`) hinein.
4. Wähle im Fenster ein Spiel und klicke auf **Jogar** (Spielen). mGBA öffnet sich.
5. **Skript-Schritt (einmal bei jedem Start des Emulators):** Gehe in mGBA auf *Tools > Scripting*, dann *File > Load script*, füge den Pfad ein (das Plugin hat ihn bereits kopiert, drücke einfach Strg+V) und bestätige. Der Emulator versteckt sich im Infobereich und der Fernseher erscheint im Spiel.

## Steuerung

| Aktion | Tastatur | Controller |
|---|---|---|
| Steuerkreuz | Pfeiltasten | Steuerkreuz / linker Stick |
| A / B | X / Z | B,Y / A,X |
| L / R | Q / E | LB,LT / RB,RT |
| Start / Select | Enter / Rücktaste | Start / Back |
| Pausieren | ESC | Back + Start |
| Fortsetzen | Pause/Break | Back + Start |
| Lautstärke | + / - | — |
| Nächstes Spiel | Alt+Tab | — |

Befehle: `/gba` (Fenster), `/gba play`, `/gba pause`, `/gba resume`, `/gba stop` (speichert und schließt).

## Danke, mGBA

Dieses Plugin existiert nur dank **[mGBA](https://mgba.io)**, dem kostenlosen Open-Source-Game-Boy-Advance-Emulator von **endrift (Vicki Pfau)**, der von allen Mitwirkenden gepflegt wird. Das gesamte Verdienst für die Emulation gebührt ihnen: Wir haben lediglich eine Brücke gebaut. Das Plugin enthält mGBA 0.10.5 **unverändert** unter der Lizenz MPL 2.0. mGBA-Quellcode: <https://github.com/mgba-emu/mgba>. Siehe [CREDITS.md](../CREDITS.md).

## Hinweise

- Unabhängiges Fan-Projekt. Keine Verbindung zu Square Enix, Nintendo oder den mGBA-Autoren.
- Es sind keine ROMs enthalten. Verwende nur Spiele, die du rechtmäßig besitzt.
- Dalamud-Plugins werden von Square Enix nicht offiziell unterstützt. Nutzung auf eigene Gefahr.

## Aus dem Quellcode bauen

Installiere das .NET 10 SDK und führe im Ordner `EorzeasGBAdvance` `dotnet build -c Release` aus.

## Lizenz und Autor

Plugin-Code unter der MIT-Lizenz (siehe [LICENSE](../LICENSE)). mGBA behält seine eigene MPL-2.0-Lizenz. Erstellt von **Lirou Chiken** ([@yurammaruy](https://github.com/yurammaruy)).
