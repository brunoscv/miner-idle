# Ajustes do v8 — lista

> Criada em 2026-11-18 pela **D-298**. Durante a implementação dos blocos do GDD v8, as melhorias notadas nos testes não interrompem o marco da vez: entram aqui e viram o **marco de ajustes**, no fim, depois de todos os blocos e antes dos testes longos.

## Como usar

- Uma linha por ajuste, com a data, quem sugeriu (Bruno ou Claude), onde aparece no jogo e o que muda.
- Ajuste que mexe em **valor de regra** (fórmula, custo, tempo, balanceamento) precisa de decisão registrada antes de entrar, como sempre.
- Erro que quebra o jogo **não** espera: é corrigido no marco da vez.
- No começo do marco de ajustes, a lista é ordenada por prioridade com o Bruno e vira as etapas do plano.

## Lista

| # | Data | De | Onde | Ajuste | Estado |
|---|---|---|---|---|---|
| 1 | 2026-11-18 | Claude | Bomba (M9g) | Arte própria do tier 2 (Dinamite, Pacote, Caixa, Barril); até lá, o `icon_bomb` recolorido e maior (D-315) | M9m E2 (D-380): as 8 bombas desenhadas pelo Apellon |
| 2 | 2026-11-18 | Claude | Câmera de 60° (M9h) | Os esteios somem de uma vez 0,6 m atrás do anão: na câmera nova o arco some no meio da tela. Sumir aos poucos (transparência) ou só deixar passar os postes | M9i E6 🔶 (D-339): os postes passam, a viga some em pontilhado |
| 3 | 2026-11-18 | Claude | Câmera de 60° (M9h) | A metade de cima da tela mostra ~9 m de corredor atrás do anão, já minerado e vazio. Algo ali: marca das quebras, cacos, poeira | espera desenho do Apellon (D-339) |
| 4 | 2026-11-18 | Claude | Transição de andar (M9h, D-327) | Os cantos de cima escurecem quando a câmera sobe na transição B; paredes mais altas só na transição, se incomodar | fica como na D-327 (D-339) |
| 5 | 2026-11-18 | Claude | DBG → Câmera (M9h) | O "Recuo" é da F1 (D-148): na câmera do v8 mostra "Recuo ?" e leva a uma câmera misturada. Tirar o botão ou fazer o recuo contar da câmera em uso | M9i E6 🔶 (D-339): só aparece na F1 |
| 6 | 2026-11-19 | Bruno (1) | Barra do andar | Barra **~40% menor** com a borda `cave_meter` e a seta `cave_meter_arrow` do Apellon no lugar das nossas; as cores dos andares por cima do resto de fundo amarelo dentro da borda (o Apellon conserta a borda depois) | M9i E2 ✅ |
| 7 | 2026-11-19 | Bruno (2) | Coluna dos bônus | Os bônus saem da esquerda (disputam com a barra do andar) e vão para a **direita, abaixo do botão Ajustes** | M9i E1 ✅ |
| 8 | 2026-11-19 | Bruno (3) | Fila de cristais | "Cristais distantes no começo": **é do GDD** — 3 m entre cristais, e o Atalho (no descanso) tira 0,5 m por nível (D-252, D-277, D-325). Desconsiderado, como pedido | respondido |
| 9 | 2026-11-19 | Bruno (4) | HUD e coluna da direita | LASCAS e VERMELHAS com mais altura (o texto encosta na borda de dentro); o AD com mais espaço embaixo; LOJA e AJUSTES com o fundo dos outros (hoje preto): testar o das lascas e o do AD | M9i E1 ✅ tile do Apellon (D-334) |
| 10 | 2026-11-19 | Bruno (5) | Save | Conferir se **Apagar save** apaga tudo. **Versão do save** para os testes de agora: save de uma versão mais velha do app → aviso de versão nova com a sugestão de recomeçar (ou recomeço). Para produção, depois: atualizar o app, ver as novidades e manter o save consistente | M9i E4 ✅ (D-337); produção desenhada no plano |
| 11 | 2026-11-19 | Bruno (6) | Transição de andar | O texto do andar no escuro é pequeno: maior e numa moldura (placa, modal); mockup com opções | M9i E2 ✅ placa A (D-335) |
| 12 | 2026-11-19 | Bruno (7) | Ícones | **De-para** dos ícones atuais com os do Apellon e trocar todos: `icon_settings`, `icon_boost`, `icon_shop` na coluna da direita, a **escada** (`stair`) no Próximo Andar no lugar da seta, a marca dos andares (`cave_meter_arrow`) e o resto da pasta | M9i E1 (coluna ✅), E2 (escada, seta ✅), E6 🔶 (D-339: cristal vermelho, botão laranja, barra de tempo, pontos) |
| 13 | 2026-11-19 | Bruno (8) | Modais | Títulos com mais altura e o X de fechar maior: hoje tudo pequeno e espremido | M9i E3 ✅ |
| 14 | 2026-11-19 | Bruno (9) | HUD | "A Velocidade saiu do alto da tela": **é do GDD v8** — o HUD mostra só lascas e vermelhas (§7); Dano e Velocidade foram para a LOJA (D-281) | respondido |
| 15 | 2026-11-19 | Bruno (10) | Barra de baixo | O **Descansar** sempre na tela, apagado ("indisponível") antes do andar 10, para o jogador saber o que existe; o mesmo vale para os outros elementos (escada, barra, bomba) | M9i E1 ✅ |
| 16 | 2026-11-19 | Bruno (11) | Bomba | **Ideia, não ajuste:** um bônus para quem dá o **último golpe** no cristal com a bomba — uma disputa entre o anão e o jogador; em andares de muita vida, puxa a compra das bombas maiores. Para o Bruno conversar com o Apellon | ideia |
| 17 | 2026-11-19 | Bruno (12) | Android | **Voltar duas vezes** para sair: modal "Sair do jogo?" com o que o estagiário rende offline | M9i E5 ✅ (D-338) |
| 18 | 2026-11-19 | Bruno (13) | Ajustes | Opção do lançamento da bomba: **deslizar** (como hoje) ou **botão** | M9i E5 ✅ (D-338): DESLIZAR ou TOCAR nos AJUSTES |
| 19 | 2026-11-19 | Bruno (14) | Barra de baixo | Inverter: a **faixa da bomba embaixo** e Descansar e DESCER em cima dela (o dedo esbarra nos botões ao deslizar); os dois botões juntos com a **largura da faixa** | M9i E7 ✅ (D-340) |
| 20 | 2026-11-19 | Bruno (15) | Loja e raro | **Proposta para o Apellon, fora do GDD:** no DBG, a "loja rápida" com Picareta, Velocidade, Mineração e Crítico acima dos botões de baixo (o botão inteiro compra), o raro subindo até a LOJA por cima de tudo e a barra do andar de volta ao alto; três opções de desenho | M9i E8 ✅ aprovada em 2026-11-19 com o mockup 2 (a fileira de quatro cards, D-343) (D-341; alta: é para a conversa com o Apellon) |
| 21 | 2026-11-19 | Bruno (16) | Coluna da direita | O nome em LOJA, AD e AJUSTES fino e escuro: **branco e grosso**, como os números de LASCAS e VERMELHAS | M9i E7, complemento 🔶 (D-342) |
| 22 | 2026-11-19 | Bruno (17) | Menu do AD | As linhas achatadas, a letra pequena e o ASSISTIR pequeno: **linhas mais altas, letra e botão maiores** | M9i E7, complemento 🔶 (D-342) |
| 23 | 2026-11-19 | Bruno (18) | Celular | **A tela sempre acesa** com o jogo aberto (não apagar sozinha enquanto se olha a mina) | M9i, tela acesa ✅ (D-344); a linha "Tela sempre acesa" nos AJUSTES ✅ |
| 24 | 2026-11-25 | Apellon (pelo Bruno) | Efeitos do golpe | **Partículas douradas demais nos andares 40–50.** Causa provável (`MiningFeedbackView.OnHit`): cada golpe solta 9 faíscas laranja e, no crítico, mais 18 amarelas grandes e um "CRÍTICO!". Com a Velocidade no máximo (0,1 s) e o crítico perto de 100%, são ~270 faíscas por segundo (~120 na tela de uma vez), 10 "CRÍTICO!" por segundo e o tremor a cada golpe. Não é do raro. **Confirmado pela foto do Apellon (andar 48, Velocidade nv 19 e Crítico nv 10 no máximo):** os quadrados amarelos do crítico, 6 "CRÍTICO!" encavalados e os números "14,44M" do estagiário empilhados. Proposta: faíscas proporcionais ao ritmo do golpe, crítico mais discreto quando é quase sempre, teto de faíscas e de textos na tela | M9i, efeitos limpos ✅ (D-346) |
| 25 | 2026-12-01 | Claude | Parede da descida (M9m E7, D-385) | O `crystal_wall` tem um quadro só: a parede não racha com os golpes (só brilha e solta lascas). **Pedir ao Apellon as rachaduras** (os estágios, como os do cristal, D-300) | espera desenho do Apellon |
| 26 | 2026-12-01 | Claude | Tela do descanso (M9m E5, D-383) | As Zs vêm desenhadas no `rest_screen`: o ZZZ não anima mais. **Pedir ao Apellon as Zs numa camada à parte**, para elas subirem da chaminé (GDD v8.4 §7.4) | espera desenho do Apellon |
| 27 | 2026-12-01 | Claude | Anão do Apellon (M9m E6, D-384) | O corte da `miner-Sheet` é provisório: 0–12 a corrida, 13–15 levantar, 16 o impacto e 17 a volta. Conferir com o Apellon quais quadros ele pensou para cada coisa, e se a corrida de 13 quadros é para tocar inteira; também as variações de cor do estagiário (D-76) | espera o Apellon |
| 28 | 2026-12-01 | Claude | Parede de cristal com terra (M9m A4, D-393) | A terra no pé da parede da descida é gerada por código (`crystal_wall_ground.png`, D-393), nas cores do chãozinho dos cristais. **Pedir ao Apellon a parede já com a terra**, no estilo dos cristais da fila (sem rocha atrás, D-394) | espera desenho do Apellon |
| 29 | 2026-12-06 | Claude | Cristal tier 2 (M9p, D-413) | O `crystal_tier2` tem um quadro só: o tier 2 não racha com os golpes (só brilha e solta lascas). **Pedir ao Apellon os 4 estágios da rachadura**, como os do cristal base (D-300) | espera desenho do Apellon |
| 30 | 2026-12-06 | Claude | Cristal tier 3 (M9p, D-411) | O tier 3 é gerado do tier 2 (mais escuro, com o brilho roxo, `tools/art/m9p_tier3.py`). **Pedir ao Apellon o tier 3 desenhado** (no GDD, a "parede de cristal"), nas 5 cores e com os estágios da rachadura | espera desenho do Apellon |
