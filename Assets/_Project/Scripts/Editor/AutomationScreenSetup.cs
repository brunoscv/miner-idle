using MinersIdle.Core;
using MinersIdle.Game;
using MinersIdle.UI;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace MinersIdle.EditorTools
{
    /// <summary>
    /// M9q E2 (D-418, D-421, D-424; mockup <c>m9q-e0-jogo-boost.png</c>): as peças da automação na tela do jogo —
    /// <list type="bullet">
    /// <item>a linha "Compra automática: N melhorias" (<see cref="AutoBuyNotice"/>) logo acima da loja rápida;</item>
    /// <item>o "AUTO" da faixa da bomba e o "AUTO 5s" enquanto ela carrega (<see cref="BombSlider"/>);</item>
    /// <item>o Descanso do Boost com "compra sozinho" (a descrição do tema no <see cref="BuffCatalog"/>).</item>
    /// </list>
    /// Os AJUSTES e a lista dos marcos ficam no <see cref="SettingsSetup"/>. Idempotente.
    /// </summary>
    static class AutomationScreenSetup
    {
        const string TextsPath = "Assets/_Project/Data/FeedbackTexts.asset";
        const string NoticeName = "AutoBuyNotice";
        const float NoticeWidth = 168f, NoticeHeight = 14f;
        const float NoticeBottom = QuickShopSetup.RowBottom + QuickShopSetup.CardHeight + 6f; // logo acima dos cards
        const string AutoText = "AUTO";
        const string AutoSecondsFormat = "AUTO {0}s";
        const string OldRestDescription = "{0} de offline";
        const string RestDescription = "{0} de offline · compra sozinho";
        static readonly Color AmberText = new Color32(0xF2, 0xA9, 0x00, 0xFF);

        public static bool EnsureInScene()
        {
            bool changed = EnsureNotice();
            changed |= EnsureBombAuto();
            changed |= EnsureRestText();
            return changed;
        }

        static bool EnsureNotice()
        {
            var safeArea = GameObject.Find("SafeArea")?.transform;
            var texts = AssetDatabase.LoadAssetAtPath<FeedbackTexts>(TextsPath);
            var runner = Object.FindAnyObjectByType<MiningRunner>();
            if (safeArea == null || texts == null || runner == null || safeArea.Find(NoticeName) != null) return false;

            var root = new GameObject(NoticeName, typeof(RectTransform), typeof(AutoBuyNotice));
            root.transform.SetParent(safeArea, false);
            var anchor = safeArea.Find("QuickShop") ?? safeArea.Find("RareWindow");
            if (anchor != null) root.transform.SetSiblingIndex(anchor.GetSiblingIndex() + (anchor.name == "QuickShop" ? 1 : 0));
            var rootRect = (RectTransform)root.transform;
            rootRect.anchorMin = Vector2.zero;
            rootRect.anchorMax = Vector2.one;
            rootRect.offsetMin = rootRect.offsetMax = Vector2.zero;

            var panel = new GameObject("Panel", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
            panel.transform.SetParent(root.transform, false);
            var rect = (RectTransform)panel.transform;
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0f);
            rect.anchoredPosition = new Vector2(0f, NoticeBottom);
            rect.sizeDelta = new Vector2(NoticeWidth, NoticeHeight);
            var image = panel.GetComponent<Image>();
            image.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(UiSkinSetup.WoodFolder + "/panels/tooltip.png");
            image.type = Image.Type.Sliced;
            image.raycastTarget = false;
            var group = panel.GetComponent<CanvasGroup>();
            group.blocksRaycasts = false;
            group.interactable = false;

            var label = GrayboxSetup.CreateHudText(panel.transform, "Label", "", 33f / 4f, AmberText, Vector2.zero, Vector2.one);
            label.alignment = TextAlignmentOptions.Center;
            label.raycastTarget = false;
            var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(UiSkinSetup.GameFontPath);
            if (font != null)
            {
                label.font = font;
                label.fontSharedMaterial = font.material;
            }
            panel.SetActive(false);

            var notice = root.GetComponent<AutoBuyNotice>();
            GrayboxSetup.SetReferences(notice, ("runner", runner), ("texts", texts), ("group", group), ("label", label));
            Debug.Log("[Setup] \"Compra automática: N melhorias\" acima da loja rápida, por 2 s depois do COLETAR (M9q E2, D-418).");
            return true;
        }

        static bool EnsureBombAuto()
        {
            var slider = Object.FindAnyObjectByType<BombSlider>(FindObjectsInactive.Include);
            if (slider == null) return false;
            var so = new SerializedObject(slider);
            var auto = so.FindProperty("autoText");
            if (!string.IsNullOrEmpty(auto.stringValue)) return false;
            auto.stringValue = AutoText;
            so.FindProperty("autoSecondsFormat").stringValue = AutoSecondsFormat;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(slider);
            Debug.Log("[Setup] Faixa da bomba: \"AUTO\" com a bomba automática ligada (M9q E2, D-424).");
            return true;
        }

        /// <summary>O Descanso no Boost: "Agora: +1 h de offline · compra sozinho · 20 min" (D-421). Só troca o texto de antes.</summary>
        static bool EnsureRestText()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<BuffCatalog>(BuffColumnSetup.CatalogPath);
            if (catalog == null) return false;
            var so = new SerializedObject(catalog);
            var list = so.FindProperty("entries");
            bool changed = false;
            for (int i = 0; i < list.arraySize; i++)
            {
                var item = list.GetArrayElementAtIndex(i);
                if (item.FindPropertyRelative("source").intValue != (int)BonusSource.Ad
                    || item.FindPropertyRelative("tier").intValue != 10 * (int)AdTheme.Rest) continue;
                foreach (var field in new[] { "description", "gain", "cardText" })
                {
                    var property = item.FindPropertyRelative(field);
                    if (property.stringValue != OldRestDescription) continue;
                    property.stringValue = RestDescription;
                    changed = true;
                }
            }
            if (!changed) return false;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(catalog);
            AssetDatabase.SaveAssets();
            Debug.Log("[Setup] Boost: o Descanso diz \"compra sozinho\" (M9q E2, D-421).");
            return true;
        }
    }
}
