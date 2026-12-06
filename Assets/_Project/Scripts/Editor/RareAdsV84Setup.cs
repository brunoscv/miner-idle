using MinersIdle.Core;
using MinersIdle.Game;
using MinersIdle.UI;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using static MinersIdle.EditorTools.RareWindowSetup;

namespace MinersIdle.EditorTools
{
    /// <summary>
    /// Parte do <see cref="ProjectSetup"/> para a E2 do M9o (o raro e os anúncios do v8.4; mockups aprovados em 2026-12-02,
    /// D-407, D-408), com a cena Game aberta:
    /// <list type="bullet">
    /// <item>os ícones provisórios de <c>tools/art/m9o_icons.py</c> como sprites (Point, sem compressão);</item>
    /// <item>no <c>Data/BuffCatalog</c>, as cartas Bomba e Cristais, os 3 temas e os textos das linhas dos temas;</item>
    /// <item>a ampulheta do raro (<see cref="RareHourglass"/>) como o primeiro slot da coluna dos bônus, com o anel roxo;</item>
    /// <item>a janela do raro fecha sozinha (<see cref="RareWindowView"/>, 0,6 s);</item>
    /// <item>no menu do Boost, as 3 linhas dos temas (<see cref="BoostThemeRowView"/>) no lugar das 4 do v8.2;</item>
    /// <item>no modal do Descansar, a fileira do ×2 com anúncio embaixo (o modal cresce 30 px).</item>
    /// </list>
    /// Só cria o que falta; textos em dados (só preenche os vazios). Roda depois do <see cref="BombV84Setup"/>.
    /// </summary>
    static class RareAdsV84Setup
    {
        const string ArtFolder = "Assets/_Project/Art/UI/";
        const string DiscPath = ArtFolder + "buff_disc.png";
        const string CrystalIconPath = IconsApellonSetup.CrystalNewPath; // M9m: o cristal do Apellon (lascas)
        const string FuryIconPath = "Assets/_Vendor/AssetStore/AnvilRpgIcons/Icon332.png";
        const string BombCardPath = ArtFolder + "icon_card_bomb.png";
        const string CrystalsCardPath = ArtFolder + "icon_card_crystals.png";
        const string RestThemePath = ArtFolder + "icon_theme_rest.png";
        const int HourglassFrames = 7;
        const string TextsPath = "Assets/_Project/Data/FeedbackTexts.asset";

        // A linha de tema, na tela de 270, contada do alto à esquerda da linha (as do v8.2 têm 52 px; 4 + 3 vãos = 217).
        const float ThemeRowHeight = 70f;
        const float ThemeRowGap = 3f;
        const float Inner = 4f;
        const float IconBox = 36f;
        const float TextLeft = 46f;
        const float ButtonWidth = 70f;
        const float ButtonHeight = 26f;
        const float PipWidth = 36f;
        const float PipHeight = 10f;
        const float PipGap = 3f;
        const float TitleText = 11f;
        const float BodyText = 33f / 4f;
        const float MinText = 22f / 4f;

        // O ×2 do Descansar (D-408): uma fileira larga embaixo, do CONTINUAR ao DESCANSAR (os dois a ±55, com 100 de largura).
        const float DoubleRowHeight = 24f;
        const float DoubleRowWidth = 210f;
        const float DoubleRowGap = 6f;
        const float DoubleBottom = 10f;
        const float DoubleIconSize = 14f;

        static readonly Color HaloColor = new Color32(0xB8, 0x6B, 0xFF, 0x99);
        static readonly Color RingPurple = new Color32(0xB8, 0x6B, 0xFF, 0xFF);
        static readonly Color StatusGreen = new Color32(0x8F, 0xD0, 0x6A, 0xFF);
        static readonly Color TextColor = new Color32(0xF5, 0xF7, 0xF8, 0xFF);
        static readonly Color MutedText = new Color32(0xBE, 0xB4, 0xAA, 0xFF);
        static readonly Color PipOff = new Color32(0x46, 0x34, 0x24, 0xFF);

        static string HourglassPath(int i) => ArtFolder + "icon_hourglass_" + i + ".png";

        public static bool EnsureInScene()
        {
            bool changed = EnsureSprites();
            var catalog = AssetDatabase.LoadAssetAtPath<BuffCatalog>(BuffColumnSetup.CatalogPath);
            if (catalog != null) changed |= EnsureCatalog(catalog);
            changed |= EnsureTexts();
            var safeArea = GameObject.Find("SafeArea")?.transform;
            if (safeArea == null) return changed;
            changed |= EnsureHourglass();
            changed |= EnsureRareWindow();
            if (catalog != null) changed |= EnsureBoostThemes();
            changed |= EnsureRestDouble(safeArea);
            return changed;
        }

        // ── Sprites ─────────────────────────────────────────────────────────────────────────────────────────────

        static bool EnsureSprites()
        {
            bool changed = false;
            for (int i = 0; i < HourglassFrames; i++) changed |= EnsureSprite(HourglassPath(i));
            foreach (var path in new[] { BombCardPath, CrystalsCardPath, RestThemePath }) changed |= EnsureSprite(path);
            return changed;
        }

        static bool EnsureSprite(string path)
        {
            if (!System.IO.File.Exists(path)) return false;
            if (AssetImporter.GetAtPath(path) == null) AssetDatabase.ImportAsset(path);
            if (!(AssetImporter.GetAtPath(path) is TextureImporter importer)) return false;
            if (importer.textureType == TextureImporterType.Sprite && importer.filterMode == FilterMode.Point
                && importer.textureCompression == TextureImporterCompression.Uncompressed) return false;
            importer.textureShape = TextureImporterShape.Texture2D;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.mipmapEnabled = false;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.alphaIsTransparency = true;
            importer.SaveAndReimport();
            return true;
        }

        // ── Catálogo ────────────────────────────────────────────────────────────────────────────────────────────

        /// <summary>As linhas novas: (origem, tier, ícone, nome, descrição, ganho, texto da carta, para quem, estagiário).</summary>
        static readonly (BonusSource source, int tier, string icon, string title, string description, string gain, string cardText,
                         string note, bool intern)[] Entries =
        {
            (BonusSource.Rare, (int)RareCard.BombCharge, BombCardPath, "BOMBA {0}", "Carga da bomba {0}", "BOMBA {0}",
             "Carga da\nbomba\n{0}", "Só o anão", false),
            (BonusSource.Rare, (int)RareCard.FloorCount, CrystalsCardPath, "CRISTAIS {0}", "Cada quebra conta {0} na barra",
             "CRISTAIS {0}", "Cada quebra\nconta {0}\nna barra", "Vale no offline", true),
            // Os temas (tier 10 × o tema): a descrição com o raro tier 2; o "texto da carta", sem ele (com o Raro Dourado).
            (BonusSource.Ad, 10 * (int)AdTheme.Greed, CrystalIconPath, "Ganância", "Lascas {0} · raro tier 2", "Lascas {0}",
             "Lascas {0}", "", true),
            (BonusSource.Ad, 10 * (int)AdTheme.Fury, FuryIconPath, "Fúria", "Dano e dano crít. {0}", "Dano e dano crít. {0}",
             "Dano e dano crít. {0}", "", true),
            (BonusSource.Ad, 10 * (int)AdTheme.Rest, RestThemePath, "Descanso", "{0} de offline", "{0} de offline",
             "{0} de offline", "", false),
        };

        static bool EnsureCatalog(BuffCatalog catalog)
        {
            var so = new SerializedObject(catalog);
            var list = so.FindProperty("entries");
            int added = 0;
            foreach (var e in Entries)
            {
                if (catalog.Find(e.source, e.tier) != null) continue;
                int index = list.arraySize;
                list.arraySize = index + 1;
                var item = list.GetArrayElementAtIndex(index);
                item.FindPropertyRelative("source").intValue = (int)e.source;
                item.FindPropertyRelative("tier").intValue = e.tier;
                item.FindPropertyRelative("icon").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Sprite>(e.icon);
                item.FindPropertyRelative("title").stringValue = e.title;
                item.FindPropertyRelative("description").stringValue = e.description;
                item.FindPropertyRelative("gain").stringValue = e.gain;
                item.FindPropertyRelative("cardText").stringValue = e.cardText;
                item.FindPropertyRelative("cardNote").stringValue = e.note;
                item.FindPropertyRelative("forIntern").boolValue = e.intern;
                added++;
            }

            bool texts = string.IsNullOrEmpty(catalog.BoostUp);
            if (texts)
            {
                so.FindProperty("boostThemeNote").stringValue = "Assista de novo o mesmo tema para subir o passo.";
                so.FindProperty("boostUp").stringValue = "SUBIR";
                var steps = so.FindProperty("boostStepNames");
                string[] names = { "Curto", "Médio", "Longo" };
                steps.arraySize = names.Length;
                for (int i = 0; i < names.Length; i++) steps.GetArrayElementAtIndex(i).stringValue = names[i];
                so.FindProperty("boostThemeLeftFormat").stringValue = "{0} · falta {1}";
                so.FindProperty("boostWatchLineFormat").stringValue = "Assistir: {0} · {1}";
                so.FindProperty("boostNowLineFormat").stringValue = "Agora: {0} · {1}";
                so.FindProperty("boostUpLineFormat").stringValue = "Subir: {0} · {1}";
                so.FindProperty("boostRenewLine").stringValue = "De novo: renova o Longo";
            }
            if (added == 0 && !texts) return false;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(catalog);
            AssetDatabase.SaveAssets();
            Debug.Log($"[Setup] Catálogo dos bônus: {added} linhas do v8.4 (cartas Bomba e Cristais, os 3 temas) e os textos dos temas (M9o E2).");
            return true;
        }

        static bool EnsureTexts()
        {
            var texts = AssetDatabase.LoadAssetAtPath<FeedbackTexts>(TextsPath);
            if (texts == null || !string.IsNullOrEmpty(texts.RestDoubleFormat)) return false;
            var so = new SerializedObject(texts);
            so.FindProperty("restDoubleFormat").stringValue = "×2 com anúncio · leva {0}";
            so.FindProperty("restDoubleRewardFormat").stringValue = "Lascas vermelhas em dobro: {0}";
            so.FindProperty("summaryGainedDoubleFormat").stringValue = "+{0} (×2)";
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(texts);
            AssetDatabase.SaveAssets();
            Debug.Log("[Setup] Textos do Descansar ×2 (M9o E2, D-360).");
            return true;
        }

        // ── A ampulheta (D-400, D-407) ──────────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Uma cópia do modelo dos ícones da coluna, sem o <see cref="BuffSlot"/> nem o selo, como o primeiro filho da lista;
        /// o halo roxo atrás; o <see cref="RareHourglass"/> no objeto da coluna (sempre ligado), que liga e desliga o slot.
        /// </summary>
        static bool EnsureHourglass()
        {
            var column = Object.FindAnyObjectByType<BuffColumn>(FindObjectsInactive.Include);
            if (column == null || column.GetComponent<RareHourglass>() != null) return false;
            var so = new SerializedObject(column);
            var slots = so.FindProperty("slots").objectReferenceValue as RectTransform;
            var template = so.FindProperty("slotTemplate").objectReferenceValue as BuffSlot;
            if (slots == null || template == null) return false;

            var clone = Object.Instantiate(template.gameObject, slots, false);
            clone.name = "RareHourglass";
            clone.transform.SetAsFirstSibling();
            var cloneSlot = clone.GetComponent<BuffSlot>();
            var slotSo = new SerializedObject(cloneSlot);
            var ring = slotSo.FindProperty("ring").objectReferenceValue as Image;
            var icon = slotSo.FindProperty("icon").objectReferenceValue as Image;
            var seconds = slotSo.FindProperty("seconds").objectReferenceValue as TMP_Text;
            if (slotSo.FindProperty("badgeRoot").objectReferenceValue is GameObject badge) Object.DestroyImmediate(badge);
            Object.DestroyImmediate(cloneSlot);
            if (ring != null) ring.color = RingPurple;
            if (icon != null)
            {
                icon.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(HourglassPath(HourglassFrames - 1));
                icon.enabled = true;
                icon.preserveAspect = true;
            }

            // O halo: o disco roxo, maior que o slot, atrás de tudo; pisca com o raro na fila.
            var size = ((RectTransform)clone.transform).sizeDelta;
            var halo = Picture(clone.transform, "Halo", AssetDatabase.LoadAssetAtPath<Sprite>(DiscPath));
            halo.transform.SetAsFirstSibling();
            var haloRect = halo.rectTransform;
            haloRect.anchorMin = haloRect.anchorMax = haloRect.pivot = new Vector2(0.5f, 0.5f);
            haloRect.sizeDelta = size + new Vector2(10f, 10f);
            halo.color = HaloColor;
            halo.gameObject.SetActive(false);
            clone.SetActive(false);

            var frames = new Sprite[HourglassFrames];
            for (int i = 0; i < HourglassFrames; i++) frames[i] = AssetDatabase.LoadAssetAtPath<Sprite>(HourglassPath(i));
            var view = column.gameObject.AddComponent<RareHourglass>();
            GrayboxSetup.SetReferences(view, ("runner", Object.FindAnyObjectByType<MiningRunner>()), ("slot", clone),
                ("ring", ring), ("icon", icon), ("label", seconds), ("halo", halo));
            var viewSo = new SerializedObject(view);
            var list = viewSo.FindProperty("frames");
            list.arraySize = frames.Length;
            for (int i = 0; i < frames.Length; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = frames[i];
            viewSo.FindProperty("timeFormat").stringValue = "{0}:{1:00}";
            viewSo.FindProperty("rareLabel").stringValue = "RARO!";
            viewSo.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(column.gameObject);
            Debug.Log("[Setup] Coluna dos bônus: a ampulheta do raro com o anel roxo no topo (M9o E2, D-400, D-407).");
            return true;
        }

        // ── A janela do raro (D-356) ────────────────────────────────────────────────────────────────────────────

        static bool EnsureRareWindow()
        {
            var view = Object.FindAnyObjectByType<RareWindowView>(FindObjectsInactive.Include);
            if (view == null) return false;
            var so = new SerializedObject(view);
            if (so.FindProperty("autoClose").boolValue) return false;
            so.FindProperty("autoClose").boolValue = true;
            so.FindProperty("glowSeconds").floatValue = 0.6f;
            so.ApplyModifiedPropertiesWithoutUndo();
            if (so.FindProperty("closeButton").objectReferenceValue is Button close) close.gameObject.SetActive(false);
            Debug.Log("[Setup] Janela do raro: a carta acende 0,6 s e a janela fecha sozinha, sem o FECHAR (M9o E2, D-356).");
            return true;
        }

        // ── O menu do Boost (D-402) ─────────────────────────────────────────────────────────────────────────────

        /// <summary>
        /// As 3 linhas dos temas, cópias da 1ª linha do v8.2 (a moldura, o ícone, o nome e o botão rubi já no estilo do
        /// M9i), no mesmo lugar das 4 de antes: cada balanço mostra as suas.
        /// </summary>
        static bool EnsureBoostThemes()
        {
            var screen = Object.FindAnyObjectByType<BoostScreen>(FindObjectsInactive.Include);
            if (screen == null) return false;
            var so = new SerializedObject(screen);
            var themeRows = so.FindProperty("themeRows");
            if (themeRows.arraySize > 0) return false;
            var rows = so.FindProperty("rows");
            if (rows.arraySize == 0 || !(rows.GetArrayElementAtIndex(0).objectReferenceValue is BoostRowView first)) return false;

            var firstRect = (RectTransform)first.transform;
            float top = -firstRect.anchoredPosition.y;
            float left = firstRect.anchoredPosition.x;
            float width = firstRect.sizeDelta.x;
            var themes = new[] { AdTheme.Greed, AdTheme.Fury, AdTheme.Rest };
            var icons = new[] { CrystalIconPath, FuryIconPath, RestThemePath };
            var views = new BoostThemeRowView[themes.Length];
            for (int i = 0; i < themes.Length; i++)
                views[i] = ThemeRow(first, themes[i], AssetDatabase.LoadAssetAtPath<Sprite>(icons[i]), left,
                                    top + i * (ThemeRowHeight + ThemeRowGap), width);

            themeRows.arraySize = views.Length;
            for (int i = 0; i < views.Length; i++) themeRows.GetArrayElementAtIndex(i).objectReferenceValue = views[i];
            so.ApplyModifiedPropertiesWithoutUndo();
            Debug.Log("[Setup] Menu do Boost: as 3 linhas dos temas (Ganância, Fúria, Descanso) no lugar das do v8.2 (M9o E2, D-402).");
            return true;
        }

        static BoostThemeRowView ThemeRow(BoostRowView model, AdTheme theme, Sprite iconSprite, float left, float top, float width)
        {
            var go = Object.Instantiate(model.gameObject, model.transform.parent, false);
            go.name = "Theme" + theme;
            Object.DestroyImmediate(go.GetComponent<BoostRowView>());
            go.SetActive(true);
            var row = (RectTransform)go.transform;
            Place(row, left, top, width, ThemeRowHeight);

            if (row.Find("Frame") is RectTransform frame)
            {
                Place(frame, Inner, (ThemeRowHeight - IconBox) / 2f, IconBox, IconBox);
                if (frame.Find("Icon")?.GetComponent<Image>() is Image icon)
                {
                    icon.sprite = iconSprite;
                    icon.enabled = iconSprite != null;
                    icon.preserveAspect = true;
                }
            }
            float buttonLeft = width - ButtonWidth - Inner;
            float textWidth = buttonLeft - TextLeft - Inner;
            float lineWidth = width - TextLeft - Inner - 2f;

            var title = Restyle(row, "Title", TextLeft, 4f, textWidth, 14f, TitleText, 0f);
            var status = Restyle(row, "Duration", TextLeft, 4f, textWidth, 14f, BodyText, MinText);
            if (status != null)
            {
                status.name = "Status";
                status.alignment = TextAlignmentOptions.MidlineRight;
                status.color = StatusGreen;
            }
            var line1 = Restyle(row, "Effect", TextLeft, 33f, lineWidth, 12f, BodyText, MinText);
            if (line1 != null)
            {
                line1.name = "Line1";
                line1.color = TextColor;
            }
            var line2 = Restyle(row, "Detail", TextLeft, 47f, lineWidth, 12f, BodyText, MinText);
            if (line2 != null)
            {
                line2.name = "Line2";
                line2.color = MutedText;
            }
            if (row.Find("Left") is Transform oldLeft) Object.DestroyImmediate(oldLeft.gameObject);

            Button button = null;
            TMP_Text buttonLabel = null;
            if (row.Find("Watch") is RectTransform watch)
            {
                Place(watch, buttonLeft, Inner, ButtonWidth, ButtonHeight);
                button = watch.GetComponent<Button>();
                buttonLabel = watch.Find("Label")?.GetComponent<TMP_Text>();
            }

            // As 3 bolinhas dos passos, debaixo do nome.
            var font = title != null ? title.font : null;
            var pips = new Image[AdThemes.StepCount];
            var pipLabels = new TMP_Text[AdThemes.StepCount];
            for (int i = 0; i < pips.Length; i++)
            {
                var pip = Picture(row, "Pip" + (i + 1), null);
                pip.enabled = true;
                pip.color = PipOff;
                Place(pip.rectTransform, TextLeft + i * (PipWidth + PipGap), 19f, PipWidth, PipHeight);
                var label = Text(pip.transform, "Label", MinText, MutedText, TextAlignmentOptions.Center, font);
                Stretch(label.rectTransform);
                pips[i] = pip;
                pipLabels[i] = label;
            }

            var view = go.AddComponent<BoostThemeRowView>();
            GrayboxSetup.SetReferences(view, ("title", title), ("status", status), ("line1", line1), ("line2", line2),
                ("button", button), ("buttonLabel", buttonLabel));
            var so = new SerializedObject(view);
            so.FindProperty("theme").intValue = (int)theme;
            var pipList = so.FindProperty("pips");
            var labelList = so.FindProperty("pipLabels");
            pipList.arraySize = labelList.arraySize = pips.Length;
            for (int i = 0; i < pips.Length; i++)
            {
                pipList.GetArrayElementAtIndex(i).objectReferenceValue = pips[i];
                labelList.GetArrayElementAtIndex(i).objectReferenceValue = pipLabels[i];
            }
            so.ApplyModifiedPropertiesWithoutUndo();
            return view;
        }

        /// <summary>Um texto da linha no lugar novo; com <paramref name="min"/> &gt; 0, encolhe até ele antes de transbordar.</summary>
        static TMP_Text Restyle(RectTransform row, string name, float left, float top, float width, float height, float size, float min)
        {
            if (!(row.Find(name) is RectTransform rect) || !(rect.GetComponent<TMP_Text>() is TMP_Text text)) return null;
            Place(rect, left, top, width, height);
            text.enableAutoSizing = min > 0f;
            text.fontSize = size;
            if (min > 0f)
            {
                text.fontSizeMin = min;
                text.fontSizeMax = size;
            }
            text.text = "";
            return text;
        }

        // ── O Descansar ×2 (D-404, D-408) ───────────────────────────────────────────────────────────────────────

        static bool EnsureRestDouble(Transform safeArea)
        {
            var view = Object.FindAnyObjectByType<RestScreen>(FindObjectsInactive.Include);
            var ad = safeArea.Find(AdSetup.ScreenName)?.GetComponent<SimulatedAdScreen>();
            if (view == null || ad == null) return false;
            var so = new SerializedObject(view);
            if (so.FindProperty("doubleButton").objectReferenceValue != null) return false;
            var confirm = so.FindProperty("confirmButton").objectReferenceValue as Button;
            var continueButton = so.FindProperty("continueButton").objectReferenceValue as Button;
            if (confirm == null || continueButton == null || !(confirm.transform.parent is RectTransform panel)) return false;
            var normal = Load(Wood("buttons/button_square_normal"));
            var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(UiSkinSetup.GameFontPath);

            // O modal cresce o tamanho da fileira; o CONTINUAR e o DESCANSAR sobem junto.
            float grow = DoubleRowHeight + DoubleRowGap;
            panel.sizeDelta += new Vector2(0f, grow);
            foreach (var rect in new[] { (RectTransform)confirm.transform, (RectTransform)continueButton.transform })
            {
                rect.anchoredPosition += new Vector2(0f, grow);
                EditorUtility.SetDirty(rect);
            }

            var go = new GameObject("Double", typeof(RectTransform), typeof(Image), typeof(Button), typeof(HorizontalLayoutGroup));
            go.transform.SetParent(panel, false);
            var goRect = (RectTransform)go.transform;
            goRect.anchorMin = goRect.anchorMax = goRect.pivot = new Vector2(0.5f, 0f);
            goRect.anchoredPosition = new Vector2(0f, DoubleBottom);
            goRect.sizeDelta = new Vector2(DoubleRowWidth, DoubleRowHeight);
            var image = go.GetComponent<Image>();
            image.sprite = normal;
            image.type = Image.Type.Sliced;
            var button = go.GetComponent<Button>();
            button.targetGraphic = image;
            button.transition = Selectable.Transition.SpriteSwap;
            button.spriteState = new SpriteState { pressedSprite = Load(Wood("buttons/button_square_pressed")) };
            var inner = go.GetComponent<HorizontalLayoutGroup>();
            inner.childAlignment = TextAnchor.MiddleCenter;
            inner.spacing = 4f;
            inner.childControlWidth = inner.childControlHeight = true;
            inner.childForceExpandWidth = inner.childForceExpandHeight = false;
            var tv = AssetDatabase.LoadAssetAtPath<Sprite>(AdSetup.AdIconPath);
            if (tv != null) HudSkinSetup.Icon(go.transform, tv, DoubleIconSize, layout: true);
            var label = Text(go.transform, "Label", BodyText, HudSkinSetup.LabelColor, TextAlignmentOptions.Center, font);

            GrayboxSetup.SetReferences(view, ("doubleButton", button), ("doubleLabel", label), ("rewardedAd", ad));
            EditorUtility.SetDirty(view);
            EditorUtility.SetDirty(panel);
            Debug.Log("[Setup] Descansar: a fileira \"×2 com anúncio\" embaixo do CONTINUAR e do DESCANSAR (M9o E2, D-408).");
            return true;
        }
    }
}
