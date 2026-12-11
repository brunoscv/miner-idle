# Marco 10b — Abertura e carregamento

> Plano de 2026-12-06, **aguardando o Bruno** (P1…P8). É a **frente 3** da D-425 (a apresentação: as coisas fora do
> gameplay que fazem um jogo ser bonito), parte do M10 e do M12 do [Roadmap](Roadmap.md). Anda junto com a frente 1 (os
> testes do v8.4) e a frente 2 ([M10a — Som e música](Marco%2010a%20-%20Som%20e%20musica.md)).

## Objetivo

**Abrir o jogo já é bonito.** No lugar da imagem parada de hoje: a logo do estúdio, depois a tela de título com a arte
do jogo e uma **barra de carregamento** que anda de verdade, com dicas embaixo (no estilo do Clash of Clans), e o jogo
entra sem esperar à toa. Junto, uma **passada de usabilidade**: o que os testes da frente 1 mostrarem que confunde ou
incomoda.

**Para você:** abrir o app no celular e ver a logo do estúdio, a tela de título com a barra enchendo e uma dica, e cair
na mina; abrir de novo depois de horas e ver a barra passar por "Contando o que o estagiário minerou…" antes do COLETAR.

## Como é hoje

- **O splash do Unity está desligado** (`ProjectSetup.EnsureSplash`: `PlayerSettings.SplashScreen.show = false`). Desde
  o Unity 6, a licença Personal pode tirar o "Made with Unity" (conferir de novo na publicação, M13).
- **A cena `Bootstrap`** mostra uma imagem só (`Art/Splash/Splash.jpg`) por pelo menos 2 s enquanto a cena `Game` carrega
  por trás, e some num esmaecer de 0,3 s (`GameBootstrap`). Não diz nada, não anda e não tem a ver com a arte de agora.
- **O save e o offline** só são lidos **depois** que a cena `Game` entra (`GameBootstrap.HandOverSave`): a conta do
  offline acontece já com o jogo na tela.
- **O Android 12 ou mais novo** mostra, antes de tudo, o ícone do app sobre uma cor de fundo (é do sistema). Hoje essa
  cor e o ícone não combinam com o que vem depois (conferir na E1).

## O que muda

| Peça | Hoje | No 10b |
|---|---|---|
| **Começo no Android** | ícone padrão, fundo do sistema | o ícone do jogo e a cor de fundo da logo do estúdio, para emendar sem piscar |
| **Logo do estúdio** | não existe | ~1,5 s, com esmaecer (P1, P2) |
| **Tela de título** | `Splash.jpg` parada por 2 s | a arte do jogo com o nome "Miners Idle", a **barra de carregamento** com moldura de madeira (os tiles do Apellon), o passo de agora escrito em cima ("Abrindo a mina…", "Lendo o save…", "Contando o que o estagiário minerou…"), **uma dica** embaixo e a **versão** no canto |
| **Carregamento** | a cena `Game` carrega por trás; save e offline depois | a barra acompanha os passos **reais**: carregar a cena, ler o save, calcular o offline, preparar a mina. A tela de título só sai quando o jogo está pronto para jogar |
| **Ícone do app** | o padrão | o ícone desenhado, adaptativo do Android (P8) |
| **Usabilidade** | — | a lista que sair dos testes da frente 1 e uma conferência de toque, leitura e tela cortada (P7) |

## Perguntas para o Bruno

| # | Pergunta | Recomendação |
|---|---|---|
| **P1** | **O estúdio já tem nome e logo?** | Se tem, me mande o arquivo (PNG grande ou SVG). Se não, a E1 entra com o **nome escrito** na fonte do jogo (Pixelify Sans) sobre fundo escuro, e a logo de verdade troca depois só no arquivo. |
| **P2** | **Quem desenha a tela de título e a logo?** | O **Apellon**, no estilo do mockup (fantasia, mina de madeira, pixel art), em 270×480 (D-14), com o nome do jogo à parte para a barra e a dica caberem embaixo. Até chegar, eu monto uma provisória com a arte que já temos (o corredor, o anão, os cristais) para a E0. |
| **P3** | **A logo do Unity:** precisa aparecer? | **Não.** No Unity 6 a licença Personal permite tirar; fica desligada como hoje. Na publicação (M13), conferir a licença de novo e anotar. |
| **P4** | **A barra:** de verdade ou de enfeite? | **De verdade:** cada passo empurra a barra (a cena até 70%, o save, o offline, a mina). Cada tela tem um **tempo mínimo** (logo 1,5 s; título ~1 s) para nada piscar, mas **sem espera inventada**: no celular, do toque no ícone até a mina, a meta é **menos de 4 s**. |
| **P5** | **"Toque para começar"** na tela de título? | **Não.** Jogo idle entra direto: a barra enche e a mina aparece (ou o COLETAR, se houve offline). Um toque a mais em toda abertura cansa. |
| **P6** | **As dicas embaixo da barra.** | **Sim**, uma por abertura, sorteada, em dados (pt-BR, nada no código): 12 a 15 dicas curtas sobre o que o jogador talvez não saiba ("Toque na barra do andar para ver os marcos", "O estagiário trabalha com o jogo fechado"…). Eu escrevo a primeira lista, você corta e muda. |
| **P7** | **A usabilidade:** o que entra? | A **lista dos seus testes** (frente 1) no que for de usabilidade, mais uma conferência minha: alvos de toque de pelo menos 48 dp (a regra do Android), textos legíveis no G75, todo botão com resposta ao toque (cor e som, do M10a), o Voltar em toda tela (já feito) e nada escondido pelo recorte da câmera do celular. O que eu achar vira lista para você aprovar antes de mudar. |
| **P8** | **O ícone do app** entra aqui? | **Sim**: é o primeiro desenho que o jogador vê, e o Android 12+ usa ele no começo da abertura. Desenho do Apellon (o anão ou um cristal, fundo próprio), no formato adaptativo (frente e fundo separados). Até chegar, o ícone de hoje. |

## Etapas

### E0 — Mockups

A logo do estúdio, a tela de título com a barra no meio do caminho, a dica e a versão, sobre a arte provisória; em
270×480, como no celular. Duas opções de lugar para a barra (embaixo ou no meio). Só segue com o mockup aprovado.

### E1 — A logo do estúdio e o começo no Android

- A cor de fundo do começo do Android igual à da logo; a cena `Bootstrap` com a logo do estúdio (P1), o esmaecer e o
  tempo mínimo.
- A `Splash.jpg` sai; o splash do Unity continua desligado (P3).

### E2 — A tela de título e a barra

- A tela de título com a arte (provisória até a do Apellon), a barra com moldura, o passo escrito, a dica (P6) e a versão.
- O carregamento em passos reais (P4): a cena `Game` carrega por trás; o save e o offline passam a acontecer **antes** da
  tela de título sair, com a tela de título viva durante a troca de cena (ela só sai quando o jogo diz "pronto").
- Os textos dos passos e as dicas em dados.
- DBG: "Abertura lenta" (segura cada passo 2 s, para ver a barra andando no Editor, onde tudo carrega rápido demais).

### E3 — O ícone do app

Quando o desenho chegar (P8): o ícone adaptativo no setup do projeto (frente, fundo e as versões antigas).

### E4 — Usabilidade

A conferência da P7 e a lista dos testes, item por item, cada um aprovado antes.

### E5 — Documentos

README, Direção de Arte e Assets (a abertura e o ícone), `CREDITS.md` se entrar arte de fora, Roadmap e este plano.

## Como testar (Bruno) — ao fim de cada etapa

**E1 e E2**
1. `Tools → Miners Idle → Projeto → Aplicar configuração do projeto` (sem `error CS`).
2. Abrir a cena **`Assets/_Project/Scenes/Bootstrap.unity`** (a abertura só existe começando por ela; a `Game` direto
   pula tudo) e dar Play.
3. Ver a logo do estúdio, a tela de título com a barra, o passo escrito e a dica, e cair na mina.
4. Com `DBG → Abertura lenta` ligado, dar Play de novo e acompanhar cada passo da barra.
5. No celular: `Tools → Miners Idle → Build → Rodar no celular (Android)`. Abrir pelo ícone, medir com o relógio do
   toque até a mina (meta: menos de 4 s), e abrir de novo depois de fechar por alguns minutos para ver o passo do offline.

**E3**
1. APK no celular; ver o ícone na tela inicial do Android e no começo da abertura.

**E4**
1. A lista de usabilidade aprovada, cada item com o seu "como ver" no celular.

## Critério de pronto

- Logo do estúdio, tela de título com barra de verdade, dica e versão; sem a `Splash.jpg` e sem o splash do Unity.
- Do toque no ícone até a mina em menos de 4 s no Moto G75, sem tela preta nem piscada entre as partes.
- O save e o offline calculados durante a barra; o COLETAR aparece logo que a mina entra.
- Textos e dicas em dados (pt-BR).
- Ícone adaptativo (quando a arte chegar).
- A lista de usabilidade aprovada e feita.
- Testes: PlayMode da abertura (os passos em ordem, a tela de título só sai com o jogo pronto, a cena `Game` direto
  continua funcionando sem abertura); os testes de save e offline seguem passando com a leitura mais cedo.
- Aprovado pelo Bruno.

## Riscos

- **Mexer na ordem do carregamento** (save e offline antes da tela sair) é a parte delicada: o save não pode ser lido
  duas vezes nem o offline contado duas vezes. A E2 mantém a mesma entrega de hoje (`HandOverSave`), só espera ela
  terminar antes de esmaecer a tela.
- **Abertura longa demais** cansa a cada vez: por isso a meta de 4 s e nenhuma espera inventada (P4, P5).
- **Arte que não chega:** tudo entra com provisória e troca só no arquivo.

## Fora deste marco

- Versão automática pelo git (é a E1 do M15, [Plano - Builds de teste](Plano%20-%20Builds%20de%20teste.md); aqui a tela
  mostra a versão que o projeto tiver).
- Tela de créditos completa (entra com o M10a se houver áudio CC-BY, ou no M12).
- Tutorial e textos novos de ensino (as dicas não substituem um tutorial; ele fica para o M12, se fizer falta nos testes).
- Os screenshots e a arte da loja do Google Play (M13).

## Esforço

| Etapa | Horas |
|---|---|
| E0 | 2–3 |
| E1 | 2–3 |
| E2 | 5–7 |
| E3 | 1–2 (com a arte pronta) |
| E4 | depende da lista |
| E5 | 1 |

## Estado

| Etapa | Estado | Data |
|---|---|---|
| Plano | 🔶 P1 (D-434), P4–P6 (D-436…D-438) e E0 (D-439) respondidas; P8 (D-441); faltam P2, P3, P7 | 2026-12-11 |
| E0 | ➖ dispensada (D-439): montada direto no jogo, vista no DBG → "Abertura" | 2026-12-11 |
| E1 | 🔶 feita, falta o teste no celular: a logo do estúdio no preto, a tela 2 (D-434); o começo do Android já é preto e sem ícone (o tema do Unity 6: fundo preto, ícone transparente), a câmera da Bootstrap preta e o primeiro quadro só preto (a logo entra no esmaecer) | 2026-12-11 |
| E2 | 🔶 feita, falta o teste do Bruno: a barra de verdade (D-436) embaixo (D-438), com o passo, a dica sorteada e a versão (D-437); textos em `Data/OpeningTexts`; a abertura atravessa a troca de cena e o save e o offline acontecem antes dela sair. DBG → "Abertura" mostra a barra andando pelos 4 passos. Depois (D-442): com tudo carregado, a barra espera 5 s em 95% para a dica e a arte serem vistas | 2026-12-11 |
| Arte | as 3 telas de início trocadas pelas versões com as cores novas do anão do Apellon (`ArtSource/logo/inicio1…3-novo-anao`, mesmos arquivos `title_1…3`, mesmo tamanho) | 2026-12-11 |
| Ícone | as 3 opções do ícone refeitas com as artes novas (`ArtSource/logo/icone1…3-novo-anao`): `app_icon_N.png` e `app_icon_N_android.png` (80 dp, D-444) por `tools/art/app_icon.py`; continua a 2 de fábrica (D-441) | 2026-12-11 |
| E3 | 🔶 feita, falta ver no celular: o ícone 2 (D-441), adaptativo, em `Art/AppIcon` (os 3 convertidos para PNG) | 2026-12-11 |
| E4 | — | — |
| E5 | — | — |
