using System.Globalization;
using MinersIdle.Core;
using MinersIdle.Presentation;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MinersIdle.UI
{
    /// <summary>
    /// DBG → Andar (M9p E1, D-349): "Tier 2 · 18%" e "Tier 3 · 10%" trocam o próximo cristal da fila (o primeiro que não é
    /// o alvo do anão) por um daquele tier, inteiro; a % é a chance de cada cristal que nasce no andar de agora. "Tiers:
    /// sim/não" liga e desliga o sorteio (desligado, os que nascem são base). A escolha fica aqui e volta a valer numa
    /// partida nova; não vai para o save. Está dentro do painel de debug: no release some junto com ele.
    /// </summary>
    public sealed class CrystalTierDebug : MiningViewBase
    {
        [SerializeField] Button tier2Button;
        [SerializeField] Button tier3Button;
        [SerializeField] Button tiersToggle;
        [Tooltip("{0} = o tier; {1} = a chance no andar de agora.")]
        [SerializeField] string tierFormat = "Tier {0} · {1}";
        [Tooltip("{0} = sim ou não.")]
        [SerializeField] string toggleFormat = "Tiers: {0}";
        [SerializeField] string yesName = "sim";
        [SerializeField] string noName = "não";

        bool _enabled = true;
        TMP_Text _tier2Label, _tier3Label, _toggleLabel;

        void Awake()
        {
            if (tier2Button != null) _tier2Label = tier2Button.GetComponentInChildren<TMP_Text>(true);
            if (tier3Button != null) _tier3Label = tier3Button.GetComponentInChildren<TMP_Text>(true);
            if (tiersToggle != null) _toggleLabel = tiersToggle.GetComponentInChildren<TMP_Text>(true);
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            if (tier2Button != null) tier2Button.onClick.AddListener(MakeTier2);
            if (tier3Button != null) tier3Button.onClick.AddListener(MakeTier3);
            if (tiersToggle != null) tiersToggle.onClick.AddListener(ToggleTiers);
            Refresh();
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            if (tier2Button != null) tier2Button.onClick.RemoveListener(MakeTier2);
            if (tier3Button != null) tier3Button.onClick.RemoveListener(MakeTier3);
            if (tiersToggle != null) tiersToggle.onClick.RemoveListener(ToggleTiers);
        }

        protected override void Subscribe(MiningSimulation simulation) => simulation.CaveChanged += OnCaveChanged;
        protected override void Unsubscribe(MiningSimulation simulation) => simulation.CaveChanged -= OnCaveChanged;

        protected override void Rebuild(MiningSimulation simulation)
        {
            simulation.TiersEnabled = _enabled; // a partida nova (o descanso) segue a escolha do DBG
            Refresh();
        }

        void OnCaveChanged(int cave) => Refresh();

        public void MakeTier2() => Simulation?.DebugMakeNextTier(2);
        public void MakeTier3() => Simulation?.DebugMakeNextTier(3);

        public void ToggleTiers()
        {
            _enabled = !_enabled;
            if (Simulation != null) Simulation.TiersEnabled = _enabled;
            Refresh();
        }

        void Refresh()
        {
            var simulation = Simulation;
            if (_tier2Label != null) _tier2Label.text = string.Format(tierFormat, 2, Percent(simulation, 2));
            if (_tier3Label != null) _tier3Label.text = string.Format(tierFormat, 3, Percent(simulation, 3));
            if (_toggleLabel != null) _toggleLabel.text = string.Format(toggleFormat, _enabled ? yesName : noName);
        }

        static string Percent(MiningSimulation simulation, int tier) =>
            simulation == null ? "—" : (simulation.TierChance(tier) * 100).ToString("0.#", CultureInfo.GetCultureInfo("pt-BR")) + "%";
    }
}
