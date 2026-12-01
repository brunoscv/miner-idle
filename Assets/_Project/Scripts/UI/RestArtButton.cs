using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MinersIdle.UI
{
    /// <summary>
    /// Atalho do debug (M9m E5): o botão "Descanso: arte nova/antiga" do DBG → Dia, para comparar a noite do Apellon
    /// (<c>rest_screen</c>, D-383) com as letras ZZZ de antes no começo do descanso. Não vai para o save.
    /// </summary>
    public sealed class RestArtButton : MonoBehaviour
    {
        [SerializeField] RestShopScreen restShop;
        [SerializeField] Button button;
        [SerializeField] TMP_Text label;
        [Tooltip("{0} = arte nova ou antiga.")]
        [SerializeField] string labelFormat = "Descanso: {0}";
        [SerializeField] string newName = "arte nova";
        [SerializeField] string oldName = "antiga";

        void Awake() => Refresh();
        void OnEnable() { if (button != null) button.onClick.AddListener(Toggle); }
        void OnDisable() { if (button != null) button.onClick.RemoveListener(Toggle); }

        public void Toggle()
        {
            if (restShop == null) return;
            restShop.UseNightArt = !restShop.UseNightArt;
            Refresh();
        }

        void Refresh()
        {
            if (label != null)
                label.text = string.Format(labelFormat, restShop == null || restShop.UseNightArt ? newName : oldName);
        }
    }
}
