# Bateria de testes do v8.4

> Checklist de 2026-12-06 para a versão nova (o APK com **todo o GDD v8.4**, Bruno, 2026-12-02): o que esperamos ver em
> cada bloco, do M9j ao M9q. Marque `[x]` conforme testar; o que falhar vira nota logo abaixo do item (ou entra na
> [lista de ajustes](Ajustes%20do%20v8%20-%20lista.md)). Os detalhes de cada bloco estão no "Como testar" do plano dele.

## Preparação

- [ ] `Tools → Miners Idle → Projeto → Aplicar configuração do projeto`, sem `error CS` no Console.
- [ ] Commitar os `.meta` dos arquivos novos do M9p e do M9q (foram no `4011f58` sem eles) e a cena e os assets que o
      setup mudou.
- [ ] `DBG → Andar → Apagar save`; Play na cena `Assets/_Project/Scenes/Game.unity`.

## Bloco 1 — Números e marcos ([M9j](Marco%209j%20-%20Numeros%20e%20marcos%20do%20v8.4.md))

- [ ] O Próximo Andar pede `andar × 5` cristais (5 no 1, 50 no 10).
- [ ] Os preços novos da loja (anão e estagiário) e das permanentes.
- [ ] A Velocidade mostra MÁX quando o golpe chega a 0,1 s.
- [ ] O crítico para em 100% e não dá dano extra acima disso.
- [ ] Três permanentes novas no descanso: Tempo Curto, Bombardeador e Olho Treinado. A Promoção não aparece mais.
- [ ] Recorde 15: o dia começa com o estagiário contratado.
- [ ] Recorde 45: as lascas vermelhas do descanso vêm em dobro.
- [ ] Recorde 60: todo andar pede 100 cristais a menos.

## Bloco 2 — Lascas pelo dano ([M9k](Marco%209k%20-%20Lascas%20pelo%20dano.md))

- [ ] Cada golpe paga lascas pelo dano causado, e a lasca voa a cada golpe (no máximo 4 por segundo, com efeito calmo).
- [ ] A bomba também paga lascas.
- [ ] Nenhuma lasca extra voa na quebra de um cristal comum.

## Bloco 3 — Estagiário só no offline ([M9l](Marco%209l%20-%20Estagiario%20offline.md))

- [ ] O estagiário não aparece na tela.
- [ ] Ele tem a linha de Crítico na loja.
- [ ] Na volta, o COLETAR ×2 com anúncio dobra as lascas. Os andares descidos e os raros não dobram.
- [ ] O teto do offline é 4 h, e 6 h depois do recorde 20.

## Arte do Apellon ([M9m](Marco%209m%20-%20Arte%20nova%20do%20Apellon.md))

- [ ] A arte nova: chão, parede e o tom de cada bioma.
- [ ] A parede da descida: ela sobe a cada Próximo Andar e precisa ser quebrada para descer.

## Bloco 4 — Bomba ([M9n](Marco%209n%20-%20Bomba%20do%20v8.4.md))

- [ ] A bomba só aparece no recorde 5, já cheia, com "Bomba liberada! Deslize »" piscando até o primeiro lançamento.
- [ ] A força cai 1% por andar (a Pequena tira 104% da vida no andar 6).
- [ ] Até a 4ª compra, a bomba acerta 1 cristal, o alvo do anão. Da Dinamite em diante, acerta todos no alcance.
- [ ] A Dinamite só pode ser comprada com o recorde 50.
- [ ] A loja mostra a força no andar e "−1% por andar". A Bomba e o Bombardeador ficam trancados antes do 5.

## Bloco 5 — Raro e anúncios ([M9o](Marco%209o%20-%20Raro%20e%20anuncios%20do%20v8.4.md))

- [ ] A ampulheta de anel roxo conta 60 s e para enquanto um raro espera na fila ou a janela está aberta.
- [ ] Ao escolher uma carta, ela acende e a janela fecha sozinha, sem botão FECHAR. Sem escolha, o jogo sorteia em 30 s.
- [ ] Cartas novas: Bomba −1 s (−2 s no tier 2) e Cristais ×2 (só no tier 2). A carta de Crítico saiu.
- [ ] O Boost tem 3 temas (Ganância, Fúria, Descanso), cada um com Curto, Médio e Longo. Assistir de novo o mesmo tema
      sobe o passo (SUBIR); no Longo, renova (RENOVAR).
- [ ] A Ganância também dá o raro no tier 2. Com o Raro Dourado, só as lascas.
- [ ] O Descansar ×2 com anúncio dobra as vermelhas do dia, e o resumo mostra "(×2)".

## Bloco 6 — Cristais tier 2 e 3 ([M9p](Marco%209p%20-%20Cristais%20tier%202%20e%203.md))

- [ ] Os tiers aparecem na fila: o tier 2 com 1,5× o tamanho, o tier 3 com 1,8×, mais escuro e roxo.
- [ ] A frequência muda com o andar:

  | Andar | Tier 3 | Tier 2 | Base |
  |---|---|---|---|
  | 1 | 10% | 18% | 72% |
  | 55 | 40% | 48% | 12% |
  | 60 em diante | — | — | 0% (só tiers) |

- [ ] O tier 2 tem 2× a vida e conta 4 na barra; o tier 3 tem 4× a vida e conta 10.
- [ ] Os tiers não racham: piscam a cada golpe.
- [ ] Na quebra, pagam a vida inteira de novo, soltam 3 lascas (com um brilho roxo no tier 3) e mostram "+4" ou "+10" ao
      lado do Próximo Andar.
- [ ] Os andares fecham com menos cristais.
- [ ] O offline conta os tiers pela média do andar.
- [ ] Atalhos no `DBG → Andar`: Tier 2, Tier 3 e "Tiers: sim/não".

## Bloco 7 — Automação e progressão ([M9q](Marco%209q%20-%20Automacao%20e%20progressao.md))

- [ ] **AJUSTES:** "Bomba automática", "Compra automática" e "Compra do estagiário" aparecem trancadas com "Andar 25",
      "Andar 30" e "Andar 40". Liberadas, o botão troca SEMPRE → SÓ OFFLINE → NUNCA.
- [ ] **Compra automática (recorde 30):**
  - [ ] Uma compra a cada 0,5 s, na ordem da loja, e o card da loja rápida pisca.
  - [ ] Uma linha que custa mais que o dobro da mais barata espera. O Estagiário de 500, por exemplo, só entra quando a
        linha mais barata passar de 250.
- [ ] **Compra do estagiário (recorde 40):** de fábrica em SÓ OFFLINE, ela compra só no COLETAR.
- [ ] **No COLETAR:** compra tudo de uma vez e mostra "Compra automática: N melhorias" por 2 s.
- [ ] **Anúncio Descanso:** liga a compra do anão pelo tempo do passo (20, 40 ou 80 min), mesmo antes do 30 e com NUNCA.
      O Boost mostra "compra sozinho".
- [ ] **Bomba automática (recorde 25):** sai sozinha quando enche, se houver cristal no alcance, e a faixa mostra "AUTO"
      (ou "AUTO 5s" enquanto carrega). Num save novo, só depois do primeiro lançamento à mão. Lançar à mão continua
      funcionando.
- [ ] **Começo do dia:** com Memória comprada, o INICIAR vai direto ao primeiro andar que pede cristais, numa transição
      só, sem parede, e a placa diz "+N andares".
- [ ] **Marcos:**
  - [ ] Tocar na barra do andar abre a lista "MARCOS": os já liberados com ✓ e apagados, o próximo em âmbar com
        "PRÓXIMO". O Voltar do Android fecha.
  - [ ] A barra tem 11 tracinhos: 3, 5, 10, 15, 20, 25, 30, 40, 45, 50 e 60.
  - [ ] Na primeira chegada a um marco, a placa diz "Liberou: …".
- [ ] **DBG → Loja:** "Auto: liberar" e o botão que mostra a vez da compra automática.

## Geral

- [ ] **Subida longa:** do andar 1 ao 20 sem o DBG, conferindo o ritmo e se algo trava (vale pelas subidas do M9n ao
      M9q).
- [ ] **Save antigo:** abre sem erro. Os anúncios do v8.2 somem e o `settings.json` antigo ganha os padrões novos sem
      perder os ajustes de antes.
- [ ] **Persistência:** os AJUSTES continuam iguais depois de fechar e abrir o jogo.
- [ ] **Celular (Moto G75):** o jogo roda liso com tiers e compra automática; o Voltar fecha cada tela; a tela fica
      sempre acesa.
- [ ] **Testes automáticos** (`bash tools/ci/run-tests.sh`, com o Editor fechado): passam a medir o `Balance_GDD_v84`.
      Os que quebrarem são corrigidos para medir o comportamento novo, nunca apagados. Já se sabe de alguns: a contagem
      de tracinhos da barra (agora 11), o começo do dia no andar 1 e a bomba automática.
- [ ] **APK:** `Tools → Miners Idle → Build → Rodar no celular (Android)`.

## Pendências que não travam

- Com o Apellon: P4 (a área da bomba), P12 (o ×2 do Médio), P18 (a frase cortada) e os ajustes 25–30 da
  [lista](Ajustes%20do%20v8%20-%20lista.md) (inclusive a arte final do tier 3 e as rachaduras do tier 2).
