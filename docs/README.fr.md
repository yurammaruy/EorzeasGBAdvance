<p align="center">
  <img src="../images/banner.gif" width="460" alt="Eorzeas GBAdvance">
</p>

<h1 align="center">Eorzeas GBAdvance</h1>

<p align="center"><img src="../images/icon.png" width="96" alt="icon"></p>

<p align="center"><b>Jouez à Game Boy Advance sur une télé dans Eorzéa. Un plugin Dalamud pour Final Fantasy XIV.</b></p>

<p align="center"><a href="../README.md">Português</a> · <a href="README.en.md">English</a> · <a href="README.ja.md">日本語</a> · <a href="README.de.md">Deutsch</a> · <b>Français</b></p>

## Fonctionnalités

- Une télé 3D dans le monde du jeu, devant votre personnage : **14, 17, 22 ou 55 pouces**.
- Votre personnage est bloqué pendant que vous jouez. **ÉCHAP met en pause** et rend les commandes (la télé s'assombrit).
- **Dossier de ROM dédié**, et mGBA est inclus : il s'installe tout seul la première fois.
- **Alt+Tab change de jeu** ; l'état est sauvegardé à la pause, au changement et à la fermeture.
- Volume avec les touches **+** et **-** (seul le volume de l'émulateur change).
- Clavier et **manette Xbox** (XInput).
- Emote `/tomescroll` automatique pendant le jeu (facultatif).
- mGBA reste **caché dans la zone de notification**, à côté de l'horloge.
- Remerciements et crédits à mGBA en portugais, anglais, japonais, allemand et français.

## Installation

1. Dans le jeu, tapez `/xlsettings`, ouvrez **Experimental** puis, sous **Custom Plugin Repositories**, collez l'adresse ci-dessous, cliquez sur **+**, puis sur **Save and Close** :
   ```
   https://github.com/yurammaruy/EorzeasGBAdvance/releases/latest/download/repo.json
   ```
2. Tapez `/xlplugins`, cherchez **Eorzeas GBAdvance** dans *All Plugins* et cliquez sur **Install**.
3. Tapez `/gba`, cliquez sur le bouton du dossier de ROM (**Abrir pasta de ROMs**) et copiez-y vos jeux (`.gba`, `.gb`, `.gbc` ou `.zip`).
4. Choisissez un jeu dans la fenêtre et cliquez sur **Jogar** (Jouer). mGBA s'ouvre.
5. **Étape du script (une fois à chaque ouverture de l'émulateur) :** dans mGBA, allez dans *Tools > Scripting*, puis *File > Load script*, collez le chemin (le plugin l'a déjà copié, faites simplement Ctrl+V) et validez. L'émulateur se cache dans la zone de notification et la télé apparaît dans le jeu.

## Commandes

| Action | Clavier | Manette |
|---|---|---|
| Croix directionnelle | Flèches | Croix / joystick gauche |
| A / B | X / Z | B,Y / A,X |
| L / R | Q / E | LB,LT / RB,RT |
| Start / Select | Entrée / Retour arrière | Start / Back |
| Pause | ÉCHAP | Back + Start |
| Reprendre | Pause/Break | Back + Start |
| Volume | + / - | — |
| Jeu suivant | Alt+Tab | — |

Commandes : `/gba` (fenêtre), `/gba play`, `/gba pause`, `/gba resume`, `/gba stop` (sauvegarde et ferme).

## Merci, mGBA

Ce plugin n'existe que grâce à **[mGBA](https://mgba.io)**, l'émulateur Game Boy Advance gratuit et open source créé par **endrift (Vicki Pfau)** et entretenu par tous ses contributeurs. Tout le mérite de l'émulation leur revient : nous n'avons fait que construire un pont. Le plugin inclut mGBA 0.10.5 **sans modification**, sous licence MPL 2.0. Code source de mGBA : <https://github.com/mgba-emu/mgba>. Voir [CREDITS.md](../CREDITS.md).

## Mentions

- Projet de fans indépendant. Aucun lien avec Square Enix, Nintendo ou les auteurs de mGBA.
- Aucune ROM n'est fournie. N'utilisez que des jeux que vous possédez légalement.
- Les plugins Dalamud ne sont pas officiellement pris en charge par Square Enix. Utilisation à vos risques.

## Compiler depuis le code source

Installez le SDK .NET 10 et lancez `dotnet build -c Release` dans le dossier `EorzeasGBAdvance`.

## Licence et auteur

Code du plugin sous licence MIT (voir [LICENSE](../LICENSE)). mGBA conserve sa propre licence MPL 2.0. Réalisé par **Lirou Chiken** ([@yurammaruy](https://github.com/yurammaruy)).
