using System;
using MinersIdle.Core;
using MinersIdle.Game;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MinersIdle.UI
{
    /// <summary>
    /// Uma linha de tema do menu do Boost do v8.4 (M9o E2; D-358, D-401, D-402; mockup <c>tools/ci/out/m9o-e0-boost.png</c>):
    /// o ícone, o nome e, com o tema ativo, o passo e o que falta ("Médio · falta 32m"); as 3 bolinhas dos passos (Curto,
    /// Médio, Longo) acesas até o de agora; o que o próximo anúncio dá ("Assistir: Lascas ×2 · raro tier 2 · 20 min" sem o
    /// tema; "Agora: …" e "Subir: …" ou "De novo: renova o Longo" com ele); e o botão ASSISTIR, SUBIR ou RENOVAR. Os números
    /// vêm do balanço (<see cref="AdThemes"/>); os textos, do <see cref="BuffCatalog"/>. Só muda o texto quando o passo, o
    /// minuto ou o divisor do DBG mudam.
    /// </summary>
    public sealed class BoostThemeRowView : MonoBehaviour
    {
        [SerializeField] AdTheme theme = AdTheme.Greed;
        [SerializeField] TMP_Text title;
        [Tooltip("Ao lado do nome: o passo e o que falta, só com o tema ativo.")]
        [SerializeField] TMP_Text status;
        [Tooltip("As 3 bolinhas dos passos (o fundo) e os nomes dentro delas.")]
        [SerializeField] Image[] pips = Array.Empty<Image>();
        [SerializeField] TMP_Text[] pipLabels = Array.Empty<TMP_Text>();
        [Tooltip("A 1ª linha: \"Assistir: …\" sem o tema, \"Agora: …\" com ele.")]
        [SerializeField] TMP_Text line1;
        [Tooltip("A 2ª linha: \"Subir: …\" ou \"De novo: renova o Longo\"; vazia sem o tema.")]
        [SerializeField] TMP_Text line2;
        [SerializeField] Button button;
        [SerializeField] TMP_Text buttonLabel;

        [Header("Cores")]
        [SerializeField] Color labelColor = new Color32(0xF5, 0xF7, 0xF8, 0xFF);
        [SerializeField] Color disabledLabelColor = new Color32(0xBE, 0xB4, 0xAA, 0xFF);
        [SerializeField] Color pipOnColor = new Color32(0xF2, 0xA9, 0x00, 0xFF);
        [SerializeField] Color pipOffColor = new Color32(0x46, 0x34, 0x24, 0xFF);
        [SerializeField] Color pipOnLabel = new Color32(0x28, 0x16, 0x08, 0xFF);
        [SerializeField] Color pipOffLabel = new Color32(0xBE, 0xB4, 0xAA, 0xFF);

        BuffCatalog _catalog;
        Action<AdTheme> _watch;
        int _shownStep = -1;
        int _buttonState = -1;
        long _leftKey = long.MinValue;
        double _shownDivisor = -1;
        bool _shownGolden;

        public AdTheme Theme => theme;
        public bool IsShown => gameObject.activeSelf;
        public bool CanPress => button.interactable;
        public string ButtonText => buttonLabel.text;
        public string StatusText => status.gameObject.activeSelf ? status.text : "";
        public string Line1Text => line1.text;
        public string Line2Text => line2.text;

        public void Bind(BuffCatalog catalog, Action<AdTheme> watch)
        {
            _catalog = catalog;
            _watch = watch;
            var entry = catalog.Find(theme);
            title.text = entry != null ? entry.Title : theme.ToString();
            for (int i = 0; i < pipLabels.Length; i++)
                if (pipLabels[i] != null) pipLabels[i].text = catalog.StepName(i + 1);
            button.onClick.AddListener(OnClick);
        }

        void OnDestroy() => button.onClick.RemoveListener(OnClick);

        void OnClick() => _watch?.Invoke(theme);

        public void Refresh(MiningSimulation simulation, bool adShowing)
        {
            bool shown = simulation.Strike.Themes.Has(theme);
            if (gameObject.activeSelf != shown) gameObject.SetActive(shown);
            if (!shown) return;

            int step = simulation.AdThemeStep(theme);
            bool golden = simulation.Permanents.HasGoldenRare;
            if (step != _shownStep || _shownDivisor != simulation.AdDurationDivisor || golden != _shownGolden)
            {
                _shownStep = step;
                _shownDivisor = simulation.AdDurationDivisor;
                _shownGolden = golden;
                _leftKey = long.MinValue;
                FillTexts(simulation, step, golden);
            }

            bool canPress = !adShowing && simulation.CanWatch(theme);
            int state = step * 2 + (canPress ? 1 : 0);
            if (state != _buttonState)
            {
                _buttonState = state;
                buttonLabel.text = step == 0 ? _catalog.BoostWatch : step < AdThemes.StepCount ? _catalog.BoostUp : _catalog.BoostRenew;
                button.interactable = canPress;
                buttonLabel.color = canPress ? labelColor : disabledLabelColor;
            }

            bool active = step > 0;
            if (status.gameObject.activeSelf != active) status.gameObject.SetActive(active);
            if (!active) return;
            double secondsLeft = simulation.AdThemeSecondsLeft(theme);
            long key = NumberFormatter.TimerKey(secondsLeft);
            if (key == _leftKey) return;
            _leftKey = key;
            status.text = string.Format(_catalog.BoostThemeLeftFormat ?? "{0} {1}", _catalog.StepName(step),
                                        NumberFormatter.FormatTimer(secondsLeft));
        }

        void FillTexts(MiningSimulation simulation, int step, bool golden)
        {
            for (int i = 0; i < pips.Length; i++)
            {
                bool on = i < step;
                if (pips[i] != null) pips[i].color = on ? pipOnColor : pipOffColor;
                if (i < pipLabels.Length && pipLabels[i] != null) pipLabels[i].color = on ? pipOnLabel : pipOffLabel;
            }
            if (step == 0)
            {
                line1.text = string.Format(_catalog.BoostWatchLineFormat ?? "{0} {1}", Effect(simulation, 1, golden), Span(simulation, 1));
                line2.text = "";
                return;
            }
            line1.text = string.Format(_catalog.BoostNowLineFormat ?? "{0} {1}", Effect(simulation, step, golden), Span(simulation, step));
            line2.text = step < AdThemes.StepCount
                ? string.Format(_catalog.BoostUpLineFormat ?? "{0} {1}", Effect(simulation, step + 1, golden), Span(simulation, step + 1))
                : _catalog.BoostRenewLine;
        }

        /// <summary>O efeito do passo pelo texto do tema ("Lascas ×2 · raro tier 2"; com o Raro Dourado, sem o raro).</summary>
        string Effect(MiningSimulation simulation, int step, bool golden)
        {
            var rule = simulation.Strike.Themes.Get(theme, step);
            string value = theme == AdTheme.Rest
                ? NumberFormatter.FormatEffect(BonusKind.OfflineSeconds, rule.OfflineSeconds)
                : NumberFormatter.FormatEffect(BonusKind.DamageMultiplier, rule.Multiplier);
            var entry = _catalog.Find(theme);
            if (entry == null) return value;
            string format = golden && !string.IsNullOrEmpty(entry.CardText) ? entry.CardText : entry.Description;
            return string.Format(format ?? "{0}", value);
        }

        string Span(MiningSimulation simulation, int step) =>
            NumberFormatter.FormatSpan(simulation.Strike.Themes.Get(theme, step).Seconds / simulation.AdDurationDivisor);

        /// <summary>A recompensa no anúncio simulado: o que o próximo passo dá e por quanto tempo.</summary>
        public string RewardText(MiningSimulation simulation)
        {
            int next = simulation.NextAdThemeStep(theme);
            return string.Format(_catalog.AdOfferRewardFormat ?? "{0} {1}", Effect(simulation, next, simulation.Permanents.HasGoldenRare),
                                 Span(simulation, next));
        }
    }
}
