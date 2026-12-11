using MinersIdle.Game;
using MinersIdle.Presentation;
using MinersIdle.UI;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace MinersIdle.EditorTools
{
    /// <summary>
    /// D-440 (pedido do Bruno em 2026-12-11): os AJUSTES em duas abas, GERAL (tudo o que a tela já tinha, com os botões de
    /// baixo) e EFEITOS (temporária: uma linha por som, com o nome do catálogo e o volume, numa lista que rola, e um
    /// "Voltar ao catálogo"). Os textos vão para os <see cref="FeedbackTexts"/>. Idempotente.
    /// </summary>
    static partial class SettingsSetup
    {
        const float TabsHeight = 16f;
        const float EffectsListHeight = 236f;
        const float EffectsNoteHeight = 14f;
        const float ResetHeight = 18f;

        static bool EnsureTabs()
        {
            bool changed = EnsureTabTexts();
            var view = Object.FindAnyObjectByType<SettingsScreen>(FindObjectsInactive.Include);
            if (view == null) return changed;
            var screen = new SerializedObject(view).FindProperty("screen").objectReferenceValue as GameObject;
            var panel = screen != null ? screen.transform.Find("Panel") : null;
            var inset = panel != null ? panel.Find("Inset") : null;
            var buttons = panel != null ? panel.Find("Buttons") : null;
            if (inset == null || panel.Find("Tabs") != null) return changed;
            _font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(UiSkinSetup.GameFontPath);
            _numbers = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(UiSkinSetup.NumbersFontPath);
            var texts = AssetDatabase.LoadAssetAtPath<FeedbackTexts>(TextsPath);

            // As abas, acima das linhas.
            var tabs = Block(panel, "Tabs", TabsHeight);
            tabs.SetSiblingIndex(inset.GetSiblingIndex());
            var (general, generalLabel) = TabButton(tabs, "General", 0f, 0.5f);
            var (effects, effectsLabel) = TabButton(tabs, "Effects", 0.5f, 1f);

            // A aba EFEITOS: a lista que rola, no lugar das linhas.
            var part = Block(panel, "EffectsTab", EffectsListHeight + ResetHeight + 6f);
            part.SetSiblingIndex(inset.GetSiblingIndex() + 1);
            var box = Inset(part, "Inset");
            var boxElement = box.gameObject.AddComponent<LayoutElement>();
            boxElement.ignoreLayout = true;
            var boxRect = (RectTransform)box;
            boxRect.anchorMin = new Vector2(0f, 1f);
            boxRect.anchorMax = Vector2.one;
            boxRect.pivot = new Vector2(0.5f, 1f);
            boxRect.offsetMin = new Vector2(0f, -EffectsListHeight);
            boxRect.offsetMax = Vector2.zero;
            Object.DestroyImmediate(box.GetComponent<VerticalLayoutGroup>());

            var scrollGo = new GameObject("Scroll", typeof(RectTransform), typeof(RectMask2D), typeof(ScrollRect));
            scrollGo.transform.SetParent(box, false);
            var viewport = (RectTransform)scrollGo.transform;
            viewport.anchorMin = Vector2.zero;
            viewport.anchorMax = Vector2.one;
            viewport.offsetMin = new Vector2(0f, 3f);
            viewport.offsetMax = new Vector2(0f, -3f);
            var rows = new GameObject("Rows", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            rows.transform.SetParent(viewport, false);
            var rowsRect = (RectTransform)rows.transform;
            rowsRect.anchorMin = new Vector2(0f, 1f);
            rowsRect.anchorMax = Vector2.one;
            rowsRect.pivot = new Vector2(0.5f, 1f);
            rowsRect.offsetMin = rowsRect.offsetMax = Vector2.zero;
            var layout = rows.GetComponent<VerticalLayoutGroup>();
            layout.childControlWidth = layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;
            rows.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            var scroll = scrollGo.GetComponent<ScrollRect>();
            scroll.content = rowsRect;
            scroll.viewport = viewport;
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 20f;
            // Um fundo que pega o arraste entre as linhas (a rolagem).
            var catcher = scrollGo.AddComponent<Image>();
            catcher.color = new Color(0f, 0f, 0f, 0f);

            var noteRow = Block(rows.transform, "Note", EffectsNoteHeight);
            var note = Text(noteRow, "Text", SmallText * 0.85f, MutedText, TextAlignmentOptions.Center, _font);
            Stretch(note.rectTransform);

            int count = SfxSynth.Count;
            var labels = new TMP_Text[count];
            var sliders = new Slider[count];
            var values = new TMP_Text[count];
            for (int i = 0; i < count; i++)
            {
                var row = Block(rows.transform, "Sfx" + (Sfx)i, RowHeight);
                labels[i] = Label(row, RowPad);
                sliders[i] = VolumeSlider(row);
                values[i] = Text(row, "Value", RowNumber, AmberText, TextAlignmentOptions.MidlineRight, _numbers);
                values[i].margin = new Vector4(0f, 1f, RowPad, 0f);
                Stretch(values[i].rectTransform);
            }

            // "Voltar ao catálogo", embaixo da lista.
            var reset = new GameObject("Reset", typeof(RectTransform), typeof(Image), typeof(Button));
            reset.transform.SetParent(part, false);
            var resetRect = (RectTransform)reset.transform;
            resetRect.anchorMin = resetRect.anchorMax = resetRect.pivot = new Vector2(0.5f, 0f);
            resetRect.anchoredPosition = Vector2.zero;
            resetRect.sizeDelta = new Vector2(ButtonWidth, ResetHeight);
            var resetImage = reset.GetComponent<Image>();
            resetImage.sprite = Load(Wood("buttons/button_large_normal"));
            resetImage.type = Image.Type.Sliced;
            reset.GetComponent<Button>().targetGraphic = resetImage;
            var resetLabel = Text(reset.transform, "Label", SmallText, AmberText, TextAlignmentOptions.Center, _font);
            Stretch(resetLabel.rectTransform);
            part.gameObject.SetActive(false);

            var list = part.gameObject.AddComponent<EffectsVolumeList>();
            var so = new SerializedObject(list);
            so.FindProperty("settings").objectReferenceValue = Object.FindAnyObjectByType<GameSettings>(FindObjectsInactive.Include);
            so.FindProperty("soundBoard").objectReferenceValue = Object.FindAnyObjectByType<SoundBoard>(FindObjectsInactive.Include);
            so.FindProperty("texts").objectReferenceValue = texts;
            so.FindProperty("note").objectReferenceValue = note;
            so.FindProperty("resetButton").objectReferenceValue = reset.GetComponent<Button>();
            so.FindProperty("resetLabel").objectReferenceValue = resetLabel;
            SetArray(so.FindProperty("labels"), labels);
            SetArray(so.FindProperty("sliders"), sliders);
            SetArray(so.FindProperty("values"), values);
            so.ApplyModifiedPropertiesWithoutUndo();

            var tabsView = panel.gameObject.AddComponent<SettingsTabs>();
            var tabsSo = new SerializedObject(tabsView);
            tabsSo.FindProperty("texts").objectReferenceValue = texts;
            tabsSo.FindProperty("generalTab").objectReferenceValue = general;
            tabsSo.FindProperty("generalLabel").objectReferenceValue = generalLabel;
            tabsSo.FindProperty("effectsTab").objectReferenceValue = effects;
            tabsSo.FindProperty("effectsLabel").objectReferenceValue = effectsLabel;
            tabsSo.FindProperty("effectsPart").objectReferenceValue = part.gameObject;
            tabsSo.FindProperty("activeSprite").objectReferenceValue = Load(Wood("buttons/button_large_normal"));
            tabsSo.FindProperty("inactiveSprite").objectReferenceValue = Load(Wood("buttons/button_large_disabled"));
            tabsSo.FindProperty("activeTextColor").colorValue = TextColor;
            tabsSo.FindProperty("inactiveTextColor").colorValue = MutedText;
            var parts = buttons != null ? new Object[] { inset.gameObject, buttons.gameObject } : new Object[] { inset.gameObject };
            SetArray(tabsSo.FindProperty("generalParts"), parts);
            tabsSo.ApplyModifiedPropertiesWithoutUndo();

            Debug.Log($"[Setup] AJUSTES: abas GERAL e EFEITOS, com o volume de {count} sons (D-440, temporária).");
            return true;
        }

        static bool EnsureTabTexts()
        {
            var texts = AssetDatabase.LoadAssetAtPath<FeedbackTexts>(TextsPath);
            if (texts == null || !string.IsNullOrEmpty(texts.SettingsTabGeneral)) return false;
            var so = new SerializedObject(texts);
            so.FindProperty("settingsTabGeneral").stringValue = "GERAL";
            so.FindProperty("settingsTabEffects").stringValue = "EFEITOS";
            so.FindProperty("settingsEffectsNote").stringValue = "O volume de cada som (para acertar a mistura)";
            so.FindProperty("settingsEffectsReset").stringValue = "Voltar ao padrão";
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(texts);
            AssetDatabase.SaveAssets();
            return true;
        }

        /// <summary>Uma aba: a madeira (o sprite muda com a aba aberta) e o nome, numa fatia da largura.</summary>
        static (Button button, TMP_Text label) TabButton(Transform parent, string name, float from, float to)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var rect = (RectTransform)go.transform;
            rect.anchorMin = new Vector2(from, 0f);
            rect.anchorMax = new Vector2(to, 1f);
            rect.offsetMin = new Vector2(from > 0f ? 2f : 0f, 0f);
            rect.offsetMax = new Vector2(to < 1f ? -2f : 0f, 0f);
            var image = go.GetComponent<Image>();
            image.sprite = Load(Wood("buttons/button_large_disabled"));
            image.type = Image.Type.Sliced;
            var button = go.GetComponent<Button>();
            button.targetGraphic = image;
            button.transition = Selectable.Transition.None;
            var label = Text(go.transform, "Label", SmallText, TextColor, TextAlignmentOptions.Center, _font);
            Stretch(label.rectTransform);
            return (button, label);
        }

        static void SetArray(SerializedProperty array, Object[] items)
        {
            array.arraySize = items.Length;
            for (int i = 0; i < items.Length; i++) array.GetArrayElementAtIndex(i).objectReferenceValue = items[i];
        }
    }
}
