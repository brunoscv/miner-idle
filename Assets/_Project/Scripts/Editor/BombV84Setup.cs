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
    /// Parte do <see cref="ProjectSetup"/> para o M9n E2 (a bomba do GDD v8.4 na tela), com a cena Game aberta:
    /// <list type="bullet">
    /// <item>o aviso "Bomba liberada! Deslize »" nas duas faixas da bomba, no lugar do "ARRASTE" (D-397);</item>
    /// <item>na loja do descanso, a Bomba e o Bombardeador trancados antes do andar 5, a compra da Dinamite antes do 50 e a
    /// linha "−1% por andar" embaixo da força (D-398);</item>
    /// <item>DBG → Bomba: a força de agora com o alvo (1 cristal ou a tela) e o botão Liberar (andar 5).</item>
    /// </list>
    /// Os tracinhos do 5 e do 50 na barra do andar vêm do código (<c>FloorBar</c>). Só cria e preenche o que falta.
    /// </summary>
    static class BombV84Setup
    {
        const string ShopCatalogPath = "Assets/_Project/Data/ShopCatalog.asset";

        // O aviso na faixa. O "»" no lugar da seta: as fontes de pixel não têm "→".
        const string HintName = "UnlockedHint";
        const string HintSwipe = "Bomba liberada! Deslize »";
        const string HintTap = "Bomba liberada! Toque »";
        const float HintWidth = 124f, HintShiftX = 6f;
        static readonly Color HintColor = new Color32(0xF2, 0xA9, 0x00, 0xFF); // o âmbar do "ARRASTE"

        // A loja (D-397, D-398).
        const string LockedFloor = "Libera no andar {0}";
        const string LockedNext = "{1}: libera no andar {0}";
        const string PerFloor = "−{0} por andar";

        // DBG → Bomba.
        const string UnlockName = "BombUnlock", UnlockLabel = "Liberar (andar 5)";
        const string OldNextFormat = "Bomba: {0} {1}";
        const string NextFormat = "{0} {1}\n{2}";
        /// <summary>3 fileiras de botões: Encher, Lançar, Próxima, Automática, Estilo, Liberar e Fechar.</summary>
        const float BombMenuHeight = 67f;

        public static bool EnsureInScene()
        {
            bool changed = EnsureShopTexts();
            var safeArea = GameObject.Find("SafeArea")?.transform;
            if (safeArea == null) return changed;
            var slider = safeArea.Find(BombSetup.RootName);
            if (slider != null)
                foreach (var style in slider.GetComponentsInChildren<BombSlider>(true))
                    changed |= EnsureHint(style);
            changed |= EnsureDebug();
            return changed;
        }

        static bool EnsureHint(BombSlider slider)
        {
            var serialized = new SerializedObject(slider);
            var hintProperty = serialized.FindProperty("unlockedHint");
            if (hintProperty.objectReferenceValue != null) return false;
            var ready = serialized.FindProperty("readyText").objectReferenceValue as TMP_Text;
            if (ready == null) return false;

            var hint = GrayboxSetup.CreateHudText(ready.transform.parent, HintName, HintSwipe, ready.fontSize, HintColor,
                                                  new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
            hint.font = ready.font;
            var rect = hint.rectTransform;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = ready.rectTransform.anchoredPosition + new Vector2(HintShiftX, 0f);
            rect.sizeDelta = new Vector2(HintWidth, ready.rectTransform.sizeDelta.y);
            hint.transform.SetSiblingIndex(ready.transform.GetSiblingIndex() + 1);
            hint.gameObject.SetActive(false);

            hintProperty.objectReferenceValue = hint;
            serialized.FindProperty("unlockedSwipeText").stringValue = HintSwipe;
            serialized.FindProperty("unlockedTapText").stringValue = HintTap;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            Debug.Log($"[Setup] Bomba: o aviso \"Bomba liberada!\" na faixa {slider.name} (M9n E2, D-397).");
            return true;
        }

        static bool EnsureShopTexts()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<ShopCatalog>(ShopCatalogPath);
            if (catalog == null) return false;
            var so = new SerializedObject(catalog);
            var entries = so.FindProperty("permanentEntries");
            bool changed = false;
            for (int i = 0; i < entries.arraySize; i++)
            {
                var entry = entries.GetArrayElementAtIndex(i);
                var id = (PermanentId)entry.FindPropertyRelative("permanent").enumValueIndex;
                if (id == PermanentId.Bomb)
                {
                    changed |= SetIfEmpty(entry.FindPropertyRelative("lockedFormat"), LockedFloor);
                    changed |= SetIfEmpty(entry.FindPropertyRelative("lockedNextFormat"), LockedNext);
                    changed |= SetIfEmpty(entry.FindPropertyRelative("perFloorFormat"), PerFloor);
                }
                else if (id == PermanentId.Bomber)
                {
                    changed |= SetIfEmpty(entry.FindPropertyRelative("lockedFormat"), LockedFloor);
                }
            }
            if (!changed) return false;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(catalog);
            AssetDatabase.SaveAssets();
            Debug.Log("[Setup] Loja: Bomba e Bombardeador trancados até o andar 5, a Dinamite até o 50, e \"−1% por andar\" " +
                      "(M9n E2, D-397, D-398).");
            return true;
        }

        static bool SetIfEmpty(SerializedProperty property, string value)
        {
            if (property == null || !string.IsNullOrEmpty(property.stringValue)) return false;
            property.stringValue = value;
            return true;
        }

        static bool EnsureDebug()
        {
            var debugPanel = Object.FindAnyObjectByType<DebugPanel>(FindObjectsInactive.Include);
            var menu = debugPanel != null ? debugPanel.transform.Find(DebugPanelSetup.BombMenuName) : null;
            var panel = menu != null ? menu.GetComponent<BombDebugPanel>() : null;
            if (panel == null) return false;

            bool changed = false;
            var serialized = new SerializedObject(panel);
            var format = serialized.FindProperty("nextFormat");
            if (format.stringValue == OldNextFormat)
            {
                format.stringValue = NextFormat;
                changed = true;
            }

            var unlock = serialized.FindProperty("unlockButton");
            if (unlock.objectReferenceValue == null)
            {
                var grid = menu.Find("Content/Buttons");
                var existing = grid.Find(UnlockName);
                var button = existing != null ? existing.GetComponent<Button>()
                                              : DebugPanelSetup.CreateButton(grid, UnlockName, UnlockLabel);
                grid.Find("Close")?.SetAsLastSibling();
                unlock.objectReferenceValue = button;
                changed = true;
            }
            if (changed) serialized.ApplyModifiedPropertiesWithoutUndo();

            // O rótulo da Próxima bomba em duas linhas (o nome e a força; embaixo, o alvo).
            var nextLabel = (serialized.FindProperty("nextButton").objectReferenceValue as Button)?.GetComponentInChildren<TMP_Text>();
            if (nextLabel != null && nextLabel.textWrappingMode != TextWrappingModes.Normal)
            {
                nextLabel.textWrappingMode = TextWrappingModes.Normal;
                nextLabel.lineSpacing = -20f;
                EditorUtility.SetDirty(nextLabel);
                changed = true;
            }

            var content = menu.Find("Content") as RectTransform;
            if (content != null && !Mathf.Approximately(content.sizeDelta.y, BombMenuHeight))
            {
                content.sizeDelta = new Vector2(content.sizeDelta.x, BombMenuHeight);
                changed = true;
            }

            if (changed) Debug.Log("[Setup] DBG → Bomba: a força de agora com o alvo e o Liberar (andar 5) (M9n E2).");
            return changed;
        }
    }
}
