using System.IO;
using MinersIdle.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace MinersIdle.EditorTools
{
    /// <summary>
    /// M9m E5 (D-383): a noite do Apellon (<c>rest_screen</c>, 64×128) no começo do descanso, no lugar das letras ZZZ.
    /// Dentro do ZZZ da tela do descanso (a tela toda continua o botão que pula): a camada "Night", com a tela inteira em
    /// <c>#090A14</c> e o desenho em 4× (256×512 da referência 270×480). O desenho fica centrado pela parte desenhada (a
    /// lua e a casinha, linhas 3 a 92): numa tela de 480 o corte cai só nas linhas lisas de cima (3) e de baixo (35), e
    /// numa tela mais alta sobra <c>#090A14</c>. O fade fica no <see cref="RestShopScreen"/>. Também o botão "Descanso: arte
    /// nova/antiga" no DBG → Dia (<see cref="RestArtButton"/>). Idempotente.
    /// </summary>
    static class RestNightSetup
    {
        internal const string ArtPath = "Assets/_Project/Art/UI/rest_screen.png";
        const string NightName = "Night";
        const string ButtonName = "RestArt";
        const string ButtonLabel = "Descanso: arte nova";
        const int Scale = 4;
        /// <summary>Quanto o fundo passa da SafeArea, em px da referência (o entalhe e a barra de gestos cabem).</summary>
        const float OutsideSafeArea = 200f;
        static readonly Color Backdrop = new Color32(0x09, 0x0A, 0x14, 0xFF);

        /// <summary>O meio da parte desenhada, em linhas do desenho a partir de cima (a lua até o chão da casinha: 3 a 92).</summary>
        const float DrawnMiddleRow = 48f;

        public static bool EnsureInScene()
        {
            if (!File.Exists(ArtPath)) return false;
            var restShop = Object.FindAnyObjectByType<RestShopScreen>(FindObjectsInactive.Include);
            var zzz = restShop != null ? restShop.transform.Find("Screen/Zzz") : null;
            if (zzz == null) return false;
            return EnsureNight(restShop, zzz) | EnsureButton(restShop);
        }

        static bool EnsureNight(RestShopScreen restShop, Transform zzz)
        {
            if (zzz.Find(NightName) != null) return false;
            UiSkinSetup.ConfigureSprite(ArtPath, Vector4.zero);
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(ArtPath);
            if (sprite == null) return false;

            var night = new GameObject(NightName, typeof(RectTransform), typeof(CanvasGroup), typeof(Image));
            night.transform.SetParent(zzz, false);
            night.transform.SetAsFirstSibling(); // atrás das letras (que somem com ela)
            var nightRect = (RectTransform)night.transform;
            DebugPanelSetup.Stretch(nightRect, Vector2.zero, Vector2.one);
            // A tela do descanso fica na SafeArea: o fundo passa da borda dela para cobrir o entalhe e a barra de baixo.
            nightRect.offsetMin = -Vector2.one * OutsideSafeArea;
            nightRect.offsetMax = Vector2.one * OutsideSafeArea;
            var backdrop = night.GetComponent<Image>();
            backdrop.color = Backdrop;
            backdrop.raycastTarget = false; // o toque vai para o ZZZ, que pula
            var group = night.GetComponent<CanvasGroup>();
            group.alpha = 0f;
            group.blocksRaycasts = false;

            var art = new GameObject("Art", typeof(RectTransform), typeof(Image));
            art.transform.SetParent(night.transform, false);
            var rect = (RectTransform)art.transform;
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
            var size = new Vector2(sprite.rect.width * Scale, sprite.rect.height * Scale);
            rect.sizeDelta = size;
            // O meio da parte desenhada no meio da tela: o desenho desce o que o meio dela está acima do meio do quadro.
            rect.anchoredPosition = new Vector2(0f, -(sprite.rect.height * 0.5f - DrawnMiddleRow) * Scale);
            var image = art.GetComponent<Image>();
            image.sprite = sprite;
            image.raycastTarget = false;

            GrayboxSetup.SetReferences(restShop, ("night", group));
            Debug.Log("[Setup] Descanso: a noite do Apellon em 4× no lugar das letras ZZZ, com fade (M9m E5, D-383).");
            return true;
        }

        /// <summary>DBG → Dia → "Descanso: arte nova/antiga", antes do Fechar.</summary>
        static bool EnsureButton(RestShopScreen restShop)
        {
            var debugPanel = Object.FindAnyObjectByType<DebugPanel>(FindObjectsInactive.Include);
            var menu = debugPanel != null ? debugPanel.transform.Find(DebugPanelSetup.DayMenuName) : null;
            var grid = menu != null ? menu.Find("Content/Buttons") : null;
            if (grid == null || grid.Find(ButtonName) != null) return false;

            var button = DebugPanelSetup.CreateButton(grid, ButtonName, ButtonLabel);
            var close = grid.Find("Close");
            if (close != null) button.transform.SetSiblingIndex(close.GetSiblingIndex());
            var toggle = button.gameObject.AddComponent<RestArtButton>();
            GrayboxSetup.SetReferences(toggle, ("restShop", restShop), ("button", button),
                ("label", button.GetComponentInChildren<TMPro.TMP_Text>(true)));
            Debug.Log("[Setup] Botão \"Descanso: arte nova/antiga\" no DBG → Dia (M9m E5).");
            return true;
        }
    }
}
