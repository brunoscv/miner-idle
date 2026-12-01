# Marco 9l — Estagiário offline

> Plano de 2026-11-26, **aprovado no mesmo dia** com as duas recomendações (P1, P2 → D-377, D-378). É o **bloco 3** da [Análise do GDD v8.4](Analise%20-%20GDD%20v8.4.md) §6, depois do [M9k](Marco%209k%20-%20Lascas%20pelo%20dano.md) (aprovado, D-376). Base: GDD v8.4 ([`docs/GDD_Idle_Miner v84.pdf`](../GDD_Idle_Miner%20v84.pdf), §1, §4.1, §5) e as decisões **D-354** (o estagiário só no offline, fora da tela, com o crítico como média), **D-368** (a linha de Crítico dele entra aqui) e **D-360** (o anúncio que dobra a volta do offline).
>
> **Os testes ficam para o fim de todo o v8.4** (pedido do Bruno em 2026-11-25): cada etapa só precisa compilar; os testes do estagiário online são corrigidos na bateria do fim para medir o v8.4.

## Objetivo

**O estagiário vira o minerador de quando você não está.** Com o jogo aberto ele não aparece nem bate; as melhorias dele só valem no offline. Ele ganha a linha de **Crítico**, que no offline entra como média. Na volta, o "Bem-vindo de volta" ganha um segundo botão: ver um anúncio e **coletar em dobro**.

**Para você:** contratar o estagiário e ver que nada muda na tela; fechar o app (ou `DBG → Offline → Fora 1 h`) e ver o que ele trouxe; tocar no **×2** da volta, ver o anúncio simulado e receber o dobro.

## O que muda (e o que fica)

| Peça | Hoje (v8.2, também no M9j e M9k) | No 9l (v8.4) |
|---|---|---|
| **Estagiário na tela** | corre com o anão e bate no mesmo cristal (D-209, D-292) | **não aparece** e não bate (D-354) |
| **Lascas online** | o golpe dele paga (M9k) | nada: só o anão e a bomba pagam online |
| **Mineração dele online** | soma no multiplicador de lascas do anão (D-209) | **não soma**: as melhorias dele só valem no offline (D-354) |
| **Linha de Crítico dele** | não existe (D-167) | **nova**: `20 × 2,5^n`, +1% por nível, até 50 (50%) |
| **Crítico no offline** | não há | média: `dano × (1 + chance × 0,5)` (o ×1,5 de base, sem o Dedo Fogoso, D-354) |
| **Volta do offline** | COLETAR | COLETAR e **COLETAR ×2** com anúncio (D-360) |
| **Contratar** | 500 lascas, desde o andar 1 (M9j) | igual |
| **Começar o dia com ele** | o marco do andar 15 (M9j) | igual (ele começa contratado e trabalha no próximo offline) |

Ficam **como estão**: a conta do offline (corrida + golpes por cristal, os andares com o avanço automático, os raros dele, o teto de 4/6 h e as horas dos anúncios), o Treinar (+100% por nível, M9j), as cartas do raro que ainda estiverem ativas ao fechar (valem para ele até acabar, D-181, D-190) e os balanços antigos (`Balance_GDD_v8` e antes: o estagiário continua na tela, para comparar).

## As regras (o que já está decidido)

- **Fora da tela (D-354):** com o `Balance_GDD_v84`, o estagiário contratado não tem sprite, golpe, número de dano nem som. Um campo novo no balanço (`internOfflineOnly`) liga isso, como o `PaysPerHit` do M9k: os balanços antigos não mudam.
- **As melhorias dele só no offline (D-354):** a Mineração dele deixa de somar no multiplicador do anão com o jogo aberto. Online, quem multiplica as lascas é a Mineração do anão, o Coração Ardente e as cartas/anúncios.
- **Crítico dele (D-368, D-354):** chance = `0,01 × nível` (no máximo 50%). No offline, o dano dele vira `dano × (1 + chance × (1,5 − 1))`; com 50%, ×1,25. Só acelera a quebra: as lascas de cada cristal continuam a vida dele × a Mineração dele (M9k).
- **COLETAR ×2 (D-360):** um *Rewarded* com a sua própria *placement*; no jogo, o anúncio simulado de 30 s (D-218) até o SDK entrar.

## Perguntas para o Bruno

| # | Pergunta | **[REC]** |
|---|---|---|
| **P1** (D-377) | **Como o jogador sabe que o estagiário existe**, se ele não aparece? Sem nada na tela, "Contratar por 500" vira um mistério. | **Uma linha na LOJA, no topo da seção do estagiário:** "Ele minera enquanto você está fora." (texto em dados). A tela de sair do jogo já fala dele (`ExitGameScreen`), e o "Bem-vindo de volta" mostra o que ele trouxe. Nada no HUD: o HUD é do jogo aberto, e o estagiário agora é do fechado. |
| **P2** (D-378) | **O COLETAR ×2:** como fica o botão e o que ele dobra? | **Dois botões lado a lado** no "Bem-vindo de volta": **COLETAR** (como hoje) e **×2** com o ícone de AD, no estilo do botão AD que já existe. O ×2 abre o anúncio simulado; no RECOMPENSA, entra o dobro das lascas e o modal fecha sozinho. Dobra **só as lascas** (os andares descidos e os raros não). Se o app fechar no meio do anúncio, a volta continua esperando, sem perder nada (o pendente só sai no coletar). Sem limite por dia por enquanto: o limite, se precisar, vem com o SDK (bloco 5). |

## Etapas

Cada etapa termina com o jogo rodando. Sem testes novos até a bateria do fim; cada etapa compila no batch do setup (`[Setup]` sem `error CS`).

### E1 — O núcleo: ele só trabalha fora

- `MiningRules.InternOfflineOnly` (campo `internOfflineOnly` no `MiningRulesAsset`); o setup liga no `Balance_GDD_v84` (passo novo, só se ainda estiver desligado).
- `MiningSimulation`: com o campo ligado, o estagiário contratado não chega, não conta tempo e não bate (o `InternHitLanded` some com o jogo aberto). Contratar, demitir, o marco do andar 15 e as melhorias continuam iguais.
- `MinerStats`: com o campo ligado, a Mineração dele não soma no multiplicador do anão.
- **Crítico dele:** `UpgradeId.InternCritical` (no fim do enum, para não mexer no save) na árvore dele; `InternStats.CritChance`; o `OfflineMining` usa o dano médio. O setup cria a linha no `Balance_GDD_v84` (`20 × 2,5^n`, +0,01, até 50) e no catálogo da LOJA ("Crítico", em %).
- **DBG → Estagiário:** o "+1 nível" já sobe toda a árvore dele (passa a subir o Crítico também); o topo mostra a chance de crítico. O `DBG → Offline` mostra o dano médio.

**Como ficou (2026-11-26):**

- `MiningRules.InternOfflineOnly` (campo `internOfflineOnly` no balanço); o setup (`EnsureGddV84InternOffline`) ligou no `Balance_GDD_v84`. Com ele ligado, a simulação não conta o tempo do estagiário nem o faz chegar ou bater (`InternWorksOnline`); contratar, demitir, o marco do andar 15 e as compras seguem iguais. `MiningSimulation.IsInternOnScreen` fica pronto para a E2 esconder o sprite.
- `MinerStats`: com o campo ligado, a Mineração dele não soma no multiplicador do anão.
- **Crítico dele:** `UpgradeId.InternCritical` no fim do enum (o save guarda as linhas pelo nome), na árvore dele (`IsInternTree`), com `InternStats.CritChance` e `InternStats.OfflineDamage(crítico)` = `dano × (1 + chance × (1,5 − 1))`. O `OfflineMining` usa esse dano médio nos golpes por cristal (com as cartas por cima, como antes); a simulação passa o ×1,5 de base do balanço. O setup criou a linha no `Balance_GDD_v84` (`20 × 2,5^n`, +0,01, até 50) e no catálogo ("Crítico", "Chance {0} » {1}", com a arte do Crítico do anão); nos balanços sem a linha ela some.
- **DBG → Estagiário:** o resumo ganhou "Crítico N (x%)" e "médio offline" ao lado do dano. O "+1 nv melhorias" já sobe o Crítico junto. (O dano médio ficou aqui, e não no `DBG → Offline`: lá aparecem os golpes por cristal, que já usam a média.)
- O sprite dele ainda aparece até a E2 (parado, sem golpe).
- Compilado no batch do setup, sem `error CS`.

### E2 — Na tela: ele some

- `DescentStage`: com o campo ligado, o sprite dele não aparece (nem correndo, nem minerando). O `MiningFeedbackView` e o som já não recebem golpe dele.
- **LOJA:** a linha da P1 no topo da seção do estagiário (texto no catálogo). A prévia das linhas dele continua (dano, intervalo, Mineração, Crítico): é o que ele terá no offline.
- Conferir o texto da tela de sair do jogo (`ExitGameScreen`) e o do "Bem-vindo de volta" com o estagiário só offline.

**Como ficou (2026-11-26):**

- `DescentStage`: o sprite dele (e a sombra) só aparece com `IsInternOnScreen`, que no v8.4 é sempre falso. Nos balanços antigos ele continua correndo e batendo junto.
- **LOJA → ESTAGIÁRIO:** "Ele minera enquanto você está fora." no alto da aba (D-377), em texto discreto como o "Compre ao Descansar" das permanentes. O texto fica no catálogo (`internNote`); a `ShopView` só mostra quando o balanço tem o estagiário offline.
- **Dois textos que mentiam no v8.4:** a linha de contratar dizia "Um ajudante que minera junto" e virou "Minera enquanto você está fora" (é ela que se vê **antes** de contratar, onde a dúvida da P1 aparece primeiro); a tela de sair dizia "continua minerando com o jogo fechado" e virou "minera com o jogo fechado". O "Bem-vindo de volta" ("O estagiário trouxe") já estava certo.
- Compilado no batch do setup, sem `error CS`.

### E3 — COLETAR ×2

- Núcleo: `CollectOffline(multiplicador)`; o ×2 soma o dobro no saldo e nas lascas do dia.
- `OfflineReturnScreen`: o botão ×2 da P2 (montado pelo `OfflineReturnSetup`), que chama o `SimulatedAdScreen` e coleta em dobro no RECOMPENSA. Textos no `FeedbackTexts`.
- O `DBG → Bônus → Pular espera` (D-234) já serve para não esperar os 30 s.

**Como ficou (2026-12-01):**

- Núcleo: `MiningSimulation.CollectOffline(multiplicador)` (e o do `MiningRunner`, que grava na hora): com 2, entra o dobro das lascas no saldo e nas lascas do dia; os andares descidos e os raros já tinham entrado e não mudam. Sem volta pendente, nada.
- `OfflineReturnScreen`: o botão **×2** ao lado do COLETAR (madeira do botão AD, a TV e "×2" em âmbar), só no balanço com o estagiário só no offline (`InternOfflineOnly`, v8.4); nos antigos o COLETAR fica sozinho no meio. O ×2 tira o modal da frente e abre o `SimulatedAdScreen` com "Lascas em dobro: +N"; no RECOMPENSA coleta em dobro. Enquanto o anúncio passa, o modal não reabre.
- Fechar o app no meio do anúncio: a volta continua no save (só sai no coletar), então o modal reabre com o mesmo valor.
- Setup: `OfflineReturnSetup.EnsureDoubleButton` (roda depois do `AdSetup`, que cria o anúncio) põe a fileira centrada com os dois botões e os textos novos (`offlineCollectDouble`, `offlineDoubleRewardFormat`) no `FeedbackTexts`.

### E4 — Documentos e conferência

- [Guia de Balanceamento](../Guia%20de%20Balanceamento.md) §4.3 (a Mineração dele sai do multiplicador online), §4.4 (o estagiário só offline e a linha de Crítico) e §4.5 (o dano médio e o ×2); a Análise do v8.4 marcando o bloco 3.
- Uma subida do andar 1 ao 20 com o estagiário contratado cedo, fechando o app algumas vezes, para ver o peso do offline.

**Como ficou (2026-12-01):**

- Guia de Balanceamento: o cabeçalho com o bloco 3; §4.3 (o golpe que paga é o do anão e o da bomba; a Mineração dele fora do multiplicador online); §4.4 (o aviso do `Intern Offline Only` e a linha **Crítico dele**, com a média do offline e o código `InternStats.OfflineDamage`); §4.5 (o dano médio na conta e o COLETAR ×2).
- Análise do v8.4 §6: o bloco 3 com E1–E3 aprovadas.
- A **subida do Bruno** (andar 1 ao 20) feita em 2026-12-01: marco aprovado (D-387).

## Como testar (Bruno) — ao fim de cada etapa

Cena `Assets/_Project/Scenes/Game.unity`, Play no Editor (ou `Tools → Miners Idle → Build → Rodar no celular (Android)`). Antes, `DBG → Save → Apagar save`.

**E1**

1. `DBG → Estagiário → Contratar`: o contador de LASCAS só sobe com os golpes do anão (e da bomba). (O sprite dele ainda aparece até a E2, mas parado.)
2. Compre Mineração do estagiário (`DBG → Estagiário → +1 nível` algumas vezes) e vá ao andar 10 (`DBG → Andar`): um cristal inteiro (38,4 de vida) rende 38,4 × a Mineração do **anão**, sem a dele.
3. `DBG → Estagiário`: o "médio offline" sobe com o Crítico (com 50%, ×1,25 do dano); no `DBG → Offline`, "Fora 1 h" traz menos golpes por cristal e lascas = cristais × vida × Mineração dele.
4. A LOJA mostra a linha Crítico do estagiário (0% » 1%, custo 20).

**E2**

1. Antes de contratar: a linha Estagiário da LOJA diz "Minera enquanto você está fora".
2. Com ele contratado (`DBG → Estagiário → Contratar`), a tela só tem o anão: nada dele correndo, batendo, nem número de dano.
3. LOJA → aba ESTAGIÁRIO: "Ele minera enquanto você está fora." no alto, antes das linhas dele.
4. Voltar do Android (ou Esc no Editor) até a tela de sair: "O estagiário minera com o jogo fechado: até 4 h de offline."

**E3**

1. `DBG → Offline → Fora 1 h` com o estagiário: o "Bem-vindo de volta" mostra COLETAR e ×2.
2. Toque em ×2: o anúncio simulado abre; `DBG → Bônus → Pular espera` e RECOMPENSA: entra o dobro do que dizia o modal, e ele fecha.
3. Repita e feche o app no meio do anúncio: ao abrir, a volta continua lá, com o mesmo valor.
4. COLETAR simples continua entrando o valor normal.

**E4**

1. Save novo, sem DBG, do andar 1 ao 20, contratando o estagiário quando der e fechando o app de vez em quando. Anote se o offline pesa demais ou de menos.

## Critério de pronto

- No `Balance_GDD_v84`, o estagiário não aparece nem bate com o jogo aberto, e a Mineração dele não soma online.
- A linha de Crítico dele existe, compra e acelera o offline pela média.
- A volta do offline tem COLETAR e COLETAR ×2 com o anúncio simulado; fechar no meio não perde nada.
- Os balanços antigos continuam com o estagiário na tela.
- Compila; a bateria de testes fica para o fim do v8.4.
- Guia de Balanceamento, README, Roadmap e decisões atualizados.

## Riscos

- **O online fica mais pobre de novo.** Quem tinha a Mineração do estagiário alta perde esse multiplicador com o jogo aberto. É o que o GDD pede (D-354); a subida da E4 diz se pesa.
- **Contratar sem ver.** Pagar 500 lascas por algo que não aparece pode parecer perda; a P1 é a resposta mínima. Se não bastar, vira ajuste no fim do v8.4.
- **Testes do estagiário online quebram** (os de golpe dele, `InternTests`, os PlayMode dele na tela). Combinado: bateria do fim, corrigidos para medir o v8.4.

## Fora deste marco

- O anúncio que dobra o Descansar e os 9 anúncios em abas (bloco 5).
- A compra automática das melhorias do estagiário no andar 40 (bloco 7).
- O SDK do Unity Ads de verdade (depois do v8.4).

## Esforço

| Etapa | Horas |
|---|---|
| E1 | 4–5 |
| E2 | 2–3 |
| E3 | 3–4 |
| E4 | 1–2 |

Total: **~10–14 h**.

## Estado

| Etapa | Estado | Notas |
|---|---|---|
| Plano | ✅ aprovado em 2026-11-26 ("Aprovo as 2"): P1, P2 → D-377, D-378 | — |
| E1 O núcleo: ele só trabalha fora | ✅ aprovada pelo Bruno em 2026-11-26 ("Testei, segue") | Compila; testes na bateria do fim. Ver "Como ficou" na E1 |
| E2 Na tela: ele some | ✅ aprovada pelo Bruno em 2026-12-01 ("testei a E2 do M9l, segue") | Compila; ver "Como ficou" na E2 |
| E3 COLETAR ×2 | ✅ aprovada pelo Bruno em 2026-12-01 ("testei a E3, segue") | Compila; ver "Como ficou" na E3 |
| E4 Documentos e conferência | ✅ documentos e a subida do Bruno do andar 1 ao 20 em 2026-12-01 | Ver "Como ficou" na E4 |
| **Marco** | ✅ **aprovado pelo Bruno em 2026-12-01 ("fiz a subida, aprovado, segue"; D-387)** | Testes automáticos na bateria do fim do v8.4 |
