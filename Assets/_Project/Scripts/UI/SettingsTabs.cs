using MinersIdle.Game;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MinersIdle.UI
{
    /// <summary>
    /// As abas dos AJUSTES (pedido do Bruno em 2026-12-11, D-440): GERAL, com tudo o que a tela tinha, e EFEITOS, com o
    /// volume de cada som. A tela abre sempre na GERAL. Está no painel da janela: abrir os AJUSTES liga o painel.
    /// </summary>
    public sealed class SettingsTabs : MonoBehaviour
    {
        [SerializeField] FeedbackTexts texts;
        [SerializeField] Button generalTab;
        [SerializeField] TMP_Text generalLabel;
        [SerializeField] Button effectsTab;
        [SerializeField] TMP_Text effectsLabel;
        [Tooltip("O que aparece na GERAL (as linhas e os botões de baixo).")]
        [SerializeField] GameObject[] generalParts = new GameObject[0];
        [SerializeField] GameObject effectsPart;
        [SerializeField] Sprite activeSprite;
        [SerializeField] Sprite inactiveSprite;
        [SerializeField] Color activeTextColor = Color.white;
        [SerializeField] Color inactiveTextColor = Color.gray;

        public bool ShowsEffects => effectsPart != null && effectsPart.activeSelf;

        void Awake()
        {
            if (texts == null) return;
            if (generalLabel != null) generalLabel.text = texts.SettingsTabGeneral;
            if (effectsLabel != null) effectsLabel.text = texts.SettingsTabEffects;
        }

        void OnEnable()
        {
            if (generalTab != null) generalTab.onClick.AddListener(ShowGeneral);
            if (effectsTab != null) effectsTab.onClick.AddListener(ShowEffects);
            ShowGeneral();
        }

        void OnDisable()
        {
            if (generalTab != null) generalTab.onClick.RemoveListener(ShowGeneral);
            if (effectsTab != null) effectsTab.onClick.RemoveListener(ShowEffects);
        }

        public void ShowGeneral() => Show(false);
        public void ShowEffects() => Show(true);

        void Show(bool effects)
        {
            foreach (var part in generalParts)
                if (part != null && part.activeSelf == effects) part.SetActive(!effects);
            if (effectsPart != null && effectsPart.activeSelf != effects) effectsPart.SetActive(effects);
            Paint(generalTab, generalLabel, !effects);
            Paint(effectsTab, effectsLabel, effects);
        }

        void Paint(Button tab, TMP_Text label, bool active)
        {
            var sprite = active ? activeSprite : inactiveSprite;
            if (tab != null && sprite != null) tab.image.sprite = sprite;
            if (label != null) label.color = active ? activeTextColor : inactiveTextColor;
        }
    }
}
