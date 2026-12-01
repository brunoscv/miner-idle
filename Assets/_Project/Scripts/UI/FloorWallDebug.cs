using MinersIdle.Core;
using MinersIdle.Presentation;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MinersIdle.UI
{
    /// <summary>
    /// DBG → Andar (M9m E7, D-385): "Parede na descida: sim/não" (desligada, o DESCER e o automático descem direto, como
    /// antes da D-385; vale também para o offline) e "Quebrar parede" (a parede de pé quebra na hora, para não esperar os
    /// golpes). A escolha fica aqui e volta a valer numa partida nova (o descanso); não vai para o save. Está dentro do
    /// painel de debug: no release some junto com ele.
    /// </summary>
    public sealed class FloorWallDebug : MiningViewBase
    {
        [SerializeField] Button wallToggle;
        [SerializeField] Button breakWall;
        [Tooltip("{0} = sim ou não.")]
        [SerializeField] string wallFormat = "Parede na descida: {0}";
        [SerializeField] string yesName = "sim";
        [SerializeField] string noName = "não";
        [Tooltip("Sem parede de pé, o botão fica apagado.")]
        [SerializeField] string breakLabel = "Quebrar parede";

        bool _enabled = true;
        TMP_Text _wallLabel;

        void Awake()
        {
            if (wallToggle != null) _wallLabel = wallToggle.GetComponentInChildren<TMP_Text>(true);
            var label = breakWall != null ? breakWall.GetComponentInChildren<TMP_Text>(true) : null;
            if (label != null) label.text = breakLabel;
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            if (wallToggle != null) wallToggle.onClick.AddListener(ToggleWall);
            if (breakWall != null) breakWall.onClick.AddListener(BreakWall);
            Refresh();
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            if (wallToggle != null) wallToggle.onClick.RemoveListener(ToggleWall);
            if (breakWall != null) breakWall.onClick.RemoveListener(BreakWall);
        }

        protected override void Subscribe(MiningSimulation simulation) => simulation.FloorWallChanged += OnWallChanged;
        protected override void Unsubscribe(MiningSimulation simulation) => simulation.FloorWallChanged -= OnWallChanged;

        protected override void Rebuild(MiningSimulation simulation)
        {
            simulation.FloorWallEnabled = _enabled; // a partida nova (o descanso) segue a escolha do DBG
            Refresh();
        }

        void OnWallChanged(Crystal wall) => Refresh();

        public void ToggleWall()
        {
            _enabled = !_enabled;
            if (Simulation != null) Simulation.FloorWallEnabled = _enabled;
            Refresh();
        }

        public void BreakWall()
        {
            Simulation?.BreakFloorWall();
            Refresh();
        }

        void Refresh()
        {
            if (_wallLabel != null) _wallLabel.text = string.Format(wallFormat, _enabled ? yesName : noName);
            if (breakWall != null) breakWall.interactable = Simulation != null && Simulation.FloorWall != null;
        }
    }
}
