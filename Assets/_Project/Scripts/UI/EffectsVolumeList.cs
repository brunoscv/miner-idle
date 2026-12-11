using MinersIdle.Game;
using MinersIdle.Presentation;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace MinersIdle.UI
{
    /// <summary>
    /// A aba EFEITOS dos AJUSTES (D-440, temporária): uma linha por som do jogo, na ordem do <see cref="Sfx"/>, com o nome
    /// do catálogo e o volume de 5% em 5%. Mexer no deslizador toca o som no volume novo. O escolhido fica nos ajustes
    /// (<c>settings.json</c>); no fim da mistura vira o volume do catálogo e a aba sai.
    /// </summary>
    public sealed class EffectsVolumeList : MonoBehaviour
    {
        const int Steps = SettingsScreen.VolumeSteps;

        [SerializeField] GameSettings settings;
        [SerializeField] SoundBoard soundBoard;
        [SerializeField] FeedbackTexts texts;
        [Tooltip("Uma linha por som, na ordem do enum Sfx.")]
        [SerializeField] TMP_Text[] labels = new TMP_Text[0];
        [SerializeField] Slider[] sliders = new Slider[0];
        [SerializeField] TMP_Text[] values = new TMP_Text[0];
        [SerializeField] TMP_Text note;
        [SerializeField] Button resetButton;
        [SerializeField] TMP_Text resetLabel;
        [Tooltip("Segundos entre um toque do som e o próximo, ao arrastar.")]
        [SerializeField, Min(0f)] float previewGap = 0.15f;

        UnityAction<float>[] _actions = new UnityAction<float>[0];
        float _lastPreview = float.NegativeInfinity;

        void OnEnable()
        {
            if (texts != null)
            {
                if (note != null) note.text = texts.SettingsEffectsNote;
                if (resetLabel != null) resetLabel.text = texts.SettingsEffectsReset;
            }
            _actions = new UnityAction<float>[sliders.Length];
            for (int i = 0; i < sliders.Length; i++)
            {
                if (sliders[i] == null) continue;
                sliders[i].minValue = 0f;
                sliders[i].maxValue = Steps;
                sliders[i].wholeNumbers = true;
                int index = i;
                _actions[i] = step => OnSlider(index, step);
                sliders[i].onValueChanged.AddListener(_actions[i]);
            }
            if (resetButton != null) resetButton.onClick.AddListener(ResetAll);
            Refresh();
        }

        void OnDisable()
        {
            for (int i = 0; i < sliders.Length && i < _actions.Length; i++)
                if (sliders[i] != null && _actions[i] != null) sliders[i].onValueChanged.RemoveListener(_actions[i]);
            if (resetButton != null) resetButton.onClick.RemoveListener(ResetAll);
            if (settings != null) settings.Flush();
        }

        void OnSlider(int index, float step)
        {
            if (settings == null) return;
            settings.SetSfxVolume(index, step / Steps);
            RefreshRow(index);
            if (soundBoard != null && Time.unscaledTime - _lastPreview >= previewGap)
            {
                _lastPreview = Time.unscaledTime;
                soundBoard.Preview((Sfx)index);
            }
        }

        void ResetAll()
        {
            if (settings != null) settings.ClearSfxVolumes();
            Refresh();
        }

        void Refresh()
        {
            for (int i = 0; i < sliders.Length; i++) RefreshRow(i);
        }

        void RefreshRow(int i)
        {
            if (soundBoard == null || i >= SfxSynth.Count) return;
            var sfx = (Sfx)i;
            float volume = settings != null && settings.SfxVolume(i) >= 0f ? settings.SfxVolume(i) : soundBoard.CatalogVolume(sfx);
            if (i < labels.Length && labels[i] != null) labels[i].text = soundBoard.LabelOf(sfx) ?? sfx.ToString();
            if (i < sliders.Length && sliders[i] != null) sliders[i].SetValueWithoutNotify(Mathf.RoundToInt(volume * Steps));
            if (i < values.Length && values[i] != null && texts != null)
                values[i].text = string.Format(texts.SettingsVolumeFormat, Mathf.RoundToInt(volume * 100f));
        }
    }
}
