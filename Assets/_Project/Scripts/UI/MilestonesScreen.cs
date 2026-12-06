using System.Collections.Generic;
using MinersIdle.Core;
using MinersIdle.Game;
using MinersIdle.Presentation;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MinersIdle.UI
{
    /// <summary>
    /// A lista dos marcos (M9q E2, D-363, D-423; mockup <c>m9q-e0-marcos.png</c>): tocar na barra do andar abre um modal
    /// no estilo dos AJUSTES, com uma linha por marco do balanço (<see cref="MiningSimulation.Milestones"/>): o andar, o
    /// nome e uma frase do que faz (textos em dados). Os já liberados pelo recorde ficam apagados de leve, com o ✓; o
    /// próximo, em destaque, com "PRÓXIMO". Como os AJUSTES, escurece e bloqueia o mapa sem pausar a mineração.
    /// </summary>
    public sealed class MilestonesScreen : MiningViewBase, IBackHandler
    {
        [SerializeField] FeedbackTexts texts;
        [Tooltip("A barra do andar: o toque nela abre a lista.")]
        [SerializeField] Button openButton;
        [SerializeField] GameObject screen;
        [SerializeField] TMP_Text title;
        [SerializeField] Button closeButton;
        [Tooltip("Onde as linhas ficam (o layout cuida da altura).")]
        [SerializeField] RectTransform list;
        [Tooltip("A linha copiada para cada marco (fica desligada).")]
        [SerializeField] MilestoneRowView rowTemplate;
        [SerializeField] Color textColor = new Color32(0xF5, 0xF7, 0xF8, 0xFF);
        [SerializeField] Color doneColor = new Color32(0xBE, 0xB4, 0xAA, 0xFF);
        [SerializeField] Color nextColor = new Color32(0xF2, 0xA9, 0x00, 0xFF);
        [SerializeField, Range(0f, 1f)] float doneAlpha = 0.55f;

        readonly List<MilestoneRowView> _rows = new List<MilestoneRowView>();

        public bool IsOpen => screen != null && screen.activeSelf;
        /// <summary>As linhas à vista (para testes).</summary>
        public IReadOnlyList<MilestoneRowView> Rows => _rows;

        void Awake()
        {
            if (title != null && texts != null) title.text = texts.MilestonesTitle;
            if (rowTemplate != null) rowTemplate.gameObject.SetActive(false);
            if (screen != null) screen.SetActive(false);
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            if (openButton != null) openButton.onClick.AddListener(Open);
            if (closeButton != null) closeButton.onClick.AddListener(Close);
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            if (openButton != null) openButton.onClick.RemoveListener(Open);
            if (closeButton != null) closeButton.onClick.RemoveListener(Close);
        }

        protected override void Subscribe(MiningSimulation simulation) => simulation.PermanentsChanged += OnPermanentsChanged;
        protected override void Unsubscribe(MiningSimulation simulation) => simulation.PermanentsChanged -= OnPermanentsChanged;

        protected override void Rebuild(MiningSimulation simulation)
        {
            if (IsOpen) Fill();
        }

        void OnPermanentsChanged()
        {
            if (IsOpen) Fill();
        }

        public void Open()
        {
            if (screen == null || Simulation == null) return;
            Fill();
            screen.SetActive(true);
        }

        public void Close()
        {
            if (screen != null) screen.SetActive(false);
        }

        public bool HandleBack()
        {
            if (!IsOpen) return false;
            Close();
            return true;
        }

        void Fill()
        {
            var simulation = Simulation;
            if (simulation == null || rowTemplate == null || list == null || texts == null) return;
            var milestones = simulation.Milestones;
            int deepest = simulation.DeepestFloor;
            int next = FloorMilestoneList.NextIndex(milestones, deepest);

            while (_rows.Count < milestones.Count)
            {
                var row = Instantiate(rowTemplate, list);
                row.name = "Milestone" + (_rows.Count + 1);
                _rows.Add(row);
            }
            for (int i = 0; i < _rows.Count; i++)
            {
                bool used = i < milestones.Count;
                if (_rows[i].gameObject.activeSelf != used) _rows[i].gameObject.SetActive(used);
                if (!used) continue;
                var milestone = milestones[i];
                _rows[i].Show(NumberFormatter.Format(milestone.Floor), texts.MilestoneName(milestone.Kind),
                              texts.MilestoneDescription(milestone.Kind), texts.MilestonesNext,
                              milestone.IsReached(deepest), i == next, textColor, doneColor, nextColor, doneAlpha);
            }
        }
    }
}
