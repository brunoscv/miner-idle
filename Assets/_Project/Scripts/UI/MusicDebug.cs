using MinersIdle.Presentation;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MinersIdle.UI
{
    /// <summary>
    /// DBG → Som (M10a E3): "Música: próxima" toca a próxima faixa (as dos biomas e a do descanso; depois da última, volta à
    /// do jogo de agora) e "Música: sim/não" liga e desliga. O nome da faixa aparece no alto do menu.
    /// </summary>
    public sealed class MusicDebug : MonoBehaviour
    {
        [SerializeField] MusicPlayer music;
        [SerializeField] Button nextButton;
        [SerializeField] Button toggleButton;
        [SerializeField] TMP_Text info;
        [SerializeField] string onLabel = "Música: sim";
        [SerializeField] string offLabel = "Música: não";
        [Tooltip("{0} = o nome do arquivo da faixa.")]
        [SerializeField] string infoFormat = "Música: {0}";
        [SerializeField] string noneName = "nenhuma";

        void OnEnable()
        {
            if (nextButton != null) nextButton.onClick.AddListener(Next);
            if (toggleButton != null) toggleButton.onClick.AddListener(Toggle);
            Refresh(false);
        }

        void OnDisable()
        {
            if (nextButton != null) nextButton.onClick.RemoveListener(Next);
            if (toggleButton != null) toggleButton.onClick.RemoveListener(Toggle);
        }

        public void Next()
        {
            if (music == null) return;
            music.DebugNext();
            Refresh(true);
        }

        public void Toggle()
        {
            if (music == null) return;
            music.MusicEnabled = !music.MusicEnabled;
            Refresh(true);
        }

        void Refresh(bool withInfo)
        {
            if (music == null) return;
            var label = toggleButton != null ? toggleButton.GetComponentInChildren<TMP_Text>(true) : null;
            if (label != null) label.text = music.MusicEnabled ? onLabel : offLabel;
            if (withInfo && info != null)
                info.text = string.Format(infoFormat, music.Current != null ? music.Current.name : noneName);
        }
    }
}
