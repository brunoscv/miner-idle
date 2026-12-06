# Guia de balanceamento — onde ficam as fórmulas e como mexer

> Para quem vai testar e ajustar a jogabilidade (custos, danos, tempos) sem precisar ler o código todo.
> Escrito em 2026-11-19 com o jogo no GDD v8.2; **atualizado em 2026-11-25 para o GDD v8.4** (M9j, bloco 1: balanço ativo `Balance_GDD_v84`; M9k, bloco 2: lascas pelo dano, pagas a cada golpe) e **em 2026-12-01** para o bloco 3 (M9l: o estagiário só no offline, com o Crítico dele e o COLETAR ×2) e **em 2026-12-06** para os blocos 4 (M9n: a bomba do v8.4) e 5 (M9o: o raro e os anúncios do v8.4). O bloco 6 (M9p: os cristais tier 2 e 3) entrou em 2026-12-06; o bloco 7 (automação) ainda não.

## 1. Resumo em 30 segundos

- **Quase todo número do jogo está em um arquivo só:** `Assets/_Project/Data/Balance_GDD_v84.asset`. É um ScriptableObject e se edita no **Inspector** do Unity (clicar no asset na janela Project).
- **As fórmulas** (o "jeito" de fazer a conta) ficam em C#, no núcleo `Assets/_Project/Scripts/Core/`. Os **números** que entram nelas vêm do asset. Para balancear, quase sempre basta mexer nos números; só se mexe no C# para mudar o *formato* da conta.
- **Não edite o `Balance_GDD_v84` direto.** Duplique e teste na cópia (ver §2). Motivos: testes automáticos leem os balanços do GDD, o setup do projeto repõe alguns campos, e o Bruno registra toda mudança de valor como decisão (`docs/planning/Decisoes e Riscos.md`).

## 2. Como testar um ajuste (passo a passo seguro)

1. Abra o projeto no Unity 6000.6.0f1.
2. Na janela **Project**, vá em `Assets/_Project/Data/`, clique em `Balance_GDD_v84` e aperte **Ctrl+D**. Renomeie a cópia, por exemplo `Balance_Teste`.
3. Abra a cena `Assets/_Project/Scenes/Game.unity`.
4. Na **Hierarchy**, ache o objeto que tem o componente **Mining Runner** (use a busca da Hierarchy: `t:MiningRunner`). No campo **Rules**, arraste o `Balance_Teste`. Salve a cena.
   - O setup do projeto só troca esse campo se ele estiver num balanço antigo (protótipo, v5, v7 ou v8.2); um asset seu fica.
5. Clique no `Balance_Teste` e mude os valores no Inspector. Cada campo tem **tooltip** (passe o mouse no nome) dizendo o que faz e o valor do GDD.
6. Aperte **Play**. Os valores são lidos quando o jogo começa: mudou algo, pare e dê Play de novo.
7. Se o save antigo atrapalhar (níveis comprados com o preço velho, andar alto demais), use o painel **DBG** do jogo → apagar o save / **Reiniciar run**. Para pular a subida: **DBG → Picareta / Velocidade / Mineração / Crítico +10** (níveis de graça), **Ir ao andar N** (os marcos), **DBG → Dia → +1 nv permanentes** e **+100 vermelhas**.
8. Gostou? Leve os números para o Bruno. Ele registra a decisão e passa os valores para o `Balance_GDD_v84` (e corrige os testes que medem o valor antigo).

**Alternativa rápida para a Picareta e a distância dos cristais:** o menu **DBG → Cálculos**, dentro do jogo, troca a taxa e o incremento da Picareta (passos de 0,01 e 1) e a distância entre cristais (3 m ⇄ 1 m) sem mexer em asset nenhum (vale só no aparelho/Editor de quem trocou; "Padrão GDD" volta tudo).

### Como cada linha de melhoria é descrita no asset

Toda melhoria (Picareta, Velocidade, Memória…) é um bloco com 5 campos:

| Campo | O que é |
|---|---|
| **Cost Formula** | O formato do custo (tabela abaixo) |
| **Base Cost** | Custo da 1ª compra (ou o multiplicador, na DamageScaled) |
| **Cost Growth** | Quanto o custo cresce por compra |
| **Max Level** | Número máximo de compras. **0 desliga a linha** (some da loja) |
| **Effect** | O que cada nível dá; o significado depende da linha (ver §4) |

`n` = número de compras já feitas (começa em 0). O custo mostrado é o da **próxima** compra.

| Cost Formula | Conta do custo | Quem usa hoje |
|---|---|---|
| **Exponential** | `Base Cost × Cost Growth^n` | Picareta, Velocidade, Mineração, Crítico, Estagiário e a árvore dele |
| **Linear** | `Base Cost + Cost Growth × n` | Bombardeador e Olho Treinado (v8.4) |
| **OffsetExponential** | `Base Cost + Cost Growth^n` | as outras permanentes (lascas vermelhas): `10 + 1,5^n` = 11, 11,5, 12,25… |
| **DamageScaled** | `Base Cost × (dano atual da Picareta)` | ninguém no v8.4 (era a Picareta do v8.2) |

## 3. Onde fica cada coisa (arquivos)

| Arquivo | O que tem | Mexe para balancear? |
|---|---|---|
| `Assets/_Project/Data/Balance_GDD_v84.asset` | **Todos os números**: cristal, andares, anão, loja, estagiário, crítico, raro, anúncios, bomba, descanso, permanentes e marcos de andar | **Sim** (numa cópia) |
| `Assets/_Project/Scripts/Game/Data/MiningRulesAsset.cs` | A classe do asset acima: os campos, tooltips e valores padrão; converte o asset nas regras do núcleo | Só para criar campo novo |
| `Assets/_Project/Scripts/Core/Mining/MiningRules.cs` | Fórmulas de vida e lascas do cristal por andar, requisito do Próximo Andar, teto do offline, marcos de andar | Só para mudar o formato |
| `Assets/_Project/Scripts/Core/Economy/UpgradeDefinition.cs` | As 4 fórmulas de custo (tabela acima) | Só para mudar o formato |
| `Assets/_Project/Scripts/Core/Economy/MinerStats.cs` | Dano, intervalo, corrida, multiplicador de lascas e crítico **do anão** | Só para mudar o formato |
| `Assets/_Project/Scripts/Core/Economy/InternStats.cs` | Dano, intervalo e lascas offline **do estagiário** | Só para mudar o formato |
| `Assets/_Project/Scripts/Core/Economy/Permanents.cs` | Efeito de cada permanente (Sangue, Coração, Memória, Atalho…) | Só para mudar o formato |
| `Assets/_Project/Scripts/Core/Economy/PermanentRules.cs` | Tabela das lascas vermelhas por andar (`RedShardTable`) | Só para mudar o formato |
| `Assets/_Project/Scripts/Core/Economy/FloorMilestones.cs` | Os marcos 15, 45 e 60 do v8.4 (estagiário no começo do dia, vermelhas ×2, −100 cristais) | Só para mudar o formato |
| `Assets/_Project/Scripts/Core/Economy/Purchases.cs` | Regra de compra; a Velocidade vira MÁX quando o golpe chega ao piso (D-371) | Só para mudar o formato |
| `Assets/_Project/Scripts/Core/Mining/MiningSimulation.cs` | O loop: aplica bônus do raro/anúncio, rola o crítico, multiplicador do crítico (linhas ~850–870 e ~1290–1315) | Só para mudar o formato |
| `Assets/_Project/Scripts/Core/Mining/BombRules.cs` | Regras da bomba | Só para mudar o formato |
| `Assets/_Project/Scripts/Core/Economy/OfflineMining.cs` | Conta do que o estagiário minera com o app fechado | Só para mudar o formato |
| `Assets/_Project/Data/ShopCatalog.asset` | **Textos e ícones** da loja e das permanentes (título, formato do efeito) — não tem número de regra | Só se mudar o texto |
| `Assets/_Project/Data/BuffCatalog.asset`, `FeedbackTexts.asset` | Textos e ícones dos bônus e mensagens | Não |
| `Assets/_Project/Data/Biomes/Caverna_01…10.asset` | **Só visual** (texturas, cor, névoa) de cada bioma | Não |
| `Balance_GDD_v1/v5/v7/v8`, `Balance_Prototipo` | Balanços antigos (o `v8` é o GDD v8.2), só para comparação; **o jogo não usa** | Não |

## 4. Mapa: fórmula → funcionalidade

Nomes em **negrito** são os campos do asset como aparecem no Inspector (o Unity mostra `pickaxeCaveGrowth` como "Pickaxe Cave Growth"). Os valores são os do `Balance_GDD_v84` hoje.

**Unidades:** distância em "unidades da trilha", **1 m = 2 un**. Tempo em segundos. `andar` começa em 1.

### 4.1 Cristal e andares

| Funcionalidade | Fórmula | Campos (valor atual) | Código |
|---|---|---|---|
| **Vida do cristal** no andar | `Crystal Health × Cave Health Growth^(andar − 1)` | **Crystal Health** 1 · **Cave Health Growth** 1,5 | `MiningRules.CrystalHealthIn` |
| **Lascas (moeda) por cristal** | `vida do andar` × multiplicador de lascas (§4.3), **pagas a cada golpe pelo dano causado** (§4.3); a quebra conta, mas não paga (D-348) | **Reward Formula** Health (**Crystal Reward** e **Cave Reward Growth** não valem nela; no v8.2 era FloorScaled: `vida × 0,2 × max(1, andar − 1)`, pago na quebra) | `MiningRules.CrystalRewardIn`, `MiningRules.PaysPerHit` |
| **Número de andares** | — | **Cave Count** 100 | |
| **Bioma** (troca de visual) | a cada **Levels Per Biome** andares | **Levels Per Biome** 10 | `MiningRules.BiomeOf` |
| **Cristais para o Próximo Andar** | `andar × Floor Breaks − Memória − (Floor Discount com o recorde no Floor Discount Floor)` (mín. 0) | **Floor Breaks** 5 · **Floor Discount Floor** 60 · **Floor Discount** 100 | `Permanents.FloorRequirement` |
| **Fila de cristais** | começa com **Initial Crystals**; nasce 1 a cada **Spawn Interval** s até **Max Crystals**; abaixo de **Min Crystals** nasce na hora | 10 · 5 s · 12 · 10 | `CrystalTrack.cs` |
| **Distância entre cristais** | `Min Crystal Spacing − Atalho × 0,5 m` (mín. 10% da base) | **Min Crystal Spacing** 6 un (3 m) | `Permanents.CrystalSpacing` |
| Avanço automático / estagiário / raro liberam no andar | recorde de andar ≥ valor | **Auto Advance Floor** 3 · **Intern Floor** 1 · **Rare Floor** 10 | `MiningRules.Is…Unlocked` |
| Marcos do v8.4 (para sempre, pelo recorde) | dia começa com o estagiário · vermelhas ×2 · −100 cristais | **Intern Start Floor** 15 · **Red Shards Double Floor** 45 · **Floor Discount Floor** 60 | `FloorMilestones` |

Exemplo (vida / lascas do cristal inteiro sem bônus): andar 1 → 1 / 1 · andar 3 → 2,25 / 2,25 · andar 10 → 38,4 / 38,4 · andar 20 → 2.217 / 2.217. No v8.2 eram 0,2 · 0,9 · 69,2 · 8.424: o começo rende mais e, do andar 10 em diante, menos.

**Os cristais tier 2 e 3** (M9p, D-349, D-411…D-416): cada cristal que nasce (menos o raro, que é sempre base) sorteia o tier pelo andar: primeiro o tier 3, depois o tier 2 no que sobrou; o resto é base. As faixas ficam no **Crystal Tiers** do asset (uma entrada por tier, com as faixas `a partir do andar → chance`).

| Funcionalidade | Fórmula | Campos (valor atual) | Código |
|---|---|---|---|
| **Vida e lascas do tier** | `Health Factor × as do cristal base do andar`; os golpes pagam o dano (§4.3) e **a quebra paga a vida inteira de novo** × o multiplicador de lascas | tier 2: **Health Factor** 2 · tier 3: 4 | `CrystalTrack`, `MiningSimulation.BreakReward` |
| **Peso na barra do andar** | a quebra conta **Bar Weight** × a carta Cristais ×2 (D-412); a sobra se perde | tier 2: **Bar Weight** 4 · tier 3: 10 | `MiningSimulation.RegisterBreakOf` |
| **Chance (faixa)** | vale a última faixa que começa até o andar; 1 = substitui o de baixo | tier 2: 1 → 20% · 20 → 40% · 50 → 80% · 60 → 100% · tier 3: 1 → 10% · 31 → 20% · 51 → 40% · 81 → 50% | `CrystalTiers.ChanceAt` |
| **Chance de verdade** (o sorteio de cima para baixo) | `tier 3 = c3`; `tier 2 = (1 − c3) × c2`; `base = o resto` | andar 1: 10 / 18 / 72% · 20: 10 / 36 / 54% · 31: 20 / 32 / 48% · 50: 20 / 64 / 16% · 55: 40 / 48 / 12% · 60: 40 / 60 / 0% · 81+: 50 / 50 / 0% | `CrystalTiers.ProbabilityAt` |
| Na tela | tier 2 a 1,5× o base (o desenho do Apellon), tier 3 a 1,8× (gerado, provisório); sem rachadura, o golpe brilha | **Tier 2 Scale** 1,5 · **Tier 3 Scale** 1,8 (no `DescentStage`) | `DescentStage.CrystalSizeOf` |

**O ritmo:** o peso médio de um cristal na barra é 2,44 nos andares 1–19, 2,98 no 20–30, 3,76 no 31–49, 4,72 no 50, 6,04 no 55, 6,4 no 60 e 7 do 81 em diante. Os andares fecham com bem menos cristais do que pede o `andar × 5`, e cada um rende mais lascas (tier 2: 2× a vida, paga duas vezes = 4× o base; tier 3: 8× o base).

**A parede da descida** (M9m E7, D-385): no DESCER e no avanço automático, uma parede sobe à frente e o anão precisa quebrá-la antes da transição.

| Funcionalidade | Fórmula | Campos (valor atual) | Código |
|---|---|---|---|
| **Vida da parede** | `Floor Wall Life Factor × vida do cristal do andar que se deixa` | **Floor Wall Life Factor** 2 (0 = sem parede, os balanços antigos) | `MiningRules.FloorWallHealthIn` |
| **Lascas da parede** | `Floor Wall Life Factor × lascas do cristal`, pagas a cada golpe pelo dano (§4.3), com o multiplicador de lascas; a quebra não conta na barra | (vem da vida) | `MiningRules.FloorWallRewardIn`, `MiningSimulation.PayHit` |
| **Tempo por andar** | mais a corrida até ela e `⌈vida dela ÷ dano⌉` golpes; o crítico e a bomba (a % da vida dela) valem | — | `MiningSimulation.RaiseFloorWall` |

Exemplo (vida da parede, sem bônus): andar 1 → 2 (1 golpe com o dano 2 de começo) · andar 10 → 76,9 de vida e ~76,9 lascas × o multiplicador · andar 20 → 4.434. Como fonte de lascas, a parede rende o mesmo que 2 cristais do andar. Como custo de tempo, pesa mais nos andares em que o dano está atrasado em relação à vida.

### 4.2 Anão: dano, velocidade, corrida

| Funcionalidade | Fórmula | Campos (valor atual) | Código |
|---|---|---|---|
| **Dano da Picareta** | `Damage + Pickaxe.Effect × n + Pickaxe Cave Growth^n` (n = compras) × Sangue da Montanha × bônus ativos | **Damage** 1 · **Pickaxe.Effect** 0 (o "incremento") · **Pickaxe Cave Growth** 1,2 (a "taxa") · **Pickaxe Formula** LevelScaled | `MinerStats.Compute` |
| **Custo da Picareta** | `5 × 1,5^n` (Exponential) | **Pickaxe**: Base Cost 5 · Cost Growth 1,5 · Max Level 199 (o nível 200) | `UpgradeDefinition.CostAt` |
| **Intervalo entre golpes** (Velocidade) | `max(Min Hit Interval, Hit Interval − Speed.Effect × n − Tempo Curto)` ÷ bônus; no piso, a linha vira MÁX (D-371) | **Hit Interval** 2 s · **Speed**: Effect 0,01 · Max 100 · **Min Hit Interval** 0,1 s | `MinerStats.Compute` |
| **Custo da Velocidade** | `10 × 3^n` | **Speed**: Base Cost 10 · Cost Growth 3 | |
| **Corrida** | `Walk Speed × (1 + Boots.Effect × n)` | **Walk Speed** 4 un/s · **Boots** desligada (Max 0) | |
| Primeiro golpe ao chegar no cristal | Immediate = bate na chegada | **Arrival Strike** Immediate | |
| Volta da picareta | segundos parados depois do golpe se o cristal quebrou | **Swing Recovery** 0,72 | |
| Picareta Dupla | ×Effect no dano | **Double Pickaxe** desligada (Max 0) | |

Exemplo da Picareta (dano / custo da próxima): 0 compras → 2 / 5 · 5 → 3,49 / 38 · 10 → 7,19 / 288 · 20 → 39,3 / 16.626 · 199 (máx.) → ~5,7 × 10¹⁵. Velocidade: 10, 2.430 na 6ª compra, 590.490 na 11ª.

### 4.3 Lascas (moeda) e crítico

| Funcionalidade | Fórmula | Campos (valor atual) | Código |
|---|---|---|---|
| **Lascas de um golpe** (v8.4) | `min(dano, vida que restava) × (lascas do cristal ÷ vida dele) × multiplicador de lascas`, na hora do golpe; vale para o golpe do anão e da bomba (D-373); no v8.4 o estagiário não bate com o jogo aberto (D-354), e nos balanços antigos o golpe dele também paga. O dano além da vida não paga; o multiplicador é o **de agora** (uma carta ou compra vale já no golpe seguinte) | (vem da vida, §4.1, e do multiplicador abaixo) | `MiningSimulation.PayHit` |
| **Multiplicador de lascas** | `1 + Mining.Effect × n + Coração Ardente` × cartas/anúncios; a Mineração do estagiário **não** entra com o jogo aberto no v8.4 (só vale no offline, D-354; nos balanços antigos ainda soma, D-209) | **Mining**: Effect 0,1 (+10%/nível) · Max 200 (sem teto além do nível máximo) | `MinerStats.Compute` |
| **Custo da Mineração** | `10 × 2,5^n` | **Mining**: Base Cost 10 · Cost Growth 2,5 | |
| **Chance de crítico** | `Crit Chance + Critical.Effect × n + Dedos Nervosos + cartas/anúncios` (máx. do v8.4: 50% + 50% = 100%) | **Crit Chance** 0 · **Critical**: Effect 0,01 · Max 50 | `MiningSimulation.CritChance` |
| **Custo do Crítico** | `10 × 2,5^n` | **Critical**: Base Cost 10 · Cost Growth 2,5 | |
| **Dano do crítico** | `(Crit Multiplier + Dedo Fogoso) × cartas/anúncios de Dano de Crítico`; a chance acima de 100% não dá mais dano (D-366) | **Crit Multiplier** 1,5 | `MiningSimulation.CritMultiplier` |

### 4.4 Estagiário (2º minerador)

No v8.4 (**Intern Offline Only** ligado no `Balance_GDD_v84`, M9l) ele **só trabalha com o app fechado**: com o jogo aberto não aparece, não bate e as melhorias dele não valem (D-354). Tudo desta seção é o que ele leva para o offline (§4.5). Desligar o campo volta ao estagiário na tela dos balanços antigos.

| Funcionalidade | Fórmula | Campos (valor atual) |
|---|---|---|
| **Contratar** | compra única, desde o andar 1 (**Intern Floor** 1) | **Intern**: Base Cost 500 · Max 1 (0 = sem estagiário) |
| **Dano dele** | `Intern Pickaxe.Effect × Intern Pickaxe Damage Growth^n × (1 + Treinar)` | **Intern Pickaxe**: Effect 5 · **Intern Pickaxe Damage Growth** 2 |
| Custo da Picareta dele | `50 × 1,5^n`, máx. 100 | **Intern Pickaxe**: Base Cost 50 · Cost Growth 1,5 |
| **Intervalo dele** | `max(Min Hit Interval, Hit Interval − Intern Speed.Effect × n)`; no piso, MÁX | **Intern Speed**: Effect 0,01 · custo `50 × 2,5^n` · máx. 100 |
| **Mineração dele** | +Effect no que ele traz do offline (no v8.4, não soma no jogo aberto) | **Intern Mining**: Effect 0,1 · custo `50 × 2,5^n` · máx. 100 (+1000%) |
| **Crítico dele** (M9l, D-368) | chance = `Intern Critical.Effect × n` (máx. 50%); no offline, entra como média: `dano × (1 + chance × (Crit Multiplier − 1))`, com o ×1,5 de base e **sem** o Dedo Fogoso (D-354). Com 50%: ×1,25 | **Intern Critical**: Effect 0,01 · custo `20 × 2,5^n` · máx. 50 |

Código: `InternStats.Compute` (e `InternStats.OfflineDamage` para a média). O crítico do anão e o Sangue da Montanha **não** valem para ele.

### 4.5 Offline (app fechado)

| Funcionalidade | Fórmula | Campos (valor atual) |
|---|---|---|
| Teto de tempo que conta | 4 h; 6 h depois de chegar ao andar 20; + horas dos anúncios ativos ao fechar, até o teto dos anúncios | **Offline Max Hours** 4 · **Offline Deep Hours** 6 · **Offline Deep Floor** 20 · **Ad Offline Cap Hours** 8 |
| O que rende | só o estagiário minera: cristais = tempo ÷ (corrida + ⌈vida ÷ dano médio⌉ golpes); cada cristal rende as lascas dele inteiro (no v8.4, a vida) × Mineração dele. O dano médio leva o Crítico dele (§4.4) | (vem das linhas do estagiário) |
| A parede da descida no offline (M9m E7, D-385) | com o avanço automático, cada andar descido custa também a parede (§4.1): a corrida e `⌈vida dela ÷ dano médio⌉` golpes, e ela paga as lascas dela × Mineração dele. Uma parede de pé ao fechar é a primeira que ele quebra; se o tempo acaba no meio, os golpes que couberam pagam e ela volta de pé com a vida que falta. Os andares pulados no começo do dia não têm parede | **Floor Wall Life Factor** (§4.1) |
| Os tiers no offline (M9p, D-415) | sem sorteio: o tempo por cristal, as lascas (com a vida paga de novo na quebra) e o peso na barra pela média das chances do andar (§4.1) | **Crystal Tiers** (§4.1) |
| COLETAR ×2 (M9l, D-360, D-378) | depois do anúncio (simulado, 30 s), entram `2 ×` as lascas da volta; os andares descidos e os raros não dobram. Só no balanço com o estagiário só offline | — (o 2 é do código: `OfflineReturnScreen`) |

Código: `OfflineMining.cs`.

### 4.6 Bomba

| Funcionalidade | Fórmula | Campos (valor atual) |
|---|---|---|
| **Dano da bomba** | `força × vida máxima` do alvo (sem crítico nem bônus); o dano paga lascas como um golpe, com o multiplicador (D-373) | **Bomb Fractions** 1,1 · 1,2 · 1,3 · 1,4 · 1,5 · 1,6 · 1,7 · 1,9 (a 1ª é de graça; cada compra da permanente Bomba passa para a próxima) |
| **Força no andar** | `força = max(Bomb Min Fraction, fração − Bomb Floor Decay × andar)`: a Pequena tira 104% no andar 6 e 80% no 30 (D-352); a explosão usa a força do andar em que a bomba saiu | **Bomb Floor Decay** 0,01 · **Bomb Min Fraction** 0,01 |
| **Quando existe** | só com o recorde no **Bomb Floor**; aparece cheia e com o aviso "Bomba liberada!" até o primeiro lançamento (D-397) | **Bomb Floor** 5 |
| **Alvo** | da 1ª à **Bomb Tier 2 Level**ª bomba: 1 cristal, o alvo do anão (D-395, D-396); dela em diante: todos no alcance. A compra dessa bomba pede o recorde no **Bomb Tier 2 Floor** | **Bomb Tier 2 Level** 4 (a 5ª, a Dinamite) · **Bomb Tier 2 Floor** 50 |
| Recarga / voo / alcance | recarga = `Bomb Charge Seconds − Bombardeador` (mín. 10%), depois `− carta Bomba` (mín. 1 s, D-405) | **Bomb Charge Seconds** 5 · **Bomb Flight Seconds** 0,4 · **Bomb Reach** 7 un (3,5 m) |

Com os campos de andar em 0 (os balanços de antes do v8.4), a bomba existe desde o começo, é sempre em área e não perde força.

Código: `BombRules.cs` e `MiningSimulation`.

### 4.7 Cristal raro (as cartas)

| Funcionalidade | Fórmula | Campos (valor atual) |
|---|---|---|
| Quando nasce | a cada **Rare Interval** s de run, depois do andar **Rare Floor** (0 = usa **Rare Chance** por cristal). O contador **aparece** (a ampulheta de anel roxo, D-400, D-407) e **para** enquanto um raro espera na fila ou a janela está aberta | **Rare Interval** 60 · **Rare Chance** 0,15 (só sem contador) |
| Tempo para escolher | depois disso o jogo sorteia; a carta escolhida acende 0,6 s e a janela fecha sozinha (D-356) | **Rare Choose Seconds** 30 |
| **Cartas (tier 1)** | Damage = dano ×valor · Shards = lascas ×valor · CritDamage = dano do crítico ×valor · BombCharge = −valor s na carga da bomba (só com a bomba liberada) · FloorCount = cada quebra conta valor na barra do andar (vale no offline, não na parede da descida) | **Rare Cards**: Damage 2 · Shards 2 · CritDamage 2 · BombCharge 1, 30 s cada |
| **Cartas (tier 2)** | com o Raro Dourado ou a Ganância; as do tier 1 mais as que só existem aqui | **Rare Tier 2 Cards**: Damage 4 · Shards 4 · CritDamage 4 · BombCharge 2 · FloorCount 2, 30 s |

Código: `Bonuses.cs`, `RareWindow.cs`, `MiningSimulation`.

### 4.8 Anúncios (Boost)

No v8.4 são **3 temas** (D-358), cada um com 3 passos: o 1º anúncio dá o Curto; assistir de novo com o tema ativo sobe para o Médio e depois o Longo, com o tempo cheio do passo novo; no Longo, renova. Quando o bônus do tema acaba, ele volta ao Curto (D-401). O passo não fica no save: vem dos bônus ativos.

| Tema | Efeito | Campos (valor atual, **Ad Themes**: Curto · Médio · Longo) |
|---|---|---|
| Ganância | lascas ×Multiplier e o raro no tier 2 enquanto dura | ×2 / 20 min · ×2 / 40 min · ×4 / 80 min |
| Fúria | dano e dano do crítico ×Multiplier | ×2 / 20 min · ×2 / 40 min · ×4 / 80 min |
| Descanso | soma Offline Hours ao teto do offline (até 8 h) e liga o **Auto Upgrade** pelo tempo do passo: as melhorias do anão compram sozinhas como "Sempre", mesmo antes do andar 30 e com "Nunca" (D-403, D-421; §4.10) | +1 h / 20 min · +2 h / 40 min · +4 h / 80 min |

O ×2 do Médio é provisório, até o Apellon responder (P12 da análise do v8.4). **Ad Offers** e **Ad Rare Tier 2 Minutes** são do v8.2 e ficam vazios no `Balance_GDD_v84`.

**Ad Speed Divisor** e **Ad Boost Seconds** são do v7 e ficam em 0 (desligados).

### 4.9 Descansar, lascas vermelhas e permanentes

**O ×2 do Descansar** (D-404, D-408): com o anúncio, as lascas vermelhas do dia saem em dobro (`Rest(força, 2)`); o resumo do dia mostra "(×2)".

**Lascas vermelhas ganhas ao descansar** = soma, do andar **Rest Level** até o andar alcançado, de: **Red Shard Per Level** (1) por andar; nos múltiplos de **Red Shard Milestone Step** (10) vale **Red Shard Milestone** (5); a partir de **Red Shard Big Milestone From** (50), o múltiplo vale **Red Shard Big Milestone** (10). Ex.: chegar ao andar 20 dá 5 + 9 + 5 = 19. Depois, `× (1 + Olho Treinado) × (2 com o recorde no Red Shards Double Floor, 45)` (D-370). Código: `RedShardTable` em `PermanentRules.cs` e `Permanents.Pending`.

Permanentes (custo em lascas vermelhas; a maioria `Base Cost + Cost Growth^n`):

| Permanente | Campo | Efeito por nível (Effect) | Máx. | Onde age |
|---|---|---|---|---|
| Memória | **Memory** | −5 cristais no requisito do Próximo Andar (custo `10 + 1,1^n`) | 100 | `FloorRequirement` |
| Sangue da Montanha | **Mountain Blood** | +100% no dano final (`10 + 1,5^n`) | 40 | `DamageMultiplier` |
| Coração Ardente | **Burning Heart** | +100% de lascas (`10 + 1,5^n`) | 40 | `RewardBonus` |
| Dedos Nervosos | **Nervous Fingers** | +5% de chance de crítico (`10 + 1,5^n`) | 10 | `CritBonus` |
| Dedo Fogoso | **Fiery Finger** | +0,05 no dano do crítico, mostrado "+5%" (`10 + 1,5^n`) | 40 | `CritDamageBonus` |
| Alma dos Anões | **Dwarf Soul** | a run começa com +1 nível de Picareta (`5 + 1,1^n`) | 100 | `StartingPickaxe` |
| Treinar Estagiário | **Intern Training** | +100% no dano do estagiário (`10 + 2^n`) | 10 | `InternDamageMultiplier` |
| Promoção do Estagiário | **Intern Promotion** | **desligada no v8.4** (Max 0): o marco do andar 15 faz o mesmo (D-367) | 0 | `StartsWithIntern` |
| Atalho | **Shortcut** | −0,5 m entre cristais (`10 + 5^n`) | 5 | `CrystalSpacing` |
| Raro Dourado | **Golden Rare** | compra única (500): cartas no tier 2; abre no andar do raro | 1 | `HasGoldenRare` |
| Bomba | **Bomb** | passa para a próxima bomba da lista (`10 + 3^n`: 11, 13, 19, 37…); trancada antes do andar 5, e a 4ª compra antes do 50 (D-397, D-398) | 7 | `BombLevel` |
| Tempo Curto | **Short Time** | −0,1 s no intervalo do golpe (`10 + 2^n`) | 10 | `ShortTimeSeconds` |
| Bombardeador | **Bomber** | −0,5 s na carga da bomba (Linear `15 + 5n`) | 4 | `BombChargeReduction` |
| Olho Treinado | **Trained Eye** | +100% de lascas vermelhas (Linear `10 + 5n`) | 10 | `Pending` |

Todas em `Assets/_Project/Scripts/Core/Economy/Permanents.cs`.

### 4.10 Automação e marcos (M9q)

**Os marcos** (o recorde de andar libera para sempre, D-253, D-363). A lista sai das regras (`FloorMilestoneList`), na
ordem do andar; um campo em 0 tira o marco (e o tracinho da barra):

| Andar | Marco | Campo |
|---|---|---|
| 3 | avanço automático | **Auto Advance Floor** |
| 5 | a bomba | **Bomb Floor** |
| 10 | o cristal raro | **Rare Floor** |
| 15 | o dia começa com o estagiário | **Intern Start Floor** |
| 20 | offline de 6 h | **Offline Deep Floor** |
| 25 | **bomba automática** | **Auto Bomb Floor** |
| 30 | **compra automática** (anão) | **Auto Buy Floor** |
| 40 | **compra do estagiário** | **Intern Auto Buy Floor** |
| 45 | lascas vermelhas em dobro | **Red Shards Double Floor** |
| 50 | a bomba tier 2 | **Bomb Tier 2 Floor** |
| 60 | −100 cristais em todo andar | **Floor Discount Floor** · **Floor Discount** |

**A compra automática** (D-359, D-417…D-419), em `AutoBuyer.cs`:

| Funcionalidade | Regra | Onde mexer |
|---|---|---|
| A sequência | uma só, na ordem da loja: Picareta, Velocidade, Mineração, Crítico, Estagiário (o grupo do anão, do andar 30) e as 4 do estagiário (do 40). Linha no MÁX, trancada ou de um grupo desligado sai da vez | `AutoBuyer.DwarfLines` / `InternLines` (código) |
| "Muito cara" | a linha da vez custa mais que **2×** a mais barata de todas: a vez vai para a mais barata; se não, compra 1 nível e a vez passa à seguinte; sem lascas, espera | `AutoBuyer.TooExpensiveFactor` = 2 (código) |
| O ritmo | com o jogo aberto, uma decisão a cada **0,5 s** de jogo (comprando ou esperando) | `MiningSimulation.AutoBuyInterval` = 0,5 (código) |
| Os modos | **Sempre**: com o jogo aberto e no COLETAR · **Só offline**: só no COLETAR, de uma vez, depois do ×2 · **Nunca**. Fábrica: anão Sempre, estagiário Só offline (D-420) | AJUSTES (`settings.json`, não o save) |
| Auto Upgrade | o anúncio Descanso faz o grupo do anão valer como Sempre pelo tempo do passo (20 / 40 / 80 min) | **Ad Themes** (o tempo do passo do Descanso) |

**A bomba automática** (D-353, D-424): do **Auto Bomb Floor** (25) em diante, com o ajuste ligado (fábrica), a bomba sai
assim que enche, se houver cristal no alcance. Num save em que a bomba nunca foi lançada à mão, espera o primeiro
lançamento. O jogador ainda pode lançar à mão.

**O começo do dia** (D-362, D-422): com **Skip Free Floors At Start** ligado, o INICIAR vai direto ao primeiro andar que
pede algum cristal (`FloorRequirement` > 0), numa transição só, sem parede; o recorde e as lascas vermelhas contam lá. Com
a Memória no máximo (−500) e o −100 do andar 60, os andares até o ~120 pediriam 0: o pulo vai até o último andar que pede
algo.

Com os campos de andar em 0 e o pulo desligado (os balanços de antes do v8.4), não há automação e o dia começa no 1.

Código: `AutoBuyer.cs`, `FloorMilestoneList.cs`, `FloorMilestones.cs` e `MiningSimulation` (a compra, a bomba e o pulo).

## 5. Cuidados

- **Max Level 0 desliga** a linha (some da loja). É o jeito certo de tirar uma melhoria do teste.
- **Valores inválidos desligam o sistema, com aviso no Console** (`[Valores] …`): fração da bomba fora de 0–1, carta repetida, anúncio sem minutos etc. Se uma coisa "sumiu", olhe o Console.
- **Setup repõe alguns campos** quando roda (menu `Tools → Miners Idle → Projeto` e todo build): o `Balance_GDD_v84` só nasce se não existe (apagar ele faz o setup criar de novo a partir do v8.2 com os números do v8.4); no v84, zerar o **Intern Start Floor**, o Max Level do **Short Time** ou o **Auto Buy Floor** faz o setup preencher de novo os marcos, as permanentes novas ou os marcos da automação (25, 30, 40 e o pulo). Na cópia (`Balance_Teste`) isso não acontece.
- **Testes automáticos** (`Tests/EditMode/GddV8RulesTests.cs`, `CalculationTests.cs`, `AdOffersTests.cs`, `RareCounterTests.cs`, `PlayMode/CalculationsPanelTests.cs`) leem o `Balance_GDD_v8` (o v8.2) e conferem os números de lá. Combinado com o Bruno: na bateria do fim do v8.4 eles passam a medir o `Balance_GDD_v84`.
- **Build para o celular** usa o balanço que estiver no campo **Rules** do Mining Runner na cena `Game`. Para testar no aparelho com a cópia, basta ela estar ligada lá.
- **Textos da loja** ("+10% de dano" etc.) vêm de `ShopCatalog.asset` com o valor calculado pelo núcleo; mudar o Effect atualiza o número mostrado.
- **Arredondamento** só na exibição (`Core/Text/NumberFormatter.cs`); a conta usa `double` cheio.
