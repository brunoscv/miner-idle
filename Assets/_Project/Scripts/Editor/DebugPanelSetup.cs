using MinersIdle.Game;
using MinersIdle.Presentation;
using MinersIdle.UI;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace MinersIdle.EditorTools
{
    /// <summary>
    /// Parte do <see cref="GrayboxSetup"/> para o painel de debug (M2 E5; compras desde o M3 E3; botão "Câmera" da descida
    /// desde o M6 E3), na cena Game já aberta:
    /// o EventSystem (sem ele nenhum botão recebe toque) e o painel com o botão "DBG" no canto de baixo. Os rótulos e os
    /// modelos de texto são dados da cena. Só cria o que falta; um painel de versão anterior (sem os botões de compra) é
    /// refeito do zero, porque é todo gerado aqui. Desde 2026-11-05 (D-147) os atalhos vão para os menus Loja, Efeitos e
    /// Caverna (<see cref="DebugMenu"/>), que abrem em cima como a câmera; os botões são os mesmos objetos, só mudam de pai.
    /// </summary>
    static class DebugPanelSetup
    {
        const string PanelName = "DebugPanel";

        /// <summary>Modelo das estatísticas (ver o Tooltip de <c>DebugPanel.statsFormat</c>).</summary>
        const string StatsFormat =
            "Semente {0}\nTempo ×{1} · {2} min de jogo\nGolpes {3} · Quebras {4}\nLascas/min {5}\n" +
            "Cristais {6}/{7} · Alvo #{8} · Descida {9} un"; // os toques e os dedos saíram com o toque (M9g, D-311)

        /// <summary>Modelo do nível e próximo custo das melhorias (ver o Tooltip de <c>DebugPanel.upgradesFormat</c>).</summary>
        /// <remarks>A Dupla e as Botas saíram no GDD v7 (D-136): os índices {6}–{9} ficam sem uso.</remarks>
        const string UpgradesFormat =
            "Picareta nv {0} (próx. {1}) · Velocidade nv {2} (próx. {3})\nMineração nv {4} (próx. {5}) · " +
            "Crítico nv {12} (próx. {13})";
        const string MaxedLabel = "máx.";

        /// <summary>Medição do M5 E5 (ver o Tooltip de <c>BuildInfoLabel.statsFormat</c>).</summary>
        const string FrameStatsFormat =
            "{0:0} fps (média {2:0})\n{1:1} min · lentos {3:0}\npior quadro {4:0} ms\nGC {5:0} quadros · {6:0} B";

        const float ContentHeight = 264f;
        // Marco 8b (E3, mockup aprovado): o DBG e o aviso do cálculo ficam acima da barra de baixo (Descansar e PASSAR).
        // M9g (E0, mockups do deslize): sobem de novo, acima da faixa da bomba (y 52 a 97); antes, y 54 e o painel em 74.
        // M9i E7 (D-340): a faixa foi para o fundo e o alto do conjunto de baixo passou de 97 para 99; sobem 2 px junto.
        static readonly Vector2 TogglePosition = new Vector2(6f, 102f);
        internal static readonly Vector2 WarningPosition = new Vector2(40f, 102f);
        const float ContentBottom = 122f;
        const float TopBand = 0.70f;      // estatísticas e diagnóstico acima disto
        const float ButtonsBand = 0.53f;  // botões abaixo disto (7 fileiras); melhorias no meio

        static readonly Color PanelColor = new Color(0f, 0f, 0f, 0.8f);
        static readonly Color ButtonColor = new Color32(0x3A, 0x2A, 0x1E, 0xFF);
        static readonly Color TextColor = new Color32(0xF5, 0xF7, 0xF8, 0xFF);

        /// <summary>
        /// Marco 8b (E3): o botão DBG, o painel aberto e o aviso do cálculo sobem para cima da barra de baixo, onde antes
        /// ficavam por baixo do Descansar. Só no build de teste (o painel some no release). Devolve se mudou algo.
        /// </summary>
        internal static bool LiftAboveTheBar(Transform safeArea)
        {
            var panel = safeArea.Find(PanelName);
            if (panel == null || !(panel.Find("Toggle") is RectTransform toggle) || toggle.anchoredPosition == TogglePosition)
                return false;

            toggle.anchoredPosition = TogglePosition;
            if (panel.Find("Content") is RectTransform content) content.anchoredPosition = new Vector2(0f, ContentBottom);
            if (panel.Find("CalcWarning") is RectTransform warning) warning.anchoredPosition = WarningPosition;
            EditorUtility.SetDirty(panel.gameObject);
            Debug.Log("[Setup] Botão DBG e aviso do cálculo acima da barra de baixo e da faixa da bomba (Marco 8b, M9g).");
            return true;
        }

        public static bool Ensure()
        {
            bool changed = EnsureEventSystem();

            var safeArea = GameObject.Find("SafeArea");
            if (safeArea == null) return changed;

            var existing = safeArea.transform.Find(PanelName);
            if (existing != null)
            {
                if (existing.Find("Content/Buttons/Camera") != null)
                    return UpdateStatsFormat(existing) | EnsureCaveButtons(existing) | EnsureMenus(existing) || changed;

                var oldInfo = existing.Find("Content/BuildInfo");
                if (oldInfo != null) oldInfo.SetParent(safeArea.transform, false);
                Object.DestroyImmediate(existing.gameObject);
                Debug.Log("[Setup] Painel de debug de versão anterior removido para ser refeito.");
            }

            var root = new GameObject(PanelName, typeof(RectTransform));
            root.transform.SetParent(safeArea.transform, false);
            Stretch((RectTransform)root.transform, Vector2.zero, Vector2.one);

            var toggle = CreateButton(root.transform, "Toggle", "DBG");
            var toggleRect = (RectTransform)toggle.transform;
            toggleRect.anchorMin = toggleRect.anchorMax = toggleRect.pivot = Vector2.zero;
            toggleRect.anchoredPosition = TogglePosition;
            toggleRect.sizeDelta = new Vector2(30f, 16f);

            var content = new GameObject("Content", typeof(RectTransform), typeof(Image));
            content.transform.SetParent(root.transform, false);
            var contentRect = (RectTransform)content.transform;
            contentRect.anchorMin = new Vector2(0f, 0f);
            contentRect.anchorMax = new Vector2(1f, 0f);
            contentRect.pivot = new Vector2(0.5f, 0f);
            contentRect.anchoredPosition = new Vector2(0f, ContentBottom);
            contentRect.sizeDelta = new Vector2(-8f, ContentHeight);
            content.GetComponent<Image>().color = PanelColor;

            var stats = GrayboxSetup.CreateHudText(content.transform, "Stats", "", 7f, TextColor,
                                                   new Vector2(0f, TopBand), new Vector2(0.64f, 1f));
            stats.alignment = TextAlignmentOptions.TopLeft;
            stats.margin = new Vector4(4f, 4f, 2f, 2f);

            var frameStats = root.AddComponent<FrameStats>();

            // O rótulo de diagnóstico do M1 (versão, resolução, Safe Area, FPS) volta aqui dentro; desde o M5 (E5) com a
            // medição de quadros lentos e GC.
            var buildInfo = safeArea.transform.Find("BuildInfo");
            if (buildInfo != null)
            {
                buildInfo.SetParent(content.transform, false);
                Stretch((RectTransform)buildInfo, new Vector2(0.64f, TopBand), new Vector2(1f, 1f));
                var label = buildInfo.GetComponent<TMP_Text>();
                label.fontSize = 7f;
                label.alignment = TextAlignmentOptions.TopRight;
                label.margin = new Vector4(2f, 4f, 4f, 2f);
                buildInfo.gameObject.SetActive(true);

                var info = buildInfo.GetComponent<BuildInfoLabel>();
                GrayboxSetup.SetReferences(info, ("frameStats", frameStats));
                var infoSo = new SerializedObject(info);
                infoSo.FindProperty("statsFormat").stringValue = FrameStatsFormat;
                infoSo.ApplyModifiedPropertiesWithoutUndo();
            }

            var upgrades = GrayboxSetup.CreateHudText(content.transform, "Upgrades", "", 7f, TextColor,
                                                      new Vector2(0f, ButtonsBand), new Vector2(1f, TopBand));
            upgrades.alignment = TextAlignmentOptions.TopLeft;
            upgrades.textWrappingMode = TextWrappingModes.Normal;
            upgrades.margin = new Vector4(4f, 2f, 4f, 2f);

            var grid = new GameObject("Buttons", typeof(RectTransform), typeof(GridLayoutGroup));
            grid.transform.SetParent(content.transform, false);
            Stretch((RectTransform)grid.transform, Vector2.zero, new Vector2(1f, ButtonsBand));
            var layout = grid.GetComponent<GridLayoutGroup>();
            layout.padding = new RectOffset(4, 4, 2, 4);
            layout.cellSize = new Vector2(82f, 16f);
            layout.spacing = new Vector2(3f, 3f);
            layout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            layout.constraintCount = 3;

            var panel = root.AddComponent<DebugPanel>();
            GrayboxSetup.SetReferences(panel,
                ("runner", Object.FindAnyObjectByType<MiningRunner>()),
                ("screenShake", Object.FindAnyObjectByType<ScreenShake>()),
                ("soundBoard", Object.FindAnyObjectByType<SoundBoard>()),
                ("toggleButton", toggle),
                ("content", content),
                ("stats", stats),
                ("speed1", CreateButton(grid.transform, "Speed1", "Tempo ×1")),
                ("speed5", CreateButton(grid.transform, "Speed5", "Tempo ×5")),
                ("speed20", CreateButton(grid.transform, "Speed20", "Tempo ×20")),
                ("spawnCrystal", CreateButton(grid.transform, "SpawnCrystal", "Gerar cristal")),
                ("breakTarget", CreateButton(grid.transform, "BreakTarget", "Quebrar alvo")),
                ("addShards", CreateButton(grid.transform, "AddShards", "+100 lascas")),
                ("restartSameSeed", CreateButton(grid.transform, "RestartSameSeed", "Reiniciar (mesma)")),
                ("restartNewSeed", CreateButton(grid.transform, "RestartNewSeed", "Reiniciar (nova)")),
                ("cameraButton", CreateButton(grid.transform, "Camera", "Câmera")),
                ("buyPickaxe", CreateButton(grid.transform, "BuyPickaxe", "Comprar Picareta")),
                ("buySpeed", CreateButton(grid.transform, "BuySpeed", "Comprar Velocidade")),
                ("buyMining", CreateButton(grid.transform, "BuyMining", "Comprar Mineração")),
                ("buyCritical", CreateButton(grid.transform, BuyCriticalName, BuyCriticalLabel)),
                ("saveNow", CreateButton(grid.transform, "SaveNow", "Salvar agora")),
                ("deleteSave", CreateButton(grid.transform, "DeleteSave", "Apagar save")),
                ("forceCritical", CreateButton(grid.transform, "ForceCritical", "Crítico sempre")),
                ("shake", CreateButton(grid.transform, "Shake", "Tremor on/off")),
                ("sound", CreateButton(grid.transform, "Sound", "Som on/off")),
                ("resetStats", CreateButton(grid.transform, "ResetStats", "Zerar medição")),
                ("fillCaveBreaks", CreateButton(grid.transform, "FillCaveBreaks", FillFloorLabel)),
                ("nextCave", CreateButton(grid.transform, "NextCave", NextFloorLabel)),
                ("lastCave", CreateButton(grid.transform, "LastCave", LastCaveLabel)),
                ("tenLevels", CreateButton(grid.transform, TenLevelsName, TenLevelsLabel)),
                ("cameraPanel", Object.FindAnyObjectByType<DescentCameraPanel>()),
                ("frameStats", frameStats),
                ("upgrades", upgrades));

            var serialized = new SerializedObject(panel);
            serialized.FindProperty("statsFormat").stringValue = StatsFormat;
            serialized.FindProperty("upgradesFormat").stringValue = UpgradesFormat;
            serialized.FindProperty("maxedLabel").stringValue = MaxedLabel;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            content.SetActive(false);
            EnsureMenus(root.transform);
            Debug.Log("[Setup] Painel de debug criado na cena Game.");
            return true;
        }

        // ── Menus (D-147) ────────────────────────────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Altura do DBG só com o tempo, as estatísticas e os botões dos menus: 5 fileiras desde o M9g (o 13º botão, Bomba);
        /// 4 desde o M7 (170 px e 0,47); antes, 150 px e 0,42 com 3.
        /// </summary>
        const float MenuContentHeight = 190f;
        const float MenuButtonsBand = 0.53f; // 5 fileiras de botões (100 px) abaixo disto; estatísticas acima

        /// <summary>Um menu: nome do objeto, nome e rótulo do botão no DBG, altura e os botões que moram nele, na ordem.</summary>
        static readonly (string name, string button, string label, float height, string[] buttons)[] Menus =
        {
            ("ShopMenu", "Shop", "Loja", 128f, new[]
            {
                "SpawnCrystal", "AddShards", "BuyPickaxe", "BuySpeed", "BuyMining", BuyCriticalName,
            }),
            ("EffectsMenu", "Effects", "Efeitos", 48f, new[] { "ForceCritical", "Shake", "Sound" }),
            // M9c E1: o menu do andar (o objeto continua "CaveMenu"), com os atalhos do Próximo Andar.
            ("CaveMenu", "Cave", FloorMenuLabel, FloorMenuHeight, new[]
            {
                "FillCaveBreaks", "NextCave", TenLevelsName, "LastCave", GoToFloorName, "BreakTarget", "SaveNow",
                "RestartSameSeed", "RestartNewSeed", "DeleteSave", "ResetStats",
            }),
            // Os botões dos Cálculos (E3b-3) nascem no próprio menu (CalculationsSetup), não vêm da grade do DBG.
            (CalcMenuName, "Calc", "Cálculos", CalcMenuHeight, System.Array.Empty<string>()),
            // Os do Dia (Marco 8b) também nascem no próprio menu (DayDebugSetup).
            (DayMenuName, "Day", "Dia", DayMenuHeight, System.Array.Empty<string>()),
            // E os do Estagiário (M7, InternDebugSetup), com o mesmo tamanho do Dia.
            (InternMenuName, "Intern", "Estagiário", DayMenuHeight, System.Array.Empty<string>()),
            // E os do Offline (M9 E1, OfflineDebugSetup): 3 fileiras de botões e a conta do último offline no alto.
            (OfflineMenuName, "Offline", "Offline", OfflineMenuHeight, System.Array.Empty<string>()),
            // E os do Bônus (M9b E1, BonusDebugSetup): os bônus ativos no alto e 4 fileiras de botões (o raro desde a E4).
            (BonusMenuName, "Bonus", "Bônus", BonusMenuHeight, System.Array.Empty<string>()),
            // E os da Bomba (M9g, BombSetup): 2 fileiras de botões.
            (BombMenuName, "Bomb", "Bomba", 48f, System.Array.Empty<string>()),
            // E os do Som (M10a E1, SoundSetup): a opção de agora no alto e um botão por som.
            (SoundsMenuName, "Sounds", "Som", SoundsMenuHeight, System.Array.Empty<string>()),
        };

        internal const string SoundsMenuName = "SoundsMenu";

        /// <summary>
        /// O menu Som (M10a E1): a opção de agora no alto (<see cref="SoundsTextHeight"/>) e 8 fileiras de botões (os 19
        /// sons, os 2 da música do E3, o "Tocar de novo" e o Fechar).
        /// </summary>
        internal const float SoundsMenuHeight = 185f;
        internal const float SoundsTextHeight = 26f;

        internal const string BombMenuName = "BombMenu";

        internal const string BonusMenuName = "BonusMenu";

        /// <summary>
        /// O menu Bônus (M9b): os bônus e a janela do raro no alto (<see cref="DayTextHeight"/>) e 8 fileiras de botões (o AD
        /// desde a E5, o contador do raro desde o M9e E1, os anúncios do Boost desde a E2).
        /// </summary>
        internal const float BonusMenuHeight = 196f;

        internal const string InternMenuName = "InternMenu";

        internal const string OfflineMenuName = "OfflineMenu";

        /// <summary>O menu Offline (M9): a conta do último offline no alto (<see cref="DayTextHeight"/>) e 3 fileiras de botões.</summary>
        internal const float OfflineMenuHeight = 100f;

        internal const string DayMenuName = "DayMenu";

        /// <summary>O menu Dia: o resumo do dia e das permanentes no alto (<see cref="DayTextHeight"/>) e 2 fileiras de botões.</summary>
        internal const float DayMenuHeight = 80f;
        internal const float DayTextHeight = 32f;

        internal const string CalcMenuName = "CalcMenu";

        /// <summary>O menu Cálculos: a linha da Picareta no alto (<see cref="CalcTextHeight"/>) e 4 fileiras de botões.</summary>
        internal const float CalcMenuHeight = 106f;
        internal const float CalcTextHeight = 24f;

        /// <summary>A ordem dos botões que ficam no DBG.</summary>
        static readonly string[] MainButtons =
        {
            "Speed1", "Speed5", "Speed20", "Camera", "Shop", "Effects", "Cave", "Calc", "Day", "Intern", "Offline", "Bonus", "Bomb",
            "Sounds", "Opening",
        };

        /// <summary>Altura da faixa do nível e custo das melhorias, no alto da Loja.</summary>
        const float ShopUpgradesHeight = 34f;

        /// <summary>
        /// Cria o que falta dos menus e põe neles os botões que ainda estão na grade do DBG (os de versões anteriores e os
        /// que algum passo do setup criou lá). Tira o "Comprar P. Dupla" (linha que saiu no GDD v7, D-136).
        /// </summary>
        static bool EnsureMenus(Transform panel)
        {
            var debugPanel = panel.GetComponent<DebugPanel>();
            var content = (RectTransform)panel.Find("Content");
            var grid = content != null ? content.Find("Buttons") : null;
            if (debugPanel == null || grid == null) return false;
            bool changed = false;

            var dupla = grid.Find("BuyDoublePickaxe");
            if (dupla != null)
            {
                Object.DestroyImmediate(dupla.gameObject);
                Debug.Log("[Setup] Painel de debug: \"Comprar P. Dupla\" removido (a Dupla saiu no GDD v7, D-136).");
                changed = true;
            }

            // M9g (D-311): o "Toques auto" saiu com o toque (estava na grade ou já no menu Efeitos).
            var autoTap = FindButton(panel, "AutoTap");
            if (autoTap != null)
            {
                Object.DestroyImmediate(autoTap.gameObject);
                Debug.Log("[Setup] Painel de debug: \"Toques auto\" removido (o toque saiu no M9g, D-311).");
                changed = true;
            }

            foreach (var (name, buttonName, label, height, buttons) in Menus)
            {
                var menu = panel.Find(name);
                if (menu == null)
                {
                    menu = CreateMenu(panel, name, height,
                                      name == "ShopMenu" ? ShopUpgradesHeight : name == CalcMenuName ? CalcTextHeight
                                      : name == SoundsMenuName ? SoundsTextHeight
                                      : name == DayMenuName || name == InternMenuName || name == OfflineMenuName || name == BonusMenuName
                                          ? DayTextHeight : 0f);
                    var open = CreateButton(grid, buttonName, label);
                    GrayboxSetup.SetReferences(debugPanel, (MenuField(name, "Button"), open),
                                               (MenuField(name, "Menu"), menu.GetComponent<DebugMenu>()));
                    Debug.Log($"[Setup] Painel de debug: menu \"{label}\" (D-147).");
                    changed = true;
                }

                var menuButtons = menu.Find("Content/Buttons");
                foreach (var b in buttons)
                {
                    var button = grid.Find(b);
                    if (button == null) continue;
                    button.SetParent(menuButtons, false);
                    changed = true;
                }
                // Na ordem da lista, com o Fechar por último.
                int index = 0;
                foreach (var b in buttons)
                {
                    var child = menuButtons.Find(b);
                    if (child != null) child.SetSiblingIndex(index++);
                }
                var close = menuButtons.Find("Close");
                if (close != null) close.SetAsLastSibling();
            }

            // O nível e o custo das melhorias vão para o alto da Loja.
            var upgrades = content.Find("Upgrades");
            var shopContent = panel.Find("ShopMenu/Content");
            if (upgrades != null && shopContent != null)
            {
                upgrades.SetParent(shopContent, false);
                var rect = (RectTransform)upgrades;
                rect.anchorMin = new Vector2(0f, 1f);
                rect.anchorMax = new Vector2(1f, 1f);
                rect.pivot = new Vector2(0.5f, 1f);
                rect.offsetMin = new Vector2(0f, -ShopUpgradesHeight);
                rect.offsetMax = Vector2.zero;
                changed = true;
            }

            for (int i = 0; i < MainButtons.Length; i++)
            {
                var child = grid.Find(MainButtons[i]);
                if (child != null && child.GetSiblingIndex() != i)
                {
                    child.SetSiblingIndex(i);
                    changed = true;
                }
            }

            // O DBG fica só com o tempo, as estatísticas e os botões dos menus.
            if (!Mathf.Approximately(content.sizeDelta.y, MenuContentHeight))
            {
                content.sizeDelta = new Vector2(content.sizeDelta.x, MenuContentHeight);
                Stretch((RectTransform)grid, Vector2.zero, new Vector2(1f, MenuButtonsBand));
                var stats = content.Find("Stats");
                if (stats != null) Stretch((RectTransform)stats, new Vector2(0f, MenuButtonsBand), new Vector2(0.64f, 1f));
                var info = content.Find("BuildInfo");
                if (info != null) Stretch((RectTransform)info, new Vector2(0.64f, MenuButtonsBand), new Vector2(1f, 1f));
                changed = true;
            }
            return changed;
        }

        /// <summary>"ShopMenu" + "Button" → "shopButton"; + "Menu" → "shopMenu" (os campos do DebugPanel).</summary>
        static string MenuField(string menuName, string suffix)
        {
            string stem = menuName.Substring(0, menuName.Length - "Menu".Length);
            return char.ToLowerInvariant(stem[0]) + stem.Substring(1) + suffix;
        }

        /// <summary>Um menu em cima da tela, logo abaixo do HUD, como os controles da câmera; o Fechar já vem na grade.</summary>
        static Transform CreateMenu(Transform panel, string name, float height, float textTop)
        {
            var root = new GameObject(name, typeof(RectTransform));
            root.transform.SetParent(panel, false);
            Stretch((RectTransform)root.transform, Vector2.zero, Vector2.one);

            var content = new GameObject("Content", typeof(RectTransform), typeof(Image));
            content.transform.SetParent(root.transform, false);
            var contentRect = (RectTransform)content.transform;
            contentRect.anchorMin = new Vector2(0f, 1f);
            contentRect.anchorMax = new Vector2(1f, 1f);
            contentRect.pivot = new Vector2(0.5f, 1f);
            contentRect.anchoredPosition = new Vector2(0f, -42f); // logo abaixo do HUD, como a câmera
            contentRect.sizeDelta = new Vector2(-8f, height);
            content.GetComponent<Image>().color = PanelColor; // recebe raycast: tocar no menu não vira toque no jogo

            var grid = new GameObject("Buttons", typeof(RectTransform), typeof(GridLayoutGroup));
            grid.transform.SetParent(content.transform, false);
            var gridRect = (RectTransform)grid.transform;
            Stretch(gridRect, Vector2.zero, Vector2.one);
            gridRect.offsetMax = new Vector2(0f, -textTop);
            var layout = grid.GetComponent<GridLayoutGroup>();
            layout.padding = new RectOffset(4, 4, 4, 4);
            layout.cellSize = new Vector2(82f, 16f);
            layout.spacing = new Vector2(3f, 3f);
            layout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            layout.constraintCount = 3;

            var close = CreateButton(grid.transform, "Close", "Fechar");
            var menu = root.AddComponent<DebugMenu>();
            GrayboxSetup.SetReferences(menu, ("content", content), ("close", close));
            return root.transform;
        }

        /// <summary>Um botão do painel onde quer que esteja (na grade do DBG ou já dentro de um menu).</summary>
        static Transform FindButton(Transform panel, string name)
        {
            var inGrid = panel.Find("Content/Buttons/" + name);
            if (inGrid != null) return inGrid;
            foreach (var menu in Menus)
            {
                var inMenu = panel.Find($"{menu.name}/Content/Buttons/{name}");
                if (inMenu != null) return inMenu;
            }
            return null;
        }

        /// <summary>
        /// O modelo das estatísticas mudou (M6 E2: lote → distância descida; 2026-11-01: o diagnóstico do toque, D-118);
        /// atualiza o texto da cena.
        /// </summary>
        static bool UpdateStatsFormat(Transform panel)
        {
            var serialized = new SerializedObject(panel.GetComponent<DebugPanel>());
            var format = serialized.FindProperty("statsFormat");
            if (format.stringValue == StatsFormat) return false;

            format.stringValue = StatsFormat;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            Debug.Log("[Setup] Estatísticas do painel de debug atualizadas (diagnóstico do toque).");
            return true;
        }

        /// <summary>
        /// M8 (E1): "Encher 100 cristais" e "Próxima caverna" no fim da grade, e o Letrado nas melhorias; E3: "Caverna 10
        /// (fim)", ao lado deles.
        /// </summary>
        static bool EnsureCaveButtons(Transform panel)
        {
            bool changed = false;
            var serialized = new SerializedObject(panel.GetComponent<DebugPanel>());
            var format = serialized.FindProperty("upgradesFormat");
            if (format.stringValue != UpgradesFormat)
            {
                format.stringValue = UpgradesFormat;
                serialized.ApplyModifiedPropertiesWithoutUndo();
                changed = true;
            }

            var grid = panel.Find("Content/Buttons");
            if (grid == null) return changed;

            if (FindButton(panel, "FillCaveBreaks") == null)
            {
                GrayboxSetup.SetReferences(panel.GetComponent<DebugPanel>(),
                    ("fillCaveBreaks", CreateButton(grid, "FillCaveBreaks", FillFloorLabel)),
                    ("nextCave", CreateButton(grid, "NextCave", NextFloorLabel)));
                Debug.Log("[Setup] Painel de debug: atalhos das cavernas (M8).");
                changed = true;
            }

            // E3b do M8: o Comprar Botas (linha desligada desde o GDD v5) vira Comprar Crítico, no mesmo lugar.
            var boots = grid.Find("BuyBoots");
            if (FindButton(panel, BuyCriticalName) == null && boots != null)
            {
                boots.name = BuyCriticalName;
                boots.GetComponentInChildren<TMP_Text>().text = BuyCriticalLabel;
                GrayboxSetup.SetReferences(panel.GetComponent<DebugPanel>(), ("buyCritical", boots.GetComponent<Button>()));
                Debug.Log("[Setup] Painel de debug: Comprar Crítico no lugar de Comprar Botas (E3b do M8).");
                changed = true;
            }

            // M8 (E3): o atalho do fim da descida.
            if (FindButton(panel, "LastCave") == null)
            {
                GrayboxSetup.SetReferences(panel.GetComponent<DebugPanel>(),
                    ("lastCave", CreateButton(grid, "LastCave", LastCaveLabel)));
                Debug.Log("[Setup] Painel de debug: atalho da última caverna (M8).");
                changed = true;
            }

            // E3b-2 do M8 (D-129): os 100 níveis do v7. O fim vira "Nível 100 (fim)" e entra o "+10 níveis", para ver os biomas.
            var lastCaveLabel = FindButton(panel, "LastCave")?.GetComponentInChildren<TMP_Text>();
            if (lastCaveLabel != null && lastCaveLabel.text != LastCaveLabel)
            {
                lastCaveLabel.text = LastCaveLabel;
                changed = true;
            }
            if (FindButton(panel, TenLevelsName) == null)
            {
                GrayboxSetup.SetReferences(panel.GetComponent<DebugPanel>(),
                    ("tenLevels", CreateButton(grid, TenLevelsName, TenLevelsLabel)));
                Debug.Log("[Setup] Painel de debug: \"Nível 100 (fim)\" e \"+10 níveis\" (E3b-2 do M8).");
                changed = true;
            }
            return EnsureFloorButtons(panel) || changed;
        }

        /// <summary>
        /// M9c E1 (GDD v8): os atalhos do andar moram no menu Andar (o "Caverna" de antes, D-147): Encher a barra, Próximo
        /// andar, +10 andares, Andar 100 e o "Ir ao andar…" novo. Vêm da Loja (onde estavam) e trocam de rótulo; a ordem
        /// fica com o <see cref="EnsureMenus"/>, que roda depois.
        /// </summary>
        static bool EnsureFloorButtons(Transform panel)
        {
            bool changed = false;
            var debugPanel = panel.GetComponent<DebugPanel>();
            var floorButtons = panel.Find("CaveMenu/Content/Buttons");
            if (floorButtons == null) return false;

            foreach (var name in new[] { "FillCaveBreaks", TenLevelsName, "LastCave" })
            {
                var button = panel.Find("ShopMenu/Content/Buttons/" + name);
                if (button == null) continue;
                button.SetParent(floorButtons, false);
                changed = true;
            }

            if (FindButton(panel, GoToFloorName) == null)
            {
                GrayboxSetup.SetReferences(debugPanel, ("goToFloor", CreateButton(floorButtons, GoToFloorName, "Ir ao andar 5")));
                changed = true;
            }
            var so = new SerializedObject(debugPanel);
            var format = so.FindProperty("goToFloorFormat");
            if (format.stringValue != GoToFloorFormat)
            {
                format.stringValue = GoToFloorFormat;
                so.ApplyModifiedPropertiesWithoutUndo();
                changed = true;
            }

            foreach (var (name, label) in new[] { ("FillCaveBreaks", FillFloorLabel), ("NextCave", NextFloorLabel),
                                                  (TenLevelsName, TenLevelsLabel), ("LastCave", LastCaveLabel) })
            {
                var text = FindButton(panel, name)?.GetComponentInChildren<TMP_Text>();
                if (text == null || text.text == label) continue;
                text.text = label;
                changed = true;
            }

            var open = panel.Find("Content/Buttons/Cave")?.GetComponentInChildren<TMP_Text>();
            if (open != null && open.text != FloorMenuLabel)
            {
                open.text = FloorMenuLabel;
                changed = true;
            }
            var content = (RectTransform)panel.Find("CaveMenu/Content");
            if (content != null && !Mathf.Approximately(content.sizeDelta.y, FloorMenuHeight))
            {
                content.sizeDelta = new Vector2(content.sizeDelta.x, FloorMenuHeight);
                changed = true;
            }

            if (changed) Debug.Log("[Setup] Painel de debug: menu Andar com Encher a barra, Próximo andar, +10 andares, Andar 100 " +
                                   "e Ir ao andar… (M9c E1).");
            return changed;
        }

        const string FloorMenuLabel = "Andar";
        /// <summary>O menu Andar: 7 fileiras de 3 botões (com a Transição, a Transição curta, M9c E2, o Recorde e o Auto, M9c
        /// E3, a Barra de vida e os Estágios, M9f, o Cristal com terra, M9m E3, a Parede na descida e o Quebrar parede, M9m E7,
        /// a Parede de cristal com terra, M9m A4, o Tier 2, o Tier 3 e os Tiers, M9p E1, e o Fechar).</summary>
        const float FloorMenuHeight = 188f;
        const string FillFloorLabel = "Encher a barra";
        const string NextFloorLabel = "Próximo andar";
        const string GoToFloorName = "GoToFloor";
        const string GoToFloorFormat = "Ir ao andar {0}";
        const string LastCaveLabel = "Andar 100 (fim)";
        const string TenLevelsName = "TenLevels";
        const string TenLevelsLabel = "+10 andares";
        const string BuyCriticalName = "BuyCritical";
        const string BuyCriticalLabel = "Comprar Crítico";

        internal static bool EnsureEventSystem()
        {
            if (Object.FindAnyObjectByType<EventSystem>() != null) return false;

            var go = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            go.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();
            Debug.Log("[Setup] EventSystem (Input System) criado na cena aberta.");
            return true;
        }

        internal static Button CreateButton(Transform parent, string name, string label)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            go.GetComponent<Image>().color = ButtonColor;
            GrayboxSetup.CreateHudText(go.transform, "Label", label, 7f, TextColor, Vector2.zero, Vector2.one);
            return go.GetComponent<Button>();
        }

        internal static void Stretch(RectTransform rect, Vector2 anchorMin, Vector2 anchorMax)
        {
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }
    }
}
