# Marco 9n — A bomba do v8.4

> Plano de 2026-12-01, **aprovado no mesmo dia** com as cinco recomendações (P1…P5 → D-395…D-399). É o **bloco 4** da [Análise do GDD v8.4](Analise%20-%20GDD%20v8.4.md) §6, depois do [M9l](Marco%209l%20-%20Estagiario%20offline.md) (D-387) e do [M9m](Marco%209m%20-%20Arte%20nova%20do%20Apellon.md) (D-389). Base: GDD v8.4 ([`docs/GDD_Idle_Miner v84.pdf`](../GDD_Idle_Miner%20v84.pdf), §3.4, §4.2, §4.3) e as decisões **D-350** (1 cristal no tier 1, a tela toda no tier 2; provisório até o Apellon responder a P4), **D-351** (a permanente Bomba: a Pequena de graça no andar 5, 7 compras a `10 + 3^(n−1)`, a 4ª pede o andar 50), **D-352** (a força `% da bomba − 1% × andar`) e **D-369** (a permanente entra aqui; o Bombardeador já entrou no M9j).
>
> **Os testes ficam para o fim de todo o v8.4** (pedido do Bruno em 2026-11-25): cada etapa só precisa compilar; os testes da bomba (`BombTests`, `BombFlowTests`, `BackAndBombTests`) são corrigidos na bateria do fim para medir o v8.4.

## Objetivo

**A bomba vira uma recompensa de andar e começa quebrando tudo.** Ela não existe no começo do jogo: aparece no **andar 5**, já com a Pequena. No início ela tira **mais que a vida inteira** do cristal (a Pequena tira 110%) e perde **1% por andar**, então nos primeiros andares cada bomba é uma quebra garantida, e lá embaixo ela vira ajuda. No tier 1 ela acerta **um cristal**; as bombas do tier 2 (da Dinamite em diante, que pedem o andar 50) acertam **todos os cristais da tela**.

**Para você:** começar um save e ver que não há bomba; chegar no andar 5 e ver a bomba aparecer; lançar e ver o cristal da frente quebrar de uma vez; descer e ver a % cair; comprar bombas no descanso até a 4ª pedir o andar 50; com a Dinamite, ver a explosão pegar a fila inteira.

## O que muda (e o que fica)

| Peça | Hoje (v8.2, também no M9j–M9m) | No 9n (v8.4) |
|---|---|---|
| **Quando aparece** | desde o começo, a Pequena de graça (D-255) | **no andar 5** (pelo recorde, para sempre, como os outros marcos); antes disso não há faixa da bomba (D-351) |
| **Força** | 10% · 20% · 30% · 40% · 50% · 60% · 70% · 100% da vida máxima (D-240) | **110% · 120% · 130% · 140% · 150% · 160% · 170% · 190%**, menos **1% por andar** (D-352): a Pequena no andar 1 = 109%, no 11 = 99%, no 100 = 10% |
| **Alvo** | todos os cristais até 3,5 m (D-307, D-324) | **tier 1 (Pequena a Normal Vermelha): 1 cristal**; **tier 2 (Dinamite a Barril): todos até 3,5 m**, como hoje (D-350) |
| **Permanente Bomba** | `10 + 2^(n−1)`: 11, 12, 14, 18, 26, 42, 74 (D-255) | **`10 + 3^(n−1)`: 11, 13, 19, 37, 91, 253, 739**; da **4ª compra** (Dinamite) em diante pede o **andar 50** (D-351) |
| **Barra do andar** | tracinhos nos andares 3, 10, 15, 20… | **mais o 5 e o 50** (a bomba e o tier 2) |

Ficam **como estão**: o lançamento (deslizar ou tocar, D-310, D-333), a carga de 5 s com o Bombardeador (M9j), o voo de 0,4 s, o alcance de 3,5 m (D-324), a bomba não pegar crítico nem bônus no dano (D-255) e pagar lascas pelo dano com o multiplicador (D-373), a bomba atingir a parede da descida (D-385), a arte das 8 bombas (M9m) e os balanços antigos (`Balance_GDD_v8` e antes: a bomba do v8.2, para comparar).

## As regras (o que já está decidido)

- **Liberada no andar 5 (D-351):** pelo recorde (`DeepestFloor`), como o avanço automático do andar 3 (D-253). Antes disso, `HasBomb` é falso: sem faixa, sem carga, sem lançamento. Ao chegar no 5, a bomba entra **cheia** (como no começo da run, D-313).
- **A força (D-352):** `fração = base − 0,01 × andar em que o anão está`. A base vem da bomba em uso (1,1 … 1,9). O jogo tem 100 andares (`caveCount`), então a menor força possível é a Pequena no andar 100 (10%); um piso de 1% fica no código só de guarda, para nunca dar zero ou negativo.
- **Mais de 100% (D-352):** o dano é `vida máxima × fração`; com mais de 100%, o cristal quebra inteiro. As lascas pagam só a vida que restava (`PayHit` já usa `min(dano, vida que restava)`, D-373), então a sobra não vira lasca.
- **O alvo (D-350):** tier 1 acerta **um** cristal; tier 2 acerta todos no alcance. Os campos novos no balanço dizem a partir de qual bomba é área; os balanços antigos continuam com área sempre.
- **A permanente (D-351):** o custo vira `10 + 3^(n−1)`; a compra que leva à Dinamite (a 4ª) e as seguintes pedem o recorde no andar 50. O nível 0 continua sendo a Pequena, de graça, mas só vale depois do andar 5.
- **Tudo no balanço:** os andares (5 e 50), a perda por andar (0,01), o piso (0,01) e a bomba a partir da qual é área (a 5ª, índice 4) entram como campos do `MiningRulesAsset`. O setup preenche no `Balance_GDD_v84` (passo novo, só se ainda estiver com os valores do v8.2), como fez com o `internOfflineOnly` no M9l.

## Perguntas para o Bruno

| # | Pergunta | **[REC]** |
|---|---|---|
| **P1** (D-395) | **O que liga a área:** a bomba em uso ser do tier 2 (a Dinamite em diante, comprada depois do andar 50) ou só chegar no andar 50? | **A bomba em uso.** O GDD diz que "uma melhoria" leva a bomba para a tela toda; a compra da Dinamite é essa melhoria. Chegar no 50 libera a compra, e a área vem com ela. |
| **P2** (D-396) | **Qual é o "1 cristal"** do tier 1? | **O alvo do anão** (o cristal que ele está picando ou para onde corre). Sem alvo, o primeiro da fila no alcance de 3,5 m; sem nenhum no alcance, a bomba espera cheia, como hoje. Com a parede da descida na frente, o alvo é a parede (D-385). |
| **P3** (D-397) | **Antes do andar 5**, o que o jogador vê da bomba? E ao chegar no 5? | **Nada no HUD** antes do 5 (a faixa da bomba some), e na loja do descanso as linhas **Bomba** e **Bombardeador** ficam trancadas com "Libera no andar 5" (o Bombardeador não serve sem bomba). **Ao chegar no 5 pela primeira vez**, a faixa aparece cheia, piscando, com um texto curto "Bomba liberada! Deslize →" (ou "Toque", pelo ajuste) até o primeiro lançamento. A placa dos marcos na transição (D-363) é do bloco 7. |
| **P4** (D-398) | **Como a loja mostra a força**, se ela muda a cada andar? | **A força no andar de agora:** "109% » 119%" no andar 1, "98% » 108%" no 12; embaixo, menor, "−1% por andar". Na 4ª compra antes do 50: trancada, "Dinamite: libera no andar 50". O DBG → Bomba mostra a força de agora e se o alvo é 1 cristal ou a tela. |
| **P5** (D-399) | **Quem já tem bombas compradas** no save (com o preço do v8.2)? | **Fica com o nível que tem.** Os saves são de teste, e a subida do v8.4 já sugere recomeçar (D-367). Se o recorde não chegou no 5, a bomba fica escondida até lá, com o nível guardado; um nível acima da Normal Vermelha sem o andar 50 continua valendo (não tiramos o que foi comprado). |

## Etapas

Cada etapa termina com o jogo rodando. Sem testes novos até a bateria do fim; cada etapa compila no batch do setup (`[Setup]` sem `error CS`).

### E1 — O núcleo: força, alvo e liberação

- `BombRules`: aceita frações acima de 1 (até 2) e ganha os campos da P1–P3: o andar que libera (5), a perda por andar (0,01), o piso (0,01) e a bomba a partir da qual é área (índice 4). `FractionAt(índice, andar)` devolve a força já com o andar. `BombRules.None()` e os balanços antigos: andar 0 (sempre liberada), perda 0, área desde a primeira (o v8.2 como está).
- `MiningSimulation`: `IsBombUnlocked` pelo recorde; `HasBomb` só com ela liberada; a bomba entra cheia quando o recorde chega no andar. `BombFraction` com o andar de agora; o lançamento guarda a força do andar em que saiu (a explosão usa essa, mesmo se o andar trocar no ar; numa troca de andar ela some, como hoje). `CollectBombTargets`: tier 1 só o alvo (P2), tier 2 todos no alcance. `IsBombArea` para a tela e o DBG.
- `Permanents` / `PermanentRules`: a linha Bomba e a do Bombardeador trancadas antes do andar 5 e a compra da Dinamite em diante antes do andar 50. Hoje a tranca (`IsLocked`, `RequiredLevel`) é só pelo nível do Treinar; ela ganha a tranca por andar (`RequiredFloor`), com o recorde vindo do estado.
- **O setup** (`EnsureGddV84Bomb`): no `Balance_GDD_v84`, as frações 1,1 … 1,9, o custo `10 + 3^(n−1)` (crescimento 3), os andares 5 e 50, a perda e o piso. Só troca se ainda estiver com os valores do v8.2 (idempotente).

**Como ficou (2026-12-01):**

- `BombRules` aceita frações até 2 (`MaxFraction`) e ganha a perda por andar (`FloorDecay`) e o piso (`MinFraction`); `FractionAt(índice, andar)` = `max(piso, base − perda × andar)`. Sem perda (o v8.2), a base.
- Os andares ficaram nos marcos, junto dos outros do v8.4: `FloorMilestones` ganhou `BombFloor` (5), `BombTier2Floor` (50) e `BombTier2Level` (4, a Dinamite), com `IsBombUnlocked(recorde)`, `IsBombArea(bomba)` e `BombFloorFor(próxima bomba)`. Com tudo em 0 (os balanços de antes), a bomba existe desde o começo e é sempre em área. Os campos novos no `MiningRulesAsset`: `bombFloorDecay` e `bombMinFraction` no grupo da Bomba; `bombFloor`, `bombTier2Floor` e `bombTier2Level` com os marcos.
- `MiningSimulation`: `HasBomb` só com a bomba liberada (`IsBombUnlocked`, pelo recorde); `HasBombRules` diz se o balanço tem bomba. A carga começa cheia e não anda enquanto a bomba não existe, então ela aparece cheia no andar 5 (D-397). `BombFraction` usa o andar de agora, e a explosão usa a força do andar em que ela saiu. `IsBombArea`; no tier 1, `CollectBombTargets` pega só o alvo do anão (sem alvo, o primeiro da fila), se estiver no alcance (D-396). A prévia da linha Bomba mostra a força no andar de agora, também antes de a bomba aparecer.
- `Permanents`: a Bomba e o Bombardeador trancados antes do recorde no 5; a compra da Dinamite em diante, antes do 50 (`RequiredLevel` devolve o andar, como no Raro Dourado). Quem já tem o nível fica com ele (D-399). O `DBG → Bomba → Próxima` troca de bomba sem olhar a tranca, para testar.
- O setup gravou no `Balance_GDD_v84`: 1,1 1,2 1,3 1,4 1,5 1,6 1,7 1,9; perda 0,01; piso 0,01; andares 5 e 50; tier 2 a partir da 5ª bomba; a linha Bomba com crescimento 3 (11, 13, 19, 37, 91, 253, 739). Compila sem erro, e a segunda passada do setup não muda nada.
- A faixa da bomba já some antes do andar 5 (o `BombSlider` se esconde sem bomba). O aviso, a loja e a barra do andar são da E2.

### E2 — Na tela

- **HUD:** a faixa da bomba (`BombSlider`) já some sem bomba (E1). Ao chegar no 5 pela primeira vez, ela aparece cheia e pisca, com "Bomba liberada! Deslize →" (ou "Toque →") até o primeiro lançamento (texto no `FeedbackTexts`). O lembrete fica salvo, para não voltar a cada abertura.
- **Voo e explosão:** com 1 cristal, a bomba voa para ele e a explosão é a de um cristal (o `BombFlightView` já voa para a lista de alvos; a lista passa a ter um). Com a área, como hoje. O número de dano aparece no cristal atingido.
- **Barra do andar:** tracinhos no 5 e no 50 (os andares da bomba entram na lista do `FloorBar`).
- **Loja do descanso (P4):** a linha Bomba mostra a força no andar de agora ("109% » 119%") e "−1% por andar"; trancada antes do 5 ("Libera no andar 5"), e a 4ª compra antes do 50 ("Dinamite: libera no andar 50"). O Bombardeador trancado antes do 5. A loja rápida segue a mesma tranca.
- **DBG → Bomba:** o "Bomba: Pequena 10%" vira a força de agora ("Pequena 104% · 1 cristal" / "Dinamite 145% · tela"); um botão "Liberar (andar 5)" para testar sem subir.

**Como ficou (2026-12-02):**

- **O aviso fica dentro da faixa,** no lugar do "ARRASTE", e não acima dela: desde a D-340 a faixa fica embaixo, com o Descansar e o Próximo Andar logo em cima. O texto é "Bomba liberada! Deslize »" (ou "Toque »"); a seta virou "»" porque as fontes de pixel não têm "→". Ele pisca e o botão da bomba pulsa, da chegada no andar 5 até o primeiro lançamento.
- **O aviso fica no save** (`thrownBomb` na parte permanente, `PermanentState.HasThrownBomb`): não volta ao reabrir o jogo nem depois do descanso, e volta com Apagar save. Um save antigo, sem o campo, vê o aviso uma vez. Sem o marco no balanço (v8.2), não há aviso.
- **Barra do andar:** os tracinhos do 5 e do 50 vêm dos marcos (`FloorBar`); nos balanços antigos, 0, ficam de fora.
- **Loja do descanso:** antes do 5, a Bomba e o Bombardeador dizem "Libera no andar 5". A 4ª compra antes do 50 diz "Dinamite: libera no andar 50" (o nome vem da lista das bombas). A força no andar de agora ("Pequena 96% » 106%" no andar 14) ganha a linha "−1% por andar" embaixo; a perda vem do balanço (`PermanentPreview.PerFloor`), então os balanços antigos não mostram a linha. A loja rápida não tem as permanentes, então não muda.
- **DBG → Bomba:** o botão da bomba mostra o nome e a força em cima e o alvo embaixo ("Pequena 104%" / "1 cristal"); o **Liberar (andar 5)** põe o recorde no 5 e enche a bomba. O menu ganhou uma fileira.
- O voo para um cristal só já vinha da E1 (a lista de alvos tem um). Compila sem erro; a segunda passada do setup não muda a cena nem o catálogo. Setup novo: `BombV84Setup`.

### E3 — Documentos e conferência

- [Guia de Balanceamento](../Guia%20de%20Balanceamento.md): a bomba do v8.4 (a tabela de força por andar, os custos novos, a tranca do 5 e do 50, o alvo).
- README, Roadmap, a análise do v8.4 (§6, bloco 4) e as decisões novas no [Decisões e Riscos](Decisoes%20e%20Riscos.md).
- **A subida do Bruno:** save novo, sem DBG, do andar 1 ao 20, olhando quando a bomba chega e quanto ela ajuda. Anotar se 1 cristal por bomba pesa pouco depois do andar 10 (as notas vão para a lista de ajustes, para a bateria do fim).

## Como testar (Bruno) — ao fim de cada etapa

Cena `Assets/_Project/Scenes/Game.unity`, Play no Editor (ou `Tools → Miners Idle → Build → Rodar no celular (Android)`). Antes, `DBG → Save → Apagar save`.

**E1**

1. Save novo: nos andares 1–4 não há bomba (a faixa some sozinha, porque o `BombSlider` já se esconde sem bomba).
2. `DBG → Andar → Ir ao andar 5`: a bomba fica cheia; lance: o cristal da frente quebra inteiro, e só ele.
3. `DBG → Andar → Ir ao andar 30` e lance: a Pequena tira 80% (o cristal fica com um quinto da vida).
4. `DBG → Dia → +100 vermelhas`, descanse e compre a Bomba: 11, 13, 19; a 4ª fica trancada até o andar 50 (`DBG → Andar → Ir ao andar 50`), e custa 37.
5. Com a Dinamite (`DBG → Bomba → Próxima` até ela): a explosão pega todos os cristais da tela.

**E2**

1. Save novo: a barra do andar tem tracinhos no 5 e no 50.
2. Chegue no 5 (ou `DBG → Bomba → Liberar (andar 5)`): a faixa aparece cheia, com "Bomba liberada! Deslize »" piscando no lugar do "ARRASTE" e o botão pulsando; depois do primeiro lançamento o texto some e não volta ao reabrir o jogo nem depois de descansar.
3. Na loja do descanso: Bomba e Bombardeador com "Libera no andar 5" antes do 5; depois, a Bomba mostra a força do andar ("Pequena 96% » 106%" no andar 14) e "−1% por andar" embaixo; com 3 compras, a 4ª diz "Dinamite: libera no andar 50".
4. `DBG → Bomba` mostra a força de agora e, embaixo, "1 cristal" ou "tela"; mude de andar com o menu aberto e veja a % acompanhar.

**E3**

1. Save novo, sem DBG, do andar 1 ao 20. Anote se a bomba chega cedo ou tarde e se 1 cristal por bomba é pouco.

## Critério de pronto

- No `Balance_GDD_v84`, a bomba só existe a partir do recorde no andar 5, com a força `base − 1% × andar` (110% … 190%).
- O tier 1 acerta 1 cristal; o tier 2 acerta todos no alcance.
- A permanente Bomba custa `10 + 3^(n−1)` e a 4ª compra pede o andar 50; Bomba e Bombardeador trancados antes do 5.
- O HUD, a loja e a barra do andar mostram a liberação e a força; o DBG mostra a força e o alvo.
- Os balanços antigos continuam com a bomba do v8.2.
- Compila; a bateria de testes fica para o fim do v8.4.
- Guia de Balanceamento, README, Roadmap, análise e decisões atualizados.

## Riscos

- **A P4 da análise ainda está com o Apellon.** O "1 cristal no tier 1, a tela no tier 2" é provisório (D-350). Se ele responder outra coisa, muda o campo da bomba a partir da qual é área, sem código novo.
- **Do andar 5 ao 10, a bomba pode deixar o começo rápido demais:** a cada 5 s (ou 3 s com o Bombardeador), um cristal quebra inteiro. É o que o GDD pede; a subida da E3 diz se pesa.
- **Uma bomba que quebra na hora o alvo do anão** no meio do golpe: o caminho já existe (D-126, `Break(crystal, midSwing: true)`), mas agora vai acontecer em quase toda bomba. Olhar na E1 se o anão não fica parado nem bate no ar.
- **Testes da bomba quebram** (as %, o alvo em área, os custos, a bomba desde o começo). Combinado: bateria do fim, corrigidos para medir o v8.4.

## Fora deste marco

- As cartas do raro que carregam a bomba 1 s ou 2 s mais rápido (bloco 5, D-357).
- A bomba automática do andar 25 (bloco 7, D-353); o "Automática" do DBG continua só de teste.
- A bomba sobre os cristais tier 2 e 3 (bloco 6; a % já vale sobre a vida de cada um, D-349).
- A placa dos marcos na transição e a lista dos marcos (bloco 7, D-363).
- A bomba no offline (o estagiário não usa bomba, como hoje).

## Esforço

| Etapa | Horas |
|---|---|
| E1 | 4–5 |
| E2 | 3–4 |
| E3 | 1–2 |

Total: **~8–11 h**.

## Estado

| Etapa | Estado | Notas |
|---|---|---|
| Plano | ✅ aprovado em 2026-12-01 ("Aprovo as 5"): P1…P5 → D-395…D-399 | — |
| E1 O núcleo: força, alvo e liberação | ✅ feita em 2026-12-01, fechada em 2026-12-06 | Compila; o teste à mão e os testes automáticos na bateria do fim. Ver "Como ficou" na E1 |
| E2 Na tela | ✅ feita em 2026-12-02, fechada em 2026-12-06 | Compila; idempotente. Ver "Como ficou" na E2 |
| E3 Documentos e conferência | ✅ 2026-12-06 | Guia de Balanceamento (§4.6, §4.9), README, Roadmap, análise e decisões; a subida do 1 ao 20 vai para a bateria do fim |
| **Marco** | ✅ **fechado pelo Bruno em 2026-12-06 (D-409)** | Teste à mão, subida e testes automáticos na bateria do fim do v8.4 |
