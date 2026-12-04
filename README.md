<p align="center">
  <img src="images/banner.gif" width="460" alt="Eorzeas GBAdvance">
</p>

<h1 align="center">Eorzeas GBAdvance</h1>

<p align="center"><img src="images/icon.png" width="96" alt="icon"></p>

<p align="center"><b>Jogue Game Boy Advance numa TV dentro de Eorzea — plugin do Dalamud para Final Fantasy XIV</b></p>

<p align="center">
  <img src="https://img.shields.io/badge/Dalamud-plugin-8A2BE2?style=for-the-badge" alt="Dalamud">
  <img src="https://img.shields.io/badge/FFXIV-Final%20Fantasy%20XIV-1f6feb?style=for-the-badge" alt="FFXIV">
  <img src="https://img.shields.io/badge/mGBA-0.10.5-5b21b6?style=for-the-badge" alt="mGBA">
  <img src="https://img.shields.io/badge/license-MIT-2ea043?style=for-the-badge" alt="MIT">
  <a href="https://github.com/yurammaruy/EorzeasGBAdvance/releases"><img src="https://img.shields.io/github/v/release/yurammaruy/EorzeasGBAdvance?style=for-the-badge&color=f59e0b" alt="release"></a>
</p>

<p align="center"><b>Português</b> · <a href="docs/README.en.md">English</a> · <a href="docs/README.ja.md">日本語</a> · <a href="docs/README.de.md">Deutsch</a> · <a href="docs/README.fr.md">Français</a></p>

---

> [!IMPORTANT]
> **A TV entra no jogo como uma HUD** (uma interface desenhada por cima da tela do jogo), **não como um objeto sólido do mundo**. Ela não tem colisão e o cenário não a esconde de verdade.

> [!TIP]
> **Recomendação (não obrigação):** use o plugin com o personagem em **visão de primeira pessoa**. A experiência fica mais imersiva, como se a TV estivesse mesmo na sua frente.

## ✨ Recursos

| | |
|---|---|
| 📺 **TV em HUD, 14", 17", 22" ou 55"**<br>Aparece na frente do personagem em escala proporcional ao jogo. A parte de trás é um painel preto. | ⏸️ **Pausa silenciosa com ícone**<br>ESC pausa e **muta** o emulador, a TV some e um ícone pixel art aparece no canto da tela. Arraste para onde quiser; um clique reabre o jogo pausado. |
| ⌨️ **Controles iguais aos do mGBA**<br>O mod usa os mesmos comandos que você configurou no emulador (Configurações > Controles). Só teclado. | 🔊 **Volume com + e −**<br>Muda só o volume do emulador, sem mexer no resto do computador. |
| 💬 **Converse enquanto joga**<br>Clique no chat e digite: nada do que você escreve vai para o emulador. | 🌍 **5 idiomas**<br>Português (padrão), English, 日本語, Deutsch e Français — todos os idiomas do FFXIV. |
| 📁 **Pasta de ROMs própria**<br>O mGBA já vem dentro do plugin e é instalado sozinho. Você só coloca os seus jogos na pasta. | 🫥 **mGBA perto do relógio**<br>O emulador fica escondido na bandeja do sistema enquanto você joga. |
| 🔁 **Alt+Tab troca de jogo**<br>Salva o estado e abre o próximo jogo da pasta, sem reabrir o emulador. | ⚙️ **Aba de configurações**<br>Troque a pasta raiz das ROMs, instale o .NET 10 SDK com um clique (opcional) ou reinstale tudo. |

## 📸 Veja em ação

<p align="center">
  <img src="images/screenshot_tv.jpg" width="640" alt="A TV dentro do FFXIV (Final Fantasy VI rodando no mGBA)."><br>
  <sub>A TV dentro do FFXIV (Final Fantasy VI rodando no mGBA).</sub>
</p>

## 📦 Instalação

1. No jogo, digite `/xlsettings`, abra a aba **Experimental** e, em **Custom Plugin Repositories**, cole o endereço abaixo, clique em **+**, marque a caixinha e clique em **Save and Close**:
   ```
   https://raw.githubusercontent.com/yurammaruy/EorzeasGBAdvance/main/repo.json
   ```
2. Digite `/xlplugins`, procure **Eorzeas GBAdvance** em *All Plugins* e clique em **Install**.
3. Digite `/gba`, clique em **Abrir pasta de ROMs** e copie seus jogos (`.gba`, `.gb`, `.gbc` ou `.zip`) para lá.
4. Escolha o jogo, o tamanho da tela e clique em **Jogar**. O mGBA abre.
5. **Passo do script (uma vez cada vez que o emulador abre):** no mGBA, vá em *Ferramentas (Tools) > Scripting*, depois em *Arquivo (File) > Carregar script*, cole o caminho (o mod já o copiou: é só apertar Ctrl+V) e confirme. O emulador se esconde perto do relógio e a TV aparece no jogo.

## 🎮 Controles

Os controles do mod são **os mesmos configurados no mGBA**. Se você ainda não mudou nada, valem os padrões do mGBA:

| Botão do GBA | Tecla padrão |
|---|---|
| Direcional | `Setas` |
| A | `X` |
| B | `Z` |
| L | `A` |
| R | `S` |
| Start | `Enter` |
| Select | `Backspace` |

Para mudar, abra o mGBA > Configurações > Controles (teclado) e depois clique em **Atualizar controles** na aba *Jogar* do mod.

Outros atalhos: **ESC** pausa · **Pause/Break** retoma · **+** e **−** mudam o volume · **Alt+Tab** troca de jogo · comandos `/gba`, `/gba play`, `/gba pause`, `/gba resume`, `/gba stop`.

## ⏸️ Pausa silenciosa

<p align="center"><img src="images/pause_icon.png" width="120" alt="pause icon"></p>

1. Aperte **ESC**: o jogo é pausado **e mutado** (sem aquele chiado de estática) e os controles voltam para o FFXIV.
2. A TV some e aparece um **ícone** no canto inferior esquerdo da tela. **Arraste** para onde quiser. Ele tem uma animação leve, só para lembrar que você deixou o jogo pausado.
3. **Um clique** no ícone abre a tela do jogo pausada (escurecida). Lá você pode **Retomar** ou **Minimizar** de volta para o ícone.
4. Para continuar jogando: **Pause/Break**, o botão *Retomar* ou `/gba resume`.

## 💬 Conversando enquanto joga

Clique na caixa de chat com o mouse e escreva à vontade: enquanto você digita, o mod **não envia nenhuma tecla ao emulador** e não bloqueia o chat.

## 🌍 Idiomas

Na aba **Idioma** você escolhe o idioma do mod: **Português (padrão)**, English, 日本語, Deutsch ou Français.

## ⚙️ Configurações do mod

- **Pasta raiz das ROMs:** escolha outra pasta para os seus jogos.
- **Reinstalar tudo:** reinstala o mGBA incluído e restaura as configurações básicas do mod e do emulador (seus jogos, saves e estados salvos são mantidos).
- **.NET 10 SDK (opcional):** com um clique, o mod abre o instalador oficial (via winget) e instala no lugar correto. Você pode instalar **antes** (`winget install --id Microsoft.DotNet.SDK.10 -e`) **ou depois**, pelo próprio mod — **recomendado instalar pelo mod**, que já usa o diretório correto.

## ❓ Perguntas frequentes

<details>
<summary><b>Posso jogar com controle (joystick)?</b></summary>

Não. O FFXIV sempre reconhece um controle conectado e o mod não consegue desligar isso, então o mod funciona **somente com o teclado**.

</details>

<details>
<summary><b>Preciso do .NET 10 SDK?</b></summary>

Para jogar normalmente, em geral não (o XIVLauncher/Dalamud já traz o que o plugin precisa). Mas, se quiser, você pode instalá-lo antes ou pelo mod (aba *Configurações*).

</details>

<details>
<summary><b>Por que a TV atravessa objetos?</b></summary>

Porque ela é uma **HUD**, não um objeto sólido do mundo. Use em primeira pessoa para a melhor experiência.

</details>

<details>
<summary><b>Por que preciso carregar um script no mGBA?</b></summary>

É o jeito que o mGBA 0.10.5 oferece para ligar o emulador ao mod. São 10 segundos, uma vez a cada abertura. O mod já tenta carregar o script sozinho se o mGBA aceitar isso (o histórico de mudanças do mGBA indica que as versões de desenvolvimento 0.11 em diante terão essa opção).

</details>

## 💜 Agradecimento ao mGBA

Este plugin só existe graças ao **[mGBA](https://mgba.io)**, o emulador de Game Boy Advance gratuito e de código aberto criado por **endrift (Vicki Pfau)** e mantido por todos os colaboradores do projeto. Todo o mérito pela emulação é deles: nós apenas construímos uma ponte. O plugin inclui o mGBA 0.10.5 **sem modificações**, sob a licença MPL 2.0. Código-fonte do mGBA: <https://github.com/mgba-emu/mgba>. Veja [CREDITS.md](CREDITS.md).

## ⚖️ Avisos

- Projeto independente de fãs. Não é afiliado à Square Enix, à Nintendo nem aos autores do mGBA.
- Nenhuma ROM acompanha o plugin. Use apenas jogos que você possui legalmente.
- Plugins do Dalamud não são oficialmente apoiados pela Square Enix. Use por sua conta e risco.

## 🛠️ Compilar do código-fonte

Instale o .NET 10 SDK e rode `dotnet build -c Release` dentro da pasta `EorzeasGBAdvance`. O GitHub Actions também compila e publica sozinho a cada versão.

## 📜 Licença e autor

Código do plugin sob a licença MIT (veja [LICENSE](LICENSE)). O mGBA mantém a licença MPL 2.0 dele. Feito por **Lirou Chiken** ([@yurammaruy](https://github.com/yurammaruy)).
