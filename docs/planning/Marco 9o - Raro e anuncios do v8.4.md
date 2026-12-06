# Marco 9o — O raro e os anúncios do v8.4

> Plano de 2026-12-02, **aprovado no mesmo dia** com as sete recomendações (P1…P7 → D-400…D-406). É o **bloco 5** da [Análise do GDD v8.4](Analise%20-%20GDD%20v8.4.md) §6, depois do [M9n](Marco%209n%20-%20Bomba%20do%20v8.4.md) (a bomba). Base: GDD v8.4 ([`docs/GDD_Idle_Miner v84.pdf`](../GDD_Idle_Miner%20v84.pdf), §3.4, §3.4.1, §3.5, §7.4) e as decisões **D-355** (o contador do raro aparece, mockup antes), **D-356** (a janela do raro fecha sozinha), **D-357** (as cartas novas duram 30 s), **D-358** (os anúncios em 3 temas, o tamanho vira "quantos anúncios"), **D-360** (o anúncio que dobra o Descansar) e **D-361** (o banner, que fica fora daqui).
>
> **Os testes ficam para o fim de todo o v8.4** (pedido do Bruno em 2026-11-25): cada etapa só precisa compilar; os testes do raro e dos anúncios (`RareWindowTests`, `BoostTests`, `AdOffersTests` e os de fluxo) são corrigidos na bateria do fim para medir o v8.4.
>
> **A versão nova (APK) sai com todo o v8.4** (Bruno, 2026-12-02): este bloco, o 6 (cristais tier 2 e 3) e o 7 (automação), e depois a bateria de testes.

## Objetivo

**O raro deixa de ser surpresa e os anúncios viram escolhas de tema.** O jogador vê a ampulheta do raro esvaziando e sabe quando ele vem. Ao escolher a carta, a janela fecha sozinha. As cartas mudam: sai a chance de crítico e entram a bomba que carrega mais rápido e o "2× cristais do andar". O menu do Boost passa a ter **3 temas** (Ganância, Fúria, Descanso), e assistir de novo o mesmo tema **sobe um passo** (Curto → Médio → Longo). O Descansar ganha um **×2 com anúncio** nas lascas vermelhas.

**Para você:** chegar no andar 10 e ver a ampulheta; deixar o raro vir, escolher e ver a janela fechar; pegar a carta da bomba e ver a faixa encher mais rápido; abrir o Boost, assistir a Ganância três vezes e ver subir de ×2 a ×4; descansar com o ×2 e ver as vermelhas em dobro.

## O que muda (e o que fica)

| Peça | Hoje (v8.2, também no M9j–M9n) | No 9o (v8.4) |
|---|---|---|
| **Contador do raro** | escondido; só o DBG mostra (D-285) | **à vista:** uma ampulheta com um anel que esvazia, no topo da coluna dos bônus (D-355) |
| **Janela do raro** | depois da escolha fica aberta mostrando a carta, até o FECHAR (D-186) | a carta escolhida (ou sorteada) **acende ~0,6 s e a janela fecha sozinha** (D-356); a fila de raros (D-221) abre a próxima |
| **Cartas tier 1** | Dano ×2 · Lascas ×2 · Crítico +10% · Dano de Crítico ×2 | Dano ×2 · Lascas ×2 · Dano de Crítico ×2 · **Bomba 1 s mais rápida** |
| **Cartas tier 2** | ×4 · ×4 · +20% · ×4 | ×4 · ×4 · ×4 · **Bomba 2 s mais rápida** · **2× cristais do andar** (cada quebra conta 2 na barra) |
| **Anúncios do Boost** | Curto, Médio e Grande (tudo junto: dano, lascas, dano do crítico, chance de crítico e horas) e o 4º, "tier 2 por 1 h" (D-244, D-250) | **3 temas**, cada um com 3 passos (D-358): **Ganância** (lascas ×2 · ×2 · ×4, com o raro no tier 2), **Fúria** (dano e dano do crítico ×2 · ×2 · ×4), **Descanso** (+1 h · +2 h · +4 h de offline); 20 min · 40 min · 1 h 20. Sai a chance de crítico, sai o 4º anúncio |
| **Descansar** | DESCANSAR | DESCANSAR e **×2 com anúncio** nas lascas vermelhas (D-360) |

Ficam **como estão**: o raro a cada 60 s depois do andar 10 (D-283), a janela com 2 cartas e 30 s para escolher, a fila de raros, o Raro Dourado (500 vermelhas, o tier 2 para sempre, D-286), o anúncio simulado de 30 s com RECOMPENSA (D-218), o "vale o maior" entre bônus de fontes diferentes (D-251), o teto do offline de 8 h com as horas extras (D-244, D-254), os bônus valendo para o estagiário menos o crítico (D-246) e os balanços antigos (o `Balance_GDD_v8` e antes ficam com os anúncios e as cartas do v8.2).

## As regras (o que já está decidido)

- **O contador (D-355):** é o mesmo de hoje (`RareCountdown`, 60 s); só passa a aparecer. Antes do andar 10 a ampulheta não existe. Com a janela aberta, ou com um raro na fila esperando quebrar, ela fica cheia, parada.
- **A janela fecha sozinha (D-356):** depois da escolha (ou do sorteio dos 30 s), a carta escolhida fica acesa ~0,6 s e a janela fecha. Esse tempo é da tela; para o Núcleo, a carta entra na hora da escolha, como hoje.
- **As cartas novas (D-357):** duram 30 s, como as outras. **Bomba mais rápida:** tira 1 s (tier 1) ou 2 s (tier 2) da carga da bomba, depois do Bombardeador. **2× cristais do andar:** cada cristal quebrado conta 2 na barra do Próximo Andar; a sobra além do requisito se perde (como o tier 2 e 3 do bloco 6).
- **Os 3 temas (D-358):** todos no Rewarded, uma *placement* por tema (no jogo, o anúncio simulado). O 1º anúncio dá o **Curto**; assistir de novo o mesmo tema com ele ativo **sobe** para o Médio e depois para o Longo, e cada passo renova o tempo. Dois temas diferentes juntos valem juntos (são atributos diferentes); a Ganância e uma carta Lascas ×2: vale o maior (D-251).
- **A Ganância liga o raro no tier 2** enquanto dura, nos 3 passos (sai o 4º anúncio, revê a D-250). Com o Raro Dourado, ela só dá as lascas.
- **O ×2 do Médio** da Ganância e da Fúria fica **×2**, como no GDD, até o Apellon responder a P12 da análise; é um número do balanço, muda sem código.
- **O Descansar ×2 (D-360):** um Rewarded comum, com a sua *placement*; no jogo, o anúncio simulado de 30 s.
- **Tudo no balanço:** os temas, os passos (multiplicador, minutos, horas de offline) e as cartas novas entram no `Balance_GDD_v84` por um passo novo do setup (só se ainda estiver com os valores do v8.2, como no M9n).

## Perguntas para o Bruno

| # | Pergunta | **[REC]** |
|---|---|---|
| **P1** (D-400) | **A ampulheta do raro:** só o anel esvaziando ou também os segundos? E quando o raro nasce? | **O anel e os segundos embaixo, pequenos** ("0:42"), no topo da coluna dos bônus. Quando o raro nasce, a ampulheta **pisca** até ele ser quebrado e fica cheia, parada, com a janela aberta. Mockup na E0 antes do código. |
| **P2** (D-401) | **Quando o passo do anúncio volta ao Curto?** E depois do Longo? | **Quando o bônus do tema acaba** (o tempo zera): o próximo anúncio desse tema volta ao Curto. No Longo, assistir de novo **renova o Longo**. Subir de passo dá o tempo cheio do passo novo (o Médio dá 40 min, não soma com o que sobrava do Curto). |
| **P3** (D-402) | **Como fica o menu do Boost?** | **3 linhas, uma por tema**, como as de hoje: ícone, nome, o que o **próximo** anúncio dá ("Lascas ×2 · 40 min · raro tier 2"), **3 bolinhas** com o passo de agora (Curto, Médio, Longo), o tempo que falta e o botão: **ASSISTIR** (sem o tema), **SUBIR** (no Curto ou no Médio) ou **RENOVAR** (no Longo). Mockup na E0. Sem abas: com os passos, cabem 3 linhas. |
| **P4** (D-403) | **O Descanso tem o Auto Upgrade** (20 min, 40 min, 1 h 20), mas a compra automática é do bloco 7. O que entra agora? | **Agora, só as horas de offline** (+1 h, +2 h, +4 h). O Auto Upgrade entra no bloco 7, junto da compra automática do andar 30 (é a mesma regra, D-359); a linha do Descanso ganha o texto dele lá. |
| **P5** (D-404) | **Onde fica o ×2 do Descansar?** | **No modal do Descansar, ao lado do DESCANSAR**: dois botões, DESCANSAR e ×2 com o ícone de AD, no estilo do COLETAR ×2 (D-378). O ×2 abre o anúncio simulado; no RECOMPENSA, o descanso acontece com as lascas vermelhas em dobro e o resumo do dia mostra o ×2. Fechar o app no meio não perde nada: o modal volta. Sem limite por dia por enquanto (o limite, se precisar, vem com o SDK). |
| **P6** (D-405) | **As cartas novas, os detalhes:** a bomba mais rápida tem piso? O "2× cristais" vale no offline e na parede da descida? | **Piso de 1 s na carga** (5 s − 2 s do Bombardeador − 2 s da carta = 1 s). Sem bomba liberada, a carta da bomba **não é sorteada** (só acontece num balanço com o raro antes do andar 5). **O "2× cristais" vale no offline** (como as outras cartas, D-284) e **não vale na parede da descida**, que não conta na barra (D-385). |
| **P7** (D-406) | **Saves com os anúncios do v8.2 ativos** (Curto, Médio, Grande, tier 2) e com a carta Crítico +10% ativa? | **Os anúncios antigos somem ao abrir** (os saves são de teste, D-367), e os temas começam no Curto. **A carta Crítico ativa termina o tempo dela** (são no máximo 30 s). |

## Etapas

Cada etapa termina com o jogo rodando. Sem testes novos até a bateria do fim; cada etapa compila no batch do setup (`[Setup]` sem `error CS`).

### E0 — Mockups

- A ampulheta no topo da coluna dos bônus (cheia, esvaziando, piscando com o raro na tela).
- O menu do Boost com os 3 temas, as bolinhas dos passos e os três estados do botão.
- O modal do Descansar com DESCANSAR e ×2.
- Os ícones provisórios das 2 cartas novas (a bomba com um relógio e o "2×" na barra), recortados do pacote de ícones até o Apellon desenhar.

Saem como PNG em `tools/ci/out/m9o-e0-*.png`, para você aprovar antes da E2.

**Como ficou (2026-12-02):** feitos sobre capturas reais do jogo (`m9o-e0-real-*.png`), com as peças novas desenhadas por cima.

- `m9o-e0-ampulheta.png` e `-detalhe.png`: a ampulheta é um slot igual aos dos bônus (o disco, o anel que esvazia, o rótulo embaixo), sempre o primeiro da coluna. A areia de cima acompanha o anel. Com o raro na tela, um halo pisca e o rótulo vira "RARO!". **Variante B:** o anel roxo das cartas do raro, para separar dos bônus.
- `m9o-e0-cartas.png`: "Bomba −1 s" e "Bomba −2 s" (a bomba com o relógio da Velocidade, "Só o anão") e "Cristais ×2" (dois cristais, "Vale no offline"). Escolhida, a carta ganha uma moldura dourada, a outra apaga e a janela fecha; a carta entra na coluna e a ampulheta recomeça em 1:00.
- `m9o-e0-boost.png`: 3 linhas (o ícone, o nome, o passo e o que falta, as 3 bolinhas Curto/Médio/Longo, "Agora" e "Subir"/"De novo", e o botão ASSISTIR/SUBIR/RENOVAR). Ícones provisórios: o cristal das lascas (Ganância), a explosão do dano crítico (Fúria) e a lua da tela do descanso do Apellon (Descanso). Na coluna, o tema entra com o ícone dele e o "×".
- `m9o-e0-descansar.png`: **A**, os 3 botões lado a lado (CONTINUAR, DESCANSAR e o ×2 de madeira com a TV, como o COLETAR ×2), com ou sem a linha "Com o ×2 (anúncio): você leva 14"; **B**, se apertar no celular, o ×2 largo numa fileira embaixo.

### E1 — O núcleo: cartas, temas e o ×2 do descanso

- **Cartas:** `RareCard` ganha `BombCharge` (o valor são os segundos a menos) e `FloorCount` (o valor é quanto cada quebra conta). `BombChargeSeconds` desconta a carta ativa, com o piso de 1 s (P6); `CaveBreaks` soma o valor da carta a cada quebra; o offline conta igual. A carta da bomba sai do sorteio sem a bomba liberada.
- **Temas:** `AdTheme` (Ganância, Fúria, Descanso) e o passo de cada um no estado da run (`AdStep`, salvo). `WatchAd(tema)` sobe o passo (P2) e põe os bônus do passo: Ganância = `ShardsMultiplier` + `RareTier2`; Fúria = `DamageMultiplier` + `CritDamageMultiplier`; Descanso = as horas de offline. O passo volta a 0 quando os bônus do tema acabam. `RareTier` olha a Ganância no lugar do 4º anúncio. O offline (as horas extras, o tier 2 dos raros do offline) segue os temas.
- **O balanço:** `MiningRulesAsset` ganha a tabela dos temas (tema × passo: multiplicador, minutos, horas) e, no `Balance_GDD_v84`, as cartas novas: tier 1 = Dano ×2, Lascas ×2, Dano de Crítico ×2, Bomba −1 s; tier 2 = ×4, ×4, ×4, Bomba −2 s, Cristais ×2; todas 30 s. Os balanços antigos ficam com os 4 anúncios do v8.2.
- **O Descansar ×2:** `Rest(doubleRedShards: true)` dobra as lascas vermelhas do dia (a base e os marcos; o resumo do dia diz que dobrou).
- **O save** (v13): o passo dos temas; os bônus de anúncio do v8.2 somem ao abrir um save antigo (P7).
- **O setup** (`EnsureGddV84RareAndAds`): grava as cartas e os temas no `Balance_GDD_v84`, só se ainda estiver com os do v8.2 (idempotente).
- **DBG → Bônus** (para testar antes da tela): "Ganância / Fúria / Descanso +1 passo", sem ver o anúncio, e "Descansar ×2".

**Como ficou (2026-12-02):** compila no batch do setup, sem `error CS`; o setup roda duas vezes sem mudar nada na segunda.

- **As cartas:** `RareCard` ganhou `BombCharge` e `FloorCount`. A carga da bomba (`BombChargeSeconds`) desconta a carta depois do Bombardeador, com o piso de 1 s. Cada quebra soma `FloorCountPerBreak` na barra (2 com a carta); a parede da descida não conta. No offline, a carta faz cada quebra do estagiário contar 2, também na descida automática. O tier 2 agora pode ter carta só dele (os Cristais ×2): o sorteio no tier 2 usa as do tier 1 mais essa. A Bomba só entra no sorteio com a bomba liberada (andar 5), no jogo e no offline.
- **Os temas:** `AdTheme` (Ganância, Fúria, Descanso) e `AdThemes` (3 passos por tema) no balanço. `WatchAd(tema)` sobe um passo (no Longo, renova) e troca os bônus do passo anterior pelos do novo, com o tempo cheio. A Ganância dá lascas × e o raro no tier 2 (sem o Raro Dourado). A Fúria dá dano × e dano do crítico ×. O Descanso dá as horas a mais no teto do offline (até 8 h). **Mudança do plano:** o passo não ganhou campo no save. Ele vem dos próprios bônus ativos do tema: cada bônus guarda o tema e o passo. Assim, quando os bônus acabam, o tema volta ao Curto sozinho, e o save não muda de versão. Os anúncios do v8.2 de um save antigo somem ao abrir num balanço com os temas (D-406).
- **O Descansar ×2:** `Rest(força, multiplicador)` dobra as vermelhas do dia. O resumo do dia guarda o ×2 (e o save também, para a tela do descanso reaberta).
- **O balanço:** `EnsureGddV84RareAndAds` grava no `Balance_GDD_v84` as cartas do v8.4 (só se ainda tiver o Crítico) e os 9 passos dos temas (só se estiverem vazios), e tira os 4 anúncios do v8.2. O `Balance_GDD_v8` e os de antes não mudam.
- **DBG → Bônus:** "Ganância / Fúria / Descanso +1 passo", "Descansar ×2" e as cartas "Bomba" e "Cristais". No v8.4 somem os 4 anúncios do v8.2 e as cartas Rápido e Crítico, então o menu não cresceu. No alto, cada tema com o passo, o efeito e o tempo ("Ganância Médio ×2, 39 min 58 s").
- **Até a E2:** o menu do Boost do v8.2 fica vazio no v8.4 (os 4 anúncios saíram do balanço). Os temas, por enquanto, só pelo DBG.

### E2 — Na tela

- **A ampulheta** no topo da coluna dos bônus (`BuffColumn`), pelo mockup aprovado: o anel segue `RareCountdown ÷ RareInterval`; pisca com o raro na tela.
- **A janela do raro** (`RareWindowView`): a carta acende ~0,6 s e a janela fecha; sai o FECHAR depois do sorteio (o Voltar do Android segue fechando).
- **As cartas novas** no `BuffCatalog`: nome, efeito ("Bomba −1 s", "Cristais ×2"), ícone provisório; a coluna dos bônus mostra as duas.
- **O menu do Boost** (`BoostScreen`, `BoostRowView`): 3 linhas, uma por tema, com as bolinhas, o que o próximo anúncio dá e ASSISTIR / SUBIR / RENOVAR; a coluna dos bônus mostra o tema e o passo ("Ganância · Médio").
- **O modal do Descansar** (`RestScreen`): DESCANSAR e ×2 com o anúncio simulado; o resumo do dia mostra "×2".
- **DBG → Bônus:** "Raro agora" e "Contador 5 s" continuam; os botões de carta ganham as duas novas; os "+1 passo" da E1 e o "Anúncios curtos" (÷60) continuam.

**Como ficou (2026-12-02):** compila no batch do setup, sem `error CS`; o setup roda duas vezes sem mudar nada na segunda. Capturas do jogo rodando em `tools/ci/out/m9o-e2-*.png` (andar 12, Boost, Descansar, raro aberto, escolha acesa e janela fechada).

- **A ampulheta** (`RareHourglass`): é o primeiro slot da coluna dos bônus, com o anel roxo (D-407), a ampulheta de 7 quadros (a areia acompanha o anel) e o tempo embaixo ("0:42"). Some antes do andar do raro. Com o raro na fila, o halo roxo pisca e o tempo vira "RARO!".
- **O contador para enquanto o raro espera** (D-400, "fica cheia, parada"): com o raro na fila ou a janela aberta, o Núcleo não anda o contador (`IsRareWaiting`). Antes ele seguia contando por baixo. Efeito: o raro vem um pouco menos vezes (o tempo de quebrar e de escolher não conta mais).
- **A janela do raro:** sem o FECHAR. A carta escolhida acende 0,6 s e a janela fecha sozinha. Nos 30 s sem escolha, a sorteada acende e fecha do mesmo jeito. O Voltar do Android espera o brilho acabar.
- **As cartas novas** no catálogo: "BOMBA −1 s" ("Só o anão") e "CRISTAIS ×2" ("Vale no offline").
- **O menu do Boost:** 3 linhas novas, uma por tema, com o ícone, o passo e o que falta ("Médio · falta 40m"), as 3 bolinhas, "Agora: …" e "Subir: …" (no Longo, "De novo: renova o Longo") e o botão ASSISTIR / SUBIR / RENOVAR. Com o Raro Dourado, a Ganância não fala mais do "raro tier 2". As 4 linhas do v8.2 continuam na cena para os balanços antigos; cada balanço mostra só o seu jogo de linhas.
- **A coluna dos bônus:** cada tema é um ícone só, com o selo do efeito (o cristal com "×2", a lua com "+1h", a explosão da Fúria com "×2"), e o tempo que falta.
- **O Descansar** (D-408): a linha "×2 com anúncio · leva 14" fica embaixo de CONTINUAR e DESCANSAR, na largura toda. Ela fecha o modal e abre o anúncio; na recompensa, o dia fecha com as vermelhas em dobro e o resumo mostra "+14 (×2)". Nos balanços antigos a linha some e sobra um espaço de 30 px no modal (só nos antigos).
- **Ícones provisórios** (até a arte do Apellon): a ampulheta, a carta Bomba, a carta Cristais e a lua do Descanso, gerados por `tools/art/m9o_icons.py`. A Ganância usa o cristal do Apellon; a Fúria, a explosão (ícone do Anvil).
- **O botão AD** abre o menu do Boost também no v8.4.

### E3 — Documentos e conferência

- [Guia de Balanceamento](../Guia%20de%20Balanceamento.md): as cartas do v8.4, a tabela dos temas e passos, o ×2 do descanso.
- README, Roadmap, a análise do v8.4 (§6, bloco 5) e as decisões novas no [Decisões e Riscos](Decisoes%20e%20Riscos.md).
- **A subida do Bruno:** save novo, sem DBG, do andar 1 ao 20, usando a Ganância e a Fúria pelo menos uma vez e descansando com o ×2. Anotar se a ampulheta tira a graça da surpresa e se 3 anúncios para chegar no Longo pesam (as notas vão para a lista de ajustes).

## Como testar (Bruno) — ao fim de cada etapa

Cena `Assets/_Project/Scenes/Game.unity`, Play no Editor (ou `Tools → Miners Idle → Build → Rodar no celular (Android)`). Antes, `DBG → Save → Apagar save`.

**E0**

1. Abra os PNGs `tools/ci/out/m9o-e0-*.png` e aprove (ou peça mudanças) a ampulheta, o menu do Boost, o modal do Descansar e os dois ícones.

**E1** (a tela ainda é a de hoje; o DBG mostra)

1. `DBG → Andar → Ir ao andar 10`, `DBG → Bônus → Raro agora`: as cartas sorteadas são só Dano, Lascas, Dano de Crítico e Bomba (não aparece mais o Crítico +10%).
2. Pegue a Bomba −1 s (ou `DBG → Bônus → Carta Bomba`): a faixa enche em 4 s (com o Bombardeador no máximo, em 1 s, o piso).
3. Com o tier 2 (`DBG → Bônus → Tier 2: sim`), `Raro agora` pode sortear Cristais ×2 (ou `Carta Cristais`): cada quebra anda 2 na barra do andar.
4. `DBG → Bônus → Ganância +1 passo` três vezes: o alto do menu mostra "Ganância Curto ×2", "Médio ×2" e "Longo ×4", e `Tier 2` passa a dizer "sim" (o raro sorteia do tier 2). `Fúria +1 passo` e `Descanso +1 passo` também; com o Descanso, a linha "Offline se fechar agora" sobe 1 h, 2 h, 4 h.
5. `Anúncios curtos: sim` e depois `Ganância +1 passo`: em ~20 s o tema acaba, e o próximo `+1 passo` volta ao Curto.
6. `DBG → Bônus → Descansar ×2`: a tela do descanso abre com as vermelhas do dia em dobro (compare com `DBG → Dia → Descansar agora` num andar igual).

**E2**

1. Save novo; `DBG → Andar → Ir ao andar 10`: a ampulheta roxa aparece no topo da coluna da esquerda e esvazia em 1:00. Quando o raro nasce na trilha, ela fica cheia, parada, o halo pisca e o tempo vira "RARO!". (`DBG → Bônus → Contador 5 s` encurta a espera.)
2. Quebre o raro e escolha uma carta: ela acende e a janela fecha sozinha (não tem mais FECHAR). Na próxima, espere os 30 s sem escolher: a sorteada acende e a janela fecha. A ampulheta volta a esvaziar só depois disso.
3. `DBG → Bônus → Carta Bomba` e `Carta Cristais`: as duas aparecem na coluna; toque nelas para ver o nome.
4. Toque em AD: o Boost tem 3 linhas (Ganância, Fúria, Descanso). Na Ganância, ASSISTIR → RECOMPENSA: a linha mostra "Curto · falta 20m", a 1ª bolinha acesa, "Agora: …" e "Subir: …", e o botão vira SUBIR; na coluna aparece o cristal com "×2". Mais duas vezes chega no Longo (RENOVAR). Faça o mesmo na Fúria e no Descanso (a lua com "+1h").
5. `DBG → Bônus → Anúncios curtos: sim` e assista um tema: em ~20 s ele acaba, some da coluna e o botão volta a ASSISTIR.
6. Toque em DESCANSAR: embaixo dos dois botões está "×2 com anúncio · leva N". Toque nele, RECOMPENSA: a tela do descanso mostra as vermelhas em dobro, com "(×2)".

**E3**

1. Save novo, sem DBG, do andar 1 ao 20, com Ganância, Fúria e um Descansar ×2.

## Critério de pronto

- No `Balance_GDD_v84`, o raro tem as cartas do v8.4 (sem a chance de crítico; com a bomba mais rápida e o 2× cristais no tier 2).
- O contador do raro aparece; a janela fecha sozinha depois da escolha.
- O Boost tem os 3 temas com os passos Curto → Médio → Longo; a Ganância liga o tier 2 do raro; sai o 4º anúncio.
- O Descansar tem o ×2 com anúncio.
- Os balanços antigos continuam com o raro e os anúncios do v8.2.
- Compila; a bateria de testes fica para o fim do v8.4.
- Guia de Balanceamento, README, Roadmap, análise e decisões atualizados.

## Riscos

- **A P12 da análise ainda está com o Apellon** (o ×2 do Médio). Se ele responder ×3, muda o número no balanço, sem código.
- **A ampulheta pode tirar a surpresa do raro** (era o motivo da D-285). É o que o GDD pede; a subida da E3 diz se pesa.
- **Três anúncios para o Longo** podem cansar. Se pesar, a alternativa da P12 da análise (um anúncio por tema, sempre o Longo, com limite por dia) troca só a regra do passo.
- **A "Bomba −2 s" com o Bombardeador no máximo** deixa a bomba a cada 1 s por 30 s, quebrando quase tudo no começo. É o GDD; a subida mostra.
- **Muitos testes quebram** (as cartas, os 4 anúncios, o FECHAR do raro, o contador escondido). Combinado: bateria do fim, corrigidos para medir o v8.4.

## Fora deste marco

- O **Auto Upgrade** do anúncio Descanso e a compra automática (bloco 7, D-359; P4).
- O **banner** nas telas paradas (D-361): precisa do SDK e de mockup; fica para quando a rede de anúncios entrar.
- O **SDK de anúncios** (LevelPlay) e as *placements* de verdade: segue o anúncio simulado (D-218).
- Os **cristais tier 2 e 3** (bloco 6): o "2× cristais" já vale para eles quando chegarem (cada quebra conta 4 × 2 ou 10 × 2).
- A arte final das cartas novas e da ampulheta (pedido ao Apellon na lista de ajustes).

## Esforço

| Etapa | Horas |
|---|---|
| E0 | 2–3 |
| E1 | 5–7 |
| E2 | 6–8 |
| E3 | 1–2 |

Total: **~14–20 h**.

## Estado

| Etapa | Estado | Notas |
|---|---|---|
| Plano | ✅ aprovado em 2026-12-02 ("Aprovo as 7"): P1…P7 → D-400…D-406 | — |
| E0 Mockups | ✅ aprovada em 2026-12-02: o anel roxo (D-407) e o Descansar B, com o ×2 embaixo (D-408) | 4 folhas em `tools/ci/out/m9o-e0-*.png` |
| E1 O núcleo: cartas, temas e o ×2 do descanso | ✅ feita em 2026-12-02, fechada em 2026-12-06 | o passo dos temas vem dos bônus ativos, sem campo novo no save |
| E2 Na tela | ✅ feita em 2026-12-02, fechada em 2026-12-06 | o contador do raro agora para com o raro na fila (D-400); ícones provisórios; capturas em `tools/ci/out/m9o-e2-*.png` |
| E3 Documentos e conferência | ✅ 2026-12-06 | Guia de Balanceamento (§4.6 a §4.9), README, Roadmap, análise e decisões; a subida do 1 ao 20 vai para a bateria do fim |
| **Marco** | ✅ **fechado pelo Bruno em 2026-12-06 (D-410)** | Teste à mão, subida e testes automáticos na bateria do fim do v8.4 |
