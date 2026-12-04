<p align="center">
  <img src="../images/banner.gif" width="460" alt="Eorzeas GBAdvance">
</p>

<h1 align="center">Eorzeas GBAdvance</h1>

<p align="center"><img src="../images/icon.png" width="96" alt="icon"></p>

<p align="center"><b>Jouez à Game Boy Advance sur une télé dans Eorzéa — un plugin Dalamud pour Final Fantasy XIV</b></p>

<p align="center">
  <img src="https://img.shields.io/badge/Dalamud-plugin-8A2BE2?style=for-the-badge" alt="Dalamud">
  <img src="https://img.shields.io/badge/FFXIV-Final%20Fantasy%20XIV-1f6feb?style=for-the-badge" alt="FFXIV">
  <img src="https://img.shields.io/badge/mGBA-0.10.5-5b21b6?style=for-the-badge" alt="mGBA">
  <img src="https://img.shields.io/badge/license-MIT-2ea043?style=for-the-badge" alt="MIT">
  <a href="https://github.com/yurammaruy/EorzeasGBAdvance/releases"><img src="https://img.shields.io/github/v/release/yurammaruy/EorzeasGBAdvance?style=for-the-badge&color=f59e0b" alt="release"></a>
</p>

<p align="center"><a href="../README.md">Português</a> · <a href="README.en.md">English</a> · <a href="README.ja.md">日本語</a> · <a href="README.de.md">Deutsch</a> · <b>Français</b></p>

---

> [!IMPORTANT]
> **La télé entre dans le jeu comme un HUD** (une interface dessinée par-dessus l'écran du jeu), **pas comme un objet solide du monde**. Elle n'a pas de collision et le décor ne la cache pas vraiment.

> [!TIP]
> **Recommandation (pas une obligation) :** utilisez le plugin avec votre personnage en **vue à la première personne**. L'immersion est bien meilleure, comme si la télé était vraiment devant vous.

## ✨ Fonctionnalités

| | |
|---|---|
| 📺 **Télé en HUD, 14", 17", 22" ou 55"**<br>Apparaît devant votre personnage à une échelle proportionnelle au jeu. L'arrière est un panneau noir. | ⏸️ **Pause silencieuse avec icône**<br>ÉCHAP met en pause et **coupe le son** de l'émulateur, la télé disparaît et une icône pixel art apparaît dans le coin de l'écran. Déplaçable où vous voulez ; un clic rouvre le jeu en pause. |
| ⌨️ **Mêmes commandes que mGBA**<br>Le mod utilise exactement les touches que vous avez configurées dans l'émulateur (Paramètres > Commandes). Clavier uniquement. | 🔊 **Volume avec + et −**<br>Ne change que le volume de l'émulateur. |
| 💬 **Discutez en jouant**<br>Cliquez sur le chat et écrivez : rien de ce que vous tapez n'est envoyé à l'émulateur. | 🌍 **5 langues**<br>Português (par défaut), English, 日本語, Deutsch et Français — toutes les langues de FFXIV. |
| 📁 **Dossier de ROM dédié**<br>mGBA est inclus et s'installe tout seul. Vous n'avez qu'à déposer vos jeux dans le dossier. | 🫥 **mGBA près de l'horloge**<br>L'émulateur reste caché dans la zone de notification pendant que vous jouez. |
| 🔁 **Alt+Tab change de jeu**<br>Sauvegarde l'état et ouvre le jeu suivant du dossier, sans rouvrir l'émulateur. | ⚙️ **Onglet Paramètres**<br>Changez le dossier racine des ROM, installez le SDK .NET 10 en un clic (facultatif) ou réinstallez tout. |

## 📸 En action

<p align="center">
  <img src="../images/screenshot_tv.jpg" width="640" alt="La télé dans FFXIV (Final Fantasy VI tournant sur mGBA)."><br>
  <sub>La télé dans FFXIV (Final Fantasy VI tournant sur mGBA).</sub>
</p>

## 📦 Installation

1. Dans le jeu, tapez `/xlsettings`, ouvrez l'onglet **Experimental** puis, sous **Custom Plugin Repositories**, collez l'adresse ci-dessous, cliquez sur **+**, cochez la case et cliquez sur **Save and Close** :
   ```
   https://raw.githubusercontent.com/yurammaruy/EorzeasGBAdvance/main/repo.json
   ```
2. Tapez `/xlplugins`, cherchez **Eorzeas GBAdvance** dans *All Plugins* et cliquez sur **Install**.
3. Tapez `/gba`, cliquez sur le bouton du dossier de ROM et copiez-y vos jeux (`.gba`, `.gb`, `.gbc` ou `.zip`).
4. Choisissez le jeu et la taille de l'écran puis cliquez sur **Jouer**. mGBA s'ouvre.
5. **Étape du script (une fois à chaque ouverture de l'émulateur) :** dans mGBA, allez dans *Tools > Scripting*, puis *File > Load script*, collez le chemin (le mod l'a déjà copié : faites simplement Ctrl+V) et validez. L'émulateur se cache près de l'horloge et la télé apparaît dans le jeu.

## 🎮 Commandes

Les commandes du mod sont **les mêmes que celles configurées dans mGBA**. Si vous n'avez rien changé, les valeurs par défaut de mGBA s'appliquent :

| Bouton GBA | Touche par défaut |
|---|---|
| Croix directionnelle | `Flèches` |
| A | `X` |
| B | `Z` |
| L | `A` |
| R | `S` |
| Start | `Entrée` |
| Select | `Retour arrière` |

Pour les modifier, ouvrez mGBA > Paramètres > Commandes (clavier) puis cliquez sur **Actualiser les commandes** dans l'onglet *Jouer* du mod.

Autres raccourcis : **ÉCHAP** met en pause · **Pause/Break** reprend · **+** et **−** changent le volume · **Alt+Tab** change de jeu · commandes `/gba`, `/gba play`, `/gba pause`, `/gba resume`, `/gba stop`.

## ⏸️ Pause silencieuse

<p align="center"><img src="../images/pause_icon.png" width="120" alt="pause icon"></p>

1. Appuyez sur **ÉCHAP** : le jeu est mis en pause **et coupé** (fini le grésillement agaçant) et les commandes reviennent à FFXIV.
2. La télé disparaît et une **icône** apparaît en bas à gauche de l'écran. **Faites-la glisser** où vous voulez. Elle a une légère animation, juste pour vous rappeler que le jeu est en pause.
3. **Un clic** sur l'icône ouvre l'écran du jeu en pause (assombri). Vous pouvez y **Reprendre** ou **Réduire** de nouveau en icône.
4. Pour continuer : **Pause/Break**, le bouton *Reprendre* ou `/gba resume`.

## 💬 Discuter en jouant

Cliquez sur la zone de chat avec la souris et écrivez librement : pendant la saisie, le mod **n'envoie aucune touche à l'émulateur** et ne bloque pas le chat.

## 🌍 Langues

Dans l'onglet **Langue**, choisissez la langue du mod : **Português (par défaut)**, English, 日本語, Deutsch ou Français.

## ⚙️ Paramètres du mod

- **Dossier racine des ROM :** choisissez un autre dossier pour vos jeux.
- **Tout réinstaller :** réinstalle le mGBA fourni et restaure les paramètres de base du mod et de l'émulateur (vos jeux, sauvegardes et états sauvegardés sont conservés).
- **SDK .NET 10 (facultatif) :** en un clic, le mod ouvre l'installateur officiel (via winget) et l'installe au bon endroit. Vous pouvez l'installer **avant** (`winget install --id Microsoft.DotNet.SDK.10 -e`) **ou après**, depuis le mod lui-même — **l'installation par le mod est recommandée**, car elle utilise le bon répertoire.

## ❓ FAQ

<details>
<summary><b>Puis-je jouer avec une manette ?</b></summary>

Non. FFXIV reconnaît toujours une manette branchée et le mod ne peut pas le désactiver ; le mod fonctionne donc **uniquement au clavier**.

</details>

<details>
<summary><b>Ai-je besoin du SDK .NET 10 ?</b></summary>

Pour simplement jouer, en général non (XIVLauncher/Dalamud apportent déjà ce qu'il faut). Mais si vous le souhaitez, vous pouvez l'installer avant ou depuis le mod (onglet *Paramètres*).

</details>

<details>
<summary><b>Pourquoi la télé traverse-t-elle les objets ?</b></summary>

Parce que c'est un **HUD**, pas un objet solide du monde. Utilisez la première personne pour la meilleure expérience.

</details>

<details>
<summary><b>Pourquoi dois-je charger un script dans mGBA ?</b></summary>

C'est le moyen qu'offre mGBA 0.10.5 pour relier l'émulateur au mod. Cela prend 10 secondes, une fois à chaque ouverture. Le mod essaie déjà de charger le script tout seul si votre mGBA le permet (selon l'historique des changements de mGBA, les versions de développement 0.11 et suivantes auront cette option).

</details>

## 💜 Merci, mGBA

Ce plugin n'existe que grâce à **[mGBA](https://mgba.io)**, l'émulateur Game Boy Advance gratuit et open source créé par **endrift (Vicki Pfau)** et entretenu par tous ses contributeurs. Tout le mérite de l'émulation leur revient : nous n'avons fait que construire un pont. Le plugin inclut mGBA 0.10.5 **sans modification**, sous licence MPL 2.0. Code source de mGBA : <https://github.com/mgba-emu/mgba>. Voir [CREDITS.md](../CREDITS.md).

## ⚖️ Mentions

- Projet de fans indépendant. Aucun lien avec Square Enix, Nintendo ou les auteurs de mGBA.
- Aucune ROM n'est fournie. N'utilisez que des jeux que vous possédez légalement.
- Les plugins Dalamud ne sont pas officiellement pris en charge par Square Enix. Utilisation à vos risques.

## 🛠️ Compiler depuis le code source

Installez le SDK .NET 10 et lancez `dotnet build -c Release` dans le dossier `EorzeasGBAdvance`. GitHub Actions compile et publie aussi automatiquement chaque version.

## 📜 Licence et auteur

Code du plugin sous licence MIT (voir [LICENSE](../LICENSE)). mGBA conserve sa propre licence MPL 2.0. Réalisé par **Lirou Chiken** ([@yurammaruy](https://github.com/yurammaruy)).
