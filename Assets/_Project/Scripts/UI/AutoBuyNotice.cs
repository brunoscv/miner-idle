using MinersIdle.Core;
using MinersIdle.Game;
using MinersIdle.Presentation;
using TMPro;
using UnityEngine;

namespace MinersIdle.UI
{
    /// <summary>
    /// "Compra automática: 12 melhorias" (M9q E2, D-418; mockup <c>m9q-e0-jogo-boost.png</c>): uma linha pequena acima da
    /// loja rápida, por 2 s, quando o COLETAR (ou o atalho do DBG) compra de uma vez. Some sozinha, com um fade no fim.
    /// Só escuta o <see cref="MiningSimulation.AutoBuyBatchDone"/>; o texto vem dos dados.
    /// </summary>
    public sealed class AutoBuyNotice : MiningViewBase
    {
        [SerializeField] FeedbackTexts texts;
        [SerializeField] CanvasGroup group;
        [SerializeField] TMP_Text label;
        [SerializeField, Min(0.1f)] float seconds = 2f;
        [SerializeField, Min(0f)] float fadeSeconds = 0.4f;

        float _left;

        public bool IsShown => group != null && group.gameObject.activeSelf;
        public string Text => label != null ? label.text : "";

        void Awake()
        {
            if (group != null) group.gameObject.SetActive(false);
        }

        protected override void Subscribe(MiningSimulation simulation) => simulation.AutoBuyBatchDone += Show;
        protected override void Unsubscribe(MiningSimulation simulation) => simulation.AutoBuyBatchDone -= Show;

        protected override void Rebuild(MiningSimulation simulation)
        {
            _left = 0f;
            if (group != null) group.gameObject.SetActive(false);
        }

        void Show(int count)
        {
            if (group == null || label == null || texts == null || count <= 0) return;
            label.text = count == 1 && !string.IsNullOrEmpty(texts.AutoBuyBatchOne)
                ? texts.AutoBuyBatchOne
                : string.Format(texts.AutoBuyBatchFormat ?? "{0}", NumberFormatter.Format(count));
            _left = seconds;
            group.alpha = 1f;
            group.gameObject.SetActive(true);
        }

        void Update()
        {
            if (_left <= 0f) return;
            _left -= Time.unscaledDeltaTime;
            if (_left <= 0f)
            {
                group.gameObject.SetActive(false);
                return;
            }
            group.alpha = fadeSeconds > 0f ? Mathf.Clamp01(_left / fadeSeconds) : 1f;
        }
    }
}
