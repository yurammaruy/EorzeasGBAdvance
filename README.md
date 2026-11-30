<p align="center">
  <img src="images/banner.gif" width="460" alt="Eorzeas GBAdvance">
</p>

<h1 align="center">Eorzeas GBAdvance</h1>

<p align="center"><img src="images/icon.png" width="96" alt="icon"></p>

<p align="center"><b>Jogue Game Boy Advance numa TV dentro de Eorzea. Plugin do Dalamud para Final Fantasy XIV.</b></p>

<p align="center"><b>Português</b> · <a href="docs/README.en.md">English</a> · <a href="docs/README.ja.md">日本語</a> · <a href="docs/README.de.md">Deutsch</a> · <a href="docs/README.fr.md">Français</a></p>

## Recursos

- TV 3D no mundo do jogo, na frente do personagem: **14, 17, 22 ou 55 polegadas**.
- Personagem travado enquanto você joga. **ESC pausa** e devolve os controles (a TV fica escurecida).
- **Pasta de ROMs própria** e o mGBA já vem dentro do plugin: ele é instalado sozinho na primeira vez.
- **Alt+Tab troca de jogo**; o estado é salvo ao pausar, trocar e fechar.
- Volume com as teclas **+** e **-** (muda só o volume do emulador).
- Teclado e **controle Xbox** (XInput).
- Emote `/tomescroll` automático enquanto joga (opcional).
- O mGBA fica **escondido na bandeja do sistema**, perto do relógio.
- Agradecimento e créditos ao mGBA em português, inglês, japonês, alemão e francês.

## Instalação

1. No jogo, digite `/xlsettings`, vá em **Experimental** e, em **Custom Plugin Repositories**, cole o endereço abaixo, clique em **+** e depois em **Save and Close**:
   ```
   https://github.com/yurammaruy/EorzeasGBAdvance/releases/latest/download/repo.json
   ```
2. Digite `/xlplugins`, procure **Eorzeas GBAdvance** em *All Plugins* e clique em **Install**.
3. Digite `/gba`, clique em **Abrir pasta de ROMs** e copie seus jogos (`.gba`, `.gb`, `.gbc` ou `.zip`) para lá.
4. Escolha o jogo na janela e clique em **Jogar**. O mGBA abre.
5. **Passo do script (uma vez a cada vez que o emulador abre):** no mGBA, vá em *Ferramentas (Tools) > Scripting*, depois em *Arquivo (File) > Carregar script*, cole o caminho (o plugin já o copiou para você, é só apertar Ctrl+V) e confirme. O emulador se esconde na bandeja e a TV aparece no jogo.

## Controles

| Ação | Teclado | Controle |
|---|---|---|
| Direcional | Setas | Direcional / analógico |
| A / B | X / Z | B,Y / A,X |
| L / R | Q / E | LB,LT / RB,RT |
| Start / Select | Enter / Backspace | Start / Voltar |
| Pausar | ESC | Voltar + Start |
| Retomar | Pause/Break | Voltar + Start |
| Volume | + / - | — |
| Próximo jogo | Alt+Tab | — |

Comandos: `/gba` (janela), `/gba play`, `/gba pause`, `/gba resume`, `/gba stop` (salva e fecha).

## Agradecimento ao mGBA

Este plugin só existe graças ao **[mGBA](https://mgba.io)**, o emulador de Game Boy Advance gratuito e de código aberto criado por **endrift (Vicki Pfau)** e mantido por todos os colaboradores do projeto. Todo o mérito pela emulação é deles: nós apenas construímos uma ponte. O plugin inclui o mGBA 0.10.5 **sem modificações**, sob a licença MPL 2.0. Código-fonte do mGBA: <https://github.com/mgba-emu/mgba>. Veja [CREDITS.md](CREDITS.md).

## Avisos

- Projeto independente de fãs. Não é afiliado à Square Enix, à Nintendo nem aos autores do mGBA.
- Nenhuma ROM acompanha o plugin. Use apenas jogos que você possui legalmente.
- Plugins do Dalamud não são oficialmente apoiados pela Square Enix. Use por sua conta e risco.

## Compilar do código-fonte

Instale o .NET 10 SDK e rode `dotnet build -c Release` dentro da pasta `EorzeasGBAdvance`.

## Licença e autor

Código do plugin sob a licença MIT (veja [LICENSE](LICENSE)). O mGBA mantém a licença MPL 2.0 dele. Feito por **Lirou Chiken** ([@yurammaruy](https://github.com/yurammaruy)).
