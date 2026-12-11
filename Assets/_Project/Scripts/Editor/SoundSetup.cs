using System.Collections.Generic;
using System.IO;
using System.Text;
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
    /// M10a E1 (D-426…D-433): os sons de verdade. Configura a importação dos arquivos em <c>Assets/_Vendor/Audio</c>
    /// (efeitos curtos: mono, descomprimidos na memória, ADPCM), monta o <see cref="SoundCatalog"/> a partir da tabela abaixo
    /// (a fonte da verdade: a escolha do Bruno muda a opção de fábrica aqui), liga o catálogo ao <see cref="SoundBoard"/> e
    /// cria o DBG → Som (<see cref="SoundDebug"/>). Idempotente.
    /// <para>A primeira versão (2026-12-11) foi escolhida pelos nomes e pela duração dos arquivos; o golpe é a escolha do
    /// Bruno (os 5 <c>impactMetal_heavy</c> do Kenney, em sequência, ou um só pelo DBG). Os sons novos (do
    /// <see cref="Sfx.TierBreak"/> em diante) já têm opções para ouvir no DBG; a E2 liga cada um no evento dele.</para>
    /// </summary>
    static class SoundSetup
    {
        const string VendorFolder = "Assets/_Vendor/Audio";
        const string CatalogPath = "Assets/_Project/Data/SoundCatalog.asset";
        const string ReplayName = "SoundReplay", ReplayLabel = "Tocar de novo";

        const string Impact = "KenneyImpact/", Ui = "KenneyInterface/", Rpg = "KenneyRpg/", Retro = "Juhani512/";

        /// <summary>Uma opção: o nome no DBG e as variações (caminhos dentro de <see cref="VendorFolder"/>).</summary>
        static (string name, string[] files) O(string name, params string[] files) => (name, files);

        static string[] Range(string prefix, string stem, int from, int to, string extension)
        {
            var list = new List<string>();
            for (int i = from; i <= to; i++) list.Add($"{prefix}{stem}{i:000}{extension}");
            return list.ToArray();
        }

        /// <summary>
        /// Os sons, na ordem do <see cref="Sfx"/>: o nome curto (DBG), o volume, se as variações vão em sequência e as opções
        /// (a primeira é a de fábrica). Volumes de partida: o golpe e os botões mais baixos (tocam muito).
        /// </summary>
        static readonly (Sfx sfx, string label, float volume, bool sequence, (string name, string[] files)[] options)[] Table =
        {
            // 2026-12-11 (terceiro teste): os dois candidatos do Bruno, achados no tocador de sons; o primeiro de fábrica.
            // O metal pesado (a escolha de antes) fica de opção.
            (Sfx.Hit, "Golpe", 0.7f, true, new[]
            {
                O("pancada 3", Retro + "sfx_damage_hit3.wav"),
                O("soco 1", Retro + "sfx_wpn_punch1.wav"),
                O("metal pesado (todos)", Range(Impact, "impactMetal_heavy_", 0, 4, ".ogg")),
                O("metal pesado 0", Impact + "impactMetal_heavy_000.ogg"),
                O("metal pesado 1", Impact + "impactMetal_heavy_001.ogg"),
                O("metal pesado 2", Impact + "impactMetal_heavy_002.ogg"),
                O("metal pesado 3", Impact + "impactMetal_heavy_003.ogg"),
                O("metal pesado 4", Impact + "impactMetal_heavy_004.ogg"),
            }),
            // 2026-12-11: os agudos de 8 bits ficaram horríveis em cima do golpe (Bruno); agora metal e sino do Kenney.
            (Sfx.Critical, "Crítico", 0.7f, false, new[]
            {
                O("metal leve (todos)", Range(Impact, "impactMetal_light_", 0, 4, ".ogg")),
                O("sino curto", Impact + "impactBell_heavy_004.ogg"),
                O("prato leve", Impact + "impactPlate_light_000.ogg"),
                O("metal médio", Impact + "impactMetal_medium_000.ogg"),
            }),
            // 2026-12-11: o vidro pesado ficou ruim (Bruno); agora o vidro curto da Interface, mais "cristal".
            (Sfx.Break, "Quebra", 0.9f, false, new[]
            {
                O("cristal", Ui + "glass_001.ogg"),
                O("vidrinhos (todos)", Ui + "glass_002.ogg", Ui + "glass_003.ogg", Ui + "glass_005.ogg", Ui + "glass_006.ogg"),
                O("cristal longo", Ui + "glass_004.ogg"),
                O("sino médio", Impact + "impactBell_heavy_003.ogg"),
                O("lata (todos)", Range(Impact, "impactTin_medium_", 0, 4, ".ogg")),
            }),
            // 2026-12-11: a moeda de 8 bits ficou ruim (Bruno); agora mais curta e mais "de verdade".
            (Sfx.Purchase, "Compra", 0.8f, false, new[]
            {
                O("moedas na mão", Rpg + "handleCoins2.ogg"),
                O("moeda curta", Retro + "sfx_coin_single2.wav"),
                O("moeda dupla 4", Retro + "sfx_coin_double4.wav"),
                O("bolsinha", Rpg + "handleSmallLeather.ogg"),
                O("pingo", Ui + "drop_002.ogg"),
            }),
            (Sfx.Milestone, "Marco", 0.8f, false, new[]
            {
                O("fanfarra 3", Retro + "sfx_sounds_fanfare3.wav"),
                O("fanfarra 2", Retro + "sfx_sounds_fanfare2.wav"),
                O("power-up 1", Retro + "sfx_sounds_powerup1.wav"),
                O("power-up 5", Retro + "sfx_sounds_powerup5.wav"),
            }),
            // 2026-12-11: a queda de 8 bits ficou ruim (Bruno); agora a madeira da mina rangendo e o baque.
            (Sfx.FloorDown, "Descida", 0.9f, false, new[]
            {
                O("madeira rangendo", Rpg + "creak1.ogg"),
                O("rangido longo", Rpg + "creak2.ogg"),
                O("baque na madeira (todos)", Range(Impact, "impactWood_heavy_", 0, 4, ".ogg")),
                O("portal 3", Retro + "sfx_movement_portal3.wav"),
                O("queda 3", Retro + "sfx_sounds_falling3.wav"),
            }),
            // 2026-12-11 (terceiro teste): a escolha do Bruno de fábrica; a "curta forte 4" (aprovada antes) fica de opção.
            (Sfx.Explosion, "Explosão", 1f, false, new[]
            {
                O("dano 3", Retro + "sfx_sounds_damage3.wav"),
                O("curta forte 4", Retro + "sfx_exp_short_hard4.wav"),
                O("curta forte 12", Retro + "sfx_exp_short_hard12.wav"),
                O("curta suave 1", Retro + "sfx_exp_short_soft1.wav"),
                O("média 1", Retro + "sfx_exp_medium1.wav"),
            }),
            (Sfx.TierBreak, "Tier 2/3", 1f, false, new[]
            {
                O("vidro pesado longo", Impact + "impactGlass_heavy_001.ogg", Impact + "impactGlass_heavy_004.ogg"),
                O("vidro médio", Range(Impact, "impactGlass_medium_", 0, 4, ".ogg")),
                O("8 bits", Retro + "sfx_sounds_impact10.wav"),
            }),
            (Sfx.BombThrow, "Lançar", 0.8f, false, new[]
            {
                O("assobio", Retro + "sfx_wpn_grenadewhistle1.wav"),
                O("pulo 6", Retro + "sfx_movement_jump6.wav"),
                O("faca", Rpg + "drawKnife1.ogg"),
            }),
            (Sfx.BombReady, "Bomba pronta", 0.7f, false, new[]
            {
                O("bong", Ui + "bong_001.ogg"),
                O("pluck", Ui + "pluck_002.ogg"),
                O("power-up 3", Retro + "sfx_sounds_powerup3.wav"),
            }),
            (Sfx.WallBreak, "Parede", 1f, false, new[]
            {
                O("mineração", Range(Impact, "impactMining_", 0, 4, ".ogg")),
                O("explosão suave", Retro + "sfx_exp_short_soft3.wav"),
                O("8 bits", Retro + "sfx_sounds_impact11.wav"),
            }),
            (Sfx.Button, "Botão", 0.6f, false, new[]
            {
                O("clique", Ui + "click_001.ogg"),
                O("seleção", Ui + "select_001.ogg"),
                O("tique", Ui + "tick_001.ogg"),
                O("8 bits", Retro + "sfx_menu_select1.wav"),
            }),
            // 2026-12-11 (terceiro teste): o "tique 4" do Bruno no abrir e no fechar.
            (Sfx.WindowOpen, "Abrir", 0.6f, false, new[]
            {
                O("tique 4", Ui + "tick_004.ogg"),
                O("abrir", Ui + "open_001.ogg"),
                O("maximizar", Ui + "maximize_001.ogg"),
                O("8 bits", Retro + "sfx_menu_move1.wav"),
            }),
            (Sfx.WindowClose, "Fechar", 0.6f, false, new[]
            {
                O("tique 4", Ui + "tick_004.ogg"),
                O("fechar", Ui + "close_001.ogg"),
                O("minimizar", Ui + "minimize_001.ogg"),
                O("8 bits", Retro + "sfx_menu_move2.wav"),
            }),
            (Sfx.CardPick, "Carta", 0.8f, false, new[]
            {
                O("confirmação 1", Ui + "confirmation_001.ogg"),
                O("confirmação 3", Ui + "confirmation_003.ogg"),
                O("power-up 5", Retro + "sfx_sounds_powerup5.wav"),
            }),
            (Sfx.MilestoneUnlocked, "Liberou", 0.9f, false, new[]
            {
                O("fanfarra 1", Retro + "sfx_sounds_fanfare1.wav"),
                O("power-up 10", Retro + "sfx_sounds_powerup10.wav"),
                O("confirmação 2", Ui + "confirmation_002.ogg"),
            }),
            (Sfx.Collect, "COLETAR", 0.9f, false, new[]
            {
                O("moedas na mão", Rpg + "handleCoins.ogg"),
                O("cascata 1", Retro + "sfx_coin_cluster1.wav"),
                O("cascata 3", Retro + "sfx_coin_cluster3.wav"),
            }),
            (Sfx.Rest, "Descansar", 0.8f, false, new[]
            {
                O("porta fechando", Rpg + "doorClose_1.ogg"),
                O("pausa 5", Retro + "sfx_sounds_pause5_in.wav"),
                O("pausa 7", Retro + "sfx_sounds_pause7_in.wav"),
            }),
            (Sfx.Denied, "Sem saldo", 0.7f, false, new[]
            {
                O("erro 4", Ui + "error_004.ogg"),
                O("erro 8", Ui + "error_008.ogg"),
                O("negativo 1", Retro + "sfx_sounds_negative1.wav"),
            }),
        };

        public static bool EnsureInScene()
        {
            if (!AssetDatabase.IsValidFolder(VendorFolder)) return false;
            int configured = ConfigureImporters();
            if (configured > 0) Debug.Log($"[Setup] Sons: {configured} arquivos importados como efeito (mono, ADPCM, na memória).");

            var catalog = EnsureCatalog();
            bool changed = false;
            var board = Object.FindAnyObjectByType<SoundBoard>(FindObjectsInactive.Include);
            if (board != null && catalog != null && board.Catalog != catalog)
            {
                GrayboxSetup.SetReferences(board, ("catalog", catalog));
                Debug.Log("[Setup] Sons: o SoundBoard toca do catálogo (M10a E1).");
                changed = true;
            }
            changed |= EnsureDebugMenu(board);
            changed |= EnsureDenied(board);
            changed |= EnsureWindowSounds(board);
            changed |= EnsureButtonSounds(board);
            changed |= EnsureUnlockedSound(board);
            changed |= EnsureMusic(board);
            return changed;
        }

        /// <summary>Efeitos curtos: mono, descomprimidos ao carregar (tocam sem atraso), em ADPCM. Devolve quantos mudou.</summary>
        static int ConfigureImporters()
        {
            int count = 0;
            foreach (var guid in AssetDatabase.FindAssets("t:AudioClip", new[] { VendorFolder }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (path.StartsWith(MusicFolder + "/")) continue; // a música tem a importação dela (E3)
                if (!(AssetImporter.GetAtPath(path) is AudioImporter importer)) continue;
                var settings = importer.defaultSampleSettings;
                if (importer.forceToMono && !importer.loadInBackground
                    && settings.loadType == AudioClipLoadType.DecompressOnLoad
                    && settings.compressionFormat == AudioCompressionFormat.ADPCM && settings.preloadAudioData)
                    continue;
                importer.forceToMono = true;
                importer.loadInBackground = false;
                settings.loadType = AudioClipLoadType.DecompressOnLoad;
                settings.compressionFormat = AudioCompressionFormat.ADPCM;
                settings.preloadAudioData = true;
                importer.defaultSampleSettings = settings;
                importer.SaveAndReimport();
                count++;
            }
            return count;
        }

        /// <summary>O catálogo igual à tabela (refeito só quando ela muda; arquivo que falta é avisado e fica de fora).</summary>
        static SoundCatalog EnsureCatalog()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<SoundCatalog>(CatalogPath);
            bool created = false;
            if (catalog == null)
            {
                catalog = ScriptableObject.CreateInstance<SoundCatalog>();
                AssetDatabase.CreateAsset(catalog, CatalogPath);
                created = true;
            }

            var entries = new List<SoundCatalog.Entry>();
            var missing = new List<string>();
            foreach (var (sfx, label, volume, sequence, options) in Table)
            {
                var built = new List<SoundCatalog.Option>();
                foreach (var (name, files) in options)
                {
                    var clips = new List<AudioClip>();
                    foreach (var file in files)
                    {
                        var clip = AssetDatabase.LoadAssetAtPath<AudioClip>($"{VendorFolder}/{file}");
                        if (clip != null) clips.Add(clip);
                        else missing.Add(file);
                    }
                    if (clips.Count > 0) built.Add(new SoundCatalog.Option(name, clips.ToArray()));
                }
                entries.Add(new SoundCatalog.Entry(sfx, label, volume, sequence, built.ToArray(), 0));
            }
            foreach (var file in missing) Debug.LogWarning($"[Setup] Sons: falta o arquivo {VendorFolder}/{file}.");

            if (!created && Signature(catalog.Entries) == Signature(entries)) return catalog;
            catalog.SetEntriesFromSetup(entries.ToArray());
            EditorUtility.SetDirty(catalog);
            AssetDatabase.SaveAssets();
            Debug.Log($"[Setup] Sons: catálogo com {entries.Count} sons (M10a E1).");
            return catalog;
        }

        static string Signature(IReadOnlyList<SoundCatalog.Entry> entries)
        {
            var text = new StringBuilder();
            foreach (var entry in entries)
            {
                if (entry == null) continue;
                text.Append(entry.Sfx).Append('|').Append(entry.Label).Append('|').Append(entry.Volume).Append('|')
                    .Append(entry.Sequence).Append('|').Append(entry.Chosen).Append('{');
                foreach (var option in entry.Options)
                {
                    text.Append(option.Name).Append(':');
                    foreach (var clip in option.Clips) text.Append(AssetDatabase.GetAssetPath(clip)).Append(',');
                    text.Append(';');
                }
                text.Append('}');
            }
            return text.ToString();
        }

        /// <summary>O DBG → Som: o texto da opção no alto, um botão por som, "Tocar de novo" e o Fechar por último.</summary>
        static bool EnsureDebugMenu(SoundBoard board)
        {
            var debugPanel = Object.FindAnyObjectByType<DebugPanel>(FindObjectsInactive.Include);
            var menu = debugPanel != null ? debugPanel.transform.Find(DebugPanelSetup.SoundsMenuName) : null;
            var grid = menu != null ? menu.Find("Content/Buttons") : null;
            if (grid == null || board == null || menu.GetComponent<SoundDebug>() != null) return false;

            var buttons = new Button[SfxSynth.Count];
            for (int i = 0; i < buttons.Length; i++)
            {
                var sfx = (Sfx)i;
                string label = i < Table.Length ? Table[i].label : sfx.ToString();
                buttons[i] = DebugPanelSetup.CreateButton(grid, "Sound" + sfx, label);
            }
            var replay = DebugPanelSetup.CreateButton(grid, ReplayName, ReplayLabel);
            grid.Find("Close")?.SetAsLastSibling();

            var content = menu.Find("Content");
            var info = GrayboxSetup.CreateHudText(content, "Info", "", 7f, Color.white, new Vector2(0f, 1f), new Vector2(1f, 1f));
            var infoRect = (RectTransform)info.transform;
            infoRect.pivot = new Vector2(0.5f, 1f);
            infoRect.offsetMin = new Vector2(0f, -DebugPanelSetup.SoundsTextHeight);
            infoRect.offsetMax = Vector2.zero;
            info.alignment = TextAlignmentOptions.TopLeft;
            info.margin = new Vector4(4f, 3f, 4f, 0f);

            var debug = menu.gameObject.AddComponent<SoundDebug>();
            GrayboxSetup.SetReferences(debug, ("soundBoard", board), ("replayButton", replay), ("info", info));
            var so = new SerializedObject(debug);
            var array = so.FindProperty("buttons");
            array.arraySize = buttons.Length;
            for (int i = 0; i < buttons.Length; i++) array.GetArrayElementAtIndex(i).objectReferenceValue = buttons[i];
            so.ApplyModifiedPropertiesWithoutUndo();
            Debug.Log("[Setup] Painel de debug: menu Som com um botão por som (M10a E1).");
            return true;
        }

        /// <summary>O "sem saldo" nas lojas (o toque num botão de compra apagado), M10a 2026-12-11.</summary>
        static bool EnsureDenied(SoundBoard board)
        {
            if (board == null) return false;
            bool changed = false;
            foreach (var view in new MonoBehaviour[]
                     {
                         Object.FindAnyObjectByType<ShopView>(FindObjectsInactive.Include),
                         Object.FindAnyObjectByType<RestShopScreen>(FindObjectsInactive.Include),
                         Object.FindAnyObjectByType<QuickShopView>(FindObjectsInactive.Include),
                     })
            {
                if (view == null) continue;
                var property = new SerializedObject(view).FindProperty("soundBoard");
                if (property == null || property.objectReferenceValue == board) continue;
                GrayboxSetup.SetReferences(view, ("soundBoard", board));
                changed = true;
            }
            if (changed) Debug.Log("[Setup] Sons: \"sem saldo\" nas lojas (M10a).");
            return changed;
        }

        /// <summary>
        /// O abrir e o fechar das janelas (M10a 2026-12-11): um <see cref="WindowSound"/> no objeto "screen" de cada tela
        /// do Voltar. O raro fica de fora: já abre com o som de marco.
        /// </summary>
        static bool EnsureWindowSounds(SoundBoard board)
        {
            if (board == null) return false;
            int added = 0;
            foreach (var behaviour in Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include))
            {
                if (!(behaviour is IBackHandler) || behaviour is RareWindowView) continue;
                var screen = new SerializedObject(behaviour).FindProperty("screen")?.objectReferenceValue as GameObject;
                if (screen == null || screen.GetComponent<WindowSound>() != null) continue;
                var sound = screen.AddComponent<WindowSound>();
                GrayboxSetup.SetReferences(sound, ("soundBoard", board));
                added++;
            }
            if (added > 0) Debug.Log($"[Setup] Sons: abrir e fechar em {added} janelas (M10a).");
            return added > 0;
        }

        /// <summary>
        /// E2: o clique em todo botão da cena (um <see cref="ButtonSound"/> em cada), menos os do DBG e da abertura. As
        /// linhas das lojas nascem no Play (prefab) e já têm a compra e o "sem saldo".
        /// </summary>
        static bool EnsureButtonSounds(SoundBoard board)
        {
            if (board == null) return false;
            var debugPanel = Object.FindAnyObjectByType<DebugPanel>(FindObjectsInactive.Include);
            int added = 0;
            foreach (var button in Object.FindObjectsByType<Button>(FindObjectsInactive.Include))
            {
                if (button.GetComponent<ButtonSound>() != null) continue;
                if (debugPanel != null && button.transform.IsChildOf(debugPanel.transform)) continue;
                if (button.GetComponentInParent<OpeningScreens>(true) != null) continue;
                var sound = button.gameObject.AddComponent<ButtonSound>();
                GrayboxSetup.SetReferences(sound, ("soundBoard", board), ("target", button));
                added++;
            }
            if (added > 0) Debug.Log($"[Setup] Sons: clique em {added} botões (M10a E2).");
            return added > 0;
        }

        /// <summary>E2: o "Liberou: …" da placa do andar toca o som de liberar.</summary>
        static bool EnsureUnlockedSound(SoundBoard board)
        {
            var banner = Object.FindAnyObjectByType<CaveBanner>(FindObjectsInactive.Include);
            if (banner == null || board == null) return false;
            var property = new SerializedObject(banner).FindProperty("sound");
            if (property == null || property.objectReferenceValue == board) return false;
            GrayboxSetup.SetReferences(banner, ("sound", board));
            Debug.Log("[Setup] Sons: o \"Liberou\" da placa do andar (M10a E2).");
            return true;
        }

        // ── E3: a música (D-426, D-427, D-428) ─────────────────────────────────────────────────────────────────────

        const string MusicFolder = VendorFolder + "/Music";
        const string RestMusicPath = MusicFolder + "/old_tower_inn.mp3";
        const string MusicName = "Music";

        /// <summary>
        /// D-426: uma faixa por grupo de biomas (do primeiro ao último, contando do 1). É a fonte da verdade: o setup põe a
        /// faixa em cada <see cref="BiomeDefinition"/> do grupo. Todas CC0 do OpenGameArt (2026-12-11, conferidas na página).
        /// </summary>
        static readonly (int from, int to, string file, string name)[] BiomeMusic =
        {
            (1, 3, "minstrel_dance.mp3", "Minstrel Dance"),          // Entrada, Galeria, Veio: alegre
            (4, 6, "bards_tale.mp3", "The Bard's Tale"),             // Zona metálica, Câmara, Fenda cristalina: misteriosa
            (7, 8, "perilous_dungeon.mp3", "Perilous Dungeon"),      // Profundidade térmica, Abismo: tensa
            (9, 10, "lava_dungeon.mp3", "Lava Dungeon"),             // Núcleo, Coração do vulcão: épica
        };

        static bool EnsureMusic(SoundBoard board)
        {
            if (board == null) return false;
            ConfigureMusicImporter(RestMusicPath);
            foreach (var group in BiomeMusic) ConfigureMusicImporter($"{MusicFolder}/{group.file}");
            var rest = AssetDatabase.LoadAssetAtPath<AudioClip>(RestMusicPath);
            if (AssetDatabase.LoadAssetAtPath<AudioClip>($"{MusicFolder}/{BiomeMusic[0].file}") == null) return false;

            var stage = Object.FindAnyObjectByType<DescentStage>(FindObjectsInactive.Include);
            var biomesProperty = stage != null ? new SerializedObject(stage).FindProperty("biomes") : null;
            if (biomesProperty == null) return false;
            var biomes = new BiomeDefinition[biomesProperty.arraySize];
            for (int i = 0; i < biomes.Length; i++)
                biomes[i] = biomesProperty.GetArrayElementAtIndex(i).objectReferenceValue as BiomeDefinition;

            bool changed = false;
            foreach (var (from, to, file, name) in BiomeMusic)
            {
                var clip = AssetDatabase.LoadAssetAtPath<AudioClip>($"{MusicFolder}/{file}");
                if (clip == null)
                {
                    Debug.LogWarning($"[Setup] Música: falta o arquivo {MusicFolder}/{file} (biomas {from}–{to}).");
                    continue;
                }
                bool groupChanged = false;
                for (int i = from - 1; i < to && i < biomes.Length; i++)
                {
                    if (biomes[i] == null || biomes[i].Music == clip) continue;
                    var so = new SerializedObject(biomes[i]);
                    so.FindProperty("music").objectReferenceValue = clip;
                    so.ApplyModifiedPropertiesWithoutUndo();
                    EditorUtility.SetDirty(biomes[i]);
                    groupChanged = true;
                }
                if (!groupChanged) continue;
                Debug.Log($"[Setup] Música: \"{name}\" nos biomas {from}–{to} (D-426).");
                changed = true;
            }
            if (changed) AssetDatabase.SaveAssets();

            var player = Object.FindAnyObjectByType<MusicPlayer>(FindObjectsInactive.Include);
            if (player == null)
            {
                var go = new GameObject(MusicName);
                go.transform.SetParent(board.transform.parent, false);
                player = go.AddComponent<MusicPlayer>();
                var so = new SerializedObject(player);
                so.FindProperty("runner").objectReferenceValue = Object.FindAnyObjectByType<MiningRunner>();
                so.FindProperty("restMusic").objectReferenceValue = rest;
                var array = so.FindProperty("biomes");
                array.arraySize = biomes.Length;
                for (int i = 0; i < biomes.Length; i++) array.GetArrayElementAtIndex(i).objectReferenceValue = biomes[i];
                so.ApplyModifiedPropertiesWithoutUndo();
                Debug.Log("[Setup] Música: o MusicPlayer na cena, com a troca suave e a do descanso (M10a E3).");
                changed = true;
            }

            var effects = Object.FindAnyObjectByType<SettingsEffects>(FindObjectsInactive.Include);
            if (effects != null && new SerializedObject(effects).FindProperty("music").objectReferenceValue != player)
            {
                GrayboxSetup.SetReferences(effects, ("music", player));
                changed = true;
            }
            foreach (var window in Object.FindObjectsByType<WindowSound>(FindObjectsInactive.Include))
            {
                if (new SerializedObject(window).FindProperty("music").objectReferenceValue == player) continue;
                GrayboxSetup.SetReferences(window, ("music", player));
                changed = true;
            }
            changed |= EnsureMusicDebug(player);
            return changed;
        }

        /// <summary>Música: tocando aos poucos do arquivo (não cabe descomprimida na memória), em segundo plano.</summary>
        static void ConfigureMusicImporter(string path)
        {
            if (!(AssetImporter.GetAtPath(path) is AudioImporter importer)) return;
            var settings = importer.defaultSampleSettings;
            if (settings.loadType == AudioClipLoadType.Streaming && settings.compressionFormat == AudioCompressionFormat.Vorbis
                && importer.loadInBackground && !settings.preloadAudioData) return;
            importer.forceToMono = false;
            importer.loadInBackground = true;
            settings.loadType = AudioClipLoadType.Streaming;
            settings.compressionFormat = AudioCompressionFormat.Vorbis;
            settings.quality = 0.5f;
            settings.preloadAudioData = false;
            importer.defaultSampleSettings = settings;
            importer.SaveAndReimport();
        }

        const string MusicNextName = "MusicNext", MusicToggleName = "MusicToggle";

        /// <summary>DBG → Som: "Música: próxima" e "Música: sim/não", antes do "Tocar de novo"; o menu cresce uma fileira.</summary>
        static bool EnsureMusicDebug(MusicPlayer player)
        {
            var debugPanel = Object.FindAnyObjectByType<DebugPanel>(FindObjectsInactive.Include);
            var menu = debugPanel != null ? debugPanel.transform.Find(DebugPanelSetup.SoundsMenuName) : null;
            var grid = menu != null ? menu.Find("Content/Buttons") : null;
            if (grid == null || menu.GetComponent<MusicDebug>() != null) return false;

            var next = DebugPanelSetup.CreateButton(grid, MusicNextName, "Música: próxima");
            var toggle = DebugPanelSetup.CreateButton(grid, MusicToggleName, "Música: sim");
            grid.Find(ReplayName)?.SetAsLastSibling();
            grid.Find("Close")?.SetAsLastSibling();

            var content = (RectTransform)menu.Find("Content");
            if (content.sizeDelta.y < DebugPanelSetup.SoundsMenuHeight)
                content.sizeDelta = new Vector2(content.sizeDelta.x, DebugPanelSetup.SoundsMenuHeight);

            var debug = menu.gameObject.AddComponent<MusicDebug>();
            GrayboxSetup.SetReferences(debug, ("music", player), ("nextButton", next), ("toggleButton", toggle),
                                       ("info", content.Find("Info")?.GetComponent<TMP_Text>()));
            Debug.Log("[Setup] Painel de debug: \"Música: próxima\" e \"Música: sim/não\" no menu Som (M10a E3).");
            return true;
        }

        /// <summary>Os arquivos que a tabela usa, para conferência (o caminho dentro de <c>Assets/_Vendor/Audio</c>).</summary>
        internal static IEnumerable<string> Files()
        {
            foreach (var row in Table)
                foreach (var option in row.options)
                    foreach (var file in option.files)
                        yield return file;
        }
    }
}
