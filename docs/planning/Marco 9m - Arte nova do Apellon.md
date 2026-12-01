# Marco 9m — A arte nova do Apellon

> Plano de 2026-12-01, **aprovado no mesmo dia** (P1…P8 → D-379…D-386; mudaram da recomendação a P2, a P3 e a P7). Trata da arte que o Apellon mandou em 2026-11-23, que ainda não está no jogo; o levantamento é de 2026-12-01. Base: GDD v8.4 ([`docs/GDD_Idle_Miner v84.pdf`](../GDD_Idle_Miner%20v84.pdf): §3.1 tier 2, §6 progressão das cavernas, §7.1 HUD, §7.4 o ZZZ do descanso) e as decisões D-77, D-145, D-176 (chão em faixa), D-240 (as 8 bombas), D-268 (a transição B), D-299 (a cor do cristal por bioma), D-302 (o raro gerado da linha azul) e D-315 (as bombas provisórias).
>
> **Onde entra (D-379):** depois do [M9l](Marco%209l%20-%20Estagiario%20offline.md) e antes do bloco 4 da [Análise do v8.4](Analise%20-%20GDD%20v8.4.md) §6. A única regra nova é a **parede da descida** (D-385): vida de 2× o cristal do andar, paga lascas, a bomba atinge e entra no offline.
>
> **Os testes ficam para o fim de todo o v8.4** (pedido do Bruno em 2026-11-25): cada etapa só precisa compilar no batch do setup (`[Setup]` sem `error CS`).

## Objetivo

**Colocar no jogo a arte do Apellon de 23/11: o anão novo, as 8 bombas, os ícones do HUD, os cristais com o chãozinho, o chão e a parede dos andares 1 a 10, a tela do descanso e a parede de cristal que se quebra antes da placa do andar.** Com o chão e a parede nas mesmas cores, a caverna escurece a cada andar que o jogador desce.

**Para você:** jogar do andar 1 ao 12. A caverna escurece a cada DESCER, o anão quebra a parede de cristal (e ganha as lascas dela) antes da placa, e as bombas, os ícones e a tela do ZZZ são os desenhos do Apellon. Cada peça nova tem um botão no DBG para comparar com a antiga.

## A arte (o que o Apellon mandou em 2026-11-23)

Os arquivos estão em `Downloads/svg (2)/svg`. Quase tudo veio em SVG de pixel art (um `<rect>` por pixel, `crispEdges`). O [`tools/art/svg_to_png.py`](../../tools/art/svg_to_png.py) converte para PNG em 1× sem perda: conferido pixel a pixel contra os PNGs que o próprio Apellon exportou (`ground_01_set` em 1× e `miner-Sheet` em 10×, nenhum pixel diferente).

| Arquivo | Tamanho | O que é | No jogo hoje |
|---|---|---|---|
| `miner-Sheet` | 648×48: **18 quadros de 36×48** | O anão novo, de frente, com a lanterna no capacete: cerca de 13 quadros com a picareta baixa e 5 de golpe (levanta, no alto, o arco, a volta) | As folhas do PixelLab (`dwarf-walking` 3×3, `dwarf-mining` 13 quadros, de 256 px e de 64 px) |
| `icon_bomb_1…8` | 48×48 cada | As 8 bombas **sem a sombra**, na ordem da D-240: Pequena, Pequena Vermelha, Normal, Normal Vermelha, Dinamite, Pacote, Caixa, Barril | O `bombs.png` gerado do `icon_bomb` com sombra, e o tier 2 em bolas recoloridas (D-315, item 1 da [lista de ajustes](Ajustes%20do%20v8%20-%20lista.md)) |
| `icon_crystal_2` | 32×32 | Um cristal só, ciano e rosa: o ícone das lascas | O `icon_crystal`, com vários cristais |
| `icon_crystal_red_2` | 32×32 | Um cristal só, vermelho e dourado: o ícone das lascas vermelhas | O `icon_crystal_red` (D-339) |
| `crystals` | 128×160 | A mesma folha do `crystals_v8.png` (4 estágios × 5 cores). **As cores dos cristais são as mesmas, conferidas cor a cor.** A novidade é o **chãozinho de terra** embaixo de cada cristal, com 4 marrons: `#AD7757`, `#C09473`, `#7A4841` e `#4D2B32` | O cristal sem chão, com a sombra oval gerada (`DescentArt.Shadow`) |
| `crystal_tier2` | 48×48 | O cristal grande (tier 2), só em **azul** (as cores da linha azul da folha) e com o chãozinho | A mecânica não existe (bloco 6) |
| `crystal_wall` | 128×64 | Uma parede de cristais com uma abertura no meio, nas cores da linha **amarela** da folha | Não existe. A parede do v7 (D-98) saiu no v8.2 |
| `ground_01_set` | 160×48: **10 tiles de 16 px × 3 linhas** | Cada linha é o corredor inteiro de parede a parede: `parede parede beira transição miolo miolo transição beira parede parede`. As 3 linhas são **3 tons**, do claro ao escuro. A parede tem pontinhos de cristal e usa os marrons do chão | Andares 1–10: a faixa `ground_01a…e` (D-145), com a parede de rocha tingida pelo bioma |
| `rest_screen` (PNG) | 64×128 | Noite com lua e uma casinha com as Zs saindo da chaminé. As bordas de cima e de baixo são todas `#090A14` | O ZZZ é montado no código (`RestShopScreen`, 3 letras subindo em 1,5 s) |

## O que já existe (e o que muda)

| Peça | Hoje | No 9m |
|---|---|---|
| Ícones do HUD | `icon_crystal` (lascas) e `icon_crystal_red` (vermelhas), postos pelo `HudSkinSetup` e pelo `IconsV8Setup` | Os `_2` em todo lugar onde os antigos aparecem: HUD, preço das LOJAS, loja rápida, descanso e "Bem-vindo de volta" |
| Bombas | `BombArtSetup` gera o `bombs.png` (8 × 48 px), com sombra, usado na faixa, no descanso e no voo | O setup monta duas folhas com os 8 desenhos (D-380): `bombs.png` **com** a sombra do desenho antigo, para onde a bomba é exibida (faixa, descanso, menus, lojas), e `bombs_flight.png` **sem** sombra, para a bomba lançada |
| Cristais da fila | `crystals_v8.png` + a sombra oval | A folha com o chãozinho **como está no arquivo**, terra nas cores do desenho (D-381); a sombra oval sai |
| Chão e parede, andares 1–10 | A faixa `ground_01a…e` e a parede de rocha com `WallTint` | O `ground_01_set`: o chão com os tiles 2–7, a parede com os tiles 0–1, e o tom e o escurecimento pelo andar (D-382) |
| Tela do descanso | Fundo desfocado (D-279) com as letras ZZZ | A arte do `rest_screen` (D-383) |
| Anão | PixelLab, com o DBG → Câmera → "Anão 64px" para comparar | O anão do Apellon, e o DBG passa a trocar entre PixelLab e Apellon (D-384) |
| DESCER | A transição B (D-268): a câmera sobe, mostra a placa e desce | **Antes** da B, o anão quebra a **parede da descida**: 2× a vida do cristal do andar, paga lascas pelo dano, a bomba atinge; no offline, cada andar descido custa a parede (D-385) |

Ficam **como estão**: as outras regras, a fórmula das lascas, as cores dos cristais por bioma (D-299), a transição B depois da parede, as bordas e os esteios do corredor, e os andares 11 em diante (só o andar 11 é conferido, para a passagem do 10 não pular de tom).

## Perguntas para o Bruno (respondidas em 2026-12-01)

| # | Pergunta | Decisão |
|---|---|---|
| **P1** | Quando entra? | **D-379:** depois do M9l e antes do bloco 4. |
| **P2** | Bombas sem sombra: e no voo? | **D-380** (mudou da recomendação): a sombra (a do `icon_bomb` antigo) só onde a bomba é **exibida**: faixa, descanso, menus, lojas. A bomba **lançada** vai sem sombra. |
| **P3** | A terra embaixo dos cristais segue o chão? | **D-381** (mudou): não; a folha entra **como está no arquivo**, com a terra nas cores do desenho. A sombra oval sai. |
| **P4** | Os 3 tons do `ground_01_set` e o escurecer | **D-382:** claro nos andares 1–3, médio nos 4–7, escuro nos 8–10, e −3% de luz por andar no chão, na parede e na névoa. |
| **P5** | A tela do descanso | **D-383:** 4× na largura, o resto em `#090A14`, as Zs desenhadas ficam, as letras do jogo saem, fade de 1,5 s, e um toque pula. As Zs à parte ficam com o Apellon. |
| **P6** | O corte do anão | **D-384:** quadros 0–12 a corrida e 13–17 o golpe, com o impacto no 16; o que ficar ruim se ajusta depois. |
| **P7** | A parede da descida | **D-385** (mudou: é regra): vida = **2 × a vida do cristal base do andar atual**; cada golpe paga o dano em lascas (com os multiplicadores), o crítico vale e a bomba atinge. Vale no DESCER e no avanço automático, e **entra no offline**. Não aparece nos andares pulados no começo do dia. |
| **P8** | O tier 2 só em azul | **D-386:** as 5 cores pela troca de rampa, guardadas para o bloco 6. |

## Etapas

Cada etapa termina com o jogo rodando e com um botão no DBG para comparar com o antigo. Sem testes novos até a bateria do fim; cada etapa compila no batch do setup.

### E0 — Os arquivos no projeto

- `svg_to_png.py` para cada asset (1×): `icon_bomb_1…8` em `Art/UI/Bomb/`; `icon_crystal_2` em `Art/Crystals/` e `icon_crystal_red_2` em `Art/UI/`; `crystals` como `crystals_v8_ground.png`, `crystal_tier2` e `crystal_wall` em `Art/Crystals/`; `ground_01_set` em `Art/Tile/Ground/`; `miner-Sheet` como `miner_sheet.png` em `Art/Character/`. O `rest_screen.png` é copiado para `Art/UI/`.
- Os SVGs originais vão para `ArtSource/` (`ui/`, `crystals/`, `tiles/ground/`, `characters/miner_apellon/`), fora do git como o resto da arte-fonte.
- A importação de cada um fica no Setup da etapa que usa o arquivo (Point, sem compressão, sem mipmaps, PPU 16).

**Como ficou (2026-12-01):** os 16 PNGs convertidos pelo `svg_to_png.py` (1×, nenhum com problema) e o `rest_screen.png` copiado, nos lugares acima; o `crystals` entrou como `crystals_v8_ground.png` e o `miner-Sheet` como `miner_sheet.png`. As fontes (SVGs, e os PNGs que o Apellon exportou junto) estão em `ArtSource/ui/`, `ArtSource/crystals/`, `ArtSource/tiles/ground/` e `ArtSource/characters/miner_apellon/`.

### E1 — Ícones das lascas

- `HudSkinSetup` e `IconsV8Setup`: o `icon_crystal_2` e o `icon_crystal_red_2` no lugar dos antigos, em todo lugar que hoje mostra os antigos. O setup procura pelo sprite antigo na cena e nos prefabs, para não sobrar nenhum.
- DBG → Câmera → "Ícones: novos/antigos".

**Como ficou (2026-12-01):**

- `IconsApellonSetup` (roda por último no setup da cena): configura os dois PNGs como sprite de pixel art e troca **toda** referência ao `icon_crystal` pelo `icon_crystal_2` e ao `icon_crystal_red` pelo `icon_crystal_red_2`, na cena, nos prefabs (`PermanentRow`) e nos dados (`BuffCatalog`, a carta LASCAS). Os setups antigos continuam criando com os ícones de antes, e este troca depois; o `IconsV8Setup` passou a aceitar o vermelho novo no preço das permanentes (senão voltava ao antigo).
- O `icon_crystal` fica no projeto: os cristais antigos da fila (DBG) ainda saem dele.
- DBG → Câmera → **"Ícones: novos/antigos"** (`IconSwapButton`): troca o sprite das imagens da cena na hora, para comparar. Não vai para o save.

### E2 — As 8 bombas

- `BombArtSetup` monta as duas folhas da D-380 com os 8 desenhos (8 × 48 px, ordem da D-240). A `bombs.png` leva embaixo de cada bomba a sombra do `icon_bomb` antigo (`#202E37`, 2 linhas, 2 px abaixo do desenho, na largura dele); nos desenhos que encostam no pé do quadro (o Barril), a sombra sobe até caber e encosta no pé. A `bombs_flight.png` sai sem sombra. Sem os 8 arquivos, continua gerando como antes.
- A faixa, a linha Bomba do descanso e os menus continuam lendo a `bombs.png`; o voo (`BombSetup`, `bombSheet`) passa a ler a `bombs_flight.png`.
- O tamanho de cada bomba no voo é conferido, porque a Dinamite e o Barril são mais altos que as bolas.
- Fecha o item 1 da [lista de ajustes](Ajustes%20do%20v8%20-%20lista.md).

**Como ficou (2026-12-01):**

- `BombArtSetup`: com os 8 `Art/UI/Bomb/icon_bomb_N.png` no projeto, monta a `bombs.png` (com sombra) e a nova `bombs_flight.png` (sem), e só regrava a folha que sair diferente. A sombra tem a largura das 4 linhas de baixo do desenho (o pavio e o brilho de cima não contam): uma linha 2 px abaixo do pé, 1 px mais larga de cada lado, e as duas pontas de 3 px na linha de baixo, como no `icon_bomb` antigo.
- `BombArtSetup.EnsureFlightInScene` (no fim do setup da cena) põe a `bombs_flight.png` no `bombSheet` do `BombFlightView`; a criação do voo no `BombSetup` também já pega a folha sem sombra.
- Tamanho no voo: o voo recorta o quadro inteiro de 48 px com o mesmo PPU para as 8, então cada bomba aparece do tamanho do desenho: a Pequena pequena, o Barril ocupando o quadro todo. Nada mudou no código do voo; fica para o teste dizer se alguma ficou grande ou pequena demais.

### E3 — Cristais com o chãozinho (e o tier 2 guardado)

- `CrystalSheetSetup`: a folha nova (`crystals`, 128×160, com a terra) no lugar da `crystals_v8.png`, como está no arquivo (D-381). A peça do cristal (`DescentPiece`) sobe o pé para a base da terra e a sombra oval sai.
- O raro dourado (D-302) é gerado de novo a partir da linha azul da folha nova, com a terra junto.
- O tier 2 em 5 linhas (`crystal_tier2_colors.png`, gerada do `crystal_tier2.png`) pela troca de paleta da folha (D-386), guardada para o bloco 6.
- DBG → Andar → "Cristal: com terra/antigo".

**Como ficou (2026-12-01):**

- As linhas da folha nova são a mesma figura em 13 cores (a terra igual em todas), e o tier 2 só usa as cores da linha azul. Por isso o raro e o tier 2 saem por **troca de paleta exata**, não pela rampa de matiz: o raro com terra é a linha azul nova com o mapa azul → dourado tirado da folha antiga (o dourado é o mesmo da D-302, a terra não muda); o tier 2 ganha uma linha por cor com o mapa azul → linha da folha.
- `CrystalSheetSetup.EnsureGroundAssets` gera `crystal_v8_ground_rare.png` (128×32) e `crystal_tier2_colors.png` (48×240: azul, amarelo, verde, anil, vermelho), e importa a folha com terra sem deixar o Unity reduzir os 160 px. O `crystal_tier2.png` fica como veio do Apellon (é a fonte das 5 cores); a folha de 5 linhas tem nome próprio.
- `DescentStage`: campos `groundCrystalSheet` e `groundRareCrystalSheet`. Com eles, o cristal da fila sai da folha com terra, na mesma linha do bioma, e a sombra oval não aparece. O pé não precisou mudar: o quadro tem a base no chão e a terra vai até a última linha dele.
- DBG → Andar → **"Cristal: com terra/antigo"** (`CrystalCrackDebug`): volta a folha do bioma com a sombra oval, para comparar. Não vai para o save.
- De passagem: o `UiSkinSetup` tirava o 9-slice do `tile_blank` da loja rápida (M9i E8) e o `QuickShopSetup` repunha, a cada rodada do setup. O `UiSkinSetup` agora pula esse arquivo, como já fazia com os outros que têm dono.

### E4 — Chão e parede dos andares 1–10 e o escurecimento

- `BiomeArtSetup`: o bioma 1 usa o `ground_01_set`. O chão é a faixa dos tiles 2–7 (beira, transição, miolo repetido, transição, beira), no lugar de `a…e`, e a parede são os tiles 0–1, no lugar da rocha tingida. A linha (o tom) vem do andar (D-382).
- `DescentStage`: um fator de luz por andar (−3%/andar nos andares 1–10) no chão, na parede e na névoa (os cristais e a terra deles não escurecem, D-381), trocado durante a transição. O andar 11 é conferido contra o 10.
- DBG → Câmera → "Chão: novo/antigo". O "Bioma" do DBG continua.

**Como ficou (2026-12-01):**

- `BiomeDefinition` ganhou o `groundSet` (o `ground_01_set`, legível), a linha de cada faixa de andares (`groundSetRowFrom` = 1, 4, 8), o passo de luz (`lightStepPerLevel` = 0,03) e uma luz fixa para os biomas sem set (`light`). O `GroundSetSetup` põe o set no bioma 1.
- O chão sai do set montado no jogo como a faixa de antes: beira (tile 2), transição (3), miolo (4) repetido, transição (6), beira (7). No set, o 4 e o 5 são iguais e o 7 é o 2 espelhado, então nada se perde. Os tiles têm 16 px, então a faixa tem 12 colunas no corredor de 3 m, na mesma densidade de 64 px/m de antes.
- A parede são os tiles 0–1 lado a lado, repetidos na altura, sem a tinta da rocha. A última coluna do tile 1 é a linha escura da quina com o chão: repetida na parede, viraria uma listra a cada meio metro, então leva a cor da coluna vizinha. A linha escura continua na beira do chão (tile 2), junto da parede.
- A luz do andar multiplica o chão, a parede, o teto e a névoa (o andar 10 fica com 73%); os cristais, o anão e os esteios não mudam. Dentro do bioma, o tom e a luz trocam no escuro da transição de andar, junto da fila nova. Sem transição (DBG), trocam na hora.
- **Andar 11 contra o 10:** sem nada, o `ground_02` do 11 (brilho médio ~157) ficava bem mais claro que o 10 (~96). Pela D-382 os biomas seguintes ganharam a luz do andar 10 (73%), o que leva o 11 a ~115: ainda mais claro que o 10 no miolo do chão. Fica para o teste do Bruno dizer se está bom ou se o 11 precisa de mais.
- DBG → Câmera → **"Chão: novo/antigo"** (`GroundSetButton`): o antigo é a faixa `ground_01a…e`, a rocha tingida e a luz cheia em todos os biomas, como antes. Não vai para o save.

### E5 — A tela do descanso

- `RestShopScreen`/`RestSetup`: a arte do `rest_screen` em 4× no lugar do fundo desfocado e das letras, com o resto da tela em `#090A14`, fade de entrada e saída, e o toque pula (D-383).
- DBG → Dia → "Descanso: arte nova/antiga".

**Como ficou (2026-12-01):**

- `RestNightSetup` põe dentro do ZZZ da tela do descanso a camada "Night": a tela em `#090A14` (passando da SafeArea, para cobrir o entalhe e a barra de baixo) e o `rest_screen` em 4× (256×512). A tela toda continua o botão que pula.
- O desenho tem 512 px de altura, mais que os 480 da referência. Ele fica centrado pela parte desenhada (da lua ao chão da casinha, linhas 3 a 92 do desenho), então numa tela de 480 o corte cai só nas linhas lisas: 12 px em cima e 80 px embaixo. Numa tela mais alta, sobra `#090A14`.
- `RestShopScreen`: com a noite, as letras do jogo não aparecem; ela entra e sai com fade de 0,3 s dentro do mesmo 1,5 s e depois vem a loja. Um toque pula direto para a loja.
- DBG → Dia → **"Descanso: arte nova/antiga"** (`RestArtButton`): volta às letras ZZZ. Não vai para o save.
- Continua pendente pedir ao Apellon as Zs numa camada à parte, para o ZZZ voltar a ser animado (D-383).

### E6 — O anão do Apellon

- `DwarfArtSetup`: importa o `miner_sheet` (quadros de 36×48) e monta as listas de quadros da corrida (0–12) e do golpe (13–17, impacto no 16) (D-384). O `DescentStage` passa a aceitar a folha numa linha só e a altura do corpo nos pixels dela.
- DBG → Câmera → "Anão: Apellon/PixelLab/64px" (no lugar do "Anão 64px"). O padrão fica com o Apellon depois do seu teste.

**Como ficou (2026-12-01):**

- `DwarfArtSetup` importa o `miner_sheet` como as folhas do PixelLab e liga ao `DescentStage`. No quadro 0, o anão vai da linha 9 à 42 (33 px) e sobram 6 px abaixo do pé. Com o corpo de 1,32 m (`DescentFraming.DwarfHeight`), o quadro fica com 1,92 × 1,44 m e a folga do pé com 0,125.
- `DescentStage`: campos do anão do Apellon (folha, colunas, corrida 0–12, levantar 13–15, impacto 16 e volta 17, pose parada 0) e o `Look` (Apellon, PixelLab, 64 px). Todo o relógio do golpe (levantar antes do dano, impacto no instante do dano, a volta, a despedida, o preparo correndo) lê as listas do anão que aparece. O Apellon é o padrão quando a folha existe.
- A corrida do Apellon tem as duas passadas em 13 quadros, e a do PixelLab em 6: o relógio da corrida anda 13/6 mais rápido, para o passo ficar no ritmo de antes.
- O estagiário continua com as folhas e os quadros do PixelLab: enquanto ele é desenhado, as listas são as de lá.
- DBG → Câmera → **"Anão: Apellon/PixelLab/64px"** passa pelos três (pula o que não tiver folha). Não vai para o save.
- Com o golpe no máximo de velocidade, os 5 quadros (3 de levantar e 2 a partir do impacto) se comprimem no intervalo como os do PixelLab; como são menos quadros, cada um dura mais.

### E7 — A parede da descida (regra nova, D-385)

- **Núcleo:** `MiningRules` ganha a parede (`floorWallLifeFactor`: 2 no `Balance_GDD_v84` e 0 nos antigos, que seguem sem parede). Ao tocar DESCER (ou no avanço automático), a simulação põe à frente um alvo "parede" com vida = 2 × a vida do cristal base do andar atual; o anão corre até ele e bate como num cristal: cada golpe paga o dano em lascas (M9k), o crítico vale e a bomba atinge (a % sobre a vida dela). A quebra começa a transição de andar. A parede não conta na barra, não é raro nem tier e não sorteia nada.
- **Save:** a parede pela metade (a vida que falta) é gravada, como o cristal da fila; fechar o app no meio e voltar mantém a parede.
- **Offline (`OfflineMining`):** cada andar descido com o avanço automático custa também a parede: os golpes do estagiário pela vida dela (com o dano médio do crítico, M9l) e as lascas dela × a Mineração dele. Os andares pulados no começo do dia (bloco 7) não têm parede.
- **Apresentação:** a parede (o `crystal_wall` recolorido pela cor do cristal do bioma) aparece à frente, de lado a lado do corredor; a cada golpe, o brilho e as lascas do cristal rachando (D-303) e o número do dano; na quebra, os estilhaços. O desenho tem um quadro só: as rachaduras da parede vão para a lista de ajustes, para o Apellon.
- **DBG → Andar:** "Parede na descida: sim/não" (desligada, volta ao DESCER direto) e "Quebrar parede" (para não esperar os golpes). O `DBG → Offline` mostra quantas paredes entraram na conta.
- [Guia de Balanceamento](../Guia%20de%20Balanceamento.md): a parede como fonte de lascas e de tempo por andar, online e offline.

**Como ficou (2026-12-01):**

- `MiningRules.FloorWallLifeFactor` (campo **Floor Wall Life Factor** do asset): 2 no `Balance_GDD_v84` (posto pelo `ProjectSetup`), 0 nos outros. A vida da parede é `fator × vida do cristal base do andar` e as lascas dela, `fator × lascas do cristal`: no v8.4, cada golpe paga o dano, como no cristal.
- **A subida:** no DESCER, e no automático na hora em que a barra enche, a fila sai inteira (a barra já está cheia) e a parede fica sozinha à frente, onde nasce o primeiro cristal de um andar. Enquanto ela está de pé, nada nasce, o DESCER fica apagado e o automático espera. Ela é um `Crystal` marcado como parede: o anão corre, bate, o crítico vale e a bomba tira a % dela. A quebra não conta na barra nem abre a janela do raro, e a transição de andar começa na hora.
- O andar 100 continua levando direto ao coração da montanha, sem parede.
- **O save (v12):** a vida que falta da parede vai no `floorWallHealth`. Ao abrir, a parede volta no lugar da fila. Um save até a 11 abre sem parede.
- **Os atalhos que trocam de andar** (Ir ao andar, +10, o começo do dia) tiram a parede junto com a fila: os andares pulados não têm parede.
- **O offline:** com o automático, cada andar descido custa a parede: os golpes do estagiário pela vida dela (com o dano médio do crítico) e a corrida, e ela paga as lascas × a Mineração dele. A parede de pé ao fechar é a primeira coisa que ele quebra, com ou sem o automático. Se o tempo acaba no meio, os golpes que couberam pagam e ela volta de pé com a vida que falta. As cartas e os anúncios que valem para ele são os do instante em que ele começa a parede.
- **A apresentação:** o `crystal_wall` nas 5 cores do cristal (`crystal_wall_colors.png`, gerada pela troca de paleta da linha amarela, a mesma das 7 cores do desenho) e com a largura do corredor, sem sombra. A cada golpe que não quebra, o brilho e as lascas na cor do bioma, saindo de 0,6 m de altura. Em todo golpe, a lasca voando e o número do dano, branco (amarelo no crítico). Nos cristais, o golpe do anão continua sem número; na parede ele aparece, para mostrar quanto falta. A quebra solta os estilhaços. Os cristais da fila somem na hora em que ela sobe.
- **DBG → Andar** (`FloorWallDebug`): **"Parede na descida: sim/não"** (desligada, volta a descer direto, também no offline; vale numa partida nova, mas não vai para o save) e **"Quebrar parede"** (apagado sem parede de pé). O menu Andar passou a ter 7 fileiras.
- **DBG → Offline:** a linha "N parede(s) da descida na conta" e, se o tempo acabou no meio de uma, "parou numa parede (falta X)".
- As rachaduras da parede foram para a lista de ajustes (item 25), para o Apellon.
- O `NextFloorButton` atualiza quando a parede sobe e quando sai.

### E8 — Documentos e conferência

- [Direção de Arte e Assets](../design/Direcao%20de%20Arte%20e%20Assets.md) (cada arte nova e de onde veio), README, Roadmap, docs/README, `CREDITS.md` (a arte do Apellon) e as decisões novas.
- Capturas de cada etapa no Editor e uma subida do andar 1 ao 12 no Moto G75 (o escurecimento, a parede e o ritmo do anão).
- O que ficou para o Apellon (as Zs à parte, as rachaduras da parede, o corte do anão) vai para a lista de ajustes.

**Como ficou (2026-12-01):**

- [Direção de Arte](../design/Direcao%20de%20Arte%20e%20Assets.md) §7: cada arte nova, de onde veio, o arquivo no projeto e o botão do DBG que a compara com a antiga.
- [CREDITS](../../CREDITS.md): a arte do Apellon de 23/11 e as folhas geradas dela por troca de paleta.
- README (o M9m no Status), [Roadmap](Roadmap.md) (o estado do M9m) e as [decisões](Decisoes%20e%20Riscos.md): D-388 registra como a parede da descida ficou.
- [Lista de ajustes](Ajustes%20do%20v8%20-%20lista.md), itens 25 a 27, para o Apellon: as rachaduras da parede, as Zs numa camada à parte e o corte do anão.
- **Capturas:** as de cada etapa foram os testes do Bruno no Editor (E1 a E7 aprovadas). Não há captura automática da descida nova, porque a bateria fica para o fim do v8.4.
- **A subida do andar 1 ao 12 no Moto G75** foi feita pelo Bruno em 2026-12-01: "fiz aprovado". Ele anotou correções do chão, da parede, do tom por andar e da parede de cristal, que vão para um ajuste à parte.

## Ajustes depois da subida (2026-12-01)

Na subida do andar 1 ao 12 no Moto G75 (M9m aprovado, D-389), o Bruno anotou quatro correções. A investigação e as respostas dele (todas com a recomendação) viraram as decisões D-390…D-393. As quatro etapas são implementadas em sequência e testadas no fim, como as do marco.

**O que estava errado, e por quê:**

- **O chão chapado, com as beiras finas e o miolo largo.** Os tiles do `ground_01_set` têm 16 px; os antigos (`ground_01a…e`) tinham 32. O jogo monta a faixa com tantos tiles quantos cabem a 64 px/m, então saíram 12 colunas (beira e transição com 0,25 m, 8 miolos) em vez de 6. O montinho das beiras (D-146) tem 0,5 m e caiu metade fora do desenho da beira: por isso o chão parecia plano.
- **As listras na parede.** As peças 0 e 1 do set são a parede vista de cima: da esquerda para a direita, a rocha e a quina escura com o chão. O jogo repetia essa largura ao longo do corredor, então a quina virava uma listra a cada 0,5 m.
- **O tom trocando nos andares 4 e 8.** Era a regra da D-382 (o tom claro nos andares 1–3, o médio nos 4–7, o escuro nos 8–10, e −3% de luz por andar). O Bruno quer a regra antiga: só muda a cada 10 andares.
- **A parede de cristal colada no chão.** O `crystal_wall` termina num corte reto, sem a terra que os cristais da fila têm, e o chão dos andares 1–30 sobe 0,2 m em arco perto das paredes (o montinho).

### A1 — Um tom por bioma nos andares 1–30 (D-390)

- O `ground_01_set` passa a valer nos biomas 1, 2 e 3: o tom claro nos andares 1–10, o médio nos 11–20 e o escuro nos 21–30, sem o −3% por andar. Os cristais seguem com a cor de cada bioma (D-299).
- `BiomeDefinition` ganha a linha fixa do set (`groundSetRow`; −1 = pela lista de antes).
- Do andar 31 em diante, como hoje (a arte de cada bioma com a luz de 73%).

### A2 — O chão com as 6 peças do Apellon (D-391)

- Com o set, a faixa é sempre as 6 peças do desenho, de parede a parede: beira, transição, miolo, miolo, transição, beira (tiles 2 a 7), com 0,5 m cada no corredor de 3 m, como o chão antigo. O pixel do chão fica 2× maior que o de hoje: é o do desenho do Apellon.
- O montinho volta a cair sobre a beira.

### A3 — A parede lateral girada (D-392)

- A parede do set é girada: ao longo do corredor, o desenho repete na direção em que foi feito para repetir (a do chão), e a quina escura fica no pé da parede, encostada no chão. Acima da faixa de 1 m da quina, a rocha repete espelhada (sem a quina), até o alto.
- O pixel da parede fica igual ao do chão (32 px/m).

### A4 — A terra no pé da parede de cristal (D-393)

- O setup gera a parede de cristal com uma faixa de terra no pé, nas 4 cores do chãozinho dos cristais (`#4D2B32`, `#7A4841`, `#AD7757`, `#C09473`), com a borda de cima irregular e uma linha escura de contato com os cristais. Perto das paredes, a terra sobe no arco do montinho (0,2 m), para assentar a parede no chão.
- A folha nova é a `crystal_wall_ground.png` (5 cores); a sem terra fica para comparar.
- DBG → Andar → **"Parede de cristal: com terra/sem"**.
- Na lista de ajustes: pedir ao Apellon a parede já com a terra, no estilo dos cristais.

### Testes dos ajustes (Bruno)

1. Andares 1, 5 e 10: o mesmo tom claro, sem escurecer andar a andar. No 11, o médio; no 21, o escuro (troca no escuro da transição). No 31, a arte do bioma 4, como antes.
2. O chão tem as beiras largas com o desenho do Apellon e o montinho em cima delas; o miolo liso tem 2 peças, como antes. `DBG → Câmera → Chão` compara com o antigo.
3. A parede não tem listras; a quina escura fica no pé dela, junto do chão.
4. DESCER: a parede de cristal assenta numa faixa de terra que sobe nas beiras. `DBG → Andar → Parede de cristal: com terra/sem` compara com a de antes.

### Como ficaram os ajustes (2026-12-01)

- **A1:** `BiomeDefinition.groundSetRow` fixa a linha do set no bioma inteiro. O `GroundSetSetup` põe o set nas cavernas 1, 2 e 3 (linhas 0, 1 e 2), com `lightStepPerLevel` 0 e luz 1, e garante esses valores a cada setup.
- **A2:** `DescentArt.FloorStrip(set, row)` monta sempre as 6 peças (tiles 2 a 7). O `DescentStage.ApplyFloorStrip` usa 6 colunas com o set, e o cálculo antigo (pelos 64 px/m) só na faixa `ground_01a…e`.
- **A3:** `DescentArt.GroundSetWall` gira a parede numa textura de 16×128: ao longo do corredor, o comprimento do desenho (repete sem emenda); subindo, a quina escura no pé e a rocha até o tile 0, e daí para cima a rocha espelhada, sem a quina. A textura repete só em u, e o `ApplyBiome` a põe a 32 px/m nas duas direções.
- **A4:** o `CrystalSheetSetup` gera a `crystal_wall_ground.png` (128×320, as 5 cores) a partir do `crystal_wall`. A terra tem 8 px de altura (≈ 0,2 m, como o chãozinho de um cristal da fila), com calombos de ±2 px. A borda de cima leva a linha `#4D2B32` do contato, depois a terra clara (`#C09473`, `#AD7757`), escurecendo para baixo (`#7A4841`, `#4D2B32`). Perto das paredes, sobe no arco do montinho (0,2 m em 0,5 m). A folha vai para o `DescentStage.floorWallGroundSheet`. DBG → Andar → "Parede de cristal: com terra/sem" (o menu Andar passou a ter 8 fileiras).
- **A4, contorno e rocha (D-394):** o Bruno escolheu as sugestões 1 e 2, elas foram feitas e saíram depois de ele ver a folha: "quero só a terrinha de baixo mesmo" (a rocha atrás "ficou estranha"). A parede ficou só com a terra.
- Compila sem erros; o setup roda duas vezes sem mudar nada na segunda.
- Nos biomas 4 em diante o chão não tem o montinho, então a terra mais alta nas beiras fica como dois montes de terra encostados nas paredes.

**Sugestões para a parede de cristal:** a 1 e a 2 foram testadas e saíram (D-394); as outras não estão decididas.

1. ❌ **Contorno preto em volta da parede**, como o dos cristais da fila.
2. ❌ **Rocha escura nas frestas** entre os cristais, para ler como uma parede que fecha o corredor.
3. **A parede subindo do chão** quando aparece (0,3 s, com poeira nas beiras), em vez de surgir pronta.
4. **A quebra em pedaços:** os cristais voam e a terra fica no chão por um instante. Combina com as rachaduras que o Apellon vai desenhar (item 25 da lista de ajustes).
5. **Um brilho que corre pela parede** de tempos em tempos, como o do raro, para chamar o golpe.

## Como testar (Bruno) — ao fim de cada etapa

Cena `Assets/_Project/Scenes/Game.unity`, Play no Editor (ou `Tools → Miners Idle → Build → Rodar no celular (Android)`). Antes, `Tools → Miners Idle → Projeto → Aplicar configuração do projeto`.

**E1**

1. O HUD mostra o cristal ciano das lascas e o vermelho das lascas vermelhas.
2. Abra a LOJA, a loja rápida, o Descansar e o "Bem-vindo de volta" (`DBG → Offline → Fora 1 h`): nenhum ícone antigo sobrou.
3. `DBG → Câmera → Ícones` alterna com os antigos.

**E2**

1. A faixa da bomba mostra a Pequena do Apellon, com a sombra embaixo.
2. `DBG → Bomba` passando pelas 8, e a linha Bomba do descanso: cada uma com o seu desenho e a sombra. A Dinamite, o Pacote, a Caixa e o Barril não são mais bolas.
3. Jogue uma: no ar ela vai sem sombra.

**E3**

1. Cada cristal da fila está no montinho de terra do desenho, sem a sombra oval, com o pé na altura do chão.
2. O cristal racha (os 3 estágios) e a terra não muda; o raro dourado também tem a terra.
3. `DBG → Andar → Cristal` alterna com o antigo.

**E4**

1. Do andar 1 ao 10 (`DBG → Andar` ou DESCER), a caverna escurece a cada andar, com o tom trocando nos andares 4 e 8.
2. A parede tem as cores do chão (marrom com pontinhos de cristal), não a rocha cinza.
3. Andar 11: não fica mais claro que o 10.
4. `DBG → Câmera → Chão` alterna com o chão de hoje.

**E5**

1. DESCANSAR → a noite com a casinha ocupa a tela, sem a borda do fundo do jogo; um toque pula.
2. `DBG → Dia → Descanso` alterna com o ZZZ antigo.

**E6**

1. O anão é o do Apellon: corre e golpeia no ritmo de hoje, e o cristal racha no impacto do golpe.
2. Compre Velocidade algumas vezes (`DBG → Loja`): o golpe acelera sem cortar quadros no meio.
3. `DBG → Câmera → Anão` passa pelos três.

**E7**

1. Encha a barra e toque DESCER: a parede aparece à frente, o anão bate nela até quebrar (cada golpe soma lascas no HUD), e então vem a placa do andar.
2. No andar 10 sem compras (cristal de 38,4 de vida), a parede tem 76,9 e paga ~76,9 lascas × os seus multiplicadores.
3. Com a bomba cheia, jogue na parede: ela perde a % da bomba sobre a vida dela, e o dano paga lascas.
4. No andar 3+, com o avanço automático, ela aparece do mesmo jeito.
5. Feche o app no meio da parede e abra: ela continua com a vida que faltava.
6. `DBG → Offline → Fora 1 h` com o estagiário descendo andares: o `DBG → Offline` mostra as paredes que entraram na conta, e o modal traz as lascas delas.
7. `DBG → Andar → Parede na descida` desliga: volta a ir direto para a placa.

## Critério de pronto

- Toda a arte da tabela no jogo, com as fontes em `ArtSource/` e os PNGs convertidos pelo `svg_to_png.py`.
- As cores dos cristais não mudaram e a terra deles é a do desenho. O chão e a parede dos andares 1–10 escurecem com a descida, e o andar 11 não clareia.
- A parede da descida tem 2× a vida do cristal do andar, paga lascas pelo dano, leva a bomba, acontece antes da placa no jogo aberto e no avanço automático, entra na conta do offline e sobrevive a fechar o app.
- Cada peça nova tem o botão de comparar no DBG.
- Compila; a bateria de testes fica para o fim do v8.4.
- Direção de Arte, README, Roadmap, CREDITS e decisões atualizados.

## Riscos

- **O anão novo e o tempo do golpe.** O corte é provisório (D-384). Os 5 quadros de golpe precisam caber no impacto e na volta de 0,72 s (D-126) e nas velocidades altas (o v8.4 desce o intervalo até perto do piso). Se não couber, o golpe pula quadros, como hoje com o PixelLab. Por isso o DBG mantém os dois anões.
- **O pulo do andar 10 para o 11.** Só o bioma 1 ganha o set novo. O bioma 2 tem outra paleta, então pode parecer uma troca de caverna em vez de uma descida. Se incomodar, o pedido ao Apellon é o `ground_02_set`.
- **A parede mexe na economia.** Cada andar passa a pagar 2× a vida de um cristal a mais e a custar o tempo de quebrá-la, online e offline (o offline desce menos andares). O fator fica no balanço (`floorWallLifeFactor`), e a subida da E8 mostra o peso. Os testes que medem o tempo e as lascas por andar mudam na bateria do fim.
- **Uma parede sem rachar.** O desenho tem um quadro só; enquanto o Apellon não desenha as rachaduras, quem diz que ela está apanhando são o brilho, as lascas e o número do dano.
- **Formatos do Apellon.** O script só aceita SVG de `<rect>`. Se ele mandar outro tipo, o script avisa e pedimos o PNG em 1×.

## Fora deste marco

- A mecânica do tier 2 e do tier 3 (bloco 6): aqui o tier 2 só fica guardado.
- A bomba do v8.4 (bloco 4): liberação nos andares 5 e 50, força de 110%…190%, área.
- O set novo de chão para os andares 11 em diante, e as 10 cores de cristal do GDD §6 (a folha tem 5, D-299).
- As variações de cor do anão novo (D-76).
- As Zs animadas da tela do descanso, que dependem da camada à parte do Apellon (D-383), e as rachaduras da parede da descida.

## Esforço

| Etapa | Horas |
|---|---|
| E0 | 1 |
| E1 | 1–2 |
| E2 | 2 |
| E3 | 2–3 |
| E4 | 4–6 |
| E5 | 2 |
| E6 | 3–5 |
| E7 | 6–8 |
| E8 | 2–3 |

Total: **~23–32 h**.

## Estado

| Etapa | Estado | Notas |
|---|---|---|
| Plano | ✅ aprovado em 2026-12-01: P1…P8 → D-379…D-386 | P2, P3 e P7 mudaram da recomendação |
| E0 Os arquivos no projeto | ✅ feita em 2026-12-01 | Ver "Como ficou" na E0 |
| E1 Ícones das lascas | ✅ aprovada pelo Bruno em 2026-12-01 | Ver "Como ficou" na E1 |
| E2 As 8 bombas | ✅ aprovada pelo Bruno em 2026-12-01 | Ver "Como ficou" na E2 |
| E3 Cristais com terra | ✅ aprovada pelo Bruno em 2026-12-01 | Ver "Como ficou" na E3 |
| E4 Chão, parede e escurecimento | ✅ aprovada pelo Bruno em 2026-12-01 | Ver "Como ficou" na E4 |
| E5 A tela do descanso | ✅ aprovada pelo Bruno em 2026-12-01 | Ver "Como ficou" na E5 |
| E6 O anão do Apellon | ✅ aprovada pelo Bruno em 2026-12-01 | Ver "Como ficou" na E6 |
| E7 A parede da descida | ✅ aprovada pelo Bruno em 2026-12-01 | Ver "Como ficou" na E7; o que ficou dela em D-388 |
| E8 Documentos e conferência | ✅ aprovada pelo Bruno em 2026-12-01, depois da subida no Moto G75 | Ver "Como ficou" na E8 |
| **M9m** | ✅ **aprovado em 2026-12-01 (D-389)** | As correções que o Bruno anotou na subida vão para um ajuste à parte |
| A1–A4 Ajustes depois da subida | ✅ aprovados pelo Bruno em 2026-12-01 ("testei, aprovado"; D-390…D-394) | Ver "Como ficaram os ajustes" |
