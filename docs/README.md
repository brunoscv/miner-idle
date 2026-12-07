# Miners Idle — documentação

> Índice criado em 2026-10-20 na **fase de planejamento**. Nenhum código, cena, asset ou configuração do Unity foi criado. Os documentos originais foram **preservados**.
> O nome de trabalho no GDD é "Idle Miner"; o repositório e este índice usam **Miners Idle** (decisão D-03 pendente).

> **2026-10-24:** a referência de design passou a ser o **GDD v5** (`gdd v5.pdf`, D-85); o GDD v1 fica como histórico.
> **2026-11-02:** a referência passou a ser o **GDD v6** (`gdd v6.pdf`, D-127); o v5 fica como histórico.
> **2026-11-04:** a referência passou a ser o **GDD v7** (`gdd v7.pdf`, D-132); o v6 fica como histórico.
> **2026-11-25:** a referência passou a ser o **GDD v8.4** (`GDD_Idle_Miner v84.pdf`, D-347; respostas em D-345…D-366); o v8.2 fica como histórico. O código segue o v8.2 até os blocos do v8.4 entrarem.
> **2026-11-16:** a referência passou a ser o **GDD v8.2** (`GDD_Idle_Miner v82.pdf`, D-248); o v7 fica como histórico. O código ainda segue o v7 até os blocos do v8 entrarem.

## Documentos originais (fonte histórica — não alterar)

| Arquivo | Conteúdo |
|---|---|
| [GDD_Idle_Miner.docx](GDD_Idle_Miner.docx) | Game Design Document do MVP v1.0 (inclui o mockup da tela) |
| [gdd v5.pdf](gdd%20v5.pdf) | GDD versão 5.0 ("Idle Miner roguelite"): estagiário redesenhado, offline, bônus do combo, cristal raro. Diferenças para o v1: [Análise - GDD v5](planning/Analise%20-%20GDD%20v5.md) |
| [gdd v6.pdf](gdd%20v6.pdf) | GDD versão 6.0 (referência de 2026-11-02 a 2026-11-04, D-127): runs de um dia, lascas vermelhas e melhorias permanentes; Letrado vira Mapa; 100 níveis. Diferenças para o v5: [Análise - GDD v6](planning/Analise%20-%20GDD%20v6.md) |
| [gdd v7.pdf](gdd%20v7.pdf) | GDD versão 7.0 (referência de 2026-11-04 a 2026-11-16, D-132): Picareta Dupla fora, Chance de Crítico, estagiário de compra única, lascas vermelhas por nível, permanentes revistas. Diferenças e respostas do Bruno: [Análise - GDD v7](planning/Analise%20-%20GDD%20v7.md) |
| [GDD_Idle_Miner v84.pdf](GDD_Idle_Miner%20v84.pdf) | **GDD versão 8.4 (23/11/2026), a referência desde 2026-11-25 (D-347):** lascas pelo dano, cristais tier 2 e 3, estagiário só offline, automação, bomba de 110%…190% que enfraquece por andar, anúncios em 3 temas × 3 durações, tabela de números nova. Diferenças e perguntas: [Análise - GDD v8.4](planning/Analise%20-%20GDD%20v8.4.md) |
| [GDD_Idle_Miner v82.pdf](GDD_Idle_Miner%20v82.pdf) | **GDD versão 8.2 (a referência de 2026-11-16 a 2026-11-25, D-248; hoje histórico):** andares com o Próximo Andar, Bomba no lugar do toque e do combo, raro por contador com tier 2, 3 anúncios, permanentes só no Descansar, câmera de 60°. Diferenças e respostas do Bruno: [Análise - GDD v8](planning/Analise%20-%20GDD%20v8.md) |
| [Designer (2).png](Designer%20(2).png) | Mockup da tela (referência visual **oficial** do estilo — D-05) |
| [Roadmap_MVP_Idle_Miner_Unity_CSharp.docx](Roadmap_MVP_Idle_Miner_Unity_CSharp.docx) | Proposta de roadmap de 11 semanas, stack e testes |

## Planejamento (novo)

| Tema | Documento | Fonte de verdade para |
|---|---|---|
| Descoberta | [planning/Descoberta - Relatorio.md](planning/Descoberta%20-%20Relatorio.md) | Inventário, achados, contradições, lições dos projetos anteriores |
| Requisitos | [design/Requisitos e Restricoes.md](design/Requisitos%20e%20Restricoes.md) | **IDs `REQ-*`** e restrições (rastreabilidade) |
| Visão e MVP | [design/Visao e Escopo do MVP.md](design/Visao%20e%20Escopo%20do%20MVP.md) | Conceito, pilares, candidatos a sistema, **escopo do MVP** |
| Balanceamento | [Guia de Balanceamento.md](Guia%20de%20Balanceamento.md) | **Onde ficam as fórmulas e os números**, como testar um ajuste e o mapa fórmula → funcionalidade |
| Economia | [design/Economia e Progressao.md](design/Economia%20e%20Progressao.md) | Análise e método de calibração da economia |
| Arte | [design/Direcao de Arte e Assets.md](design/Direcao%20de%20Arte%20e%20Assets.md) | Estilo, resolução, especificação e produção de assets |
| Interface | [design/Interface - Telas.md](design/Interface%20-%20Telas.md) | Inventário de telas e UX |
| Arquitetura | [planning/Arquitetura Tecnica.md](planning/Arquitetura%20Tecnica.md) | Decisões técnicas e estrutura do projeto Unity |
| Roadmap | [planning/Roadmap.md](planning/Roadmap.md) | Marcos, tarefas, caminho crítico, esforço |
| Planos dos marcos | [Marco 1](planning/Marco%201%20-%20Plano%20da%20fundacao.md) · [Marco 2](planning/Marco%202%20-%20Prototipo%20do%20loop.md) · [Marco 3](planning/Marco%203%20-%20Regras%20e%20economia.md) · [Marco 4](planning/Marco%204%20-%20Loja%20e%20save.md) · [Marco 5](planning/Marco%205%20-%20Toque%20e%20feedback.md) · [Marco 6](planning/Marco%206%20-%20Descida%20em%20corrida.md) · [Marco 1b](planning/Marco%201b%20-%20Art%20Spike.md) · [Marco 8](planning/Marco%208%20-%20Letrado,%20parede%20e%2010%20cavernas.md) · [Marco 8b](planning/Marco%208b%20-%20Dia%20e%20melhorias%20permanentes.md) · [Marco 7](planning/Marco%207%20-%20Estagiario.md) · [Marco 9](planning/Marco%209%20-%20Save,%20offline%20e%20ajustes.md) · [Marco 9b](planning/Marco%209b%20-%20Bonus%20temporarios.md) · [Marco 9c](planning/Marco%209c%20-%20Andares%20e%20numeros%20do%20v8.md) · [Marco 9d](planning/Marco%209d%20-%20Descansar%20e%20loja%20do%20v8.md) · [Marco 9e](planning/Marco%209e%20-%20Raro%20e%20anuncios%20do%20v8.md) · [Marco 9f](planning/Marco%209f%20-%20Cristal%20rachando.md) · [Marco 9g](planning/Marco%209g%20-%20Bomba%20e%20o%20fim%20do%20toque.md) · [Marco 9h](planning/Marco%209h%20-%20Camera%20de%2060%20graus.md) · [Marco 9i](planning/Marco%209i%20-%20Ajustes%20do%20v8.md) · [Marco 9j](planning/Marco%209j%20-%20Numeros%20e%20marcos%20do%20v8.4.md) · [Marco 9k](planning/Marco%209k%20-%20Lascas%20pelo%20dano.md) · [Marco 9l](planning/Marco%209l%20-%20Estagiario%20offline.md) · [Marco 9m](planning/Marco%209m%20-%20Arte%20nova%20do%20Apellon.md) · [Marco 9n](planning/Marco%209n%20-%20Bomba%20do%20v8.4.md) · [Marco 9o](planning/Marco%209o%20-%20Raro%20e%20anuncios%20do%20v8.4.md) · [Marco 9p](planning/Marco%209p%20-%20Cristais%20tier%202%20e%203.md) · [Marco 9q](planning/Marco%209q%20-%20Automacao%20e%20progressao.md) · [Bateria de testes do v8.4](planning/Bateria%20de%20testes%20do%20v8.4.md) · [Marco 10a](planning/Marco%2010a%20-%20Som%20e%20musica.md) · [Marco 10b](planning/Marco%2010b%20-%20Abertura%20e%20carregamento.md) · [Lista de sons](planning/Lista%20de%20sons.md) · [Ajustes do v8 (lista)](planning/Ajustes%20do%20v8%20-%20lista.md) | Etapas, como testar e critério de pronto de cada marco |
| Tutorial de ambiente | [Tutorial - Ambiente Unity e Android.md](Tutorial%20-%20Ambiente%20Unity%20e%20Android.md) | Passo a passo para leigos: Git, Unity, Android, Visual Studio, clone e rodar no PC e no celular |
| Builds de teste | [planning/Plano - Builds de teste.md](planning/Plano%20-%20Builds%20de%20teste.md) | APK para o pessoal pelo Firebase App Distribution, versão automática (D-84; **marco M15**, no fim do Roadmap) |
| Proposta de nova visão | [planning/Proposta - Descida em corrida.md](planning/Proposta%20-%20Descida%20em%20corrida.md) | Câmera de frente com o anão correndo pelo corredor (2026-10-22; câmera validada, resto **aguardando decisão**) |
| Spec do estagiário | [design/Spec - Estagiario no mapa.md](design/Spec%20-%20Estagiario%20no%20mapa.md) | Como o 2º minerador divide os alvos no mapa (resolve C-08; implementação no M6) |
| Referência de tela | [design/Referencia de tela - mapa.jpg](design/Referencia%20de%20tela%20-%20mapa.jpg) | Layout da tela com o mapa (D-26), bioma de gelo |
| Qualidade | [planning/Qualidade e Fluxo de Trabalho.md](planning/Qualidade%20e%20Fluxo%20de%20Trabalho.md) | Git, testes, DoR/DoD, triagem |
| Decisões e riscos | [planning/Decisoes e Riscos.md](planning/Decisoes%20e%20Riscos.md) | **Decisões a aprovar**, perguntas, riscos |
| Ideia guardada | [planning/Ideia guardada - Turma e conquistas.md](planning/Ideia%20guardada%20-%20Turma%20e%20conquistas.md) | Turma de amigos, recados prontos e conquistas com servidor (2026-11-02; **fora do escopo e do Roadmap**, só para não perder) |

**Convenções:** **[DOC]** = escrito nos documentos originais · **[INT]** = interpretação · **[REC]** = recomendação ainda sem decisão. Valores de economia marcados "provisório" **não são balanceamento**.

## Por onde começar a ler

1. [Decisões e Riscos §2](planning/Decisoes%20e%20Riscos.md) — o que precisa da sua aprovação.
2. [Descoberta §8](planning/Descoberta%20-%20Relatorio.md) — contradições e achados (a economia do GDD não fecha).
3. [Roadmap](planning/Roadmap.md) — o que fazer em seguida.
