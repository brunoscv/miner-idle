using System.Collections.Generic;
using System.IO;
using System.Text;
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
            (Sfx.Hit, "Golpe", 0.7f, true, new[]
            {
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
            (Sfx.Explosion, "Explosão", 1f, false, new[]
            {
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
            (Sfx.WindowOpen, "Abrir", 0.6f, false, new[]
            {
                O("abrir", Ui + "open_001.ogg"),
                O("maximizar", Ui + "maximize_001.ogg"),
                O("8 bits", Retro + "sfx_menu_move1.wav"),
            }),
            (Sfx.WindowClose, "Fechar", 0.6f, false, new[]
            {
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
            return changed;
        }

        /// <summary>Efeitos curtos: mono, descomprimidos ao carregar (tocam sem atraso), em ADPCM. Devolve quantos mudou.</summary>
        static int ConfigureImporters()
        {
            int count = 0;
            foreach (var guid in AssetDatabase.FindAssets("t:AudioClip", new[] { VendorFolder }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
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
