using MinersIdle.Presentation;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MinersIdle.UI
{
    /// <summary>
    /// Atalho do debug (M9m E4): o botão "Chão: novo/antigo" do DBG → Câmera, para comparar o chão e a parede do
    /// <c>ground_01_set</c> do Apellon, com o escurecimento por andar (D-382), com a faixa <c>ground_01a…e</c> e a rocha
    /// tingida de antes. Não vai para o save: abrir de novo volta ao novo.
    /// </summary>
    public sealed class GroundSetButton : MonoBehaviour
    {
        [SerializeField] DescentStage stage;
        [SerializeField] Button button;
        [SerializeField] TMP_Text label;
        [Tooltip("{0} = novo ou antigo.")]
        [SerializeField] string labelFormat = "Chão: {0}";
        [SerializeField] string newName = "novo";
        [SerializeField] string oldName = "antigo";

        void Awake() => Refresh();
        void OnEnable() { if (button != null) button.onClick.AddListener(Toggle); }
        void OnDisable() { if (button != null) button.onClick.RemoveListener(Toggle); }

        public void Toggle()
        {
            if (stage == null) return;
            stage.UseGroundSet = !stage.UseGroundSet;
            Refresh();
        }

        void Refresh()
        {
            if (label != null) label.text = string.Format(labelFormat, stage == null || stage.UseGroundSet ? newName : oldName);
        }
    }
}
