using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;

namespace FFEmu;

// Creditos e agradecimentos (portugues padrao + idiomas do jogo: ingles, japones, alemao e frances).
internal static class Credits
{
    public static readonly string[] Names = { "Português", "English", "日本語", "Deutsch", "Français" };

    static readonly string[][] Text =
    {
        // ---------------- Português ----------------
        new[]
        {
            "## Eorzeas GBAdvance",
            "Criado por Lirou Chiken (GitHub: yurammaruy).",
            "",
            "## Um agradecimento enorme ao mGBA",
            "Este plugin só existe graças ao mGBA, o emulador de Game Boy Advance gratuito e de código aberto criado por endrift (Vicki Pfau) e mantido por toda a comunidade de colaboradores do projeto. Rápido, preciso e muito bem feito, o mGBA ainda oferece um sistema de scripts em Lua que torna possível ligar o emulador ao FFXIV. Todo o mérito pela emulação pertence a eles: nós apenas construímos uma ponte.",
            "Obrigado, endrift e todos os colaboradores do mGBA, por darem ao mundo uma ferramenta tão cuidadosa.",
            "",
            "Direitos e créditos:",
            "- mGBA © endrift (Vicki Pfau) e colaboradores do mGBA.",
            "- Licença: Mozilla Public License 2.0 (texto completo em mGBA-LICENSE.txt e na pasta do mGBA).",
            "- Versão incluída: 0.10.5, sem modificações.",
            "- Site oficial: https://mgba.io",
            "- Código-fonte: https://github.com/mgba-emu/mgba",
            "Este plugin é um projeto independente de fãs e não é afiliado, apoiado nem endossado pelos autores do mGBA.",
            "",
            "## Outros agradecimentos",
            "- goatcorp e a comunidade do Dalamud / XIVLauncher, que tornam os plugins possíveis.",
            "- Square Enix, por Final Fantasy XIV.",
            "",
            "## Avisos legais",
            "- FINAL FANTASY XIV © SQUARE ENIX CO., LTD. Este plugin não é oficial.",
            "- Game Boy Advance é marca registrada da Nintendo Co., Ltd. Este projeto não tem relação com a Nintendo.",
            "- Nenhum jogo (ROM) acompanha este plugin. Use somente jogos que você possui legalmente.",
        },
        // ---------------- English ----------------
        new[]
        {
            "## Eorzeas GBAdvance",
            "Created by Lirou Chiken (GitHub: yurammaruy).",
            "",
            "## A huge thank you to mGBA",
            "This plugin only exists thanks to mGBA, the free and open-source Game Boy Advance emulator created by endrift (Vicki Pfau) and maintained by the whole community of contributors. Fast, accurate and beautifully made, mGBA also ships a Lua scripting system that makes it possible to connect the emulator to FFXIV. All the credit for the emulation belongs to them: we only built a bridge.",
            "Thank you, endrift and every mGBA contributor, for giving the world such a carefully crafted tool.",
            "",
            "Rights and credits:",
            "- mGBA © endrift (Vicki Pfau) and the mGBA contributors.",
            "- License: Mozilla Public License 2.0 (full text in mGBA-LICENSE.txt and in the mGBA folder).",
            "- Bundled version: 0.10.5, unmodified.",
            "- Official website: https://mgba.io",
            "- Source code: https://github.com/mgba-emu/mgba",
            "This plugin is an independent fan project and is not affiliated with, supported or endorsed by the mGBA authors.",
            "",
            "## Other thanks",
            "- goatcorp and the Dalamud / XIVLauncher community, who make plugins possible.",
            "- Square Enix, for Final Fantasy XIV.",
            "",
            "## Legal notices",
            "- FINAL FANTASY XIV © SQUARE ENIX CO., LTD. This plugin is unofficial.",
            "- Game Boy Advance is a trademark of Nintendo Co., Ltd. This project has no relation to Nintendo.",
            "- No games (ROMs) are included with this plugin. Only use games you legally own.",
        },
        // ---------------- 日本語 ----------------
        new[]
        {
            "## Eorzeas GBAdvance",
            "制作：Lirou Chiken（GitHub: yurammaruy）",
            "",
            "## mGBA への心からの感謝",
            "このプラグインは、endrift（Vicki Pfau）氏が開発し、多くのコントリビューターによって支えられている、オープンソースの無料ゲームボーイアドバンス・エミュレーター「mGBA」のおかげで存在しています。高速で正確、そして丁寧に作られた mGBA は、Lua スクリプト機能も備えており、FFXIV とエミュレーターをつなぐことができました。エミュレーションに関する功績はすべて mGBA の開発者の皆さんのものです。私たちはただ橋を架けただけです。",
            "endrift 氏と mGBA のすべてのコントリビューターの皆さん、素晴らしいソフトウェアを世界に贈ってくださり、ありがとうございます。",
            "",
            "権利表記：",
            "- mGBA © endrift（Vicki Pfau）および mGBA コントリビューター",
            "- ライセンス：Mozilla Public License 2.0（全文は mGBA-LICENSE.txt および mGBA フォルダー内）",
            "- 同梱バージョン：0.10.5（無改変）",
            "- 公式サイト：https://mgba.io",
            "- ソースコード：https://github.com/mgba-emu/mgba",
            "本プラグインは有志による非公式のプロジェクトであり、mGBA の作者とは提携・承認・推奨の関係はありません。",
            "",
            "## その他の謝辞",
            "- プラグインを可能にしてくれた goatcorp と Dalamud / XIVLauncher コミュニティ",
            "- ファイナルファンタジーXIVを生み出したスクウェア・エニックス",
            "",
            "## 免責事項",
            "- FINAL FANTASY XIV © SQUARE ENIX CO., LTD. 本プラグインは非公式です。",
            "- ゲームボーイアドバンスは任天堂株式会社の商標です。本プロジェクトは任天堂とは無関係です。",
            "- ゲーム（ROM）は同梱されていません。合法的に所有しているゲームのみをご利用ください。",
        },
        // ---------------- Deutsch ----------------
        new[]
        {
            "## Eorzeas GBAdvance",
            "Erstellt von Lirou Chiken (GitHub: yurammaruy).",
            "",
            "## Ein riesiges Dankeschön an mGBA",
            "Dieses Plugin existiert nur dank mGBA, dem kostenlosen Open-Source-Game-Boy-Advance-Emulator von endrift (Vicki Pfau), der von der gesamten Community der Mitwirkenden weiterentwickelt wird. mGBA ist schnell, präzise und sehr sorgfältig gemacht und bietet mit seinem Lua-Skriptsystem genau die Schnittstelle, mit der sich der Emulator mit FFXIV verbinden lässt. Das gesamte Verdienst für die Emulation gebührt den mGBA-Entwicklern: Wir haben lediglich eine Brücke gebaut.",
            "Danke, endrift und alle mGBA-Mitwirkenden, dass ihr der Welt ein so durchdachtes Werkzeug geschenkt habt.",
            "",
            "Rechte und Quellenangaben:",
            "- mGBA © endrift (Vicki Pfau) und die mGBA-Mitwirkenden.",
            "- Lizenz: Mozilla Public License 2.0 (Volltext in mGBA-LICENSE.txt und im mGBA-Ordner).",
            "- Enthaltene Version: 0.10.5, unverändert.",
            "- Offizielle Website: https://mgba.io",
            "- Quellcode: https://github.com/mgba-emu/mgba",
            "Dieses Plugin ist ein unabhängiges Fan-Projekt und steht in keiner Verbindung zu den mGBA-Autoren; es wird von ihnen weder unterstützt noch empfohlen.",
            "",
            "## Weiterer Dank",
            "- goatcorp und die Dalamud-/XIVLauncher-Community, die Plugins überhaupt möglich machen.",
            "- Square Enix für Final Fantasy XIV.",
            "",
            "## Rechtliche Hinweise",
            "- FINAL FANTASY XIV © SQUARE ENIX CO., LTD. Dieses Plugin ist inoffiziell.",
            "- Game Boy Advance ist eine Marke von Nintendo Co., Ltd. Dieses Projekt steht in keiner Beziehung zu Nintendo.",
            "- Dieses Plugin enthält keine Spiele (ROMs). Verwende nur Spiele, die du rechtmäßig besitzt.",
        },
        // ---------------- Français ----------------
        new[]
        {
            "## Eorzeas GBAdvance",
            "Créé par Lirou Chiken (GitHub : yurammaruy).",
            "",
            "## Un immense merci à mGBA",
            "Ce plugin n'existe que grâce à mGBA, l'émulateur Game Boy Advance gratuit et open source créé par endrift (Vicki Pfau) et entretenu par toute la communauté de contributeurs. Rapide, précis et remarquablement soigné, mGBA propose aussi un système de scripts Lua qui permet de relier l'émulateur à FFXIV. Tout le mérite de l'émulation leur revient : nous n'avons fait que construire un pont.",
            "Merci à endrift et à tous les contributeurs de mGBA d'avoir offert au monde un outil aussi soigné.",
            "",
            "Droits et crédits :",
            "- mGBA © endrift (Vicki Pfau) et les contributeurs de mGBA.",
            "- Licence : Mozilla Public License 2.0 (texte complet dans mGBA-LICENSE.txt et dans le dossier mGBA).",
            "- Version incluse : 0.10.5, non modifiée.",
            "- Site officiel : https://mgba.io",
            "- Code source : https://github.com/mgba-emu/mgba",
            "Ce plugin est un projet de fans indépendant ; il n'est ni affilié, ni soutenu, ni approuvé par les auteurs de mGBA.",
            "",
            "## Autres remerciements",
            "- goatcorp et la communauté Dalamud / XIVLauncher, qui rendent les plugins possibles.",
            "- Square Enix, pour Final Fantasy XIV.",
            "",
            "## Mentions légales",
            "- FINAL FANTASY XIV © SQUARE ENIX CO., LTD. Ce plugin n'est pas officiel.",
            "- Game Boy Advance est une marque de Nintendo Co., Ltd. Ce projet n'a aucun lien avec Nintendo.",
            "- Aucun jeu (ROM) n'est fourni avec ce plugin. N'utilisez que des jeux que vous possédez légalement.",
        },
    };

    public static void Draw(ref int lang)
    {
        if (lang < 0 || lang >= Text.Length) lang = 0;
        for (int i = 0; i < Names.Length; i++)
        {
            if (i > 0) ImGui.SameLine();
            if (ImGui.RadioButton(Names[i], lang == i)) lang = i;
        }
        ImGui.Separator();
        foreach (var line in Text[lang])
        {
            if (line.Length == 0) ImGui.Spacing();
            else if (line.StartsWith("## ")) ImGui.TextColored(new Vector4(1f, 0.85f, 0.45f, 1f), line.Substring(3));
            else ImGui.TextWrapped(line);
        }
    }
}
