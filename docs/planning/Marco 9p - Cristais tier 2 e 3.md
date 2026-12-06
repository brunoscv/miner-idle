# Marco 9p — Os cristais tier 2 e tier 3

> Plano de 2026-12-06, **aprovado no mesmo dia** com as seis recomendações (P1…P6 → D-411…D-416). É o **bloco 6** da [Análise do GDD v8.4](Analise%20-%20GDD%20v8.4.md) §2 e §6, depois do [M9n](Marco%209n%20-%20Bomba%20do%20v8.4.md) e do [M9o](Marco%209o%20-%20Raro%20e%20anuncios%20do%20v8.4.md) (fechados em 2026-12-06, D-409, D-410). Base: GDD v8.4 ([`docs/GDD_Idle_Miner v84.pdf`](../GDD_Idle_Miner%20v84.pdf), §3.1) e as decisões **D-349** (o sorteio, as faixas, o dobro de lascas, o raro sempre base, a bomba sobre a vida de cada um, a arte provisória), **D-348** (a lasca voa a cada golpe), **D-357** (a carta Cristais ×2), **D-385** (a parede da descida, que não é tier) e **D-386** (o tier 2 nas 5 cores, 1,5× na tela).
>
> **Os testes ficam para o fim de todo o v8.4** (pedido do Bruno em 2026-11-25): cada etapa só precisa compilar; os testes novos dos tiers e os que mudarem (offline, barra do andar) entram na bateria do fim.

## Objetivo

**A fila de cristais deixa de ser toda igual.** De vez em quando vem um cristal maior (tier 2) ou um bem maior e mais escuro (tier 3). Eles demoram mais para quebrar, pagam as lascas do dano como os outros e, **na quebra, pagam a vida inteira de novo**. Na barra do andar valem **4** (tier 2) e **10** (tier 3). Quanto mais fundo, mais deles; do andar 60 em diante, o cristal comum vira o tier 2.

**Para você:** num save novo, ver um tier 2 e um tier 3 na fila logo nos primeiros andares; quebrar um e ver a barra pular 4 ou 10 e o estouro de lascas na quebra; ir ao andar 60 e ver a fila sem nenhum cristal comum.

## As regras (o que já está decidido)

| | Tier 2 | Tier 3 |
|---|---|---|
| Vida | **2×** a do cristal base do andar | **4×** |
| Lascas | o dano de cada golpe (como hoje, D-348) **+ a vida inteira de novo na quebra**, com o multiplicador da hora | igual |
| Conta na barra do andar | **4** (a sobra além do requisito se perde, como hoje) | **10** |
| Chance (D-349) | andar 1–19: 20% · 20–49: 40% · 50–59: 80% · **60+: substitui o base** | 1–30: 10% · 31–50: 20% · 51–80: 40% · 81+: 50% |

- **O sorteio (D-349):** primeiro o tier 3; se não saiu, o tier 2 no que sobrou; o resto é base. No andar 55: tier 3 = 40%, tier 2 = 60% × 80% = 48%, base = 12%. No 60+, o "base" é o tier 2 (o tier 3 continua sorteando).
- **O raro é sempre base** (D-349): o cristal que vira raro não sorteia tier.
- **A bomba** tira a % da vida máxima **de cada** cristal (D-349): a Pequena no andar 6 (104%) quebra um tier 2 pela metade.
- **A parede da descida não é tier** (D-385): continua 2× o base, não conta na barra.
- **A carta Cristais ×2** (D-357) multiplica o que a quebra conta (P2).
- **Tudo no balanço:** as chances, as faixas, os fatores de vida e o peso na barra entram no `Balance_GDD_v84` por um passo novo do setup (`EnsureGddV84Tiers`, idempotente). Os balanços antigos (o `Balance_GDD_v8` e antes) ficam sem tiers.

**Conta rápida do começo:** no andar 1 o requisito é 5 cristais (`andar × 5`); um tier 3 (10% de chance) fecha o andar sozinho e um tier 2 vale quase o andar inteiro. É o que o GDD pede; a subida da E3 diz se o começo fica rápido demais (ver Riscos).

## Perguntas para o Bruno

| # | Pergunta | **[REC]** |
|---|---|---|
| **P1** (D-411) | **O tamanho e a cara na tela.** A D-386 diz 1,5× para o tier 2. E o tier 3? A arte dele não existe (o `crystal_wall` é da parede da descida). | **Tier 2 a 1,5×** (o `crystal_tier2_colors` do Apellon, nas 5 cores do bioma). **Tier 3 a 1,8×**, gerado do tier 2 com a rampa **mais escura** e um brilho roxo leve, até o Apellon desenhar (D-349). Não uso o `crystal_wall` para o tier 3: o jogador confundiria com a parede da descida. O espaço entre os cristais não muda; o mockup da E0 mostra se um tier 3 encosta no vizinho. |
| **P2** (D-412) | **A carta Cristais ×2 com um tier:** o tier 3 conta 10 ou 20? | **Multiplica: 20** (a carta diz "cada quebra conta 2×"; o tier 2 vira 8). A sobra se perde do mesmo jeito. |
| **P3** (D-413) | **As rachaduras.** O desenho do tier 2 tem um quadro só (sem os 4 estágios do cristal comum). | **Sem rachadura por enquanto:** o tier racha só com o brilho do golpe e as lascas, como a parede da descida (item 25 da lista de ajustes). Pedir ao Apellon os estágios do tier 2 e o tier 3 (vai para a lista de ajustes). |
| **P4** (D-414) | **A quebra de um tier na tela:** como mostrar o pagamento da vida de novo e o pulo na barra? | **Um estouro de lascas na quebra** (até 3 lascas voando, como a bomba, D-374) e o número da barra **pulando de uma vez** ("+4" / "+10" pequeno ao lado da barra, 0,8 s). Sem texto grande no meio da tela. |
| **P5** (D-415) | **O offline com tiers.** O offline calcula os cristais quebrados pela média do andar. | **Pela média do andar:** com as chances do andar, a média de golpes por cristal, de lascas por cristal (as do dano + a vida de novo) e do quanto cada quebra conta na barra. Sem sorteio no offline (é como o crítico médio do estagiário, D-368). O resumo do "Bem-vindo de volta" não muda. |
| **P6** (D-416) | **A fila não fica no save** (só a parede da descida fica). Fechar e abrir o jogo sorteia a fila de novo: um tier 3 pela metade pode voltar como base cheio, e o contrário. | **Aceitar** (é o que já acontece com o cristal comum pela metade). Guardar a fila no save é um marco à parte, se um dia pesar. |

## Etapas

Cada etapa termina com o jogo rodando. Sem testes novos até a bateria do fim; cada etapa compila no batch do setup (`[Setup]` sem `error CS`).

### E0 — Mockups

- A fila com um tier 2 e um tier 3 nos andares 3, 25 e 60 (o tamanho do P1, as cores do bioma, se encostam no vizinho).
- A quebra de um tier: o estouro de lascas e o "+10" ao lado da barra (P4).
- Sobre capturas reais do jogo, em `tools/ci/out/m9p-e0-*.png`, para você aprovar antes da E2.

**Como ficou (2026-12-06):** sobre a captura real do andar 12 (`m9o-e2-andar12`), com a arte de verdade no lugar do cristal.

- `m9p-e0-fila.png`: base, tier 2 (1,5×, o desenho do Apellon a 1:1 com os pixels do base) e tier 3 (1,8×) com o anão atrás, para ver o tamanho. O tier 3 não encosta no anão nem nas paredes do corredor.
- `m9p-e0-quebra.png`: o tier 3 quebrando, com o clarão roxo, 3 lascas voando e "+10" ao lado do PRÓXIMO ANDAR (de 0/60 para 10/60).
- `m9p-e0-cores.png`: o tier 2 do Apellon nas 5 cores e o tier 3 gerado, embaixo. O tier 3 sai de `tools/art/m9p_tier3.py` (o cristal mais escuro e puxado para o roxo, os riscos de brilho claros, um contorno roxo meio transparente; a terra igual).

### E1 — O núcleo: sorteio, vida, lascas e barra

- **`Crystal`** ganha `Tier` (1, 2, 3): a vida e o valor saem do fator do tier na criação. `CrystalTrack.Add` sorteia o tier pelo andar (um gancho `RollTier`, ao lado do `RollRare`); o raro não sorteia; `SpawnAt` e `AddWall` não sorteiam.
- **`CrystalTiers`** (Núcleo, nas regras): as faixas e chances por tier, o fator de vida (2, 4) e o peso na barra (4, 10). `ChanceAt(andar)` devolve as chances já combinadas (tier 3 primeiro).
- **Um sorteio só dele:** um `IRandom` próprio (`TierSeed` no `MiningRunner`), para não mexer na sequência do crítico nem do raro (os testes de hoje continuam com as mesmas cartas).
- **A quebra:** `BreakReward` paga a vida máxima × o multiplicador num tier 2 ou 3 (com o `PaysPerHit`); `RegisterBreakOf` soma `peso do tier × carta` na barra (P2). A bomba e o golpe não mudam (a % e o `PayHit` já valem por cristal).
- **O offline** (`OfflineMining`): golpes, lascas e peso na barra pela média das chances do andar (P5).
- **O setup** (`EnsureGddV84Tiers`): grava as faixas, as chances e os fatores no `Balance_GDD_v84`; os balanços antigos ficam sem tiers.
- **DBG → Cristal:** "Próximo: tier 2 / tier 3" (força o próximo da fila), "Tiers: ligados/desligados" e, no alto, as chances do andar ("T3 10% · T2 18% · base 72%").

**Como ficou (2026-12-06):** compila (Editor, EditMode, PlayMode); o setup ainda não rodou (o Editor estava aberto).

- `CrystalTiers` (Núcleo): as faixas e chances por tier, o fator de vida e o peso na barra; `ProbabilityAt(tier, andar)` com o sorteio de cima para baixo, `Roll` e `Average` (para o offline). Conferido fora do Unity: andar 1 = T3 10%, T2 18%, base 72%; andar 25 = 10/36/54; andar 55 = 40/48/12; do 60 em diante, sem base; 100 mil sorteios no 55 dão 40,2/48,1/11,8%.
- `Crystal` ganhou `Tier` e `BarWeight`; a fila sorteia o tier de cada cristal que nasce e não é raro (`RollTier`), com a vida e as lascas do andar × o fator. O raro e a parede da descida são sempre base.
- **Um sorteio só dos tiers** (`TierSeed` no `MiningRunner`): o crítico e o raro seguem com as mesmas sequências.
- **A quebra:** um tier paga de novo a vida inteira × o multiplicador de agora; a barra soma `peso × carta Cristais ×2` (D-412). O golpe e a bomba não mudaram (a % e o pagamento por golpe já valem por cristal).
- **O offline** (`OfflineMining.FloorAverages`, D-415): o tempo por cristal, as lascas e o peso na barra pela média das chances do andar. Sem tiers, a conta é a de antes.
- **O balanço:** `crystalTiers` no `MiningRulesAsset`, com as faixas no Inspector; `EnsureGddV84CrystalTiers` grava o v8.4 só com a lista vazia. Os balanços antigos ficam sem tiers.
- **DBG → Andar** (e não um menu Cristal novo): "Tier 2 · 18%" e "Tier 3 · 10%" trocam o próximo cristal da fila (o primeiro que não é o alvo do anão) por um daquele tier, inteiro, com a chance do andar no rótulo; "Tiers: sim/não" liga e desliga o sorteio. O menu ganhou uma fileira.
- **O ritmo:** a média do peso na barra é 2,44 por cristal nos andares 1–19 (2,98 no 20, 6,04 no 55, 7 no 81+): os andares fecham com bem menos cristais. É o que o GDD pede; a subida diz se pesa.
- **Até a E2:** o tier aparece com o desenho do cristal base (mesmo tamanho); só a vida, as lascas e a barra mostram a diferença.

### E2 — Na tela

- **`DescentStage`:** o tier 2 com o `crystal_tier2_colors` (a linha do bioma) a 1,5×; o tier 3 com a folha gerada (`crystal_tier3_colors.png`, pelo setup) a 1,8×; sem rachadura (P3), com o brilho do golpe.
- **A quebra:** o estouro de até 3 lascas (P4) e o "+4"/"+10" ao lado da barra do andar (`FloorBar`, `NextFloorButton`).
- **O alvo e a bomba:** o anão para no tamanho certo (o tier maior não pode ficar com o anão "dentro" do desenho); o voo da bomba mira o centro do tier.

**Como ficou (2026-12-06):** compila (Editor, EditMode, PlayMode); o setup ainda não rodou (o Editor estava aberto).

- **A fila:** o tier 2 usa o `crystal_tier2_colors` do Apellon e o tier 3 o `crystal_tier3_colors` gerado (`tools/art/m9p_tier3.py`, o mesmo do mockup), na linha da cor do bioma; 1,5× e 1,8× o tamanho do base (`tier2Scale`, `tier3Scale` no `DescentStage`, para ajustar sem código). O raro e a parede não mudam. Sem a folha, o tier aparece como um base.
- **O golpe:** sem rachadura (D-413), o tier brilha e solta as lasquinhas a cada golpe, como a parede da descida.
- **A quebra** (D-414): 3 lascas voam de pontos espalhados sobre o tier até o LASCAS (a vida paga de novo); o tier 3 tem também um clarão roxo. O "+4"/"+10" (vezes a carta Cristais ×2) aparece em âmbar no canto de cima do Próximo Andar, à esquerda do selo AUTO, e some em 0,8 s. O texto vem do `FeedbackTexts` (`+{0}`).
- **O setup:** importa a folha do tier 3 como pixel art, liga as duas folhas no `DescentStage` e cria o "+N" no Próximo Andar (`NextFloorSetup.EnsureTierGain`).
- **Não conferido na tela** (sem Play com o Editor aberto): se o tier 3 a 1,8× fica bem com o anão parado na frente dele, e se o "+10" cabe ao lado do AUTO. Os dois se ajustam por número (o tamanho no Inspector do `DescentStage`, a posição no setup).

### E3 — Documentos e conferência

- [Guia de Balanceamento](../Guia%20de%20Balanceamento.md) §4.1 (os tiers, as faixas, os fatores) e §4.5 (o offline pela média).
- README, Roadmap, a análise do v8.4 (§6, bloco 6) e as decisões novas no [Decisões e Riscos](Decisoes%20e%20Riscos.md); os pedidos de arte na [lista de ajustes](Ajustes%20do%20v8%20-%20lista.md).
- **A subida:** save novo, sem DBG, do andar 1 ao 20 (pode ir junto da bateria do fim, como no M9n e no M9o).

## Como testar (Bruno) — ao fim de cada etapa

Cena `Assets/_Project/Scenes/Game.unity`, Play no Editor (ou `Tools → Miners Idle → Build → Rodar no celular (Android)`). Antes, `DBG → Save → Apagar save`.

**E1**

1. `DBG → Cristal → Próximo: tier 3` e quebre: a barra do andar 1 enche de uma vez (10 ≥ 5), e as lascas da quebra somam a vida do cristal de novo (o HUD pula na quebra).
2. `DBG → Andar → Ir ao andar 25`: o alto do DBG mostra "T3 10% · T2 36% · base 54%"; a fila tem tiers misturados.
3. `DBG → Andar → Ir ao andar 60`: nenhum cristal base na fila (só tier 2 e 3, e o raro).
4. Com a carta Cristais ×2 (`DBG → Bônus → Cristais`), um tier 2 soma 8.
5. `DBG → Offline` de 1 h no andar 25: o "Bem-vindo de volta" mostra mais lascas e mais andares que antes dos tiers.

**E2**

1. Na fila, o tier 2 maior na cor do bioma e o tier 3 maior ainda e mais escuro; o anão para na frente deles sem entrar no desenho.
2. Quebre um tier 3: o estouro de lascas e o "+10" ao lado da barra.
3. Com a bomba (andar 5+), ela voa para o meio do tier e tira a % da vida dele.

**E3**

1. Save novo, sem DBG, do andar 1 ao 20. Anote se os tiers aparecem demais no começo.

## Critério de pronto

- No `Balance_GDD_v84`, os cristais sorteiam o tier pelas faixas da D-349 (tier 3 primeiro), com vida 2× e 4×, a vida paga de novo na quebra e o peso 4 e 10 na barra; do 60 em diante, sem base.
- O raro é sempre base; a parede da descida não muda; a bomba vale sobre a vida de cada um.
- O offline conta os tiers pela média.
- A tela mostra o tier 2 e o tier 3 diferentes do base, com a quebra e o pulo na barra.
- Os balanços antigos continuam sem tiers.
- Compila; a bateria de testes fica para o fim do v8.4.
- Guia de Balanceamento, README, Roadmap, análise e decisões atualizados.

## Riscos

- **O começo fica rápido demais.** No andar 1, 28% dos cristais são tier 2 ou 3 (10% tier 3, 18% tier 2), e um tier 3 fecha o andar sozinho. Com o avanço automático no 3 (D-367), os 10 primeiros andares podem passar voando. É o que o GDD pede; se pesar, a mudança é de número (a faixa do 1–19), com decisão registrada.
- **Tier 3 a 1,8× na fila apertada** (o espaço entre cristais é fixo e o Atalho o diminui). O mockup da E0 mostra; se encostar, o tamanho cai para 1,6×.
- **O offline pela média** dá um número um pouco diferente do jogo aberto (sem a sorte de vir um tier 3 logo). Aceitável, como o crítico médio.
- **Testes que quebram** (a barra do andar, o offline, as lascas na quebra). Combinado: bateria do fim, corrigidos para medir o v8.4.

## Fora deste marco

- A arte definitiva do tier 2 com rachaduras e a do tier 3 (Apellon).
- Guardar a fila no save (P6).
- A automação e a progressão (bloco 7): bomba e compra automáticas, pular andares no começo do dia, a lista dos marcos.

## Esforço

| Etapa | Horas |
|---|---|
| E0 | 1–2 |
| E1 | 4–6 |
| E2 | 3–4 |
| E3 | 1 |

Total: **~9–13 h**.

## Estado

| Etapa | Estado | Notas |
|---|---|---|
| Plano | ✅ aprovado em 2026-12-06 ("aprovo as 6"): P1…P6 → D-411…D-416 | — |
| E0 Mockups | ✅ aprovada em 2026-12-06 ("Aprovo, faz a E2") | `tools/ci/out/m9p-e0-fila.png`, `-quebra.png`, `-cores.png` |
| E1 O núcleo | 🔶 feita em 2026-12-06 | Compila; falta rodar o setup (Editor aberto). Ver "Como ficou" na E1 |
| E2 Na tela | 🔶 feita em 2026-12-06 | Compila; falta rodar o setup e ver no Play. Ver "Como ficou" na E2 |
| E3 Documentos e conferência | 🔶 Guia de Balanceamento (§4.1, §4.5) feito em 2026-12-06 | Falta o README/Roadmap ao fechar; a subida vai para a bateria do fim |
| **Marco** | ⏳ | Testes automáticos na bateria do fim do v8.4 |
