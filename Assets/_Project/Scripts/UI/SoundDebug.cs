using MinersIdle.Presentation;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MinersIdle.UI
{
    /// <summary>
    /// DBG → Som (M10a E1, D-433): um botão por som do jogo, na ordem do <see cref="Sfx"/>. O primeiro toque num botão toca
    /// a opção de agora; tocar de novo no mesmo botão passa para a próxima opção e toca. O texto do alto diz o som e a
    /// opção ("Golpe: todos 1/6"), para o Bruno anotar a escolhida. "Tocar de novo" repete o último. A troca vale só neste
    /// Play (não fica salva): a escolha final entra no catálogo pelo setup. Está dentro do painel de debug: no release
    /// some junto com ele.
    /// </summary>
    public sealed class SoundDebug : MonoBehaviour
    {
        [SerializeField] SoundBoard soundBoard;
        [Tooltip("Um botão por som, na ordem do enum Sfx.")]
        [SerializeField] Button[] buttons = new Button[0];
        [SerializeField] Button replayButton;
        [SerializeField] TMP_Text info;
        [Tooltip("{0} = o som; {1} = a opção; {2} = o número da opção; {3} = quantas.")]
        [SerializeField] string infoFormat = "{0}: {1}  ({2}/{3})";
        [Tooltip("{0} = o som; {1} = o número da opção; {2} = quantas.")]
        [SerializeField] string buttonFormat = "{0} {1}/{2}";
        [Tooltip("Quando o som não tem arquivo no catálogo.")]
        [SerializeField] string beepName = "bipe";
        [SerializeField] string hintText = "Toque num som para ouvir; toque de novo para a próxima opção.";

        readonly System.Collections.Generic.List<UnityEngine.Events.UnityAction> _actions =
            new System.Collections.Generic.List<UnityEngine.Events.UnityAction>();
        int _last = -1;

        void OnEnable()
        {
            _actions.Clear();
            for (int i = 0; i < buttons.Length; i++)
            {
                int index = i;
                UnityEngine.Events.UnityAction action = () => Touch(index);
                _actions.Add(action);
                if (buttons[i] != null) buttons[i].onClick.AddListener(action);
            }
            if (replayButton != null) replayButton.onClick.AddListener(Replay);
            RefreshAll();
            if (info != null && _last < 0) info.text = hintText;
        }

        void OnDisable()
        {
            for (int i = 0; i < buttons.Length && i < _actions.Count; i++)
                if (buttons[i] != null) buttons[i].onClick.RemoveListener(_actions[i]);
            _actions.Clear();
            if (replayButton != null) replayButton.onClick.RemoveListener(Replay);
        }

        /// <summary>O toque no botão do som <paramref name="index"/>: toca; se já era o último, passa de opção antes.</summary>
        public void Touch(int index)
        {
            if (soundBoard == null || index < 0 || index >= SfxSynth.Count) return;
            var sfx = (Sfx)index;
            if (_last == index) soundBoard.NextOption(sfx);
            _last = index;
            soundBoard.Preview(sfx);
            Refresh(index);
        }

        public void Replay()
        {
            if (soundBoard == null || _last < 0) return;
            soundBoard.Preview((Sfx)_last);
        }

        void RefreshAll()
        {
            for (int i = 0; i < buttons.Length; i++) Refresh(i, false);
            if (_last >= 0) Refresh(_last);
        }

        void Refresh(int index, bool withInfo = true)
        {
            if (soundBoard == null || index < 0 || index >= SfxSynth.Count) return;
            var sfx = (Sfx)index;
            string label = soundBoard.LabelOf(sfx) ?? sfx.ToString();
            int count = soundBoard.OptionCount(sfx);
            int number = count > 0 ? soundBoard.OptionIndex(sfx) + 1 : 0;

            if (index < buttons.Length && buttons[index] != null)
            {
                var text = buttons[index].GetComponentInChildren<TMP_Text>(true);
                if (text != null) text.text = string.Format(buttonFormat, label, number, count);
            }
            if (withInfo && info != null)
                info.text = string.Format(infoFormat, label, soundBoard.OptionName(sfx) ?? beepName, number, count);
        }
    }
}
