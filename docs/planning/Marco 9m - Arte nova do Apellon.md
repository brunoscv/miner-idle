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

### E1 — Ícones das lascas

- `HudSkinSetup` e `IconsV8Setup`: o `icon_crystal_2` e o `icon_crystal_red_2` no lugar dos antigos, em todo lugar que hoje mostra os antigos. O setup procura pelo sprite antigo na cena e nos prefabs, para não sobrar nenhum.
- DBG → Câmera → "Ícones: novos/antigos".

### E2 — As 8 bombas

- `BombArtSetup` monta as duas folhas da D-380 com os 8 desenhos (8 × 48 px, ordem da D-240). A `bombs.png` leva embaixo de cada bomba a sombra do `icon_bomb` antigo (`#202E37`, 2 linhas, 2 px abaixo do desenho, na largura dele); nos desenhos que encostam no pé do quadro (o Barril), o desenho sobe o que precisar. A `bombs_flight.png` sai sem sombra. Sem os 8 arquivos, continua gerando como antes.
- A faixa, a linha Bomba do descanso e os menus continuam lendo a `bombs.png`; o voo (`BombSetup`, `bombSheet`) passa a ler a `bombs_flight.png`.
- O tamanho de cada bomba no voo é conferido, porque a Dinamite e o Barril são mais altos que as bolas.
- Fecha o item 1 da [lista de ajustes](Ajustes%20do%20v8%20-%20lista.md).

### E3 — Cristais com o chãozinho (e o tier 2 guardado)

- `CrystalSheetSetup`: a folha nova (`crystals`, 128×160, com a terra) no lugar da `crystals_v8.png`, como está no arquivo (D-381). A peça do cristal (`DescentPiece`) sobe o pé para a base da terra e a sombra oval sai.
- O raro dourado (D-302) é gerado de novo a partir da linha azul da folha nova, com a terra junto.
- `crystal_tier2.png` com 5 linhas pela troca de rampa (D-386), guardada para o bloco 6.
- DBG → Andar → "Cristal: com terra/antigo".

### E4 — Chão e parede dos andares 1–10 e o escurecimento

- `BiomeArtSetup`: o bioma 1 usa o `ground_01_set`. O chão é a faixa dos tiles 2–7 (beira, transição, miolo repetido, transição, beira), no lugar de `a…e`, e a parede são os tiles 0–1, no lugar da rocha tingida. A linha (o tom) vem do andar (D-382).
- `DescentStage`: um fator de luz por andar (−3%/andar nos andares 1–10) no chão, na parede e na névoa (os cristais e a terra deles não escurecem, D-381), trocado durante a transição. O andar 11 é conferido contra o 10.
- DBG → Câmera → "Chão: novo/antigo". O "Bioma" do DBG continua.

### E5 — A tela do descanso

- `RestShopScreen`/`RestSetup`: a arte do `rest_screen` em 4× no lugar do fundo desfocado e das letras, com o resto da tela em `#090A14`, fade de entrada e saída, e o toque pula (D-383).
- DBG → Dia → "Descanso: arte nova/antiga".

### E6 — O anão do Apellon

- `DwarfArtSetup`: importa o `miner_sheet` (quadros de 36×48) e monta as listas de quadros da corrida (0–12) e do golpe (13–17, impacto no 16) (D-384). O `DescentStage` passa a aceitar a folha numa linha só e a altura do corpo nos pixels dela.
- DBG → Câmera → "Anão: Apellon/PixelLab/64px" (no lugar do "Anão 64px"). O padrão fica com o Apellon depois do seu teste.

### E7 — A parede da descida (regra nova, D-385)

- **Núcleo:** `MiningRules` ganha a parede (`floorWallLifeFactor`: 2 no `Balance_GDD_v84` e 0 nos antigos, que seguem sem parede). Ao tocar DESCER (ou no avanço automático), a simulação põe à frente um alvo "parede" com vida = 2 × a vida do cristal base do andar atual; o anão corre até ele e bate como num cristal: cada golpe paga o dano em lascas (M9k), o crítico vale e a bomba atinge (a % sobre a vida dela). A quebra começa a transição de andar. A parede não conta na barra, não é raro nem tier e não sorteia nada.
- **Save:** a parede pela metade (a vida que falta) é gravada, como o cristal da fila; fechar o app no meio e voltar mantém a parede.
- **Offline (`OfflineMining`):** cada andar descido com o avanço automático custa também a parede: os golpes do estagiário pela vida dela (com o dano médio do crítico, M9l) e as lascas dela × a Mineração dele. Os andares pulados no começo do dia (bloco 7) não têm parede.
- **Apresentação:** a parede (o `crystal_wall` recolorido pela cor do cristal do bioma) aparece à frente, de lado a lado do corredor; a cada golpe, o brilho e as lascas do cristal rachando (D-303) e o número do dano; na quebra, os estilhaços. O desenho tem um quadro só: as rachaduras da parede vão para a lista de ajustes, para o Apellon.
- **DBG → Andar:** "Parede na descida: sim/não" (desligada, volta ao DESCER direto) e "Quebrar parede" (para não esperar os golpes). O `DBG → Offline` mostra quantas paredes entraram na conta.
- [Guia de Balanceamento](../Guia%20de%20Balanceamento.md): a parede como fonte de lascas e de tempo por andar, online e offline.

### E8 — Documentos e conferência

- [Direção de Arte e Assets](../design/Direcao%20de%20Arte%20e%20Assets.md) (cada arte nova e de onde veio), README, Roadmap, docs/README, `CREDITS.md` (a arte do Apellon) e as decisões novas.
- Capturas de cada etapa no Editor e uma subida do andar 1 ao 12 no Moto G75 (o escurecimento, a parede e o ritmo do anão).
- O que ficou para o Apellon (as Zs à parte, as rachaduras da parede, o corte do anão) vai para a lista de ajustes.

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
| E0 a E8 | — | — |
