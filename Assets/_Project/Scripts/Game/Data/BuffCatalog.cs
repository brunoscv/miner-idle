using System;
using MinersIdle.Core;
using UnityEngine;

namespace MinersIdle.Game
{
    /// <summary>
    /// Como cada bônus com tempo aparece (M9b, E2; D-141, D-215): o ícone da coluna da esquerda, o nome e a descrição do
    /// detalhe e os textos do tempo (o texto grande e o ganho eram do combo, que saiu no M9g, D-311). Tudo em pt-BR e em dados:
    /// nenhum texto de interface no código. O asset do jogo é <c>Data/BuffCatalog</c>. Desde a E4, as cartas do cristal
    /// raro (origem <see cref="BonusSource.Rare"/>, tier = a <see cref="RareCard"/>) com o texto da carta, para quem vale e
    /// o texto que sobe ao escolher, e os textos da janela (D-225). Desde a E5, o boost do AD (origem
    /// <see cref="BonusSource.Ad"/>, tier 0) e os textos do anúncio simulado e do botão (D-218, D-230). Desde o M9e E3, os
    /// anúncios do Boost (origem Ad, tier = o <see cref="AdKind"/>) e os textos do menu. Desde o M9o E2, os temas do v8.4
    /// (origem Ad, tier = 10 × o <see cref="AdTheme"/>: 10, 20, 30; os bônus de cada passo acham a linha do tema) e os textos
    /// das linhas dos temas.
    /// </summary>
    [CreateAssetMenu(menuName = "Miners Idle/Catálogo dos bônus", fileName = "BuffCatalog")]
    public sealed class BuffCatalog : ScriptableObject
    {
        [Serializable]
        public sealed class Entry
        {
            [SerializeField] BonusSource source;
            [Tooltip("A carta do raro (RareCard) ou o anúncio (AdKind; 0 = o boost do v7; 10, 20, 30 = os temas do v8.4).")]
            [SerializeField] int tier;
            [SerializeField] Sprite icon;
            [Tooltip("A primeira linha do detalhe (âmbar).")]
            [SerializeField] string title;
            [Tooltip("A segunda linha do detalhe.")]
            [SerializeField] string description;
            [Tooltip("Raro: o texto que sobe do anão ao escolher a carta (\"DANO ×2\").")]
            [SerializeField] string gain;
            [Tooltip("Raro: o efeito escrito na carta da janela (pode ter quebra de linha). Tema do v8.4: o efeito sem o raro " +
                     "tier 2, para quem já tem o Raro Dourado.")]
            [SerializeField, TextArea(2, 4)] string cardText;
            [Tooltip("Raro: a linha de baixo da carta, para quem vale (\"Vale p/ o estagiário\").")]
            [SerializeField] string cardNote;
            [Tooltip("Raro: a carta vale também para o estagiário (a linha de baixo em verde).")]
            [SerializeField] bool forIntern;

            /// <summary>Para o serializador do Unity.</summary>
            public Entry() { }

            public Entry(BonusSource source, int tier, Sprite icon, string title, string description)
            {
                this.source = source;
                this.tier = tier;
                this.icon = icon;
                this.title = title;
                this.description = description;
            }

            public BonusSource Source => source;
            public int Tier => tier;
            public Sprite Icon => icon;
            public string Title => title;
            public string Description => description;
            public string Gain => gain;
            public string CardText => cardText;
            public string CardNote => cardNote;
            public bool ForIntern => forIntern;
        }

        [SerializeField] Entry[] entries = new Entry[0];

        [Header("Textos")]
        [Tooltip("Os segundos ao lado do ícone. {0} = segundos que faltam.")]
        [SerializeField] string secondsFormat;

        [Header("Cristal raro (M9b E4, D-225)")]
        [Tooltip("A terceira linha do detalhe de uma carta do raro. {0} = segundos que faltam.")]
        [SerializeField] string rareFooterFormat;
        [Tooltip("O título da janela.")]
        [SerializeField] string rareTitle;
        [Tooltip("Debaixo do título, enquanto o jogador escolhe. {0} = a duração das cartas, \"60 s\".")]
        [SerializeField] string rareChooseFormat;
        [Tooltip("Debaixo do título, quando o jogo sorteou (D-186).")]
        [SerializeField] string rarePicked;
        [Tooltip("Embaixo da barra do tempo.")]
        [SerializeField] string rareHint;
        [Tooltip("Raros esperando na fila (D-221). {0} = quantos.")]
        [SerializeField] string rareQueueFormat;
        [Tooltip("O botão de fechar a janela do sorteio.")]
        [SerializeField] string rareClose;
        [Tooltip("A duração na carta e no título. {0} = segundos.")]
        [SerializeField] string cardSecondsFormat;

        [Header("AD (M9b E5, D-218, D-230)")]
        [Tooltip("A terceira linha do detalhe do boost do AD. {0} = segundos que faltam.")]
        [SerializeField] string adFooterFormat;
        [Tooltip("O título do modal do anúncio.")]
        [SerializeField] string adTitle;
        [Tooltip("Acima do número, enquanto o anúncio passa.")]
        [SerializeField] string adWaitLabel;
        [Tooltip("No lugar do número, quando o anúncio acabou.")]
        [SerializeField] string adDone;
        [Tooltip("A recompensa no modal. {0} = quanto a velocidade multiplica (\"2,5\") · {1} = segundos do boost.")]
        [SerializeField] string adRewardFormat;
        [Tooltip("O botão que fecha o modal e dá o boost.")]
        [SerializeField] string adReward;
        [Tooltip("O nome do botão AD da coluna da direita, quando livre.")]
        [SerializeField] string adButton;

        [Header("Boost (M9e E3, P6, P7; D-244, D-250, D-251)")]
        [Tooltip("O título do menu do Boost.")]
        [SerializeField] string boostTitle;
        [Tooltip("A linha debaixo do título (D-251).")]
        [SerializeField] string boostNote;
        [Tooltip("O botão de um anúncio que não está ativo.")]
        [SerializeField] string boostWatch;
        [Tooltip("O botão de um anúncio ativo (D-244: o mesmo de novo renova).")]
        [SerializeField] string boostRenew;
        [Tooltip("Debaixo do botão de um anúncio ativo. {0} = o tempo que falta (\"31m\", \"1h18\").")]
        [SerializeField] string boostLeftFormat;
        [Tooltip("A terceira linha de um anúncio. {0} = o crítico a mais (\"+10%\") · {1} = as horas extras (\"1 h\").")]
        [SerializeField] string boostDetailFormat;
        [Tooltip("A terceira linha do anúncio do tier 2 (D-250).")]
        [SerializeField] string boostTier2Note;
        [Tooltip("O botão que fecha o menu.")]
        [SerializeField] string boostBack;
        [Tooltip("A recompensa no modal do anúncio. {0} = o ganho da linha do catálogo · {1} = a duração (\"20 min\").")]
        [SerializeField] string adOfferRewardFormat;
        [Tooltip("A terceira linha do detalhe de um anúncio na coluna. {0} = o tempo que falta.")]
        [SerializeField] string adOfferFooterFormat;

        [Header("Temas do Boost (M9o E2, D-358, D-401, D-402)")]
        [Tooltip("A linha debaixo do título, com os temas.")]
        [SerializeField] string boostThemeNote;
        [Tooltip("O botão de um tema ativo no Curto ou no Médio (o próximo anúncio sobe o passo).")]
        [SerializeField] string boostUp;
        [Tooltip("Os nomes dos passos: Curto, Médio, Longo.")]
        [SerializeField] string[] boostStepNames = new string[0];
        [Tooltip("Ao lado do nome, com o tema ativo. {0} = o passo · {1} = o tempo que falta (\"32m\").")]
        [SerializeField] string boostThemeLeftFormat;
        [Tooltip("Sem o tema. {0} = o efeito do Curto · {1} = a duração.")]
        [SerializeField] string boostWatchLineFormat;
        [Tooltip("Com o tema. {0} = o efeito do passo de agora · {1} = a duração dele.")]
        [SerializeField] string boostNowLineFormat;
        [Tooltip("Com o tema no Curto ou no Médio. {0} = o efeito do passo seguinte · {1} = a duração dele.")]
        [SerializeField] string boostUpLineFormat;
        [Tooltip("Com o tema no Longo: assistir de novo renova.")]
        [SerializeField] string boostRenewLine;

        public string BoostThemeNote => boostThemeNote;
        public string BoostUp => boostUp;
        public string BoostThemeLeftFormat => boostThemeLeftFormat;
        public string BoostWatchLineFormat => boostWatchLineFormat;
        public string BoostNowLineFormat => boostNowLineFormat;
        public string BoostUpLineFormat => boostUpLineFormat;
        public string BoostRenewLine => boostRenewLine;

        /// <summary>O nome do passo (1 = Curto, 2 = Médio, 3 = Longo); vazio fora deles.</summary>
        public string StepName(int step) =>
            boostStepNames != null && step >= 1 && step <= boostStepNames.Length ? boostStepNames[step - 1] : "";

        public string BoostTitle => boostTitle;
        public string BoostNote => boostNote;
        public string BoostWatch => boostWatch;
        public string BoostRenew => boostRenew;
        public string BoostLeftFormat => boostLeftFormat;
        public string BoostDetailFormat => boostDetailFormat;
        public string BoostTier2Note => boostTier2Note;
        public string BoostBack => boostBack;
        public string AdOfferRewardFormat => adOfferRewardFormat;
        public string AdOfferFooterFormat => adOfferFooterFormat;

        public string AdFooterFormat => adFooterFormat;
        public string AdTitle => adTitle;
        public string AdWaitLabel => adWaitLabel;
        public string AdDone => adDone;
        public string AdRewardFormat => adRewardFormat;
        public string AdReward => adReward;
        public string AdButton => adButton;

        public string RareFooterFormat => rareFooterFormat;
        public string RareTitle => rareTitle;
        public string RareChooseFormat => rareChooseFormat;
        public string RarePicked => rarePicked;
        public string RareHint => rareHint;
        public string RareQueueFormat => rareQueueFormat;
        public string RareClose => rareClose;
        public string CardSecondsFormat => cardSecondsFormat;

        public string SecondsFormat => secondsFormat;

        /// <summary>
        /// A linha de um bônus; <c>null</c> se o catálogo não o tem (aparece sem ícone). Um bônus de tema do v8.4 (o tier com
        /// o passo, <see cref="AdThemes.TierOf"/>) acha a linha do tema (tier 10 × o tema).
        /// </summary>
        public Entry Find(BonusSource source, int tier)
        {
            if (entries == null) return null;
            if (source == BonusSource.Ad && AdThemes.ThemeOf(tier) > 0) tier = 10 * AdThemes.ThemeOf(tier);
            for (int i = 0; i < entries.Length; i++)
                if (entries[i] != null && entries[i].Source == source && entries[i].Tier == tier) return entries[i];
            return null;
        }

        /// <summary>A linha do tema do v8.4; <c>null</c> se o catálogo não o tem.</summary>
        public Entry Find(AdTheme theme) => Find(BonusSource.Ad, 10 * (int)theme);
    }
}
