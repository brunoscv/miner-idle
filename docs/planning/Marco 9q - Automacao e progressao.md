# Marco 9q — A automação e a progressão do v8.4

> Plano de 2026-12-06, **aprovado no mesmo dia** com as oito recomendações (P1…P8 → D-417…D-424). É o **bloco 7**, o último da [Análise do GDD v8.4](Analise%20-%20GDD%20v8.4.md) §3.5 e §6, depois do [M9p](Marco%209p%20-%20Cristais%20tier%202%20e%203.md) (os tiers). Base: GDD v8.4 ([`docs/GDD_Idle_Miner v84.pdf`](../GDD_Idle_Miner%20v84.pdf), §3.5, §4.3, §7.2) e as decisões **D-353** (bomba automática no andar 25, ligada de fábrica), **D-359** (a compra automática em sequência, a regra do Bruno), **D-362** (pular os andares que pedem 0 cristais no começo do dia), **D-363** (a lista dos marcos) e **D-403** (o Auto Upgrade do anúncio Descanso entra aqui).
>
> **Os testes ficam para o fim de todo o v8.4** (pedido do Bruno em 2026-11-25): cada etapa só precisa compilar. Depois deste marco vêm a bateria de testes do v8.4 e o APK.

## Objetivo

**O jogo passa a se cuidar sozinho conforme o jogador desce, e mostra o caminho.** No andar 25 a bomba é jogada sozinha; no 30 o jogo compra as melhorias do anão sozinho, e no 40 as do estagiário, cada uma com Sempre / Nunca / Só offline nos AJUSTES. O anúncio Descanso liga a compra automática enquanto dura. Os andares que o começo do dia já dá de graça (os que pedem 0 cristais) passam de uma vez. E tocar na barra do andar abre a lista dos marcos: o que já foi liberado e o que vem.

**Para você:** chegar no 25 e ver a bomba sair sozinha; no 30, deixar o jogo aberto e ver as compras acontecendo uma a uma; fechar o jogo, voltar e ver as compras do "Só offline" no COLETAR; com Memória comprada, começar o dia já alguns andares abaixo; tocar na barra do andar e ler os marcos.

## O que muda (e o que fica)

| Peça | Hoje | No 9q |
|---|---|---|
| **Bomba automática** | só no DBG (`AutoBomb`, de teste, some a cada run) | nos AJUSTES ("Bomba automática", ligada de fábrica, D-353), liberada no recorde 25; o DBG continua para testar antes |
| **Compra automática** | não existe | **andar 30:** as melhorias do anão (Picareta, Velocidade, Mineração, Crítico e contratar o Estagiário); **andar 40:** as do estagiário (as 4 dele). Cada uma com **Sempre / Nunca / Só offline** nos AJUSTES. A regra de qual comprar é a da D-359 |
| **Anúncio Descanso** | +1 h, +2 h, +4 h de offline (D-403) | **+ o Auto Upgrade** pelo tempo do passo (20, 40, 80 min) |
| **Começo do dia** | sempre no andar 1; os andares que pedem 0 cristais descem um a um (e com a parede da descida em cada) | **pula de uma vez** até o primeiro andar que pede cristais, com a contagem na placa (D-362); sem parede nesses andares (D-385) |
| **Os marcos** | espalhados pelo código; a barra do andar tem tracinhos no 3, 5, 10, 20 e 50 | **uma lista só**, com o texto de cada marco: tocar na barra do andar abre a lista (feitos e por vir); ao chegar num marco novo, a placa diz o que liberou (D-363); os tracinhos ganham o 15, 25, 30, 40, 45 e 60 |

Ficam **como estão**: o avanço automático (andar 3) e o ajuste dele, a bomba manual (deslizar ou tocar), a loja e os preços, o offline do estagiário, os temas de anúncio (só o Descanso ganha o Auto Upgrade), o raro e a parede da descida.

## As regras (o que já está decidido)

**A compra automática (D-359), passo a passo**, sobre as linhas da loja na ordem da loja (as que já estão no MÁX, ou trancadas, ficam de fora):

1. O auto tem uma **vez**: a linha da sequência em que ele está (começa na primeira).
2. Na vez de uma linha, se ela **custa mais que o dobro da mais barata** de todas, ela é "muito cara": o auto pula e **recomeça na mais barata**.
3. Se não é muito cara e **dá para pagar**, compra **um nível** e a vez passa para a linha seguinte (depois da última, volta à primeira).
4. Se não é muito cara mas **não dá para pagar**, espera, na mesma vez, até ter as lascas.

Exemplo do Bruno: no começo da run, a Picareta a 5 e as outras a 10; o Estagiário de 500 é "muito caro" até a mais barata passar de 250.

**A lista dos marcos do v8.4** (o recorde de andar libera para sempre):

| Andar | Marco |
|---|---|
| 3 | avanço automático |
| 5 | a bomba (tier 1) |
| 10 | o cristal raro |
| 15 | o dia começa com o estagiário |
| 20 | offline de 6 h |
| 25 | **bomba automática** |
| 30 | **compra automática das melhorias** |
| 40 | **compra automática das melhorias do estagiário** |
| 45 | lascas vermelhas em dobro |
| 50 | a bomba tier 2 (a Dinamite e as seguintes, em área) |
| 60 | −100 cristais no requisito de todo andar |

Os números já estão no `Balance_GDD_v84` (os marcos de hoje) ou entram nele agora (25, 30, 40); os textos ficam em dados (`FeedbackTexts` ou um catálogo dos marcos), nunca no código.

## Perguntas para o Bruno

| # | Pergunta | **[REC]** |
|---|---|---|
| **P1** (D-417) | **O ritmo da compra automática com o jogo aberto.** Comprar tudo no mesmo instante ou uma por vez, devagar? E como o jogador vê? | **No máximo uma compra a cada 0,5 s** de jogo, para dar para ver; o card da loja rápida que comprou **pisca** e toca o som da compra. Sem texto na tela. |
| **P2** (D-418) | **O que é o "Só offline".** O anão não trabalha com o jogo fechado; o estagiário traz lascas. | **Compra na volta, no COLETAR** (depois do ×2, se assistiu): com as lascas que ficaram, o auto roda a regra até não dar mais para pagar, de uma vez. Uma linha pequena aparece depois, por 2 s: "Compra automática: 12 melhorias". Nada compra **durante** o offline (as compras do estagiário no meio do offline mudariam a conta; fica simples e igual ao que o jogador vê). O "Sempre" faz as duas coisas: compra com o jogo aberto **e** no COLETAR. |
| **P3** (D-419) | **As duas compras automáticas ligadas juntas** (a do anão e a do estagiário): quem compra primeiro? | **Uma sequência só**, na ordem da loja: as linhas do anão e, depois, as 4 do estagiário, com a mesma regra do dobro (D-359) sobre todas. Assim a mais barata sempre tem a vez e nenhuma das duas trava a outra. Com uma delas em "Nunca" (ou no "Só offline" com o jogo aberto), as linhas dela saem da sequência. |
| **P4** (D-420) | **O padrão de fábrica e a tranca nos AJUSTES.** | **Bomba automática: ligada** (D-353). **Compra automática: Sempre.** **Compra do estagiário: Só offline** (as melhorias dele só valem no offline, D-354; assim, com o jogo aberto, as lascas vão para o anão). Antes do marco, a linha mostra "Andar 25/30/40" no lugar do botão, como o avanço automático. O botão de 3 opções troca a cada toque: SEMPRE → SÓ OFFLINE → NUNCA. |
| **P5** (D-421) | **O Auto Upgrade do anúncio Descanso** (D-403): o que ele compra e se vale antes do andar 30 ou com "Nunca"? | **Vale como "Sempre" para as melhorias do anão** enquanto o tempo do passo durar (20, 40 ou 80 min), **mesmo antes do 30 e com "Nunca"** (o jogador assistiu o anúncio para isso). As do estagiário seguem o ajuste delas. A linha do Descanso no Boost passa a dizer "+1 h offline · compra sozinho 20 min"; na coluna dos bônus, o ícone do Descanso de sempre. |
| **P6** (D-422) | **Pular os andares no começo do dia** (D-362): como aparece? | O INICIAR leva **direto** ao primeiro andar que pede cristais, com **uma transição só**; a placa diz "ANDAR 21" e, embaixo, "+20 andares". O recorde e as lascas vermelhas desses andares contam (o dia já começa lá); sem a parede da descida neles (D-385). Só no começo do dia: no meio da run um andar nunca pede menos que o anterior. |
| **P7** (D-423) | **A lista dos marcos** (D-363): onde e como? | **Tocar na barra do andar** (a coluna da esquerda) abre um modal no estilo dos AJUSTES: uma linha por marco, com o andar, o nome e uma frase do que faz; os já liberados com ✓ e apagados de leve, o **próximo** em destaque, os outros normais. Ao chegar num marco pela primeira vez (pelo recorde), a placa da transição ganha a linha "Liberou: bomba automática!". Os tracinhos da barra ganham o 15, 25, 30, 40, 45 e 60. Mockup na E0. |
| **P8** (D-424) | **A bomba automática:** quando joga e como o jogador sabe que está ligada? | Joga **assim que enche, se houver cristal no alcance** (no tier 1, no alvo do anão; a regra que o DBG já usa). A faixa da bomba mostra "AUTO" no lugar do "ARRASTE", e o jogador **ainda pode jogar à mão**. Com o aviso "Bomba liberada!" na tela (antes do primeiro lançamento), o auto espera o jogador jogar uma vez, para ele aprender o gesto. |

## Etapas

Cada etapa termina com o jogo rodando. Sem testes novos até a bateria do fim; cada etapa compila.

### E0 — Mockups

- Os AJUSTES com as 3 linhas novas (trancada "Andar 30" e liberada com SEMPRE / SÓ OFFLINE / NUNCA).
- A lista dos marcos aberta (feitos, o próximo, os outros) e a barra do andar com os tracinhos novos.
- A placa da transição com "+20 andares" e com "Liberou: …".
- A faixa da bomba com "AUTO", a linha do Descanso no Boost e o "Compra automática: 12 melhorias".
- Sobre capturas reais, em `tools/ci/out/m9q-e0-*.png`, para você aprovar antes da E2.

**Como ficou (2026-12-06):** quatro folhas em `tools/ci/out/`, sobre capturas reais —
`m9q-e0-ajustes.png` (as 3 linhas liberadas com o recorde 40 e trancadas num save novo, "Andar 25/30/40"),
`m9q-e0-marcos.png` (a lista aberta pelo toque na barra: 3, 5 e 10 com ✓ e apagados, o 15 em destaque com "PRÓXIMO"),
`m9q-e0-placa.png` ("ANDAR 21" com "+20 andares"; "ANDAR 25" com "Liberou: bomba automática!") e
`m9q-e0-jogo-boost.png` (a faixa com "AUTO", o card da Picareta piscando, a linha "Compra automática: 12 melhorias" e o
Descanso no Boost com "compra sozinho · 20 min").

### E1 — O núcleo

- **`AutoBuyer`** (Núcleo, C# puro): a sequência da D-359 sobre uma lista de linhas, a vez, "muito cara" = mais que o dobro da mais barata, um nível por compra. Sem alocação por quadro. Usa `Purchases.NextCost`/`TryPurchase` (os preços e as trancas de hoje).
- **`MiningSimulation`:** os modos (`AutoBuyMode` Sempre / Nunca / Só offline, para o anão e para o estagiário) e a liberação pelo recorde (30 e 40); uma compra a cada 0,5 s com o jogo aberto (P1); `AutoBuyAll()` no COLETAR (P2) com a contagem para a tela; o evento da compra (para o card piscar).
- **O Auto Upgrade:** um `BonusKind` novo no fim da lista (o save guarda pelo nome), posto pelo `WatchAd(Descanso)` com o tempo do passo; enquanto ativo, as linhas do anão compram como "Sempre" (P5).
- **A bomba automática:** `AutoBomb` passa a ser o ajuste × o recorde no 25 (o DBG força); espera o primeiro lançamento à mão (P8).
- **O começo do dia:** `Permanents.NewRun` (ou o INICIAR) começa no primeiro andar que pede cristais (D-362), marcando o recorde; a transição recebe quantos andares pulou.
- **Os marcos:** uma lista no Núcleo (`FloorMilestoneList`: andar, tipo, se já foi) montada das regras; os andares novos 25, 30, 40 no `MiningRulesAsset` e no `Balance_GDD_v84` pelo setup; "marco novo neste andar" para a placa.
- **Os ajustes:** 3 campos novos no `SettingsData` (versão 2, com os padrões da P4), as propriedades no `GameSettings` e o `SettingsEffects` levando tudo à simulação.
- **DBG:** "Auto: liberar (recorde 40)", "Auto: comprar agora" (roda o `AutoBuyAll`) e, no alto, a vez de agora ("Auto: vez da Velocidade · 120"); "Começar o dia" já mostra o pulo.

**Como ficou (2026-12-06):**

- **`AutoBuyer`** (Núcleo, `Core/Economy/AutoBuyer.cs`): a regra da D-359 sobre uma sequência só (D-419) — Picareta,
  Velocidade, Mineração, Crítico e Estagiário; depois as 4 do estagiário. Uma linha no MÁX, trancada ou de um grupo
  desligado sai da vez; "muito cara" = mais que 2× a mais barata, e a vez vai para ela. Só decide (`Decide` → Comprar /
  Esperando / Nada); a simulação compra pelo `Purchase` de sempre (os mesmos eventos) e chama `Passed`. Não aloca.
- **`AutoBuyMode`** (Sempre / Só offline / Nunca) e, na `MiningSimulation`, `DwarfAutoBuy` (fábrica Sempre) e
  `InternAutoBuy` (fábrica Só offline), liberados pelo recorde no 30 e no 40. Com o jogo aberto, uma decisão a cada 0,5 s
  de jogo (comprando ou esperando: esperando, a conta não roda a cada quadro). No `CollectOffline` (o COLETAR, já com o
  ×2), a regra roda até não pagar mais, de uma vez, e sai o `AutoBuyBatchDone(n)`; cada compra solta o `AutoPurchased`
  (para o card piscar na E2). O runner não grava o save a cada compra automática (o autosave de 30 s e o COLETAR gravam).
- **O Auto Upgrade:** `BonusKind.AutoUpgrade` no fim da lista, posto pelo `WatchAd(Descanso)` com o tempo do passo,
  junto das horas de offline. Enquanto corre, as linhas do anão compram como "Sempre", antes do 30 e com "Nunca" (D-421).
  A coluna dos bônus continua mostrando só o ícone do Descanso.
- **A bomba automática:** `AutoBomb` agora é a conta (o ajuste `AutoBombEnabled`, fábrica ligado, × o recorde no 25 × a
  bomba já lançada uma vez à mão, D-424); o atalho do DBG virou `DebugAutoBomb` (força em qualquer andar). Os testes que
  ligavam o atalho passaram a usar o nome novo, sem mudar o que medem.
- **O começo do dia:** `SkipFreeFloorsAtStart()` no INICIAR (`MiningRunner.StartRun`): do andar 1 direto ao primeiro que
  pede cristais, numa transição só, sem parede; o recorde sobe lá. `SkippedFloors` guarda quantos andares (para o
  "+N andares" da placa) até a transição acabar. Só num balanço com o pulo ligado (o v8.4); o "Reiniciar run" do DBG
  continua no andar 1.
- **Os marcos:** `FloorMilestoneList` (Núcleo) monta a lista das regras (3, 5, 10, 15, 20, 25, 30, 40, 45, 50, 60 no
  v8.4; um marco em 0 fica de fora). A simulação dá `Milestones` e `NewMilestonesAt(andar)` (os que a descida libera, para
  o "Liberou: …"). Os andares novos entram nos `FloorMilestones` e no `MiningRulesAsset` (`autoBombFloor`,
  `autoBuyFloor`, `internAutoBuyFloor`, `skipFreeFloorsAtStart`); o setup `EnsureGddV84Automation` põe 25, 30, 40 e o pulo
  no `Balance_GDD_v84` (só se o 30 estiver em 0). Os outros balanços ficam em 0: sem automação.
- **Os ajustes:** `settings.json` versão 2 com `autoBomb` (ligado), `autoBuy` (Sempre) e `internAutoBuy` (Só offline);
  um arquivo da versão 1 abre com esses padrões e os ajustes de antes. `GameSettings` ganhou as 3 propriedades (e o
  `NextMode`, SEMPRE → SÓ OFFLINE → NUNCA, para o botão da E2); o `SettingsEffects` leva ao runner, que passa a cada
  partida.
- **DBG → Loja:** "Auto: liberar" (o recorde vai ao 40, liberando a bomba automática e as duas compras) e o botão da vez
  ("Auto Veloc. 120", com "…" quando espera as lascas), que no toque compra de uma vez, como o COLETAR. Os modos ficam nos
  AJUSTES da E2; até lá valem os de fábrica.

### E2 — Na tela

- **AJUSTES:** as 3 linhas (a de 3 opções é um botão de madeira com o texto, como o DESLIZAR/TOCAR; trancada, "Andar n").
- **A lista dos marcos:** o modal e o toque na barra do andar; os tracinhos novos no `FloorBar`.
- **A placa:** "+N andares" e "Liberou: …" (o `CaveBanner` ganha as linhas; os textos no `FeedbackTexts`).
- **A compra automática:** o card da loja rápida pisca na compra; a linha "Compra automática: N melhorias" depois do COLETAR.
- **A bomba:** "AUTO" na faixa; o Boost com o texto novo do Descanso.

**Como ficou (2026-12-06):**

- **AJUSTES** (`SettingsScreen`, `SettingsAutomationSetup`): depois da "Tela sempre acesa", "Bomba automática" (o
  interruptor), "Compra automática" e "Compra do estagiário" (o botão de madeira, 72 px, com SEMPRE / SÓ OFFLINE / NUNCA,
  trocando a cada toque). Antes do marco, a linha apagada com "Andar 25/30/40" no lugar do botão; num balanço sem o marco,
  a linha some (como o avanço automático).
- **A lista dos marcos** (`MilestonesScreen`, `MilestoneRowView`): a barra do andar ganhou um botão (a imagem dela já
  recebia o toque) que abre um modal no estilo dos AJUSTES, título "MARCOS". Uma linha por marco do balanço: o andar, o
  nome e a frase (nos `FeedbackTexts`, na ordem do `MilestoneKind`); os liberados com o ✓ do kit de madeira e apagados
  (55%); o próximo com o nome em âmbar, uma faixa âmbar clara atrás e "PRÓXIMO". O Voltar do Android fecha. Os tracinhos
  da barra saem da mesma lista (no v8.4, 11 andares).
- **A placa** (`CaveBanner`): com uma linha a mais, "ANDAR 21 / bioma / +20 andares" (o pulo do começo do dia) ou
  "Liberou: Bomba automática!" (a primeira chegada ao marco; vários de uma vez, separados por vírgula). A descida comum
  continua com o texto de antes. O atalho do recorde no DBG não vira "Liberou".
- **A compra automática:** o card da loja rápida da linha comprada pisca em branco e cresce um pouco (0,35 s); o som é o
  da compra, de sempre. Depois do COLETAR (ou do "Auto" do DBG), "Compra automática: 12 melhorias" acima dos cards por
  2 s, com um fade no fim (`AutoBuyNotice`).
- **A bomba:** com a automática valendo, a faixa diz "AUTO" cheia e "AUTO 5s" carregando (no lugar dos segundos), sem as
  setas; o deslize à mão continua.
- **O Boost:** a descrição do Descanso virou "{0} de offline · compra sozinho" (só troca o texto de antes): "Agora: +1 h
  de offline · compra sozinho · 20 min".
- **Fora do mockup:** o destaque do próximo marco é uma faixa âmbar clara (não uma moldura), para não depender de um
  sprite novo; e o "Liberou" usa o nome do marco como está na lista ("Bomba automática").

### E3 — Documentos e conferência

- [Guia de Balanceamento](../Guia%20de%20Balanceamento.md): a compra automática (a regra e o ritmo), o Auto Upgrade, a bomba automática, o pulo do começo do dia, os marcos.
- README, Roadmap, a análise do v8.4 (§6, bloco 7: o v8.4 inteiro no jogo) e as decisões novas no [Decisões e Riscos](Decisoes%20e%20Riscos.md).
- A subida vai para a bateria do fim, como no M9n, M9o e M9p.

## Como testar (Bruno) — ao fim de cada etapa

Cena `Assets/_Project/Scenes/Game.unity`, Play no Editor (ou `Tools → Miners Idle → Build → Rodar no celular (Android)`). Antes, `DBG → Save → Apagar save` e `Tools → Miners Idle → Projeto → Aplicar configuração do projeto`.

**E1**

1. `DBG → Loja → Auto: liberar` (recorde 40) e o botão de lascas do DBG algumas vezes: com o jogo aberto, as compras acontecem uma a cada 0,5 s, na ordem da loja; o Estagiário só entra quando a mais barata passar da metade do preço dele. O botão ao lado mostra a vez ("Auto Veloc. 120").
2. Deixe as lascas acabarem: o auto espera na vez dele ("…" no botão); com mais lascas, continua dali.
3. `DBG → Offline → 1 h` e COLETAR: o que sobrou é gasto de uma vez, incluindo as 4 linhas do estagiário (fábrica "Só offline": com o jogo aberto, ele não compra). Os modos mudam nos AJUSTES da E2.
4. Antes do 30, assista o Descanso (`DBG → Bônus → Descanso +1 passo`): as compras do anão começam e param quando o tempo acaba.
5. No 25, a bomba sai sozinha quando enche; num save novo, só depois do primeiro lançamento à mão.
6. `DBG → Dia → +100 vermelhas`, compre Memória 5 e descanse: o dia começa no andar 6, numa transição só.

**E2**

1. AJUSTES: as 3 linhas trancadas ("Andar 25/30/40") num save novo; liberadas, o botão troca SEMPRE → SÓ OFFLINE → NUNCA e o jogo obedece.
2. Toque na barra do andar: a lista dos marcos, com os feitos marcados e o próximo em destaque.
3. Chegue no 25 pela primeira vez: a placa diz "Liberou: bomba automática!" e a faixa mostra "AUTO".
4. Com Memória 5, descanse e inicie: a placa diz "+5 andares".

## Critério de pronto

- A compra automática segue a D-359 com os modos Sempre / Nunca / Só offline, liberada no 30 (anão) e no 40 (estagiário), e o Auto Upgrade do Descanso liga a do anão pelo tempo do passo.
- A bomba automática no 25, ligada de fábrica, desligável nos AJUSTES.
- O começo do dia pula os andares que pedem 0 cristais, numa transição só, com a contagem na placa.
- A lista dos marcos abre pela barra do andar; a placa mostra o marco novo; os tracinhos estão todos lá.
- Os balanços antigos continuam como estão (os andares novos em 0 = sem automação).
- Compila; a bateria de testes fica para o fim do v8.4.
- Guia de Balanceamento, README, Roadmap, análise e decisões atualizados: **o GDD v8.4 inteiro no jogo**.

## Riscos

- **A compra automática gasta as lascas que o jogador queria guardar** (para contratar o Estagiário, por exemplo). A regra do dobro ajuda; o "Nunca" e o "Só offline" resolvem. Se pesar, é ajuste de padrão (P4), sem regra nova.
- **O pulo do começo do dia fica enorme depois do andar 60** (o −100 cristais faz os andares até ~20 + Memória pedirem 0). É o que o GDD pede; a placa com a contagem explica.
- **Compras a cada 0,5 s com muitas lascas** podem levar minutos para gastar tudo no fim do jogo; o "Só offline" compra de uma vez. Se ficar lento, o ritmo é um número (P1).
- **O `settings.json` muda de versão**: quem já tem o arquivo ganha os padrões novos (sem perder os ajustes de hoje).
- **Testes que quebram** (o começo do dia no andar 1, a bomba só no DBG). Combinado: bateria do fim, corrigidos para medir o v8.4.

## Fora deste marco

- A frase cortada da regra de passagem (P18 da análise, com o Apellon, D-364).
- Guardar a vez do auto no save (ela recomeça na primeira linha ao abrir o jogo).
- Comprar automaticamente as permanentes do descanso (o GDD não pede).
- O banner (D-361) e os anúncios de verdade (o SDK).

## Esforço

| Etapa | Horas |
|---|---|
| E0 | 2–3 |
| E1 | 6–8 |
| E2 | 6–8 |
| E3 | 1–2 |

Total: **~15–21 h**.

## Estado

| Etapa | Estado | Notas |
|---|---|---|
| Plano | ✅ aprovado em 2026-12-06 ("Aprovo as 8"): P1…P8 → D-417…D-424 | — |
| E0 Mockups | ✅ aprovado em 2026-12-06 | 4 folhas em `tools/ci/out/m9q-e0-*.png` |
| E1 O núcleo | 🔶 feito em 2026-12-06 | Compila (núcleo, jogo, telas, editor e os dois projetos de teste); falta rodar o setup e testar no Play |
| E2 Na tela | 🔶 feito em 2026-12-06 | Mockups aprovados ("Aprovo, faz a E2"); compila (telas, editor e os dois projetos de teste); falta rodar o setup e ver no Play |
| E3 Documentos e conferência | ✅ feita em 2026-12-06 | Guia de Balanceamento §4.10 (e o Descanso em §4.8), README, Roadmap e análise (§6: o v8.4 inteiro no jogo); as decisões já estavam (D-417…D-424); a subida vai para a bateria do fim |
| **Marco** | ⏳ | Testes automáticos na bateria do fim do v8.4 |
