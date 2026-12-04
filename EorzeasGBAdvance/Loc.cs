using System;
using System.Collections.Generic;

namespace FFEmu;

// Idiomas do mod: Portugues (padrao) + os idiomas do FFXIV (ingles, japones, alemao, frances).
// Ordem dos textos em cada linha: [pt, en, ja, de, fr]
internal static class Loc
{
    public static int Lang = 0;
    public static readonly string[] LangNames = { "Português", "English", "日本語", "Deutsch", "Français" };

    static readonly Dictionary<string, string[]> S = new()
    {
        // ---- abas ----
        ["tab_play"] = new[] { "Jogar", "Play", "プレイ", "Spielen", "Jouer" },
        ["tab_settings"] = new[] { "Configurações", "Settings", "設定", "Einstellungen", "Paramètres" },
        ["tab_language"] = new[] { "Idioma", "Language", "言語", "Sprache", "Langue" },
        ["tab_credits"] = new[] { "Créditos", "Credits", "クレジット", "Danksagung", "Crédits" },

        // ---- aba Jogar ----
        ["game"] = new[] { "Jogo", "Game", "ゲーム", "Spiel", "Jeu" },
        ["no_rom"] = new[] { "(nenhuma ROM)", "(no ROMs)", "（ROMがありません）", "(keine ROMs)", "(aucune ROM)" },
        ["rom_folder"] = new[] { "Pasta de ROMs: {0}", "ROM folder: {0}", "ROM フォルダー：{0}", "ROM-Ordner: {0}", "Dossier des ROM : {0}" },
        ["open_roms"] = new[] { "Abrir pasta de ROMs", "Open ROM folder", "ROM フォルダーを開く", "ROM-Ordner öffnen", "Ouvrir le dossier des ROM" },
        ["screen_size"] = new[] { "Tamanho da tela:", "Screen size:", "画面サイズ：", "Bildschirmgröße:", "Taille de l'écran :" },
        ["distance"] = new[] { "Distância", "Distance", "距離", "Abstand", "Distance" },
        ["height"] = new[] { "Altura", "Height", "高さ", "Höhe", "Hauteur" },
        ["flip"] = new[] { "Inverter lado (se a tela aparecer atrás do personagem)", "Flip side (if the screen appears behind your character)", "表裏を反転（テレビがキャラクターの後ろに出る場合）", "Seite umkehren (wenn der Bildschirm hinter der Figur erscheint)", "Inverser le côté (si l'écran apparaît derrière le personnage)" },
        ["occlusion"] = new[] { "Personagem na frente da tela (oclusão aproximada)", "Character in front of the screen (approximate occlusion)", "キャラクターを画面の手前に表示（簡易オクルージョン）", "Figur vor dem Bildschirm (angenäherte Verdeckung)", "Personnage devant l'écran (occlusion approximative)" },
        ["use_emote"] = new[] { "Usar emote enquanto joga", "Use an emote while playing", "プレイ中にエモートを使う", "Emote während des Spielens verwenden", "Utiliser une émote pendant le jeu" },
        ["emote_cmd"] = new[] { "Comando do emote", "Emote command", "エモートコマンド", "Emote-Befehl", "Commande d'émote" },
        ["hide_tray"] = new[] { "Esconder o mGBA perto do relógio (bandeja do sistema)", "Hide mGBA next to the clock (system tray)", "mGBA を時計の横（通知領域）に隠す", "mGBA neben der Uhr verstecken (Infobereich)", "Masquer mGBA près de l'horloge (zone de notification)" },
        ["volume"] = new[] { "Volume do emulador (%)", "Emulator volume (%)", "エミュレーターの音量（%）", "Lautstärke des Emulators (%)", "Volume de l'émulateur (%)" },
        ["btn_play"] = new[] { "Jogar", "Play", "プレイ", "Spielen", "Jouer" },
        ["btn_pause"] = new[] { "Pausar", "Pause", "一時停止", "Pausieren", "Pause" },
        ["btn_resume"] = new[] { "Retomar", "Resume", "再開", "Fortsetzen", "Reprendre" },
        ["btn_minimize"] = new[] { "Minimizar (ícone)", "Minimize (icon)", "最小化（アイコン）", "Minimieren (Symbol)", "Réduire (icône)" },
        ["btn_save_close"] = new[] { "Salvar e fechar", "Save and close", "保存して終了", "Speichern und schließen", "Enregistrer et fermer" },
        ["btn_copy_script"] = new[] { "Copiar caminho do script", "Copy script path", "スクリプトのパスをコピー", "Skriptpfad kopieren", "Copier le chemin du script" },
        ["btn_reload_controls"] = new[] { "Atualizar controles", "Refresh controls", "操作設定を再読み込み", "Steuerung aktualisieren", "Actualiser les commandes" },
        ["status"] = new[] { "Status: {0}", "Status: {0}", "状態：{0}", "Status: {0}", "État : {0}" },
        ["notice_hud"] = new[] {
            "A TV aparece como uma HUD (interface desenhada sobre a tela do jogo), não como um objeto sólido do mundo. Recomendado: use o personagem em visão de primeira pessoa (é só uma recomendação, não uma obrigação).",
            "The TV appears as a HUD (drawn over the game screen), not as a solid object in the world. Recommended: use your character in first-person view (just a recommendation, not a requirement).",
            "テレビは世界内の固体オブジェクトではなく、ゲーム画面の上に描画される HUD として表示されます。キャラクターを一人称視点にして使うのがおすすめです（推奨であり、必須ではありません）。",
            "Der Fernseher erscheint als HUD (über das Spielbild gezeichnet), nicht als festes Objekt in der Welt. Empfehlung: Spiele mit deiner Figur in der Ego-Perspektive (nur eine Empfehlung, keine Pflicht).",
            "La télé apparaît comme un HUD (dessiné par-dessus l'écran du jeu), pas comme un objet solide du monde. Recommandé : utilisez votre personnage en vue à la première personne (simple recommandation, pas une obligation)." },
        ["controls_header"] = new[] { "Controles (iguais aos configurados no mGBA):", "Controls (same as configured in mGBA):", "操作（mGBA の設定と同じ）：", "Steuerung (wie in mGBA eingestellt):", "Commandes (identiques à celles de mGBA) :" },
        ["controls_hint"] = new[] {
            "Para mudar: mGBA > Configurações > Controles (teclado). Depois clique em 'Atualizar controles'.",
            "To change them: mGBA > Settings > Controls (keyboard). Then click 'Refresh controls'.",
            "変更するには：mGBA > 設定 > コントロール（キーボード）。その後「操作設定を再読み込み」を押してください。",
            "Zum Ändern: mGBA > Einstellungen > Steuerung (Tastatur). Danach auf 'Steuerung aktualisieren' klicken.",
            "Pour les modifier : mGBA > Paramètres > Commandes (clavier). Puis cliquez sur 'Actualiser les commandes'." },
        ["controls_default"] = new[] { "(controles padrão do mGBA: nenhuma configuração salva ainda)", "(mGBA default controls: nothing saved yet)", "（mGBA の既定の操作：保存された設定はまだありません）", "(mGBA-Standardsteuerung: noch nichts gespeichert)", "(commandes par défaut de mGBA : rien d'enregistré)" },
        ["help_pad"] = new[] {
            "Joystick: o FFXIV sempre reconhece um controle conectado e o mod não consegue desligar isso. Por isso o mod funciona somente com o teclado.",
            "Gamepad: FFXIV always recognizes a connected controller and the mod cannot turn that off. That is why the mod works with the keyboard only.",
            "ゲームパッド：FFXIV は接続されたコントローラーを常に認識し、本 MOD ではそれを無効にできません。そのため、本 MOD はキーボード専用です。",
            "Gamepad: FFXIV erkennt einen angeschlossenen Controller immer, und der Mod kann das nicht abschalten. Deshalb funktioniert der Mod nur mit der Tastatur.",
            "Manette : FFXIV reconnaît toujours une manette branchée et le mod ne peut pas le désactiver. C'est pourquoi le mod fonctionne uniquement au clavier." },
        ["help_pause"] = new[] {
            "ESC = pausa silenciosa: o emulador é mutado, a TV some e um ícone aparece no canto da tela (arraste para onde quiser; clique para abrir o jogo pausado). Pause/Break, o botão Retomar ou /gba resume voltam ao jogo.",
            "ESC = silent pause: the emulator is muted, the TV disappears and an icon appears in the corner of the screen (drag it anywhere; click it to open the paused game). Pause/Break, the Resume button or /gba resume go back to the game.",
            "ESC = 無音の一時停止：エミュレーターがミュートされ、テレビが消えて画面の隅にアイコンが表示されます（好きな場所へドラッグ可能。クリックで一時停止中の画面を開きます）。Pause/Break、再開ボタン、または /gba resume でゲームに戻ります。",
            "ESC = lautlose Pause: Der Emulator wird stummgeschaltet, der Fernseher verschwindet und ein Symbol erscheint in der Bildschirmecke (frei verschiebbar; ein Klick öffnet das pausierte Spiel). Pause/Break, der Knopf Fortsetzen oder /gba resume führen zurück ins Spiel.",
            "ÉCHAP = pause silencieuse : l'émulateur est coupé, la télé disparaît et une icône apparaît dans le coin de l'écran (déplaçable où vous voulez ; un clic ouvre le jeu en pause). Pause/Break, le bouton Reprendre ou /gba resume reviennent au jeu." },
        ["help_chat"] = new[] {
            "Para conversar enquanto joga, clique na caixa de chat com o mouse: enquanto você digita, nada é enviado ao emulador.",
            "To chat while playing, click the chat box with the mouse: while you type, nothing is sent to the emulator.",
            "プレイ中にチャットするには、マウスでチャット欄をクリックしてください。入力中はエミュレーターに何も送信されません。",
            "Um beim Spielen zu chatten, klicke mit der Maus in das Chatfeld: Beim Tippen wird nichts an den Emulator gesendet.",
            "Pour discuter pendant le jeu, cliquez sur la zone de chat avec la souris : pendant la saisie, rien n'est envoyé à l'émulateur." },
        ["help_volume"] = new[] { "Volume: teclas + e - enquanto joga.", "Volume: + and - keys while playing.", "音量：プレイ中に + キーと - キー。", "Lautstärke: Tasten + und - während des Spielens.", "Volume : touches + et - pendant le jeu." },
        ["help_alttab"] = new[] {
            "Alt+Tab = próximo jogo da pasta | Salvar e fechar = salva o estado e fecha o mGBA.",
            "Alt+Tab = next game in the folder | Save and close = saves the state and closes mGBA.",
            "Alt+Tab = フォルダー内の次のゲーム｜保存して終了 = ステートを保存して mGBA を閉じます。",
            "Alt+Tab = nächstes Spiel im Ordner | Speichern und schließen = sichert den Spielstand und schließt mGBA.",
            "Alt+Tab = jeu suivant du dossier | Enregistrer et fermer = sauvegarde l'état et ferme mGBA." },
        ["help_tray"] = new[] {
            "O mGBA fica escondido na bandeja do sistema (perto do relógio): clique no ícone para mostrar ou esconder.",
            "mGBA stays hidden in the system tray (next to the clock): click its icon to show or hide it.",
            "mGBA はシステムトレイ（時計の横）に隠れます。アイコンをクリックすると表示／非表示を切り替えられます。",
            "mGBA bleibt im Infobereich der Taskleiste (neben der Uhr) versteckt: Ein Klick auf das Symbol zeigt oder versteckt es.",
            "mGBA reste caché dans la zone de notification (près de l'horloge) : cliquez sur l'icône pour l'afficher ou le masquer." },

        // ---- pausa ----
        ["bar_paused"] = new[] { "JOGO PAUSADO", "GAME PAUSED", "一時停止中", "SPIEL PAUSIERT", "JEU EN PAUSE" },
        ["icon_tip"] = new[] { "Jogo pausado (mutado). Clique para abrir a tela; arraste para mover.", "Game paused (muted). Click to open the screen; drag to move.", "ゲームは一時停止中（ミュート）。クリックで画面を開き、ドラッグで移動できます。", "Spiel pausiert (stumm). Klicken, um den Bildschirm zu öffnen; ziehen zum Verschieben.", "Jeu en pause (son coupé). Cliquez pour ouvrir l'écran ; faites glisser pour déplacer." },

        // ---- aba Configuracoes ----
        ["set_rom_root"] = new[] { "Pasta raiz das ROMs", "ROM root folder", "ROM のルートフォルダー", "ROM-Stammordner", "Dossier racine des ROM" },
        ["set_apply"] = new[] { "Aplicar", "Apply", "適用", "Übernehmen", "Appliquer" },
        ["set_default"] = new[] { "Padrão", "Default", "既定に戻す", "Standard", "Par défaut" },
        ["set_rom_ok"] = new[] { "Pasta de ROMs atualizada.", "ROM folder updated.", "ROM フォルダーを更新しました。", "ROM-Ordner aktualisiert.", "Dossier des ROM mis à jour." },
        ["set_dotnet_title"] = new[] { ".NET 10 SDK (opcional)", ".NET 10 SDK (optional)", ".NET 10 SDK（任意）", ".NET 10 SDK (optional)", "SDK .NET 10 (facultatif)" },
        ["set_dotnet_desc"] = new[] {
            "O .NET 10 SDK é a ferramenta usada para criar/compilar plugins. Para jogar normalmente ele geralmente não é necessário (o XIVLauncher/Dalamud já traz o que o plugin precisa), mas se você quiser, com um clique o mod abre o instalador oficial (via winget) no lugar correto do Windows.",
            "The .NET 10 SDK is the tool used to build plugins. To simply play it is usually not needed (XIVLauncher/Dalamud already bring what the plugin needs), but if you want it, one click opens the official installer (via winget) and installs it in the right place.",
            ".NET 10 SDK はプラグインをビルドするためのツールです。通常のプレイでは必要ありません（XIVLauncher/Dalamud が必要なものを用意しています）。ご希望の場合は、ワンクリックで公式インストーラー（winget）を起動し、正しい場所にインストールします。",
            "Das .NET 10 SDK ist das Werkzeug zum Erstellen von Plugins. Zum bloßen Spielen wird es normalerweise nicht benötigt (XIVLauncher/Dalamud bringen alles Nötige mit), aber auf Wunsch startet ein Klick das offizielle Installationsprogramm (über winget) am richtigen Ort.",
            "Le SDK .NET 10 est l'outil servant à créer des plugins. Pour simplement jouer, il n'est généralement pas nécessaire (XIVLauncher/Dalamud apportent déjà ce qu'il faut), mais si vous le souhaitez, un clic lance l'installateur officiel (via winget) au bon endroit." },
        ["set_dotnet_btn"] = new[] { "Instalar .NET 10 SDK", "Install .NET 10 SDK", ".NET 10 SDK をインストール", ".NET 10 SDK installieren", "Installer le SDK .NET 10" },
        ["set_dotnet_started"] = new[] {
            "Instalação iniciada numa janela do Prompt de Comando. Acompanhe lá e aceite o pedido de permissão do Windows, se aparecer.",
            "Installation started in a Command Prompt window. Follow it there and accept the Windows permission prompt if it appears.",
            "コマンドプロンプトのウィンドウでインストールを開始しました。そちらで進行を確認し、Windows の許可確認が出たら承認してください。",
            "Die Installation wurde in einem Eingabeaufforderungsfenster gestartet. Verfolge sie dort und bestätige ggf. die Windows-Berechtigungsabfrage.",
            "L'installation a démarré dans une fenêtre d'invite de commandes. Suivez-la et acceptez la demande d'autorisation de Windows si elle apparaît." },
        ["set_reinstall_title"] = new[] { "Reinstalar tudo", "Reinstall everything", "すべて再インストール", "Alles neu installieren", "Tout réinstaller" },
        ["set_reinstall_desc"] = new[] {
            "Apaga e reinstala o mGBA incluído e restaura as configurações básicas do mod e do emulador. Seus jogos (ROMs), saves e estados salvos são mantidos. O idioma escolhido também é mantido.",
            "Deletes and reinstalls the bundled mGBA and restores the basic settings of the mod and the emulator. Your games (ROMs), saves and save states are kept. The chosen language is kept too.",
            "同梱の mGBA を削除して再インストールし、MOD とエミュレーターの基本設定を初期状態に戻します。ゲーム（ROM）、セーブ、ステートは保持されます。選択した言語も保持されます。",
            "Löscht und installiert das mitgelieferte mGBA neu und stellt die Grundeinstellungen von Mod und Emulator wieder her. Deine Spiele (ROMs), Spielstände und gespeicherten Zustände bleiben erhalten. Die gewählte Sprache bleibt ebenfalls erhalten.",
            "Supprime et réinstalle le mGBA fourni et restaure les paramètres de base du mod et de l'émulateur. Vos jeux (ROM), sauvegardes et états sauvegardés sont conservés. La langue choisie l'est aussi." },
        ["set_reinstall_btn"] = new[] { "Reinstalar tudo", "Reinstall everything", "すべて再インストール", "Alles neu installieren", "Tout réinstaller" },
        ["set_reinstall_confirm"] = new[] { "Clique de novo para confirmar", "Click again to confirm", "もう一度クリックして確定", "Zum Bestätigen erneut klicken", "Cliquez à nouveau pour confirmer" },

        // ---- aba Idioma ----
        ["lang_title"] = new[] { "Idioma do mod:", "Mod language:", "MOD の言語：", "Sprache des Mods:", "Langue du mod :" },
        ["lang_note"] = new[] {
            "Português é o padrão. O mod está disponível em todos os idiomas do FFXIV.",
            "Portuguese is the default. The mod is available in every FFXIV language.",
            "デフォルトはポルトガル語です。本 MOD は FFXIV のすべての言語で利用できます。",
            "Portugiesisch ist die Standardsprache. Der Mod ist in allen FFXIV-Sprachen verfügbar.",
            "Le portugais est la langue par défaut. Le mod est disponible dans toutes les langues de FFXIV." },

        // ---- status e erros ----
        ["st_stopped"] = new[] { "Parado.", "Stopped.", "停止中。", "Gestoppt.", "Arrêté." },
        ["st_opening"] = new[] { "Abrindo...", "Opening...", "起動中…", "Wird geöffnet …", "Ouverture…" },
        ["st_emu_not_ready"] = new[] { "O mGBA ainda não está instalado. {0}", "mGBA is not installed yet. {0}", "mGBA はまだインストールされていません。{0}", "mGBA ist noch nicht installiert. {0}", "mGBA n'est pas encore installé. {0}" },
        ["st_no_roms"] = new[] { "Nenhuma ROM encontrada. Coloque seus jogos na pasta de ROMs (botão 'Abrir pasta de ROMs').", "No ROMs found. Put your games in the ROM folder ('Open ROM folder' button).", "ROM が見つかりません。ゲームを ROM フォルダーに入れてください（「ROM フォルダーを開く」ボタン）。", "Keine ROMs gefunden. Lege deine Spiele in den ROM-Ordner (Knopf 'ROM-Ordner öffnen').", "Aucune ROM trouvée. Placez vos jeux dans le dossier des ROM (bouton 'Ouvrir le dossier des ROM')." },
        ["st_script_step"] = new[] {
            "PASSO NECESSÁRIO: no mGBA, menu Ferramentas (Tools) > Scripting > Arquivo (File) > Carregar script, e escolha o arquivo GBA_ponte.lua. O caminho já foi copiado: cole com Ctrl+V. ({0})",
            "REQUIRED STEP: in mGBA, menu Tools > Scripting > File > Load script, and choose the file GBA_ponte.lua. The path has been copied: paste it with Ctrl+V. ({0})",
            "必要な手順：mGBA のメニュー「ツール（Tools）> Scripting > ファイル（File）> スクリプトを読み込む（Load script）」で GBA_ponte.lua を選んでください。パスはコピー済みです。Ctrl+V で貼り付けてください。（{0}）",
            "ERFORDERLICHER SCHRITT: In mGBA im Menü Tools > Scripting > File > Load script die Datei GBA_ponte.lua wählen. Der Pfad wurde kopiert: mit Strg+V einfügen. ({0})",
            "ÉTAPE NÉCESSAIRE : dans mGBA, menu Tools > Scripting > File > Load script, puis choisissez le fichier GBA_ponte.lua. Le chemin a été copié : collez-le avec Ctrl+V. ({0})" },
        ["st_playing"] = new[] { "Jogando: {0}", "Playing: {0}", "プレイ中：{0}", "Läuft: {0}", "En jeu : {0}" },
        ["st_paused"] = new[] {
            "PAUSADO (silencioso). Controles devolvidos ao FFXIV. Clique no ícone no canto da tela para abrir o jogo pausado; Pause/Break ou /gba resume retomam.",
            "PAUSED (silent). Controls returned to FFXIV. Click the icon in the screen corner to open the paused game; Pause/Break or /gba resume resume it.",
            "一時停止中（無音）。操作は FFXIV に戻りました。画面の隅のアイコンをクリックすると一時停止中の画面を開きます。Pause/Break または /gba resume で再開します。",
            "PAUSIERT (lautlos). Steuerung an FFXIV zurückgegeben. Klicke auf das Symbol in der Bildschirmecke, um das pausierte Spiel zu öffnen; Pause/Break oder /gba resume setzen es fort.",
            "EN PAUSE (silencieux). Commandes rendues à FFXIV. Cliquez sur l'icône dans le coin de l'écran pour ouvrir le jeu en pause ; Pause/Break ou /gba resume le reprennent." },
        ["st_paused_tv"] = new[] {
            "Pausado. Pause/Break, o botão Retomar ou /gba resume voltam ao jogo.",
            "Paused. Pause/Break, the Resume button or /gba resume return to the game.",
            "一時停止中。Pause/Break、再開ボタン、または /gba resume でゲームに戻ります。",
            "Pausiert. Pause/Break, der Knopf Fortsetzen oder /gba resume führen zurück ins Spiel.",
            "En pause. Pause/Break, le bouton Reprendre ou /gba resume reviennent au jeu." },
        ["st_saving"] = new[] { "Salvando e fechando...", "Saving and closing...", "保存して終了しています…", "Wird gespeichert und geschlossen …", "Enregistrement et fermeture…" },
        ["st_switching"] = new[] { "Trocando para: {0}", "Switching to: {0}", "切り替え中：{0}", "Wechsel zu: {0}", "Passage à : {0}" },
        ["st_emu_closed"] = new[] { "O mGBA foi fechado.", "mGBA was closed.", "mGBA が閉じられました。", "mGBA wurde geschlossen.", "mGBA a été fermé." },
        ["st_emu_installing"] = new[] { "Instalando o mGBA {0} (só na primeira vez)...", "Installing mGBA {0} (first time only)...", "mGBA {0} をインストール中（初回のみ）…", "mGBA {0} wird installiert (nur beim ersten Mal) …", "Installation de mGBA {0} (première fois seulement)…" },
        ["st_emu_ready"] = new[] { "mGBA {0} pronto.", "mGBA {0} ready.", "mGBA {0} の準備ができました。", "mGBA {0} ist bereit.", "mGBA {0} est prêt." },
        ["st_emu_error"] = new[] { "Erro ao instalar o mGBA: {0}", "Error installing mGBA: {0}", "mGBA のインストール中にエラー：{0}", "Fehler bei der Installation von mGBA: {0}", "Erreur lors de l'installation de mGBA : {0}" },
        ["st_error"] = new[] { "Erro: {0}", "Error: {0}", "エラー：{0}", "Fehler: {0}", "Erreur : {0}" },
        ["st_reinstalling"] = new[] { "Reinstalando tudo...", "Reinstalling everything...", "すべて再インストール中…", "Alles wird neu installiert …", "Réinstallation complète…" },
        ["st_reinstalled"] = new[] { "Tudo reinstalado. Configurações básicas restauradas.", "Everything reinstalled. Basic settings restored.", "すべて再インストールしました。基本設定を初期化しました。", "Alles neu installiert. Grundeinstellungen wiederhergestellt.", "Tout a été réinstallé. Paramètres de base restaurés." },
        ["err_open_fail"] = new[] { "Não consegui abrir o mGBA.", "Could not open mGBA.", "mGBA を起動できませんでした。", "mGBA konnte nicht geöffnet werden.", "Impossible d'ouvrir mGBA." },
        ["err_closed_before"] = new[] { "O mGBA foi fechado antes de carregar o script.", "mGBA was closed before the script was loaded.", "スクリプトを読み込む前に mGBA が閉じられました。", "mGBA wurde geschlossen, bevor das Skript geladen wurde.", "mGBA a été fermé avant le chargement du script." },
        ["err_timeout"] = new[] { "Tempo esgotado esperando o script do mGBA.", "Timed out waiting for the mGBA script.", "mGBA のスクリプトを待つ間にタイムアウトしました。", "Zeitüberschreitung beim Warten auf das mGBA-Skript.", "Délai dépassé en attendant le script de mGBA." },
        ["err_zip_missing"] = new[] { "Arquivo do mGBA não encontrado dentro do plugin: {0}", "mGBA package not found inside the plugin: {0}", "プラグイン内に mGBA のパッケージが見つかりません：{0}", "mGBA-Paket im Plugin nicht gefunden: {0}", "Paquet mGBA introuvable dans le plugin : {0}" },
        ["err_no_exe"] = new[] { "mGBA.exe não foi encontrado depois da instalação.", "mGBA.exe was not found after installation.", "インストール後に mGBA.exe が見つかりません。", "mGBA.exe wurde nach der Installation nicht gefunden.", "mGBA.exe est introuvable après l'installation." },
    };

    public static string T(string key)
    {
        if (!S.TryGetValue(key, out var a)) return key;
        int l = Lang < 0 || Lang >= a.Length ? 0 : Lang;
        var s = a[l];
        return string.IsNullOrEmpty(s) ? a[0] : s;
    }

    public static string T(string key, params object[] args)
    {
        try { return string.Format(T(key), args); } catch { return T(key); }
    }
}
