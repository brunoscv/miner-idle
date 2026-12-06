using System.Globalization;
using MinersIdle.Core;
using MinersIdle.Presentation;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MinersIdle.UI
{
    /// <summary>
    /// DBG → Loja (M9q E1, D-417…D-421): "Auto: liberar" leva o recorde ao andar da compra do estagiário (v8.4: 40), que
    /// libera a bomba automática e as duas compras; o segundo botão mostra a vez da compra automática ("Auto Veloc. 120",
    /// com "…" quando espera as lascas) e, no toque, compra de uma vez, como o COLETAR (as linhas do anão e do estagiário,
    /// liberadas ou não). Está dentro do painel de debug: no release some junto com ele.
    /// </summary>
    public sealed class AutoBuyDebug : MiningViewBase
    {
        [SerializeField] Button unlockButton;
        [SerializeField] Button buyNowButton;
        [Tooltip("{0} = a linha da vez; {1} = o custo; {2} = \"…\" quando espera as lascas.")]
        [SerializeField] string turnFormat = "Auto {0} {1}{2}";
        [SerializeField] string waitingMark = "…";
        [SerializeField] string idleText = "Auto: nada";
        [Tooltip("Os nomes curtos das linhas, na ordem do AutoBuyer: as 5 do anão e as 4 do estagiário.")]
        [SerializeField] string[] lineNames =
            { "Pic.", "Veloc.", "Miner.", "Crít.", "Estag.", "E.Pic.", "E.Vel.", "E.Min.", "E.Crít." };

        TMP_Text _buyLabel;
        double _refreshIn;

        void Awake()
        {
            if (buyNowButton != null) _buyLabel = buyNowButton.GetComponentInChildren<TMP_Text>(true);
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            if (unlockButton != null) unlockButton.onClick.AddListener(Unlock);
            if (buyNowButton != null) buyNowButton.onClick.AddListener(BuyNow);
            Refresh();
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            if (unlockButton != null) unlockButton.onClick.RemoveListener(Unlock);
            if (buyNowButton != null) buyNowButton.onClick.RemoveListener(BuyNow);
        }

        protected override void Rebuild(MiningSimulation simulation) => Refresh();

        void Update()
        {
            // Só com o menu aberto; quatro vezes por segundo basta para acompanhar a vez.
            if (buyNowButton == null || !buyNowButton.gameObject.activeInHierarchy) return;
            _refreshIn -= Time.unscaledDeltaTime;
            if (_refreshIn > 0) return;
            _refreshIn = 0.25;
            Refresh();
        }

        public void Unlock()
        {
            Simulation?.UnlockAutomationForDebug();
            Refresh();
        }

        public void BuyNow()
        {
            Simulation?.DebugAutoBuyAll();
            Refresh();
        }

        void Refresh()
        {
            if (_buyLabel == null) return;
            var simulation = Simulation;
            if (simulation == null || simulation.AutoBuyState == AutoBuyDecision.Idle)
            {
                _buyLabel.text = idleText;
                return;
            }
            _buyLabel.text = string.Format(CultureInfo.InvariantCulture, turnFormat, NameOf(simulation.AutoBuyTurn),
                                           NumberFormatter.Format(simulation.AutoBuyTurnCost),
                                           simulation.AutoBuyState == AutoBuyDecision.Waiting ? waitingMark : "");
        }

        string NameOf(UpgradeId id)
        {
            int index = IndexOf(id);
            return index >= 0 && lineNames != null && index < lineNames.Length ? lineNames[index] : id.ToString();
        }

        static int IndexOf(UpgradeId id)
        {
            for (int i = 0; i < AutoBuyer.DwarfLines.Count; i++)
                if (AutoBuyer.DwarfLines[i] == id) return i;
            for (int i = 0; i < AutoBuyer.InternLines.Count; i++)
                if (AutoBuyer.InternLines[i] == id) return AutoBuyer.DwarfLines.Count + i;
            return -1;
        }
    }
}
