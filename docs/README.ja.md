<p align="center">
  <img src="../images/banner.gif" width="460" alt="Eorzeas GBAdvance">
</p>

<h1 align="center">Eorzeas GBAdvance</h1>

<p align="center"><img src="../images/icon.png" width="96" alt="icon"></p>

<p align="center"><b>エオルゼア内のテレビでゲームボーイアドバンスを遊ぼう。FFXIV 用 Dalamud プラグイン。</b></p>

<p align="center"><a href="../README.md">Português</a> · <a href="README.en.md">English</a> · <b>日本語</b> · <a href="README.de.md">Deutsch</a> · <a href="README.fr.md">Français</a></p>

## 機能

- ゲーム世界のキャラクターの前に 3D テレビを表示：**14・17・22・55 インチ**。
- プレイ中はキャラクターが動かなくなります。**ESC で一時停止**し、操作を FFXIV に戻せます（テレビは暗くなります）。
- **専用の ROM フォルダー**。mGBA は同梱されており、初回に自動でインストールされます。
- **Alt+Tab でゲーム切り替え**。一時停止・切り替え・終了時にステートを保存します。
- **+** キーと **-** キーで音量調整（エミュレーターの音量のみ変更）。
- キーボードと **Xbox コントローラー**（XInput）に対応。
- プレイ中に `/tomescroll` エモートを自動で実行（任意）。
- mGBA は時計の横の**通知領域（タスクトレイ）に隠れます**。
- mGBA への謝辞とクレジットを、ポルトガル語・英語・日本語・ドイツ語・フランス語で掲載。

## インストール

1. ゲーム内で `/xlsettings` と入力し、**Experimental** を開き、**Custom Plugin Repositories** に下のアドレスを貼り付けて **+** を押し、**Save and Close** をクリックします：
   ```
   https://github.com/yurammaruy/EorzeasGBAdvance/releases/latest/download/repo.json
   ```
2. `/xlplugins` と入力し、*All Plugins* で **Eorzeas GBAdvance** を探して **Install** を押します。
3. `/gba` と入力し、ROM フォルダーを開くボタン（**Abrir pasta de ROMs**）を押して、ゲーム（`.gba`、`.gb`、`.gbc`、`.zip`）をコピーします。
4. ウィンドウでゲームを選び、**Jogar**（プレイ）を押します。mGBA が開きます。
5. **スクリプトの手順（エミュレーターを開くたびに 1 回）：** mGBA の *Tools > Scripting* を開き、*File > Load script* でパスを貼り付けて（プラグインがコピー済みなので Ctrl+V だけです）確定します。エミュレーターはトレイに隠れ、ゲーム内にテレビが表示されます。

## 操作

| 操作 | キーボード | コントローラー |
|---|---|---|
| 十字キー | 矢印キー | 十字キー／左スティック |
| A / B | X / Z | B,Y / A,X |
| L / R | Q / E | LB,LT / RB,RT |
| Start / Select | Enter / Backspace | Start / Back |
| 一時停止 | ESC | Back + Start |
| 再開 | Pause/Break | Back + Start |
| 音量 | + / - | — |
| 次のゲーム | Alt+Tab | — |

コマンド：`/gba`（ウィンドウ）、`/gba play`、`/gba pause`、`/gba resume`、`/gba stop`（保存して終了）。

## mGBA への感謝

このプラグインは、**endrift（Vicki Pfau）** 氏が開発し、すべてのコントリビューターに支えられているオープンソースの無料ゲームボーイアドバンス・エミュレーター **[mGBA](https://mgba.io)** のおかげで存在しています。エミュレーションの功績はすべて mGBA の開発者のものであり、私たちはただ橋を架けただけです。本プラグインは mGBA 0.10.5 を**無改変**で同梱しており、ライセンスは MPL 2.0 です。mGBA のソースコード：<https://github.com/mgba-emu/mgba>。詳しくは [CREDITS.md](../CREDITS.md) を参照してください。

## 注意事項

- 有志による非公式プロジェクトです。スクウェア・エニックス、任天堂、mGBA の作者とは関係ありません。
- ROM は同梱されていません。合法的に所有しているゲームのみをご利用ください。
- Dalamud プラグインはスクウェア・エニックスの公式サポート対象外です。自己責任でご利用ください。

## ソースからビルド

.NET 10 SDK をインストールし、`EorzeasGBAdvance` フォルダーで `dotnet build -c Release` を実行します。

## ライセンスと作者

プラグインのコードは MIT ライセンスです（[LICENSE](../LICENSE) を参照）。mGBA は独自の MPL 2.0 ライセンスを維持しています。制作：**Lirou Chiken**（[@yurammaruy](https://github.com/yurammaruy)）。
