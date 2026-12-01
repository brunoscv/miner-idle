using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MinersIdle.UI
{
    /// <summary>
    /// Atalho do debug (M9m E1): o botão "Ícones: novos/antigos" do DBG → Câmera, para comparar os ícones das lascas do
    /// Apellon (<c>icon_crystal_2</c>, <c>icon_crystal_red_2</c>) com os de antes. O setup já trocou os ícones em toda a
    /// cena, nos prefabs e nos catálogos; aqui só se troca o sprite de cada imagem da cena, pares (antigo, novo), na hora
    /// do toque (fora do loop de mineração). Não vai para o save: abrir de novo volta aos novos.
    /// </summary>
    public sealed class IconSwapButton : MonoBehaviour
    {
        [Serializable]
        public struct Pair
        {
            public Sprite oldSprite;
            public Sprite newSprite;
        }

        [SerializeField] Button button;
        [SerializeField] TMP_Text label;
        [SerializeField] Pair[] pairs = Array.Empty<Pair>();
        [Tooltip("{0} = novos ou antigos.")]
        [SerializeField] string labelFormat = "Ícones: {0}";
        [SerializeField] string newName = "novos";
        [SerializeField] string oldName = "antigos";

        public bool ShowsNew { get; private set; } = true;

        void Awake() => Refresh();
        void OnEnable() { if (button != null) button.onClick.AddListener(Toggle); }
        void OnDisable() { if (button != null) button.onClick.RemoveListener(Toggle); }

        public void Toggle()
        {
            ShowsNew = !ShowsNew;
            foreach (var image in FindObjectsByType<Image>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                foreach (var pair in pairs)
                {
                    var from = ShowsNew ? pair.oldSprite : pair.newSprite;
                    var to = ShowsNew ? pair.newSprite : pair.oldSprite;
                    if (from == null || to == null || image.sprite != from) continue;
                    image.sprite = to;
                    break;
                }
            }
            Refresh();
        }

        void Refresh()
        {
            if (label != null) label.text = string.Format(labelFormat, ShowsNew ? newName : oldName);
        }
    }
}
