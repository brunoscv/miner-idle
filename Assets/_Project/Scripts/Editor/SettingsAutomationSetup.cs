using MinersIdle.Game;
using MinersIdle.UI;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace MinersIdle.EditorTools
{
    /// <summary>
    /// M9q E2 (D-420, D-423; mockups <c>m9q-e0-ajustes.png</c> e <c>m9q-e0-marcos.png</c>): as 3 linhas da automação nos
    /// AJUSTES (a bomba automática com o interruptor; as duas compras com um botão de madeira de 3 opções; "Andar n" no
    /// lugar até o marco) e a lista dos marcos, um modal no estilo dos AJUSTES que abre pelo toque na barra do andar.
    /// Usa as peças do <see cref="SettingsSetup"/>. Os textos vão para os <see cref="FeedbackTexts"/>. Idempotente.
    /// </summary>
    static partial class SettingsSetup
    {
        const string MilestonesName = "MilestonesScreen";
        const float ModeButtonWidth = 72f;
        const float MilestoneRowHeight = 24f;
        const float MilestoneFloorWidth = 20f;
        const float MilestoneTextLeft = RowPad + MilestoneFloorWidth + 2f;
        const float MilestoneSmallText = 6f;
        static readonly Color NextBand = new Color(0.949f, 0.663f, 0f, 0.16f);

        static readonly string[] MilestoneNames =
        {
            "Avanço automático", "A bomba", "O cristal raro", "O estagiário todo dia", "Offline de 6 h", "Bomba automática",
            "Compra automática", "Compra do estagiário", "Vermelhas em dobro", "Bomba tier 2", "Atalho dos andares",
        };

        static readonly string[] MilestoneDescriptions =
        {
            "O andar seguinte desce sozinho com a barra cheia",
            "Uma bomba por carga: deslize ou toque para jogar",
            "A cada minuto, um raro com duas cartas",
            "O dia já começa com o estagiário contratado",
            "O estagiário trabalha até 6 h com o jogo fechado",
            "A bomba sai sozinha quando enche",
            "O jogo compra as melhorias do anão",
            "O jogo compra as melhorias do estagiário",
            "O descanso dá o dobro de lascas vermelhas",
            "A Dinamite e as seguintes pegam todos no alcance",
            "Todo andar pede 100 cristais a menos",
        };

        /// <summary>Os textos novos do M9q, só onde estão vazios (um texto mudado à mão fica).</summary>
        static bool EnsureAutomationTexts()
        {
            var texts = AssetDatabase.LoadAssetAtPath<FeedbackTexts>(TextsPath);
            if (texts == null || !string.IsNullOrEmpty(texts.SettingsAutoBombLabel)) return false;
            var so = new SerializedObject(texts);
            so.FindProperty("settingsAutoBombLabel").stringValue = "Bomba automática";
            so.FindProperty("settingsAutoBuyLabel").stringValue = "Compra automática";
            so.FindProperty("settingsInternAutoBuyLabel").stringValue = "Compra do estagiário";
            SetStrings(so.FindProperty("settingsAutoBuyModes"), "SEMPRE", "SÓ OFFLINE", "NUNCA");
            so.FindProperty("autoBuyBatchFormat").stringValue = "Compra automática: {0} melhorias";
            so.FindProperty("autoBuyBatchOne").stringValue = "Compra automática: 1 melhoria";
            so.FindProperty("caveBannerDetailFormat").stringValue = "ANDAR {0}\n<size=50%>{1}\n{2}</size>";
            so.FindProperty("caveBannerSkippedFormat").stringValue = "+{0} andares";
            so.FindProperty("caveBannerUnlockedFormat").stringValue = "Liberou: {0}!";
            so.FindProperty("milestonesTitle").stringValue = "MARCOS";
            so.FindProperty("milestonesNext").stringValue = "PRÓXIMO";
            SetStrings(so.FindProperty("milestoneNames"), MilestoneNames);
            SetStrings(so.FindProperty("milestoneDescriptions"), MilestoneDescriptions);
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(texts);
            AssetDatabase.SaveAssets();
            Debug.Log("[Setup] Textos da automação e dos marcos do v8.4 (M9q E2).");
            return true;
        }

        static void SetStrings(SerializedProperty list, params string[] values)
        {
            list.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++) list.GetArrayElementAtIndex(i).stringValue = values[i];
        }

        /// <summary>
        /// As 3 linhas depois da "Tela sempre acesa": "Bomba automática" (interruptor), "Compra automática" e "Compra do
        /// estagiário" (o botão de madeira com SEMPRE / SÓ OFFLINE / NUNCA), cada uma com o "Andar n" que fica no lugar do
        /// botão até o marco.
        /// </summary>
        static bool EnsureAutomationRows()
        {
            var view = Object.FindAnyObjectByType<SettingsScreen>(FindObjectsInactive.Include);
            if (view == null) return false;
            var serialized = new SerializedObject(view);
            if (serialized.FindProperty("autoBombButton").objectReferenceValue != null) return false;
            var keep = serialized.FindProperty("keepScreenButton").objectReferenceValue as Button;
            var keepRow = keep != null ? keep.transform.parent : null;
            var inset = keepRow != null ? keepRow.parent : null;
            if (inset == null) return false;
            _font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(UiSkinSetup.GameFontPath);
            _numbers = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(UiSkinSetup.NumbersFontPath);
            int index = keepRow.GetSiblingIndex() + 1;

            var bombRow = Block(inset, "AutoBomb", RowHeight);
            bombRow.SetSiblingIndex(index++);
            var bombLabel = Label(bombRow, RowPad);
            var bombToggle = Toggle(bombRow);
            var bombLocked = LockedText(bombRow);

            var buyRow = Block(inset, "AutoBuy", RowHeight);
            buyRow.SetSiblingIndex(index++);
            var buyLabel = Label(buyRow, RowPad);
            var (buyButton, buyValue) = ModeButton(buyRow);
            var buyLocked = LockedText(buyRow);

            var internRow = Block(inset, "InternAutoBuy", RowHeight);
            internRow.SetSiblingIndex(index);
            var internLabel = Label(internRow, RowPad);
            var (internButton, internValue) = ModeButton(internRow);
            var internLocked = LockedText(internRow);

            GrayboxSetup.SetReferences(view,
                ("autoBombLabel", bombLabel), ("autoBombButton", bombToggle), ("autoBombLocked", bombLocked),
                ("autoBuyLabel", buyLabel), ("autoBuyButton", buyButton), ("autoBuyValue", buyValue), ("autoBuyLocked", buyLocked),
                ("internAutoBuyLabel", internLabel), ("internAutoBuyButton", internButton),
                ("internAutoBuyValue", internValue), ("internAutoBuyLocked", internLocked));
            Debug.Log("[Setup] AJUSTES: \"Bomba automática\", \"Compra automática\" e \"Compra do estagiário\", travadas até o 25/30/40 (M9q E2).");
            return true;
        }

        /// <summary>O "Andar n" à direita da linha, no lugar do botão até o marco (como o do avanço automático).</summary>
        static TMP_Text LockedText(Transform row)
        {
            var locked = Text(row, "Locked", SmallText, MutedText, TextAlignmentOptions.MidlineRight, _font);
            locked.margin = new Vector4(0f, 0f, RowPad, 0f);
            Stretch(locked.rectTransform);
            locked.gameObject.SetActive(false);
            return locked;
        }

        /// <summary>O botão de madeira com o nome da opção em âmbar, como o DESLIZAR/TOCAR da bomba, um pouco mais largo.</summary>
        static (Button button, TMP_Text value) ModeButton(Transform row)
        {
            var go = new GameObject("Button", typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(row, false);
            var rect = (RectTransform)go.transform;
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(1f, 0.5f);
            rect.anchoredPosition = new Vector2(-RowPad, 0f);
            rect.sizeDelta = new Vector2(ModeButtonWidth, BombButtonHeight);
            var image = go.GetComponent<Image>();
            image.sprite = Load(Wood("buttons/button_large_normal"));
            image.type = Image.Type.Sliced;
            var button = go.GetComponent<Button>();
            button.targetGraphic = image;
            button.transition = Selectable.Transition.SpriteSwap;
            button.spriteState = new SpriteState { pressedSprite = Load(Wood("buttons/button_large_pressed")) };
            var value = Text(go.transform, "Label", SmallText, AmberText, TextAlignmentOptions.Center, _font);
            Stretch(value.rectTransform);
            return (button, value);
        }

        /// <summary>
        /// A lista dos marcos: o modal (o título, o X e a lista com a linha modelo) logo acima dos AJUSTES, e o botão na
        /// barra do andar (a imagem dela já recebe o toque).
        /// </summary>
        static bool EnsureMilestonesScreen()
        {
            var safeArea = GameObject.Find("SafeArea")?.transform;
            var texts = AssetDatabase.LoadAssetAtPath<FeedbackTexts>(TextsPath);
            var bar = safeArea != null ? safeArea.Find("FloorBar") : null;
            var runner = Object.FindAnyObjectByType<MiningRunner>();
            if (safeArea == null || texts == null || bar == null || runner == null || Load(Wood("panels/window")) == null)
                return false;
            if (safeArea.Find(MilestonesName) != null) return false;
            _font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(UiSkinSetup.GameFontPath);
            _numbers = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(UiSkinSetup.NumbersFontPath);

            var root = new GameObject(MilestonesName, typeof(RectTransform));
            root.transform.SetParent(safeArea, false);
            var settingsRoot = safeArea.Find(ScreenName);
            var offline = safeArea.Find("OfflineReturn");
            if (settingsRoot != null) root.transform.SetSiblingIndex(settingsRoot.GetSiblingIndex() + 1);
            else if (offline != null) root.transform.SetSiblingIndex(offline.GetSiblingIndex());
            else root.transform.SetAsLastSibling();
            Stretch((RectTransform)root.transform);

            var (screen, panel) = Modal(root.transform, "Screen");
            var title = Title(panel);
            var close = CloseButton(panel);
            var list = Inset(panel, "List");
            var row = MilestoneRow(list);
            screen.SetActive(false);

            var openButton = bar.GetComponent<Button>();
            if (openButton == null)
            {
                openButton = bar.gameObject.AddComponent<Button>();
                openButton.transition = Selectable.Transition.None;
                openButton.targetGraphic = bar.GetComponent<Image>();
            }

            var view = root.AddComponent<MilestonesScreen>();
            GrayboxSetup.SetReferences(view, ("runner", runner), ("texts", texts), ("openButton", openButton),
                ("screen", screen), ("title", title), ("closeButton", close), ("list", (RectTransform)list),
                ("rowTemplate", row));
            Debug.Log("[Setup] A lista dos marcos: o toque na barra do andar abre o modal (M9q E2, D-423).");
            return true;
        }

        /// <summary>A linha modelo: o andar à esquerda, o nome em cima e a frase embaixo, o ✓ ou o "PRÓXIMO" à direita.</summary>
        static MilestoneRowView MilestoneRow(Transform list)
        {
            var row = Block(list, "RowTemplate", MilestoneRowHeight);
            var group = row.gameObject.AddComponent<CanvasGroup>();
            group.blocksRaycasts = false;

            var band = new GameObject("Highlight", typeof(RectTransform), typeof(Image));
            band.transform.SetParent(row, false);
            Stretch((RectTransform)band.transform);
            var bandImage = band.GetComponent<Image>();
            bandImage.color = NextBand;
            bandImage.raycastTarget = false;
            band.SetActive(false);

            var floor = Text(row, "Value", RowNumber, TextColor, TextAlignmentOptions.Center, _numbers);
            var floorRect = floor.rectTransform;
            floorRect.anchorMin = new Vector2(0f, 0f);
            floorRect.anchorMax = new Vector2(0f, 1f);
            floorRect.pivot = new Vector2(0f, 0.5f);
            floorRect.anchoredPosition = new Vector2(RowPad, 0f);
            floorRect.sizeDelta = new Vector2(MilestoneFloorWidth, 0f);

            var name = Text(row, "Name", SmallText, TextColor, TextAlignmentOptions.BottomLeft, _font);
            var nameRect = name.rectTransform;
            nameRect.anchorMin = new Vector2(0f, 0.5f);
            nameRect.anchorMax = Vector2.one;
            nameRect.offsetMin = new Vector2(MilestoneTextLeft, -1f);
            nameRect.offsetMax = new Vector2(-40f, 0f);

            var description = Text(row, "Description", MilestoneSmallText, MutedText, TextAlignmentOptions.TopLeft, _font);
            var descriptionRect = description.rectTransform;
            descriptionRect.anchorMin = Vector2.zero;
            descriptionRect.anchorMax = new Vector2(1f, 0.5f);
            descriptionRect.offsetMin = new Vector2(MilestoneTextLeft, 0f);
            descriptionRect.offsetMax = new Vector2(-RowPad, -1f);

            var check = new GameObject("Check", typeof(RectTransform), typeof(Image));
            check.transform.SetParent(row, false);
            var checkRect = (RectTransform)check.transform;
            checkRect.anchorMin = checkRect.anchorMax = checkRect.pivot = new Vector2(1f, 0.5f);
            checkRect.anchoredPosition = new Vector2(-RowPad, 2f);
            checkRect.sizeDelta = new Vector2(10f, 10f);
            var checkImage = check.GetComponent<Image>();
            checkImage.sprite = Load(Wood("icons/icon_check"));
            checkImage.preserveAspect = true;
            checkImage.raycastTarget = false;
            check.SetActive(false);

            var next = Text(row, "Next", MilestoneSmallText, AmberText, TextAlignmentOptions.MidlineRight, _font);
            var nextRect = next.rectTransform;
            nextRect.anchorMin = new Vector2(1f, 0.5f);
            nextRect.anchorMax = Vector2.one;
            nextRect.pivot = new Vector2(1f, 0.5f);
            nextRect.offsetMin = new Vector2(-40f - RowPad, 0f);
            nextRect.offsetMax = new Vector2(-RowPad, 0f);
            next.gameObject.SetActive(false);

            var view = row.gameObject.AddComponent<MilestoneRowView>();
            GrayboxSetup.SetReferences(view, ("group", group), ("floor", floor), ("title", name), ("description", description),
                ("check", checkImage), ("next", next), ("highlight", bandImage));
            return view;
        }
    }
}
