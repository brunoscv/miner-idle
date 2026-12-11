using System.Text;
using MinersIdle.Core;
using MinersIdle.Game;
using MinersIdle.Presentation;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MinersIdle.UI
{
    /// <summary>
    /// A tela AJUSTES (M9, E4, D-198; mockup aprovado pelo Bruno em 2026-11-10): volume dos efeitos, tremor da tela e
    /// vibração, que só trocam os valores do <see cref="GameSettings"/> (quem obedece é o <c>SettingsEffects</c>); os
    /// Créditos (a lista do <c>CREDITS.md</c>, em dados); e o Apagar save, em dois passos: o botão abre a confirmação e só
    /// o APAGAR dela chama o <see cref="MiningRunner.ResetProgress"/>. Os ajustes ficam (arquivo à parte, D-200).
    ///
    /// Abre pelo botão AJUSTES do HUD (que deixou de ser "Em breve", D-67). Como a loja, escurece e bloqueia o mapa sem
    /// pausar a mineração. Fechar grava os ajustes (o volume só é gravado aqui, não a cada passo do deslizador). Textos em
    /// dados.
    /// </summary>
    public sealed class SettingsScreen : MonoBehaviour, IBackHandler
    {
        /// <summary>Passos do deslizador: de 5% em 5%.</summary>
        public const int VolumeSteps = 20;

        [SerializeField] MiningRunner runner;
        [SerializeField] GameSettings settings;
        [SerializeField] FeedbackTexts texts;
        [Tooltip("Opcional: toca um golpe ao mexer no volume, para ouvir como ficou.")]
        [SerializeField] SoundBoard soundBoard;
        [Tooltip("O botão AJUSTES do HUD.")]
        [SerializeField] Button openButton;

        [Header("AJUSTES")]
        [SerializeField] GameObject screen;
        [SerializeField] TMP_Text title;
        [SerializeField] Button closeButton;
        [SerializeField] TMP_Text volumeLabel;
        [SerializeField] Slider volumeSlider;
        [SerializeField] TMP_Text volumeValue;
        [Tooltip("M10a E3 (D-428): a linha \"Música\" (opcional).")]
        [SerializeField] TMP_Text musicLabel;
        [SerializeField] Slider musicSlider;
        [SerializeField] TMP_Text musicValue;
        [SerializeField] TMP_Text shakeLabel;
        [SerializeField] Button shakeButton;
        [SerializeField] TMP_Text vibrationLabel;
        [SerializeField] Button vibrationButton;
        [Header("Avanço automático (M9c E3, P6)")]
        [SerializeField] TMP_Text autoAdvanceLabel;
        [SerializeField] Button autoAdvanceButton;
        [Tooltip("No lugar do botão até o marco: \"Andar 5\".")]
        [SerializeField] TMP_Text autoAdvanceLocked;
        [Tooltip("M9i E5 (#18): a linha \"Bomba\", com o botão que troca DESLIZAR e TOCAR.")]
        [SerializeField] TMP_Text bombLabel;
        [SerializeField] Button bombButton;
        [SerializeField] TMP_Text bombValue;
        [Tooltip("M9i #23 (D-344): a linha \"Tela sempre acesa\", com o interruptor (fábrica: ligado).")]
        [SerializeField] TMP_Text keepScreenLabel;
        [SerializeField] Button keepScreenButton;
        [Header("Automação (M9q, D-420)")]
        [Tooltip("\"Bomba automática\": o interruptor; antes do marco (25), \"Andar 25\" no lugar dele.")]
        [SerializeField] TMP_Text autoBombLabel;
        [SerializeField] Button autoBombButton;
        [SerializeField] TMP_Text autoBombLocked;
        [Tooltip("\"Compra automática\" (o anão): o botão de 3 opções; antes do marco (30), \"Andar 30\".")]
        [SerializeField] TMP_Text autoBuyLabel;
        [SerializeField] Button autoBuyButton;
        [SerializeField] TMP_Text autoBuyValue;
        [SerializeField] TMP_Text autoBuyLocked;
        [Tooltip("\"Compra do estagiário\": o botão de 3 opções; antes do marco (40), \"Andar 40\".")]
        [SerializeField] TMP_Text internAutoBuyLabel;
        [SerializeField] Button internAutoBuyButton;
        [SerializeField] TMP_Text internAutoBuyValue;
        [SerializeField] TMP_Text internAutoBuyLocked;
        [SerializeField] Color labelColor = new Color32(0xF5, 0xF7, 0xF8, 0xFF);
        [SerializeField] Color lockedLabelColor = new Color32(0xBE, 0xB4, 0xAA, 0xFF);
        [Space]
        [SerializeField] Sprite toggleOn;
        [SerializeField] Sprite toggleOff;
        [SerializeField] Button creditsButton;
        [SerializeField] TMP_Text creditsLabel;
        [SerializeField] Button deleteButton;
        [SerializeField] TMP_Text deleteLabel;

        [Header("Confirmação do Apagar save")]
        [SerializeField] GameObject confirm;
        [SerializeField] TMP_Text confirmTitle;
        [SerializeField] TMP_Text confirmBody;
        [SerializeField] TMP_Text confirmWarning;
        [SerializeField] Button cancelButton;
        [SerializeField] TMP_Text cancelLabel;
        [SerializeField] Button confirmButton;
        [SerializeField] TMP_Text confirmLabel;

        [Header("Créditos")]
        [SerializeField] GameObject credits;
        [SerializeField] TMP_Text creditsTitle;
        [SerializeField] Button creditsCloseButton;
        [SerializeField] TMP_Text creditsList;
        [SerializeField] Button backButton;
        [SerializeField] TMP_Text backLabel;
        [Tooltip("A cor dos títulos dos grupos nos Créditos (os itens ficam na cor do texto).")]
        [SerializeField] Color creditsHeaderColor = new Color32(0xF2, 0xA9, 0x00, 0xFF);
        [Tooltip("O recuo dos itens dos Créditos em relação aos títulos, em pixels da tela de referência.")]
        [SerializeField, Min(0f)] float creditsIndent = 6f;

        public bool IsOpen => screen.activeSelf;
        public bool IsConfirmOpen => confirm.activeSelf;
        public bool IsCreditsOpen => credits.activeSelf;
        public string VolumeText => volumeValue.text;
        public bool ShowsShakeOn => ((Image)shakeButton.targetGraphic).sprite == toggleOn;
        public bool ShowsVibrationOn => ((Image)vibrationButton.targetGraphic).sprite == toggleOn;
        public bool ShowsAutoAdvanceOn => ((Image)autoAdvanceButton.targetGraphic).sprite == toggleOn;
        /// <summary>A linha do avanço automático travada, com "Andar 5" no lugar do botão.</summary>
        public bool IsAutoAdvanceLocked => autoAdvanceLocked.gameObject.activeSelf;
        public string AutoAdvanceLockedText => autoAdvanceLocked.text;
        public string CreditsText => creditsList.text;
        public string BombText => bombValue != null ? bombValue.text : "";
        public bool ShowsAutoBombOn => autoBombButton != null && ((Image)autoBombButton.targetGraphic).sprite == toggleOn;
        public string AutoBuyText => autoBuyValue != null ? autoBuyValue.text : "";
        public string InternAutoBuyText => internAutoBuyValue != null ? internAutoBuyValue.text : "";
        public bool ShowsKeepScreenOn => keepScreenButton != null && ((Image)keepScreenButton.targetGraphic).sprite == toggleOn;

        void Awake()
        {
            title.text = texts.SettingsTitle;
            volumeLabel.text = texts.SettingsVolumeLabel;
            shakeLabel.text = texts.SettingsShakeLabel;
            vibrationLabel.text = texts.SettingsVibrationLabel;
            if (autoAdvanceLabel != null) autoAdvanceLabel.text = texts.SettingsAutoAdvanceLabel;
            if (bombLabel != null) bombLabel.text = texts.SettingsBombLabel;
            if (keepScreenLabel != null) keepScreenLabel.text = texts.SettingsKeepScreenLabel;
            if (autoBombLabel != null) autoBombLabel.text = texts.SettingsAutoBombLabel;
            if (autoBuyLabel != null) autoBuyLabel.text = texts.SettingsAutoBuyLabel;
            if (internAutoBuyLabel != null) internAutoBuyLabel.text = texts.SettingsInternAutoBuyLabel;
            creditsLabel.text = texts.SettingsCredits;
            deleteLabel.text = texts.SettingsDeleteSave;
            confirmTitle.text = texts.DeleteTitle;
            confirmBody.text = texts.DeleteBody;
            confirmWarning.text = texts.DeleteWarning;
            cancelLabel.text = texts.DeleteCancel;
            confirmLabel.text = texts.DeleteConfirm;
            creditsTitle.text = texts.CreditsTitle;
            backLabel.text = texts.CreditsBack;
            creditsList.text = CreditsMarkup();

            volumeSlider.minValue = 0f;
            volumeSlider.maxValue = VolumeSteps;
            volumeSlider.wholeNumbers = true;
            if (musicLabel != null) musicLabel.text = texts.SettingsMusicLabel;
            if (musicSlider != null)
            {
                musicSlider.minValue = 0f;
                musicSlider.maxValue = VolumeSteps;
                musicSlider.wholeNumbers = true;
            }
            screen.SetActive(false);
            confirm.SetActive(false);
            credits.SetActive(false);
        }

        void OnEnable()
        {
            openButton.onClick.AddListener(Open);
            closeButton.onClick.AddListener(Close);
            volumeSlider.onValueChanged.AddListener(OnVolumeSlider);
            if (musicSlider != null) musicSlider.onValueChanged.AddListener(OnMusicSlider);
            shakeButton.onClick.AddListener(ToggleShake);
            vibrationButton.onClick.AddListener(ToggleVibration);
            if (autoAdvanceButton != null) autoAdvanceButton.onClick.AddListener(ToggleAutoAdvance);
            if (bombButton != null) bombButton.onClick.AddListener(ToggleBombTap);
            if (keepScreenButton != null) keepScreenButton.onClick.AddListener(ToggleKeepScreenOn);
            if (autoBombButton != null) autoBombButton.onClick.AddListener(ToggleAutoBomb);
            if (autoBuyButton != null) autoBuyButton.onClick.AddListener(CycleAutoBuy);
            if (internAutoBuyButton != null) internAutoBuyButton.onClick.AddListener(CycleInternAutoBuy);
            creditsButton.onClick.AddListener(OpenCredits);
            deleteButton.onClick.AddListener(AskDelete);
            cancelButton.onClick.AddListener(CancelDelete);
            confirmButton.onClick.AddListener(ConfirmDelete);
            creditsCloseButton.onClick.AddListener(Close);
            backButton.onClick.AddListener(CloseCredits);
            settings.Changed += Refresh;
            Refresh();
        }

        void OnDisable()
        {
            openButton.onClick.RemoveListener(Open);
            closeButton.onClick.RemoveListener(Close);
            volumeSlider.onValueChanged.RemoveListener(OnVolumeSlider);
            if (musicSlider != null) musicSlider.onValueChanged.RemoveListener(OnMusicSlider);
            shakeButton.onClick.RemoveListener(ToggleShake);
            vibrationButton.onClick.RemoveListener(ToggleVibration);
            if (autoAdvanceButton != null) autoAdvanceButton.onClick.RemoveListener(ToggleAutoAdvance);
            if (bombButton != null) bombButton.onClick.RemoveListener(ToggleBombTap);
            if (keepScreenButton != null) keepScreenButton.onClick.RemoveListener(ToggleKeepScreenOn);
            if (autoBombButton != null) autoBombButton.onClick.RemoveListener(ToggleAutoBomb);
            if (autoBuyButton != null) autoBuyButton.onClick.RemoveListener(CycleAutoBuy);
            if (internAutoBuyButton != null) internAutoBuyButton.onClick.RemoveListener(CycleInternAutoBuy);
            creditsButton.onClick.RemoveListener(OpenCredits);
            deleteButton.onClick.RemoveListener(AskDelete);
            cancelButton.onClick.RemoveListener(CancelDelete);
            confirmButton.onClick.RemoveListener(ConfirmDelete);
            creditsCloseButton.onClick.RemoveListener(Close);
            backButton.onClick.RemoveListener(CloseCredits);
            settings.Changed -= Refresh;
        }

        public void Open()
        {
            Refresh();
            confirm.SetActive(false);
            credits.SetActive(false);
            screen.SetActive(true);
        }

        /// <summary>Fecha tudo (o X) e grava os ajustes.</summary>
        public void Close()
        {
            screen.SetActive(false);
            confirm.SetActive(false);
            credits.SetActive(false);
            settings.Flush();
        }

        /// <summary>O deslizador em passos de 5% (0 a <see cref="VolumeSteps"/>).</summary>
        public void SetVolumeStep(int step) => volumeSlider.value = Mathf.Clamp(step, 0, VolumeSteps);

        public void ToggleShake() => settings.ScreenShake = !settings.ScreenShake;
        public void ToggleVibration() => settings.Vibration = !settings.Vibration;
        public void ToggleAutoAdvance() => settings.AutoAdvance = !settings.AutoAdvance;

        /// <summary>M9i E5 (#18): DESLIZAR ⇄ TOCAR.</summary>
        public void ToggleBombTap() => settings.BombTap = !settings.BombTap;

        /// <summary>M9i #23 (D-344): a tela sempre acesa, liga e desliga.</summary>
        public void ToggleKeepScreenOn() => settings.KeepScreenOn = !settings.KeepScreenOn;

        /// <summary>M9q (D-424): a bomba automática, liga e desliga.</summary>
        public void ToggleAutoBomb() => settings.AutoBomb = !settings.AutoBomb;

        /// <summary>M9q (D-420): SEMPRE → SÓ OFFLINE → NUNCA → SEMPRE.</summary>
        public void CycleAutoBuy() => settings.AutoBuy = GameSettings.NextMode(settings.AutoBuy);
        public void CycleInternAutoBuy() => settings.InternAutoBuy = GameSettings.NextMode(settings.InternAutoBuy);

        public void OpenCredits()
        {
            screen.SetActive(false);
            credits.SetActive(true);
        }

        /// <summary>VOLTAR dos Créditos: de volta aos AJUSTES.</summary>
        public void CloseCredits()
        {
            credits.SetActive(false);
            screen.SetActive(true);
        }

        /// <summary>APAGAR SAVE: o primeiro passo só pergunta.</summary>
        public void AskDelete() => confirm.SetActive(true);

        public void CancelDelete() => confirm.SetActive(false);

        /// <summary>M9i E5: o Voltar do Android (a confirmação cancela, os Créditos voltam aos AJUSTES, os AJUSTES fecham).</summary>
        public bool HandleBack()
        {
            if (IsConfirmOpen) { CancelDelete(); return true; }
            if (IsCreditsOpen) { CloseCredits(); return true; }
            if (!IsOpen) return false;
            Close();
            return true;
        }

        /// <summary>APAGAR da confirmação: o progresso volta ao nível 1, os ajustes ficam, e a tela fecha no jogo novo.</summary>
        public void ConfirmDelete()
        {
            runner.ResetProgress();
            Close();
        }

        void OnVolumeSlider(float step)
        {
            float volume = step / VolumeSteps;
            bool changed = !Mathf.Approximately(volume, settings.EffectsVolume);
            settings.EffectsVolume = volume;
            if (changed && soundBoard != null && screen.activeInHierarchy) soundBoard.Play(Sfx.Hit);
        }

        void OnMusicSlider(float step) => settings.MusicVolume = step / VolumeSteps;

        /// <summary>M10a E3: o deslizador da música em passos de 5% (para os testes).</summary>
        public void SetMusicStep(int step)
        {
            if (musicSlider != null) musicSlider.value = Mathf.Clamp(step, 0, VolumeSteps);
        }

        public string MusicText => musicValue != null ? musicValue.text : "";

        /// <summary>Os controles mostram os ajustes de agora (também quando mudam por fora, como no DBG).</summary>
        void Refresh()
        {
            int step = Mathf.RoundToInt(settings.EffectsVolume * VolumeSteps);
            volumeSlider.SetValueWithoutNotify(step);
            volumeValue.text = string.Format(texts.SettingsVolumeFormat, Mathf.RoundToInt(settings.EffectsVolume * 100f));
            if (musicSlider != null)
            {
                musicSlider.SetValueWithoutNotify(Mathf.RoundToInt(settings.MusicVolume * VolumeSteps));
                musicValue.text = string.Format(texts.SettingsVolumeFormat, Mathf.RoundToInt(settings.MusicVolume * 100f));
            }
            ((Image)shakeButton.targetGraphic).sprite = settings.ScreenShake ? toggleOn : toggleOff;
            ((Image)vibrationButton.targetGraphic).sprite = settings.Vibration ? toggleOn : toggleOff;
            RefreshAutoAdvance();
            if (bombValue != null) bombValue.text = settings.BombTap ? texts.SettingsBombTap : texts.SettingsBombSwipe;
            if (keepScreenButton != null)
                ((Image)keepScreenButton.targetGraphic).sprite = settings.KeepScreenOn ? toggleOn : toggleOff;
            RefreshAutomation();
        }

        /// <summary>
        /// M9q (D-420): as 3 linhas da automação. Antes do marco, a linha apagada com "Andar n" no lugar do botão, como o
        /// avanço automático; num balanço sem o marco (antes do v8.4), a linha some.
        /// </summary>
        void RefreshAutomation()
        {
            if (autoBombButton != null) ((Image)autoBombButton.targetGraphic).sprite = settings.AutoBomb ? toggleOn : toggleOff;
            if (autoBuyValue != null) autoBuyValue.text = texts.AutoBuyModeName(settings.AutoBuy);
            if (internAutoBuyValue != null) internAutoBuyValue.text = texts.AutoBuyModeName(settings.InternAutoBuy);
            var simulation = runner != null ? runner.Simulation : null;
            if (simulation == null) return;
            var marks = simulation.Permanents.Rules.Milestones;
            int deepest = simulation.DeepestFloor;
            RefreshLockedRow(autoBombButton, autoBombLocked, autoBombLabel, marks.AutoBombFloor, deepest);
            RefreshLockedRow(autoBuyButton, autoBuyLocked, autoBuyLabel, marks.AutoBuyFloor, deepest);
            RefreshLockedRow(internAutoBuyButton, internAutoBuyLocked, internAutoBuyLabel, marks.InternAutoBuyFloor, deepest);
        }

        void RefreshLockedRow(Button button, TMP_Text locked, TMP_Text label, int floor, int deepest)
        {
            if (button == null || locked == null) return;
            var row = button.transform.parent.gameObject;
            if (row.activeSelf != floor > 0) row.SetActive(floor > 0);
            bool unlocked = FloorMilestones.Reached(floor, deepest);
            button.gameObject.SetActive(unlocked);
            locked.gameObject.SetActive(!unlocked);
            locked.text = string.Format(texts.SettingsAutoAdvanceLockedFormat, floor);
            if (label != null) label.color = unlocked ? labelColor : lockedLabelColor;
        }

        /// <summary>
        /// O avanço automático (P6): o botão depois do marco (andar 5, para sempre); antes, a linha apagada com "Andar 5" no
        /// lugar dele. Num balanço sem avanço automático, a linha some.
        /// </summary>
        void RefreshAutoAdvance()
        {
            if (autoAdvanceButton == null) return;
            ((Image)autoAdvanceButton.targetGraphic).sprite = settings.AutoAdvance ? toggleOn : toggleOff;
            var simulation = runner != null ? runner.Simulation : null;
            if (simulation == null) return;
            int floor = simulation.Rules.AutoAdvanceFloor;
            var row = autoAdvanceButton.transform.parent.gameObject;
            if (row.activeSelf != floor > 0) row.SetActive(floor > 0);
            bool unlocked = simulation.IsAutoAdvanceUnlocked;
            autoAdvanceButton.gameObject.SetActive(unlocked);
            autoAdvanceLocked.gameObject.SetActive(!unlocked);
            autoAdvanceLocked.text = string.Format(texts.SettingsAutoAdvanceLockedFormat, floor);
            autoAdvanceLabel.color = unlocked ? labelColor : lockedLabelColor;
        }

        /// <summary>A lista dos Créditos num texto só: os títulos em âmbar, os itens recuados.</summary>
        string CreditsMarkup()
        {
            var markup = new StringBuilder();
            string header = ColorUtility.ToHtmlStringRGB(creditsHeaderColor);
            string indent = creditsIndent.ToString(System.Globalization.CultureInfo.InvariantCulture);
            foreach (var line in texts.Credits)
            {
                if (markup.Length > 0) markup.Append('\n');
                if (line.Header) markup.Append("<color=#").Append(header).Append('>').Append(line.Text).Append("</color>");
                else markup.Append("<indent=").Append(indent).Append('>').Append(line.Text).Append("</indent>");
            }
            return markup.ToString();
        }
    }
}
