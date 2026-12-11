using MinersIdle.Game;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MinersIdle.UI
{
    /// <summary>
    /// DBG → "Abertura" (M10b, pedido do Bruno em 2026-12-11, para o Apellon ver): cada toque toca a abertura inteira por
    /// cima do jogo (a logo do estúdio no preto e a tela de início) com a próxima tela de início (1, 2, 3, 1…). O botão
    /// mostra qual vai tocar. Um toque na abertura fecha. Está dentro do painel de debug: no release some junto com ele.
    /// </summary>
    public sealed class OpeningDebug : MonoBehaviour
    {
        [SerializeField] Button button;
        [SerializeField] OpeningScreens opening;
        [Tooltip("{0} = a tela de início que o próximo toque mostra; {1} = quantas.")]
        [SerializeField] string labelFormat = "Abertura {0}/{1}";

        int _next = -1;

        void OnEnable()
        {
            if (_next < 0) _next = opening != null ? opening.ScreenIndex : 0; // começa pela de fábrica (D-434)
            if (button != null) button.onClick.AddListener(Play);
            Refresh();
        }

        void OnDisable()
        {
            if (button != null) button.onClick.RemoveListener(Play);
        }

        public void Play()
        {
            if (opening == null || opening.ScreenCount == 0) return;
            opening.ScreenIndex = _next;
            opening.Preview();
            _next = (_next + 1) % opening.ScreenCount;
            Refresh();
        }

        void Refresh()
        {
            if (button == null || opening == null) return;
            var text = button.GetComponentInChildren<TMP_Text>(true);
            if (text != null) text.text = string.Format(labelFormat, _next + 1, opening.ScreenCount);
        }
    }
}
