<p align="center">
  <img src="../images/banner.gif" width="460" alt="Eorzeas GBAdvance">
</p>

<h1 align="center">Eorzeas GBAdvance</h1>

<p align="center"><img src="../images/icon.png" width="96" alt="icon"></p>

<p align="center"><b>エオルゼアのテレビでゲームボーイアドバンスを遊ぼう — FFXIV 用 Dalamud プラグイン</b></p>

<p align="center">
  <img src="https://img.shields.io/badge/Dalamud-plugin-8A2BE2?style=for-the-badge" alt="Dalamud">
  <img src="https://img.shields.io/badge/FFXIV-Final%20Fantasy%20XIV-1f6feb?style=for-the-badge" alt="FFXIV">
  <img src="https://img.shields.io/badge/mGBA-0.10.5-5b21b6?style=for-the-badge" alt="mGBA">
  <img src="https://img.shields.io/badge/license-MIT-2ea043?style=for-the-badge" alt="MIT">
  <a href="https://github.com/yurammaruy/EorzeasGBAdvance/releases"><img src="https://img.shields.io/github/v/release/yurammaruy/EorzeasGBAdvance?style=for-the-badge&color=f59e0b" alt="release"></a>
</p>

<p align="center"><a href="../README.md">Português</a> · <a href="README.en.md">English</a> · <b>日本語</b> · <a href="README.de.md">Deutsch</a> · <a href="README.fr.md">Français</a></p>

---

> [!IMPORTANT]
> **テレビは HUD としてゲームに表示されます**（ゲーム画面の上に描画されるインターフェース）。**世界内の固体オブジェクトではありません**。当たり判定はなく、背景に本当に隠れることもありません。

> [!TIP]
> **おすすめ（必須ではありません）：** キャラクターを**一人称視点**にして使うと、まるで目の前にテレビがあるようで、没入感が高まります。

## ✨ 機能

| | |
|---|---|
| 📺 **HUD テレビ（14・17・22・55 インチ）**<br>キャラクターの前に、ゲームに合わせた縮尺で表示。裏側は黒いパネルになります。 | ⏸️ **アイコン付きの無音一時停止**<br>ESC で一時停止し、エミュレーターを**ミュート**。テレビが消え、画面の隅にドット絵のアイコンが現れます。好きな場所にドラッグでき、クリックで一時停止中の画面を開きます。 |
| ⌨️ **mGBA と同じ操作**<br>エミュレーターで設定した（設定 > コントロール）のと同じキーを使います。キーボード専用です。 | 🔊 **+ と - で音量調整**<br>エミュレーターの音量だけを変更します。 |
| 💬 **プレイ中でもチャット可能**<br>チャット欄をクリックして入力しても、エミュレーターには何も送られません。 | 🌍 **5 言語対応**<br>Português（デフォルト）、English、日本語、Deutsch、Français — FFXIV のすべての言語。 |
| 📁 **専用の ROM フォルダー**<br>mGBA は同梱で、自動的にインストールされます。ゲームをフォルダーに入れるだけです。 | 🫥 **mGBA は時計の横に**<br>プレイ中、エミュレーターはシステムトレイに隠れます。 |
| 🔁 **Alt+Tab でゲーム切り替え**<br>ステートを保存し、エミュレーターを開き直さずにフォルダー内の次のゲームを開きます。 | ⚙️ **設定タブ**<br>ROM のルートフォルダー変更、.NET 10 SDK のワンクリックインストール（任意）、すべて再インストール。 |

## 📸 動作イメージ

<p align="center">
  <img src="../images/screenshot_tv.jpg" width="640" alt="FFXIV の中のテレビ（mGBA で動くファイナルファンタジーVI）。"><br>
  <sub>FFXIV の中のテレビ（mGBA で動くファイナルファンタジーVI）。</sub>
</p>

## 📦 インストール

1. ゲーム内で `/xlsettings` と入力し、**Experimental** タブの **Custom Plugin Repositories** に下のアドレスを貼り付け、**+** を押してチェックを入れ、**Save and Close** をクリックします：
   ```
   https://raw.githubusercontent.com/yurammaruy/EorzeasGBAdvance/main/repo.json
   ```
2. `/xlplugins` と入力し、*All Plugins* で **Eorzeas GBAdvance** を探して **Install** を押します。
3. `/gba` と入力し、「ROM フォルダーを開く」ボタンを押して、ゲーム（`.gba`、`.gb`、`.gbc`、`.zip`）をコピーします。
4. ゲームと画面サイズを選び、**プレイ** を押すと mGBA が開きます。
5. **スクリプトの手順（エミュレーターを開くたびに 1 回）：** mGBA の *Tools > Scripting* を開き、*File > Load script* でパスを貼り付けて（MOD がコピー済みなので Ctrl+V だけです）確定します。エミュレーターは時計の横に隠れ、ゲーム内にテレビが表示されます。

## 🎮 操作

MOD の操作は **mGBA で設定したものと同じ**です。何も変更していなければ、mGBA の既定が使われます：

| GBA のボタン | 既定のキー |
|---|---|
| 十字キー | `矢印キー` |
| A | `X` |
| B | `Z` |
| L | `A` |
| R | `S` |
| Start | `Enter` |
| Select | `Backspace` |

変更するには、mGBA > 設定 > コントロール（キーボード）を開き、MOD の *プレイ* タブで「操作設定を再読み込み」を押してください。

その他のショートカット：**ESC** 一時停止 · **Pause/Break** 再開 · **+** と **-** 音量 · **Alt+Tab** ゲーム切り替え · コマンド `/gba`、`/gba play`、`/gba pause`、`/gba resume`、`/gba stop`。

## ⏸️ 無音の一時停止

<p align="center"><img src="../images/pause_icon.png" width="120" alt="pause icon"></p>

1. **ESC** を押すと、ゲームが一時停止し**ミュート**されます（耳障りなノイズはありません）。操作は FFXIV に戻ります。
2. テレビが消え、画面の左下に**アイコン**が表示されます。好きな場所へ**ドラッグ**できます。ゲームが一時停止中であることを思い出せるよう、控えめなアニメーションがあります。
3. アイコンを**クリック**すると、一時停止中のゲーム画面（暗め）が開きます。そこで**再開**するか、アイコンに**最小化**できます。
4. 再開するには：**Pause/Break**、*再開* ボタン、または `/gba resume`。

## 💬 プレイ中のチャット

マウスでチャット欄をクリックして自由に入力できます。入力中は、MOD はエミュレーターに**キーを送らず**、チャットも妨げません。

## 🌍 言語

**言語** タブで MOD の言語を選べます：**Português（デフォルト）**、English、日本語、Deutsch、Français。

## ⚙️ MOD の設定

- **ROM のルートフォルダー：** ゲームを置く別のフォルダーを選べます。
- **すべて再インストール：** 同梱の mGBA を再インストールし、MOD とエミュレーターの基本設定を初期化します（ゲーム、セーブ、ステートは保持されます）。
- **.NET 10 SDK（任意）：** ワンクリックで公式インストーラー（winget）を起動し、正しい場所にインストールします。**事前に**（`winget install --id Microsoft.DotNet.SDK.10 -e`）、または**後から** MOD 内でインストールできます。正しいディレクトリを使うため、**MOD からのインストールを推奨**します。

## ❓ よくある質問

<details>
<summary><b>コントローラー（ゲームパッド）で遊べますか？</b></summary>

いいえ。FFXIV は接続されたコントローラーを常に認識し、本 MOD ではそれを無効にできないため、**キーボード専用**です。

</details>

<details>
<summary><b>.NET 10 SDK は必要ですか？</b></summary>

通常のプレイでは基本的に不要です（XIVLauncher/Dalamud が必要なものを用意しています）。ご希望なら、事前に、または MOD の *設定* タブからインストールできます。

</details>

<details>
<summary><b>テレビが物を突き抜けるのはなぜですか？</b></summary>

世界内の固体オブジェクトではなく **HUD** だからです。最高の体験には一人称視点をおすすめします。

</details>

<details>
<summary><b>mGBA でスクリプトを読み込む必要があるのはなぜですか？</b></summary>

mGBA 0.10.5 がエミュレーターと MOD をつなぐために用意している方法です。起動のたびに 1 回、約 10 秒です。mGBA が対応していれば、MOD は自動でスクリプトの読み込みを試みます（mGBA の変更履歴によると、開発版 0.11 以降でこのオプションが追加される予定です）。

</details>

## 💜 mGBA への感謝

このプラグインは、**endrift（Vicki Pfau）** 氏が開発し、すべてのコントリビューターに支えられているオープンソースの無料ゲームボーイアドバンス・エミュレーター **[mGBA](https://mgba.io)** のおかげで存在しています。エミュレーションの功績はすべて mGBA の開発者のものであり、私たちはただ橋を架けただけです。本プラグインは mGBA 0.10.5 を**無改変**で同梱しており、ライセンスは MPL 2.0 です。mGBA のソースコード：<https://github.com/mgba-emu/mgba>。詳しくは [CREDITS.md](../CREDITS.md) を参照してください。

## ⚖️ 注意事項

- 有志による非公式プロジェクトです。スクウェア・エニックス、任天堂、mGBA の作者とは関係ありません。
- ROM は同梱されていません。合法的に所有しているゲームのみをご利用ください。
- Dalamud プラグインはスクウェア・エニックスの公式サポート対象外です。自己責任でご利用ください。

## 🛠️ ソースからビルド

.NET 10 SDK をインストールし、`EorzeasGBAdvance` フォルダーで `dotnet build -c Release` を実行します。GitHub Actions もバージョンごとに自動でビルド・公開します。

## 📜 ライセンスと作者

プラグインのコードは MIT ライセンスです（[LICENSE](../LICENSE) を参照）。mGBA は独自の MPL 2.0 ライセンスを維持しています。制作：**Lirou Chiken**（[@yurammaruy](https://github.com/yurammaruy)）。
