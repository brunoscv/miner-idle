using System;
using System.Text;
using MinersIdle.Core;
using MinersIdle.Game;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MinersIdle.UI
{
    /// <summary>
    /// DBG → Bônus (M9b, E1; D-217): limpa os bônus ativos e, no alto, mostra o dano a mais somado e cada bônus ativo com o
    /// tempo que falta (os botões dos marcos do combo saíram com o combo no M9g, D-311). M9b E4 (D-226): Próximo raro, Janela
    /// agora e uma carta direta de cada tipo, e a janela do raro no alto. M9b E5 (D-234): AD agora e Pular espera. M9e E1
    /// (D-285): Raro agora, Contador 5 s, Tier 2 e a carta Dano de Crítico; no alto, os segundos até o raro e o tier. As
    /// cartas que o balanço não tem ficam escondidas. M9e E2: um botão por anúncio do Boost (curto, médio, grande e o do
    /// tier 2, direto, sem o modal), "Anúncios curtos" (as durações ÷ 60) e cada anúncio ativo no alto, com o tempo que
    /// falta e as horas de offline de agora. M9o E1: um botão por tema do v8.4 ("+1 passo", direto, sem o modal), o Descansar
    /// ×2 e as cartas novas (Bomba, Cristais); os anúncios do v8.2 somem num balanço com os temas, e o alto mostra cada tema
    /// com o passo. Fica no painel de debug: no release
    /// some junto. Só manda comandos à simulação do <see cref="MiningRunner"/>. Os textos ficam na cena.
    /// </summary>
    public sealed class BonusDebugPanel : MonoBehaviour
    {
        /// <summary>De quanto em quanto tempo real a lista é refeita com o menu aberto (o tempo que falta muda sempre).</summary>
        const float RefreshSeconds = 0.1f;

        [SerializeField] MiningRunner runner;

        [SerializeField] Button clear;

        [Header("Cristal raro (M9b E4, D-226)")]
        [Tooltip("O próximo cristal que nascer é raro.")]
        [SerializeField] Button nextRare;
        [Tooltip("Abre a janela das cartas sem quebrar nada (com uma aberta, entra na fila).")]
        [SerializeField] Button openWindow;
        [Tooltip("Uma carta direto, na ordem do enum RareCard (Dano, Rápido, Lascas, Crítico, Dano de Crítico).")]
        [SerializeField] Button[] cards = Array.Empty<Button>();
        [Tooltip("O nome de cada carta no alto do menu, na ordem do enum RareCard.")]
        [SerializeField] string[] cardLabels = Array.Empty<string>();
        [Tooltip("Uma carta ativa. {0} o nome · {1} o tempo que falta · {2} o efeito (×2, +10%)")]
        [SerializeField] string rareCardFormat;
        [Tooltip("A janela aberta. {0} e {1} as cartas · {2} o tempo para escolher · {3} raros na fila")]
        [SerializeField] string windowFormat;
        [Tooltip("A janela mostrando o sorteio. {0} a carta que saiu · {1} raros na fila")]
        [SerializeField] string windowPickedFormat;
        [Tooltip("Somado ao alto com o próximo raro marcado.")]
        [SerializeField] string nextRareLabel;

        [Header("Anúncios do Boost (M9e E2)")]
        [Tooltip("Um anúncio direto, sem o modal, na ordem do AdKind (Curto, Médio, Grande, Tier 2).")]
        [SerializeField] Button[] ads = Array.Empty<Button>();
        [Tooltip("Liga e desliga as durações ÷ debugAdDivisor (para ver acabar).")]
        [SerializeField] Button shortAds;
        [SerializeField] double debugAdDivisor = 60;
        [Tooltip("O rótulo do botão. {0} sim ou não")]
        [SerializeField] string shortAdsFormat;
        [Tooltip("O nome de cada anúncio no alto, na ordem do AdKind (Curto, Médio, Grande, Tier 2).")]
        [SerializeField] string[] adLabels = Array.Empty<string>();
        [Tooltip("Um anúncio ativo. {0} o nome · {1} o efeito (×2) · {2} o tempo que falta")]
        [SerializeField] string adOfferFormat;
        [Tooltip("A linha do offline. {0} o teto se o app fechar agora")]
        [SerializeField] string offlineFormat;

        [Header("Temas dos anúncios do v8.4 (M9o E1, D-358)")]
        [Tooltip("Um passo a mais no tema, direto, sem o modal, na ordem do AdTheme (Ganância, Fúria, Descanso).")]
        [SerializeField] Button[] themes = Array.Empty<Button>();
        [Tooltip("O nome de cada tema no alto, na ordem do AdTheme.")]
        [SerializeField] string[] themeLabels = Array.Empty<string>();
        [Tooltip("O nome de cada passo: Curto, Médio, Longo.")]
        [SerializeField] string[] stepLabels = Array.Empty<string>();
        [Tooltip("Um tema ativo. {0} o nome · {1} o passo · {2} o efeito (×2, +1 h) · {3} o tempo que falta")]
        [SerializeField] string themeFormat;
        [Tooltip("Descansa agora com as lascas vermelhas em dobro (o ×2 com anúncio, D-360), em qualquer andar.")]
        [SerializeField] Button restDouble;

        [Header("Contador do raro (M9e E1, D-283, D-285)")]
        [Tooltip("Um raro já, num cristal que nasce agora (sem esperar o contador).")]
        [SerializeField] Button rareNow;
        [Tooltip("Troca o contador entre o das regras e o curto (debugIntervalSeconds).")]
        [SerializeField] Button rareCounter;
        [Tooltip("Liga e desliga o tier 2 das cartas sem o Raro Dourado.")]
        [SerializeField] Button rareTier2;
        [Tooltip("O contador curto do DBG, em segundos.")]
        [SerializeField] double debugIntervalSeconds = 5;
        [Tooltip("O rótulo do botão do contador. {0} o intervalo (60 s)")]
        [SerializeField] string counterButtonFormat;
        [Tooltip("O rótulo do botão do tier 2. {0} sim ou não")]
        [SerializeField] string tier2ButtonFormat;
        [SerializeField] string yesLabel;
        [SerializeField] string noLabel;
        [Tooltip("O contador andando. {0} o tempo até o raro · {1} o intervalo · {2} o tier")]
        [SerializeField] string counterFormat;
        [Tooltip("O contador parado antes do andar do raro. {0} o andar · {1} o tier")]
        [SerializeField] string counterLockedFormat;

        [Header("AD (M9b E5, D-234)")]
        [Tooltip("O boost do AD direto, sem o anúncio (com um ativo, nada: D-188).")]
        [SerializeField] Button adNow;
        [Tooltip("Com o anúncio na tela, mostra o RECOMPENSA já.")]
        [SerializeField] Button adSkip;
        [SerializeField] SimulatedAdScreen adScreen;
        [Tooltip("O boost do AD ativo. {0} quanto a velocidade multiplica · {1} o tempo que falta")]
        [SerializeField] string adFormat;

        [SerializeField] TMP_Text summary;
        [Tooltip("A primeira linha. {0} dano a mais somado")]
        [SerializeField] string headerFormat;
        [Tooltip("Sem bônus ativo.")]
        [SerializeField] string noneLabel;
        [Tooltip("Entre um bônus e outro.")]
        [SerializeField] string separator = " · ";

        readonly StringBuilder _text = new StringBuilder(256);
        UnityEngine.Events.UnityAction[] _cards = Array.Empty<UnityEngine.Events.UnityAction>();
        TMP_Text _counterLabel, _tier2Label, _shortAdsLabel;
        UnityEngine.Events.UnityAction[] _ads = Array.Empty<UnityEngine.Events.UnityAction>();
        UnityEngine.Events.UnityAction[] _themes = Array.Empty<UnityEngine.Events.UnityAction>();
        DebugMenu _menu;
        float _refresh;

        void Awake()
        {
            _menu = GetComponent<DebugMenu>();
            _cards = new UnityEngine.Events.UnityAction[cards.Length];
            for (int i = 0; i < cards.Length; i++)
            {
                var card = (RareCard)i;
                _cards[i] = () => GrantCard(card);
            }
            if (rareCounter != null) _counterLabel = rareCounter.GetComponentInChildren<TMP_Text>(true);
            if (rareTier2 != null) _tier2Label = rareTier2.GetComponentInChildren<TMP_Text>(true);
            if (shortAds != null) _shortAdsLabel = shortAds.GetComponentInChildren<TMP_Text>(true);
            _ads = new UnityEngine.Events.UnityAction[ads.Length];
            for (int i = 0; i < ads.Length; i++)
            {
                var kind = (AdKind)(i + 1);
                _ads[i] = () => WatchAd(kind);
            }
            _themes = new UnityEngine.Events.UnityAction[themes.Length];
            for (int i = 0; i < themes.Length; i++)
            {
                var theme = (AdTheme)(i + 1);
                _themes[i] = () => WatchTheme(theme);
            }
        }

        void OnEnable()
        {
            if (clear != null) clear.onClick.AddListener(Clear);
            if (nextRare != null) nextRare.onClick.AddListener(NextRare);
            if (adNow != null) adNow.onClick.AddListener(AdNow);
            if (adSkip != null) adSkip.onClick.AddListener(SkipAd);
            if (openWindow != null) openWindow.onClick.AddListener(OpenWindow);
            for (int i = 0; i < cards.Length; i++)
                if (cards[i] != null) cards[i].onClick.AddListener(_cards[i]);
            if (rareNow != null) rareNow.onClick.AddListener(RareNow);
            if (rareCounter != null) rareCounter.onClick.AddListener(ToggleCounter);
            if (rareTier2 != null) rareTier2.onClick.AddListener(ToggleTier2);
            for (int i = 0; i < ads.Length; i++)
                if (ads[i] != null) ads[i].onClick.AddListener(_ads[i]);
            if (shortAds != null) shortAds.onClick.AddListener(ToggleShortAds);
            for (int i = 0; i < themes.Length; i++)
                if (themes[i] != null) themes[i].onClick.AddListener(_themes[i]);
            if (restDouble != null) restDouble.onClick.AddListener(RestDouble);
            _refresh = 0f;
            RefreshButtons();
        }

        void OnDisable()
        {
            if (clear != null) clear.onClick.RemoveListener(Clear);
            if (nextRare != null) nextRare.onClick.RemoveListener(NextRare);
            if (adNow != null) adNow.onClick.RemoveListener(AdNow);
            if (adSkip != null) adSkip.onClick.RemoveListener(SkipAd);
            if (openWindow != null) openWindow.onClick.RemoveListener(OpenWindow);
            for (int i = 0; i < cards.Length; i++)
                if (cards[i] != null) cards[i].onClick.RemoveListener(_cards[i]);
            if (rareNow != null) rareNow.onClick.RemoveListener(RareNow);
            if (rareCounter != null) rareCounter.onClick.RemoveListener(ToggleCounter);
            if (rareTier2 != null) rareTier2.onClick.RemoveListener(ToggleTier2);
            for (int i = 0; i < ads.Length; i++)
                if (ads[i] != null) ads[i].onClick.RemoveListener(_ads[i]);
            if (shortAds != null) shortAds.onClick.RemoveListener(ToggleShortAds);
            for (int i = 0; i < themes.Length; i++)
                if (themes[i] != null) themes[i].onClick.RemoveListener(_themes[i]);
            if (restDouble != null) restDouble.onClick.RemoveListener(RestDouble);
        }

        void Update()
        {
            if (_menu != null && !_menu.IsOpen) return;
            _refresh -= Time.unscaledDeltaTime;
            if (_refresh > 0f) return;
            _refresh = RefreshSeconds;
            Refresh();
            RefreshButtons();
        }

        public void Clear()
        {
            runner.Simulation?.ClearBonuses();
            _refresh = 0f;
        }

        /// <summary>Próximo raro (D-226): o próximo cristal que nascer na fila é raro.</summary>
        public void NextRare()
        {
            if (runner.Simulation == null) return;
            runner.Simulation.ForceNextRare = true;
            _refresh = 0f;
        }

        /// <summary>Raro agora (D-285): um cristal nasce já, no fim da fila, e é raro; o contador recomeça.</summary>
        public void RareNow()
        {
            var simulation = runner.Simulation;
            if (simulation == null) return;
            simulation.ForceNextRare = true;
            simulation.SpawnCrystalNow();
            _refresh = 0f;
        }

        /// <summary>Contador 5 s (D-285): troca o intervalo do raro entre o das regras e o curto do DBG.</summary>
        public void ToggleCounter()
        {
            var simulation = runner.Simulation;
            if (simulation == null) return;
            simulation.RareIntervalOverride = simulation.RareIntervalOverride > 0 ? 0 : debugIntervalSeconds;
            _refresh = 0f;
            RefreshButtons();
        }

        /// <summary>Tier 2 (M9e E1): as cartas no tier 2 sem o Raro Dourado; de novo, volta.</summary>
        public void ToggleTier2()
        {
            var simulation = runner.Simulation;
            if (simulation == null) return;
            simulation.ForceRareTier2 = !simulation.ForceRareTier2;
            _refresh = 0f;
            RefreshButtons();
        }

        /// <summary>Um anúncio do Boost direto, sem o modal (M9e E2): de novo, renova (D-244).</summary>
        public void WatchAd(AdKind kind)
        {
            runner.Simulation?.WatchAd(kind);
            _refresh = 0f;
            RefreshButtons();
        }

        /// <summary>Um passo a mais no tema (M9o E1): o 1º dá o Curto; depois Médio e Longo; no Longo, renova (D-401).</summary>
        public void WatchTheme(AdTheme theme)
        {
            runner.Simulation?.WatchAd(theme);
            _refresh = 0f;
            RefreshButtons();
        }

        /// <summary>Descansar ×2 (M9o E1, D-360): o descanso agora, em qualquer andar, com as vermelhas do dia em dobro.</summary>
        public void RestDouble()
        {
            runner.Rest(force: true, redMultiplier: 2);
            _refresh = 0f;
        }

        /// <summary>Anúncios curtos (M9e E2): as durações dos próximos anúncios ÷ 60, para ver acabar; de novo, volta.</summary>
        public void ToggleShortAds()
        {
            var simulation = runner.Simulation;
            if (simulation == null) return;
            simulation.AdDurationDivisor = simulation.AdDurationDivisor > 1 ? 1 : debugAdDivisor;
            _refresh = 0f;
            RefreshButtons();
        }

        /// <summary>O rótulo do botão dos anúncios curtos (também para os testes).</summary>
        public string ShortAdsButtonText => _shortAdsLabel != null ? _shortAdsLabel.text : "";

        /// <summary>O rótulo do botão do contador (também para os testes).</summary>
        public string CounterButtonText => _counterLabel != null ? _counterLabel.text : "";

        /// <summary>O rótulo do botão do tier 2 (também para os testes).</summary>
        public string Tier2ButtonText => _tier2Label != null ? _tier2Label.text : "";

        /// <summary>Os rótulos dos botões que trocam, e as cartas que o balanço não tem escondidas.</summary>
        void RefreshButtons()
        {
            var simulation = runner != null ? runner.Simulation : null;
            if (simulation == null) return;
            var rare = simulation.Strike.Rare;
            for (int i = 0; i < cards.Length; i++)
            {
                bool has = rare.Has((RareCard)i);
                if (cards[i] != null && cards[i].gameObject.activeSelf != has) cards[i].gameObject.SetActive(has);
            }
            if (_counterLabel != null && !string.IsNullOrEmpty(counterButtonFormat))
                _counterLabel.text = string.Format(counterButtonFormat, WholeSeconds(simulation.RareInterval));
            if (_tier2Label != null && !string.IsNullOrEmpty(tier2ButtonFormat))
                _tier2Label.text = string.Format(tier2ButtonFormat, simulation.RareTier >= 2 ? yesLabel : noLabel);
            if (_shortAdsLabel != null && !string.IsNullOrEmpty(shortAdsFormat))
                _shortAdsLabel.text = string.Format(shortAdsFormat, simulation.AdDurationDivisor > 1 ? yesLabel : noLabel);
            // Os anúncios do v8.2 só no balanço que os tem; os temas, só no do v8.4 (M9o).
            bool legacyAds = simulation.Strike.Ads.IsEnabled;
            for (int i = 0; i < ads.Length; i++)
            {
                if (ads[i] == null) continue;
                if (ads[i].gameObject.activeSelf != legacyAds) ads[i].gameObject.SetActive(legacyAds);
                ads[i].interactable = simulation.CanWatch((AdKind)(i + 1));
            }
            for (int i = 0; i < themes.Length; i++)
            {
                bool has = simulation.CanWatch((AdTheme)(i + 1));
                if (themes[i] != null && themes[i].gameObject.activeSelf != has) themes[i].gameObject.SetActive(has);
            }
            // O boost de velocidade do v7 (D-234) só no balanço que o tem; no v8 ele saiu (D-290).
            bool speedAd = simulation.Strike.Ad.IsEnabled;
            if (adNow != null && adNow.gameObject.activeSelf != speedAd) adNow.gameObject.SetActive(speedAd);
        }

        /// <summary>Janela agora (D-226): a janela das cartas, como se um raro tivesse quebrado.</summary>
        public void OpenWindow()
        {
            runner.Simulation?.OpenRareWindow();
            _refresh = 0f;
        }

        /// <summary>A carta direto, sem janela (D-226).</summary>
        public void GrantCard(RareCard card)
        {
            runner.Simulation?.GrantRareCard(card);
            _refresh = 0f;
        }

        /// <summary>AD agora (D-234): o boost direto, sem anúncio; com um ativo, nada (D-188).</summary>
        public void AdNow()
        {
            runner.Simulation?.GrantAdBoost();
            _refresh = 0f;
        }

        /// <summary>Pular espera (D-234): o anúncio na tela mostra o RECOMPENSA já.</summary>
        public void SkipAd()
        {
            if (adScreen != null) adScreen.SkipWait();
        }

        /// <summary>O texto do alto do menu (também para os testes).</summary>
        public string SummaryText => summary != null ? summary.text : "";

        void Refresh()
        {
            var simulation = runner.Simulation;
            if (summary == null || simulation == null) return;

            var bonuses = simulation.Bonuses;
            _text.Clear();
            _text.AppendFormat(headerFormat, NumberFormatter.FormatPercent(bonuses.DamagePercent));
            _text.Append('\n');
            if (bonuses.Count == 0) _text.Append(noneLabel);
            bool first = true;
            for (int i = 0; i < bonuses.Count; i++)
            {
                var bonus = bonuses.All[i];
                if (ActiveBonuses.IsAdOffer(bonus) && !IsShownAdBonus(bonus)) continue;
                if (!first) _text.Append(separator);
                first = false;
                if (bonus.Source == BonusSource.Rare)
                    _text.AppendFormat(rareCardFormat ?? "{0} {1}", CardLabel((RareCard)bonus.Tier), Seconds(bonus.SecondsLeft),
                                       Effect(bonus));
                else if (AdThemes.ThemeOf(bonus.Tier) > 0)
                    _text.AppendFormat(themeFormat ?? "{0} {1} {2} {3}", ThemeLabel(AdThemes.ThemeOf(bonus.Tier)),
                                       StepLabel(AdThemes.StepOf(bonus.Tier)), Effect(bonus), Seconds(bonus.SecondsLeft));
                else if (ActiveBonuses.IsAdOffer(bonus))
                {
                    // Um anúncio do v8 é um bônus por atributo: o alto mostra um só, o do dano (ou o do tier 2).
                    _text.AppendFormat(adOfferFormat ?? "{0} {1} {2}", AdLabel(bonus.Tier),
                                       bonus.Kind == BonusKind.RareTier2 ? "" : NumberFormatter.FormatEffect(bonus.Kind, bonus.Value),
                                       Seconds(bonus.SecondsLeft));
                }
                else
                    _text.AppendFormat(adFormat ?? "{0} {1}", NumberFormatter.Format(bonus.Value), Seconds(bonus.SecondsLeft));
            }

            var window = simulation.RareWindow;
            if (window.IsChoosing && !string.IsNullOrEmpty(windowFormat))
                _text.Append('\n').AppendFormat(windowFormat, CardLabel(window.First), CardLabel(window.Second),
                                                 Seconds(window.SecondsLeft), window.Queued);
            else if (window.IsOpen && !string.IsNullOrEmpty(windowPickedFormat))
                _text.Append('\n').AppendFormat(windowPickedFormat, CardLabel(window.CardAt(window.Chosen)), window.Queued);
            if (simulation.ForceNextRare && !string.IsNullOrEmpty(nextRareLabel)) _text.Append('\n').Append(nextRareLabel);
            if (simulation.Strike.HasBoostMenu && !string.IsNullOrEmpty(offlineFormat))
                _text.Append('\n').AppendFormat(offlineFormat, NumberFormatter.FormatDuration(simulation.OfflineMaxSeconds, trimWholeHours: true));
            var rare = simulation.Strike.Rare;
            if (rare.IsEnabled && rare.UsesCounter)
            {
                if (simulation.IsRareCounting && !string.IsNullOrEmpty(counterFormat))
                    _text.Append('\n').AppendFormat(counterFormat, Seconds(simulation.RareCountdown),
                                                     WholeSeconds(simulation.RareInterval), simulation.RareTier);
                else if (!string.IsNullOrEmpty(counterLockedFormat))
                    _text.Append('\n').AppendFormat(counterLockedFormat, simulation.Rules.RareFloor, simulation.RareTier);
            }
            summary.SetText(_text);
        }

        /// <summary>O efeito de uma carta: "×2" nos multiplicadores, "+10%" na chance de crítico.</summary>
        static string Effect(ActiveBonus bonus) => NumberFormatter.FormatEffect(bonus.Kind, bonus.Value);

        static string WholeSeconds(double seconds) => Math.Round(seconds).ToString("0", PtBr) + " s";

        string AdLabel(int tier) => tier >= 1 && tier <= adLabels.Length ? adLabels[tier - 1] : ((AdKind)tier).ToString();

        string ThemeLabel(int theme) => theme >= 1 && theme <= themeLabels.Length ? themeLabels[theme - 1] : ((AdTheme)theme).ToString();

        string StepLabel(int step) => step >= 1 && step <= stepLabels.Length ? stepLabels[step - 1] : step.ToString();

        /// <summary>
        /// Um anúncio é um bônus por atributo: o alto mostra um só por anúncio. Do v8.2, o do dano (ou o do tier 2); de um
        /// tema do v8.4, o principal (Ganância: as lascas; Fúria: o dano; Descanso: as horas).
        /// </summary>
        static bool IsShownAdBonus(ActiveBonus bonus)
        {
            switch ((AdTheme)AdThemes.ThemeOf(bonus.Tier))
            {
                case AdTheme.Greed: return bonus.Kind == BonusKind.ShardsMultiplier;
                case AdTheme.Fury: return bonus.Kind == BonusKind.DamageMultiplier;
                case AdTheme.Rest: return bonus.Kind == BonusKind.OfflineSeconds;
                default: return bonus.Kind == BonusKind.DamageMultiplier || bonus.Kind == BonusKind.RareTier2;
            }
        }

        string CardLabel(RareCard card) => (int)card < cardLabels.Length ? cardLabels[(int)card] : card.ToString();

        /// <summary>
        /// O tempo que falta com um décimo ("4,3 s"): no DBG, para ver o fim exato. Acima de um minuto (os anúncios),
        /// em minutos e segundos ("19 min 05 s").
        /// </summary>
        static string Seconds(double seconds) =>
            seconds >= 60 ? NumberFormatter.FormatDuration(seconds) : Math.Max(0, seconds).ToString("0.0", PtBr) + " s";

        static readonly System.Globalization.CultureInfo PtBr = System.Globalization.CultureInfo.GetCultureInfo("pt-BR");
    }
}
