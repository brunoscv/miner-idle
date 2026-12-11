# Marco 10a — Som e música

> Plano de 2026-12-06, **aprovado em 2026-12-11** com as oito recomendações ("aprovo as 8": P1…P8 → D-426…D-433). É a **frente 2** da D-425 (a trilha sonora), a parte de áudio do
> M10 do [Roadmap](Roadmap.md). Anda junto com a frente 1 (os testes do v8.4) e a frente 3
> ([M10b — Abertura e carregamento](Marco%2010b%20-%20Abertura%20e%20carregamento.md)). Os sons vêm da
> [Lista de sons](Lista%20de%20sons.md): áudio de verdade, de bancos gratuitos com licença conferida (Bruno, 2026-12-06).

## Objetivo

**O jogo passa a ter som de verdade e música.** Os 7 bipes provisórios do M5 (`SfxSynth`) viram arquivos escolhidos pelo
Bruno; as ações que hoje são mudas (a bomba, os botões, o marco, o COLETAR, o descanso…) ganham som; e cada parte da mina
ganha música, com troca suave ao descer e uma faixa calma no descanso. Os AJUSTES ganham o volume da música, separado do
dos efeitos.

**Para você:** jogar com o som ligado e sentir o golpe, a quebra e a bomba; descer de bioma e ouvir a música mudar; ir
descansar e ouvir a música da taverna; baixar a música nos AJUSTES sem perder os efeitos.

## O que muda (e o que fica)

| Peça | Hoje | No 10a |
|---|---|---|
| **Efeitos** | 7 bipes gerados por código (`SfxSynth`): golpe, crítico, quebra, compra, marco, descida, explosão | os mesmos 7 com **arquivos** (com até 4 variações por som), e o bipe fica só de reserva quando falta o arquivo |
| **Ações mudas** | lançar a bomba, bomba pronta, parede caindo, tier 2 e 3, botões, janelas, carta, marco liberado, COLETAR, descanso, sem saldo | ganham som (os itens 8 a 20 da [Lista de sons](Lista%20de%20sons.md)) |
| **Música** | não existe | um **tocador** com loop e troca suave: uma faixa por grupo de biomas (P1) e a do descanso |
| **AJUSTES** | um volume só ("Volume", dos efeitos) | **"Efeitos"** e **"Música"**, cada um com o seu deslizador |
| **Créditos** | `CREDITS.md` só para arte e fontes | ganha a seção **Áudio**, com cada arquivo (autor, link, licença, data) |

Ficam **como estão**: o momento de cada som (o `SoundBoard` já toca na hora da regra; a animação só ilustra), o tremor,
a vibração, o DBG "Som" de liga/desliga e os textos.

## Como fica por dentro

- **Os sons em dados:** um `SoundCatalog` (ScriptableObject em `Data/`) liga cada som do jogo a uma lista de arquivos, um
  volume e uma variação de altura. O `SoundBoard` sorteia um dos arquivos a cada vez (golpe repetido não cansa). Sem
  arquivo, toca o bipe de hoje: nada quebra enquanto a escolha não termina.
- **A música em dados:** cada `BiomeDefinition` ganha o campo da música (os biomas do mesmo grupo apontam a mesma faixa,
  P1); o descanso tem a dele no catálogo. Um `MusicPlayer` (`Presentation/Audio`) só escuta: a troca de andar (o bioma
  novo), o descanso e a volta. Duas fontes de áudio fazem a troca suave (uma some enquanto a outra entra).
- **Importação no setup** (como a arte): efeitos curtos descomprimidos na memória (tocam na hora, sem atraso); música em
  **streaming** com Vorbis (lida aos poucos, ocupa pouco no APK). Arquivos em `Assets/_Vendor/Audio/<pacote>/`, cada um
  com a licença ao lado, e a linha no `CREDITS.md`.
- **Volume da música** no `settings.json` (versão 3, com o padrão da P3), aplicado pelo `SettingsEffects` como o dos
  efeitos.
- **DBG → Som** (novo): tocar cada som da lista, pular para a música do próximo grupo e "Música: sim/não", para ouvir
  tudo sem jogar até lá.

## Perguntas para o Bruno

| # | Pergunta | Recomendação |
|---|---|---|
| **P1** (D-426) | **Uma música por bioma (10) ou menos faixas?** O jogo tem 10 biomas, 10 andares cada (Entrada da mina … Coração do vulcão). Com material gratuito é difícil achar 10 faixas que combinem entre si. | **4 faixas por grupo de biomas**, do mesmo autor: **1–3** (Entrada, Galeria, Veio: alegre, a mina de todo dia), **4–6** (Zona metálica, Câmara, Fenda cristalina: mais misteriosa), **7–8** (Profundidade térmica, Abismo: mais tensa), **9–10** (Núcleo, Coração do vulcão: épica). Mais a do descanso. Como a música fica no bioma (dados), dá para chegar às 10 depois sem mexer em código. |
| **P2** (D-427) | **Como a música troca?** | **Troca suave de 1,5 s** na transição de andar, só quando o grupo muda; no descanso, entra a faixa calma; na volta à mina, a do bioma. A música **não reinicia** a cada andar do mesmo grupo. Nas janelas (loja, AJUSTES, cartas) a música só **abaixa um pouco**, sem parar. |
| **P3** (D-428) | **O volume da música nos AJUSTES.** | Dois deslizadores: **"Efeitos"** (o de hoje, 80%) e **"Música"** (novo, **60%** de fábrica: a música fica por baixo dos golpes). Os dois de 5% em 5%, como hoje. |
| **P4** (D-429) | **Quais licenças aceitar?** | **CC0 de preferência**; **CC-BY** se o som valer muito (aí entra uma linha "Créditos" nos AJUSTES com os nomes, na E4); **Pixabay** só para o que não achar em outro lugar (fora do git, D-65). **Nunca** NC, GPL ou feito por IA. |
| **P5** (D-430) | **O golpe chega a 10 por segundo** (Velocidade no máximo): todo golpe toca? | **Até 4 variações do golpe**, sorteadas, com a altura variando de leve (como hoje). Acima de **6 golpes por segundo**, toca **um golpe sim, outro não**, para o som não virar zumbido; o crítico e a quebra tocam sempre. Mesma ideia da D-346 nos efeitos visuais. |
| **P6** (D-431) | **A compra automática e a lasca voando** tocam toda vez? | A compra automática toca o som da compra **mais baixo** (D-417). A lasca voando **começa sem som**; entra só se, ouvindo o jogo, fizer falta. |
| **P7** (D-432) | **A música no COLETAR e no resumo do dia.** | O COLETAR toca a cascata de moedas por cima da música do bioma; o resumo do dia fica com a música do descanso. Sem música nova para essas telas. |
| **P8** (D-433) | **Quem escolhe os sons?** | **Você**, ouvindo: baixe os pacotes da [Lista de sons](Lista%20de%20sons.md) em `ArtSource/Audio/<pacote>/` e me diga o arquivo de cada linha (pode mandar mais de um por som, para as variações). Eu importo, ligo e registro a licença. Na dúvida entre dois, eu ligo os dois no DBG → Som para você comparar no jogo. |

## Etapas

### E0 — A escolha (Bruno)

Você baixa os 6 pacotes da lista, ouve e escolhe: os 7 sons de hoje primeiro (prioridade 1), depois os novos e as músicas.
A E1 começa assim que os 7 primeiros estiverem escolhidos; as outras escolhas podem vir durante.

### E1 — Os 7 sons de hoje com arquivo

- `SoundCatalog` (dados) com as variações, o volume e a altura de cada som; o `SoundBoard` sorteia e toca o arquivo, com o
  bipe de reserva.
- O setup importa os arquivos (efeitos descomprimidos na memória) e preenche o catálogo.
- O teto do golpe rápido (P5).
- `CREDITS.md` com a seção Áudio.
- DBG → Som com um botão por som.

**Como ficou (2026-12-11):** o Bruno baixou os pacotes do Kenney (Impact, Interface, RPG Audio) e o de 512 efeitos
em `ArtSource/audio/`; só os 79 arquivos que a tabela usa foram para `Assets/_Vendor/Audio/<pacote>/`, com a licença.
A tabela fica no `SoundSetup` (a fonte da verdade: a escolha final muda a opção de fábrica lá) e gera
`Data/SoundCatalog.asset`. Cada som tem de 3 a 6 opções, a primeira de fábrica; o golpe tem "metal pesado (todos)", as 5
variações em sequência, e cada uma sozinha. O DBG → Som (botão novo no DBG) tem um botão por som: o primeiro toque toca a
opção de agora, tocar de novo passa para a próxima; o alto do menu mostra o nome da opção ("Golpe: metal pesado 2
(3/6)") e "Tocar de novo" repete. A escolha no DBG vale só no Play. Os 12 sons novos já entram no enum e no catálogo para
serem ouvidos no DBG; tocar no jogo é a E2.

**Primeiro teste do Bruno (2026-12-11):** a quebra, a descida, a compra e o crítico ficaram ruins: as opções foram
trocadas (crítico e quebra com metal, sino e o vidro curto do Kenney; compra com moedas de verdade; descida com a madeira
rangendo), e os arquivos que saíram da tabela saíram de `Assets/_Vendor/Audio`. A Explosão ficou boa. Adiantados da E2,
porque faziam falta: o "sem saldo" (toque num botão de compra apagado, nas 3 lojas), o abrir e o fechar das janelas
(as telas do Voltar, menos o raro, que já toca o marco) e o lançar da bomba (no fim do deslize).

**Segundo teste do Bruno (2026-12-11):** ficam de fábrica, aprovados: **Compra** "moedas na mão", **Sem saldo**
"erro 4", **Descida** "madeira rangendo", **Lançar** "assobio" e **Explosão** "curta forte 4". O volume de cada som
fica com a gente, sem deslizador para o jogador (D-435).

**Terceira rodada (2026-12-11):** o Bruno escolheu no tocador de sons (`tools/audio/ouvir_sons.py`) e as escolhas
viraram as de fábrica, com as anteriores como opção no DBG → Som: **Golpe** "pancada 3" (`sfx_damage_hit3`, e o
"soco 1", `sfx_wpn_punch1`, como segunda opção; o metal pesado vira opção), **Explosão** "dano 3" (`sfx_sounds_damage3`; a "curta forte 4"
vira opção) e **Abrir/Fechar** "tique 4" (`tick_004` do Kenney, nos dois). A música dos outros grupos de biomas
chegou (todas CC0, licença conferida na página de cada uma): **4–6** "The Bard's Tale" (RandomMind, o mesmo autor da
mina e do descanso), **7–8** "Perilous Dungeon" (HydroGene) e **9–10** "Lava Dungeon Battle" (Sorth). A tabela
`BiomeMusic` do `SoundSetup` é a fonte da verdade (o setup põe a faixa em cada bioma do grupo). "8-Bit Cave Loop"
(Wolfgang_) e "Mysterious Futuristic 8-bit" (Frenchyboy), também CC0, ficam em `ArtSource/audio/musics/` como
reserva.

#### Sons a mudar (pendências do Bruno)

| Som | O que falta | Quem |
|---|---|---|
| **Quebra do cristal** | nenhuma opção serviu: precisa de um som **de cristal quebrando** (os candidatos da terceira rodada eram para o golpe) | Bruno procura e manda o arquivo; até lá fica o "cristal" |
| **Golpe** | trocado na terceira rodada ("pancada 3"): falta ouvir no jogo, a até 10 golpes por segundo | Bruno testa |
| **Abrir e fechar janelas** | ~~as opções da Interface não agradaram~~ escolhido na terceira rodada ("tique 4"): falta ouvir no jogo | Bruno testa |
| **Crítico** | o som é aceitável, mas tem de ser **bem baixo** | volume na E4 |
| **Bomba** (lançar e explosão) | **bem baixa**, abaixo da quebra do cristal | volume na E4 |
| **Os outros volumes** | acertar cada um ouvindo junto (D-435) | E4 |

### E2 — Os sons novos

- Os ganchos que faltam para os itens 8 a 20 da lista (cada um ouve o evento que já existe: lançamento e carga da bomba,
  parede da descida, quebra de tier, botões e janelas, carta escolhida, "Liberou: …", COLETAR, descanso, sem saldo).
- Os botões e as janelas pegam o som num lugar só (o mesmo componente em todo botão do jogo, posto pelo setup), sem
  repetir código em cada tela.

### E3 — A música

- `MusicPlayer` com as duas fontes e a troca suave (P2); a música de cada grupo de biomas (P1) e a do descanso.
- O deslizador "Música" nos AJUSTES (P3), o `settings.json` versão 3 (o arquivo antigo ganha o padrão sem perder nada).
- DBG → Som: "Música: próxima" e "Música: sim/não".

### E4 — Mixagem e celular

- O volume de cada som acertado ouvindo junto (o golpe não pode cobrir a quebra; a música por baixo).
- Se a P4 trouxer algum CC-BY: a linha "Créditos" nos AJUSTES.
- Medir quanto o APK cresceu e conferir no Moto G75 (atraso do som, volume, fone e alto-falante).

### E5 — Documentos

README, [Guia de Balanceamento](../Guia%20de%20Balanceamento.md) (nada de regra muda, só registrar que o som não mexe no
tempo), [Direção de Arte e Assets](../design/Direcao%20de%20Arte%20e%20Assets.md) (a parte de áudio), Roadmap e este plano.

## Como testar (Bruno) — ao fim de cada etapa

**E1**
1. `Tools → Miners Idle → Projeto → Aplicar configuração do projeto` (sem `error CS`; no Console, `[Setup] Sons…`).
2. Play na cena `Assets/_Project/Scenes/Game.unity`, com o som do PC ligado.
3. Ouvir o golpe, o crítico, a quebra, uma compra, a descida de andar e a bomba (`DBG → Andar` para descer rápido).
4. `DBG → Som`: tocar cada um dos 7 sons; o golpe deve variar entre as versões.
5. Com a Velocidade no máximo (`DBG → Loja`), o golpe não pode virar zumbido.

**E2**
1. Setup e Play como acima.
2. Lançar a bomba, esperar ela encher, quebrar um tier 2 (`DBG → Andar → Tier 2`), descer até a parede, abrir e fechar a
   loja e os AJUSTES, escolher uma carta do raro, tocar numa compra sem saldo.
3. Fechar o jogo, voltar e ouvir o COLETAR; ir descansar.

**E3**
1. Setup e Play: a música da mina começa.
2. `DBG → Andar` até o andar 31 (grupo 4–6): a música troca suave, sem corte.
3. Descansar: entra a música calma; voltar: a do bioma.
4. AJUSTES: baixar a "Música" a zero e ver que os efeitos continuam; fechar e abrir o jogo e ver os dois volumes iguais.

**E4**
1. APK no celular: `Tools → Miners Idle → Build → Rodar no celular (Android)`.
2. Jogar 10 minutos com fone e com o alto-falante: nada cansa nem some.

## Critério de pronto

- Os 7 sons de hoje e os novos com arquivos escolhidos pelo Bruno; nenhum bipe sobrando (o bipe só de reserva).
- Música nos grupos de biomas e no descanso, com troca suave.
- "Efeitos" e "Música" nos AJUSTES, gravados.
- Toda linha de áudio no `CREDITS.md` com autor, link, licença e data; nada NC, GPL ou de IA.
- APK no Moto G75 sem atraso de som; o tamanho do APK anotado.
- Testes: EditMode do catálogo (sorteio, teto do golpe rápido) e da migração do `settings.json`; PlayMode da troca de
  música e dos volumes. Os testes existentes do `SoundBoard` medem o comportamento novo (com o bipe de reserva).
- Aprovado pelo Bruno.

## Riscos

- **Tamanho do APK:** as músicas vêm em WAV de 10 MB ou mais; em Vorbis e streaming ficam em ~1 MB por minuto. Medir na E4.
- **Cansar o ouvido:** jogo idle fica aberto por horas. Por isso a música por baixo (P3), as variações e o teto do golpe (P5).
- **Licença errada:** um arquivo NC ou de IA passa despercebido. Por isso a anotação de cada arquivo (link e data) e a
  conferência na E4.
- **Atraso no Android:** alguns aparelhos atrasam o som. Efeitos descomprimidos na memória e conferência no G75.

## Fora deste marco

- Trilha original encomendada (pode substituir as faixas depois, só trocando o arquivo).
- Som do splash e da tela de carregamento (vem no [M10b](Marco%2010b%20-%20Abertura%20e%20carregamento.md), que usa
  este catálogo).
- Vozes, som 3D, música que muda com a intensidade do jogo.

## Esforço

| Etapa | Horas |
|---|---|
| E0 (Bruno) | o tempo de ouvir |
| E1 | 3–4 |
| E2 | 4–6 |
| E3 | 4–6 |
| E4 | 2–3 |
| E5 | 1 |

## Estado

| Etapa | Estado | Data |
|---|---|---|
| Plano | ✅ aprovado ("aprovo as 8"): P1…P8 → D-426…D-433 | 2026-12-11 |
| E0 (escolha) | 🔶 com o Bruno: baixar os pacotes e escolher os 7 primeiros sons | — |
| E1 | 🔶 feita, falta o teste do Bruno: catálogo (`SoundCatalog`) com a primeira escolha por nome e duração; golpe = os 5 `impactMetal_heavy` do Kenney em sequência (escolha do Bruno; um a mais que as 4 da D-430); DBG → Som com os 19 sons (os 12 novos só tocam no DBG até a E2) | 2026-12-11 |
| E2 | 🔶 feita, falta o teste do Bruno: tier 2/3 e parede na quebra, carta escolhida, COLETAR, descanso, bomba pronta (quando recarrega), "Liberou: …" na placa do andar e o clique em todo botão da cena (um som por toque: quando o toque já tem som próprio, o clique não toca). Sem saldo, janelas e lançar vieram antes | 2026-12-11 |
| E3 | 🔶 feita, falta o teste do Bruno: `MusicPlayer` com duas fontes e troca suave de 1,5 s só quando a faixa muda (D-427), abaixando com janela aberta; "Minstrel Dance" nos biomas 1–3 (os outros grupos herdam até chegarem as faixas deles, D-426) e "The Old Tower Inn" no descanso; "Música" nos AJUSTES, 60% de fábrica, `settings.json` v3 (D-428); DBG → Som "Música: próxima" e "Música: sim/não". As faixas dos grupos 4–6, 7–8 e 9–10 chegaram na terceira rodada (2026-12-11), falta ouvir | 2026-12-11 |
| E4 | 🔶 a ferramenta pronta: a aba EFEITOS dos AJUSTES (D-440), onde o Bruno acerta o volume de cada som; depois os volumes dele viram os do catálogo e a aba sai | 2026-12-11 |
| E5 | — | — |
