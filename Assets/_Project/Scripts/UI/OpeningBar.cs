using MinersIdle.Game;
using TMPro;
using UnityEngine;

namespace MinersIdle.UI
{
    /// <summary>
    /// A barra de carregamento da tela de início (M10b E2, D-436…D-438), embaixo, sobre a arte: o passo de agora em cima
    /// ("Abrindo a mina…"), a barra de madeira, uma dica sorteada a cada abertura e a versão no canto. Só desenha: quem diz
    /// até onde o jogo carregou é o <see cref="OpeningScreens"/>. Os textos estão nos <see cref="OpeningTexts"/>.
    /// </summary>
    public sealed class OpeningBar : MonoBehaviour
    {
        [SerializeField] OpeningScreens opening;
        [SerializeField] OpeningTexts texts;
        [Tooltip("O preenchimento: a âncora da direita vai de 0 a 1.")]
        [SerializeField] RectTransform fill;
        [SerializeField] TMP_Text step;
        [SerializeField] TMP_Text tip;
        [SerializeField] TMP_Text version;

        int _shownStep = -1;
        float _shownProgress = -1f;

        void OnEnable()
        {
            _shownStep = -1;
            _shownProgress = -1f;
            if (texts == null) return;
            if (tip != null)
                tip.text = texts.Tips.Count > 0 ? texts.Tips[Random.Range(0, texts.Tips.Count)] : "";
            if (version != null) version.text = string.Format(texts.VersionFormat, Application.version);
            Refresh();
        }

        void Update() => Refresh();

        void Refresh()
        {
            if (opening == null) return;
            float progress = opening.Progress;
            if (fill != null && !Mathf.Approximately(progress, _shownProgress))
            {
                _shownProgress = progress;
                fill.anchorMax = new Vector2(progress, fill.anchorMax.y);
            }
            int current = opening.Step;
            if (current != _shownStep && step != null && texts != null)
            {
                _shownStep = current;
                step.text = texts.Step(current);
            }
        }
    }
}
