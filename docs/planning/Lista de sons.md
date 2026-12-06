# Lista de sons

> Pedido do Bruno em 2026-12-06: trocar os bipes provisórios (`SfxSynth`, M5 E4) por **áudio de verdade**, de bancos
> gratuitos com licença conferida, no clima do jogo (fantasia medieval, 8 bits). Esta lista diz **o que baixar**: cada
> som que o jogo toca, quando toca, como deve soar e onde procurar. As licenças foram conferidas na página de cada
> pacote em 2026-12-06; confira de novo na hora de baixar.

## Regras das licenças

- **Pode:** CC0 (sem crédito), CC-BY (com crédito no `CREDITS.md` e na tela de créditos) e a Pixabay License (sem
  crédito; não pode distribuir o arquivo sozinho).
- **Não pode:** nada com **NC** (não comercial), nada **GPL**, nada feito por IA (o pedido é áudio de verdade: olhar a
  ficha do arquivo no Pixabay e no itch.io).
- Para cada arquivo: anotar o **link, o autor, a licença e a data** do download.
- O repositório é público (D-65): CC0 e CC-BY vão para `Assets/_Vendor/Audio/<pacote>/`, no git. O que proíbe
  redistribuir (a Pixabay License, alguns packs do itch.io) vai para `Assets/_Vendor/AssetStore/Audio/`, fora do git.

## Como baixar (o caminho curto)

Quase tudo sai de **6 downloads**. Baixe os zips inteiros e solte em `ArtSource/Audio/<nome do pacote>/` (fora de
`Assets/`). Depois me diga qual arquivo você escolheu para cada linha das tabelas abaixo (pelo nome do arquivo), e eu
importo, ligo no jogo e registro no `CREDITS.md`.

| # | Pacote | Licença | O que tem para nós |
|---|---|---|---|
| A | [512 Sound Effects (8-bit style)](https://opengameart.org/content/512-sound-effects-8-bit-style), de Juhani Junkala | CC0 | 512 efeitos 8 bits (moedas, explosões, golpes, menus, jingles). A base de quase tudo |
| B | [Interface Sounds](https://kenney.nl/assets/interface-sounds), do Kenney | CC0 | 100 cliques, abrir/fechar, confirmar, erro |
| C | [Impact Sounds](https://kenney.nl/assets/impact-sounds), do Kenney | CC0 | Impactos reais: mineração, vidro, metal, pedra |
| D | [RPG Audio](https://kenney.nl/assets/rpg-audio), do Kenney | CC0 | 50 sons de RPG: moedas, bolsa, porta, metal |
| E | [Music Jingles](https://kenney.nl/assets/music-jingles), do Kenney | CC0 | Jingles curtos 8 bits: vitória, marco, fanfarra |
| F | Músicas do RandomMind no OpenGameArt (ver a tabela das músicas) | CC0 | Chiptune medieval com versão em loop |

## Efeitos

**Prioridade:** 1 = já toca hoje (com bipe) e troca primeiro; 2 = som novo que dá vida; 3 = se sobrar tempo.

| # | Som | Quando toca | Como deve soar | Onde procurar | Prioridade |
|---|---|---|---|---|---|
| 1 | **Golpe** | Cada golpe do anão no cristal (até 10 por segundo com a Velocidade no máximo) | Curtíssimo (menos de 0,15 s), seco, "tic" de picareta em pedra. Não pode cansar o ouvido | C (os `impactMining`), A; o jogo já varia a altura a cada golpe | 1 |
| 2 | **Crítico** | Golpe crítico, por cima do golpe | Um "ting" agudo e brilhante, curto | A, C | 1 |
| 3 | **Quebra do cristal** | Um cristal comum quebra | Vidro/cristal se partindo, curto e satisfatório | C (os `impactGlass`), A | 1 |
| 4 | **Compra** | Uma melhoria comprada na loja | Moeda ("cling"), curto | D (moedas), A | 1 |
| 5 | **Marco / raro** | O raro quebra (abre a janela das cartas) e o anúncio dá o bônus | Jingle curto de "algo especial" (1 a 2 s) | E, A | 1 |
| 6 | **Descida de andar** | O anão desce para o próximo andar (a transição) | Um "vum" caindo, grave | A | 1 |
| 7 | **Explosão da bomba** | A bomba explode nos cristais | "Bum" 8 bits com estrondo de terra | A | 1 |
| 8 | **Quebra do tier 2 e 3** | Um cristal tier 2 ou 3 quebra | O som 3 maior e mais cheio; no tier 3, com um brilho mágico por cima | C, A | 2 |
| 9 | **Lançar a bomba** | O jogador desliza ou toca para lançar | Assobio curto ou pavio aceso | A | 2 |
| 10 | **Bomba pronta** | A bomba termina de carregar | "Plim" discreto | A, B | 2 |
| 11 | **Parede da descida quebrando** | A parede cai para o anão descer | Pedra grande desabando, mais pesado que o cristal | C, A | 2 |
| 12 | **Toque em botão** | Botões e abas (loja, ajustes, voltar) | Clique de madeira ou "blip" 8 bits, bem baixinho | B, A | 2 |
| 13 | **Abrir e fechar janela** | Loja, ajustes, marcos, cartas | Um "fuup" curto de abrir e outro de fechar | B | 2 |
| 14 | **Carta escolhida** | O jogador escolhe uma carta do raro | Confirmação brilhante | B, E | 2 |
| 15 | **Marco liberado** | A placa "Liberou: …" na primeira chegada a um marco | Fanfarra curta (2 a 3 s), a mais especial do jogo | E | 2 |
| 16 | **Coletar a volta** | O COLETAR do offline | Cascata de moedas | D, A | 2 |
| 17 | **Descansar** | O anão vai descansar (a tela do descanso) | Jingle calmo de fim de dia | E, A | 2 |
| 18 | **Sem saldo / trancado** | Tocar numa compra que não dá ou num item trancado | "Bonk" curto e suave, sem irritar | B, A | 3 |
| 19 | **Compra automática** | Cada compra da compra automática (uma a cada 0,5 s) | O som 4 mais baixo e mais curto; pode ser o mesmo arquivo | o mesmo do 4 | 3 |
| 20 | **Lasca voando** | A lasca voa até o contador (até 4 por segundo) | Quase nada: um "tink" bem baixo. Se incomodar, fica sem som | A | 3 |

## Músicas

Duas faixas bastam para começar: uma para a mina (o jogo quase todo) e uma para o descanso. As duas do mesmo autor,
para combinar. **Precisa ter versão em loop.**

| # | Onde toca | Como deve soar | Candidatos | Licença |
|---|---|---|---|---|
| M1 | **Mina** (o tempo todo minerando) | Medieval alegre, sem cansar em horas de jogo; melodia leve, nada épico | [Chiptune Medieval: Minstrel Dance](https://opengameart.org/content/chiptune-medieval-minstrel-dance) · Chiptune Medieval: The Bard's Tale (mesmo autor, RandomMind) | CC0 (conferir a do Minstrel Dance na página) |
| M2 | **Descanso** (a tela do descanso e o resumo do dia) | Calma, de taverna à noite | [Chiptune Medieval: The Old Tower Inn](https://opengameart.org/content/chiptune-medieval-the-old-tower-inn) | CC0 |
| M3 | *(opcional)* tela de abertura ou a volta do offline | Curta, de boas-vindas | um jingle do pacote E | CC0 |

Mais opções, se nenhuma agradar: a coleção [CC0 Retro Music](https://opengameart.org/content/cc0-retro-music) no
OpenGameArt e, no Pixabay, as buscas "8 bit medieval" e "chiptune fantasy" (Pixabay License; fora do git).

## O que muda no jogo depois

Fica para o marco do áudio, com plano e decisões antes:

- Os efeitos 1 a 7 só trocam o bipe pelo arquivo (o `SoundBoard` já toca cada um no momento certo).
- Os 8 a 20 precisam de ganchos novos no código (eventos que hoje não tocam som).
- **Música é nova:** um tocador com loop e troca suave entre a mina e o descanso, e uma linha "Música" com volume
  próprio nos AJUSTES (hoje só existe o volume dos efeitos).
