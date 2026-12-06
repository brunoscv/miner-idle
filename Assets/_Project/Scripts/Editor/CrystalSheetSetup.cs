using System.Collections.Generic;
using System.IO;
using MinersIdle.Presentation;
using MinersIdle.UI;
using UnityEditor;
using UnityEngine;

namespace MinersIdle.EditorTools
{
    /// <summary>
    /// Parte do <see cref="ProjectSetup"/> para o M9f (cristal rachando): a folha dos cristais do v8 do Bruno
    /// (<c>crystals_v8.png</c>, 4 colunas = inteiro e 3 rachaduras, 5 linhas = azul, amarelo, verde, anil, vermelho, quadros
    /// de 32 px) importada como pixel art; a linha de cada bioma pelo contraste com o fundo (D-299), com a cor dos estilhaços
    /// tirada do desenho; a linha dourada do raro gerada a partir da azul (D-302), em arquivo à parte; e, na cena, o raro
    /// dourado e os botões "Barra de vida" e "Estágios" do DBG → Andar. Só preenche o que falta: uma linha posta à mão no
    /// bioma fica.
    /// </summary>
    static class CrystalSheetSetup
    {
        internal const string SheetPath = CrystalArtSetup.Folder + "/crystals_v8.png";
        internal const string RarePath = CrystalArtSetup.Folder + "/crystal_v8_rare.png";
        const int Frame = 32;

        /// <summary>A linha da folha de cada caverna (D-299): 0 azul, 1 amarelo, 2 verde, 3 anil, 4 vermelho.</summary>
        static readonly int[] RowOfCave = { 0, 2, 3, 1, 4, 1, 0, 2, 4, 3 };

        /// <summary>O dourado do raro (D-302): o matiz da rampa e a cor dos estilhaços.</summary>
        static readonly Color32 Gold = new Color32(0xF2, 0xC1, 0x4E, 0xFF);

        public static void EnsureAssets()
        {
            if (!File.Exists(SheetPath)) return;
            int configured = CrystalArtSetup.Configure(SheetPath) + KeepSize(SheetPath);

            var sheet = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            sheet.LoadImage(File.ReadAllBytes(SheetPath));
            try
            {
                if (!File.Exists(RarePath))
                {
                    var strip = new Texture2D(sheet.width, Frame, TextureFormat.RGBA32, false);
                    strip.SetPixels(sheet.GetPixels(0, sheet.height - Frame, sheet.width, Frame)); // a linha de cima, a azul
                    var gold = CrystalArtSetup.Ramp(strip, Gold);
                    File.WriteAllBytes(RarePath, gold.EncodeToPNG());
                    Object.DestroyImmediate(strip);
                    Object.DestroyImmediate(gold);
                    AssetDatabase.ImportAsset(RarePath);
                    Debug.Log($"[Setup] Linha dourada do raro gerada da azul em {RarePath} (M9f, D-302).");
                }
                configured += CrystalArtSetup.Configure(RarePath);
                if (configured > 0) Debug.Log($"[Setup] Folha dos cristais do v8 configurada (pixel art): {configured}.");

                var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(SheetPath);
                int rows = sheet.height / Frame, assigned = 0;
                for (int cave = 0; cave < BiomeArtSetup.CaveCount && cave < RowOfCave.Length; cave++)
                {
                    var biome = AssetDatabase.LoadAssetAtPath<BiomeDefinition>(BiomeArtSetup.BiomePath(cave));
                    if (biome == null || biome.CrystalSheet != null || texture == null || RowOfCave[cave] >= rows) continue;
                    var so = new SerializedObject(biome);
                    so.FindProperty("crystalSheet").objectReferenceValue = texture;
                    so.FindProperty("crystalRow").intValue = RowOfCave[cave];
                    so.FindProperty("crystalShardColor").colorValue = ShardColor(sheet, RowOfCave[cave]);
                    so.ApplyModifiedPropertiesWithoutUndo();
                    EditorUtility.SetDirty(biome);
                    assigned++;
                }
                if (assigned > 0)
                {
                    AssetDatabase.SaveAssets();
                    Debug.Log($"[Setup] Cristal do v8 (folha rachando) em {assigned} biomas (M9f, D-299).");
                }
            }
            finally
            {
                Object.DestroyImmediate(sheet);
            }
        }

        /// <summary>
        /// A folha tem 128 × 160 (5 linhas), fora da potência de 2: sem isto o Unity a reduz para 128 × 128 e os quadros
        /// esticam e a última linha some. Uma 6ª linha (192) também não é potência de 2.
        /// </summary>
        static int KeepSize(string path)
        {
            if (!(AssetImporter.GetAtPath(path) is TextureImporter importer) || importer.npotScale == TextureImporterNPOTScale.None)
                return 0;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.SaveAndReimport();
            return 1;
        }

        /// <summary>
        /// A cor dos estilhaços de uma linha: a média da metade mais clara dos pixels do cristal inteiro (fora o contorno),
        /// para o estilhaço ler como o corpo do cristal e não como a sombra.
        /// </summary>
        static Color ShardColor(Texture2D sheet, int row)
        {
            var pixels = sheet.GetPixels(0, sheet.height - (row + 1) * Frame, Frame, Frame);
            var values = new System.Collections.Generic.List<(float v, Color c)>();
            foreach (var p in pixels)
            {
                if (p.a < 0.5f) continue;
                Color.RGBToHSV(p, out _, out _, out float v);
                if (v >= 0.18f) values.Add((v, p));
            }
            if (values.Count == 0) return Color.white;
            values.Sort((a, b) => b.v.CompareTo(a.v));
            int count = Mathf.Max(1, values.Count / 2);
            Color sum = Color.clear;
            for (int i = 0; i < count; i++) sum += values[i].c;
            var mean = sum / count;
            mean.a = 1f;
            return mean;
        }

        const string HealthBarButton = "CrystalHealthBar";
        const string StagesButton = "CrystalStages";

        /// <summary>Na cena Game (já aberta): o raro dourado no DescentStage e os botões do DBG → Andar.</summary>
        public static bool EnsureInScene()
        {
            var stage = Object.FindAnyObjectByType<DescentStage>(FindObjectsInactive.Include);
            if (stage == null) return false;
            bool changed = false;

            var rare = AssetDatabase.LoadAssetAtPath<Texture2D>(RarePath);
            var so = new SerializedObject(stage);
            var field = so.FindProperty("rareCrystalSheet");
            if (rare != null && field.objectReferenceValue == null)
            {
                field.objectReferenceValue = rare;
                so.FindProperty("rareShardColor").colorValue = Gold;
                so.ApplyModifiedPropertiesWithoutUndo();
                Debug.Log("[Setup] Cristal raro dourado, rachando, na fila (M9f, D-302).");
                changed = true;
            }

            var debugPanel = Object.FindAnyObjectByType<DebugPanel>(FindObjectsInactive.Include);
            var menu = debugPanel != null ? debugPanel.transform.Find("CaveMenu") : null;
            var grid = menu != null ? menu.Find("Content/Buttons") : null;
            if (grid == null || menu.GetComponent<CrystalCrackDebug>() != null) return changed;

            var bar = Button(grid, HealthBarButton, "Barra de vida: não");
            var stages = Button(grid, StagesButton, "Estágios: não");
            grid.Find("Close")?.SetAsLastSibling();
            var debug = menu.gameObject.AddComponent<CrystalCrackDebug>();
            GrayboxSetup.SetReferences(debug, ("stage", stage), ("healthBarToggle", bar), ("stagesToggle", stages));
            Debug.Log("[Setup] Painel de debug: \"Barra de vida\" e \"Estágios\" no menu Andar (M9f).");
            return true;
        }

        // ── M9m E3 (D-381, D-386): os cristais com a terra do Apellon ──────────────────────────────────────────────────

        internal const string GroundPath = CrystalArtSetup.Folder + "/crystals_v8_ground.png";
        internal const string GroundRarePath = CrystalArtSetup.Folder + "/crystal_v8_ground_rare.png";
        internal const string Tier2Path = CrystalArtSetup.Folder + "/crystal_tier2.png";
        internal const string Tier2ColorsPath = CrystalArtSetup.Folder + "/crystal_tier2_colors.png";
        /// <summary>M9p (D-411): o tier 3 provisório, gerado do tier 2 por <c>tools/art/m9p_tier3.py</c> (mais escuro, brilho roxo).</summary>
        internal const string Tier3ColorsPath = CrystalArtSetup.Folder + "/crystal_tier3_colors.png";
        internal const string WallPath = CrystalArtSetup.Folder + "/crystal_wall.png";
        internal const string WallColorsPath = CrystalArtSetup.Folder + "/crystal_wall_colors.png";
        /// <summary>M9m A4 (D-393): a parede nas 5 cores com o chãozinho dos cristais no pé.</summary>
        internal const string WallGroundPath = CrystalArtSetup.Folder + "/crystal_wall_ground.png";
        /// <summary>A linha da folha com terra em que o <c>crystal_wall</c> foi desenhado (a amarela: as 7 cores dele estão nela).</summary>
        const int WallSourceRow = 1;
        const string GroundButton = "CrystalGround";

        /// <summary>
        /// A folha com terra importada; o raro dourado com terra e o tier 2 nas 5 cores gerados por troca de paleta. As
        /// linhas da folha são a mesma figura em 13 cores (a terra igual em todas), então a troca é exata: o raro leva a
        /// linha azul nova com o mapa azul → dourado da folha antiga (o mesmo dourado da D-302, a terra fica); o tier 2
        /// (desenhado na paleta azul) ganha uma linha por cor com o mapa azul → linha da folha (D-386). Só gera o que falta.
        /// </summary>
        public static void EnsureGroundAssets()
        {
            if (!File.Exists(GroundPath)) return;
            int configured = CrystalArtSetup.Configure(GroundPath) + KeepSize(GroundPath);

            var ground = Load(GroundPath);
            try
            {
                if (!File.Exists(GroundRarePath) && File.Exists(SheetPath) && File.Exists(RarePath))
                {
                    var old = Load(SheetPath);
                    var rare = Load(RarePath);
                    var toGold = Map(Row(old, 0), Row(rare, 0));
                    Save(GroundRarePath, ground.width, Frame, Recolor(Row(ground, 0), toGold));
                    Object.DestroyImmediate(old);
                    Object.DestroyImmediate(rare);
                    Debug.Log($"[Setup] Raro dourado com a terra gerado em {GroundRarePath} (M9m E3, D-381).");
                }
                if (File.Exists(GroundRarePath)) configured += CrystalArtSetup.Configure(GroundRarePath);

                if (!File.Exists(Tier2ColorsPath) && File.Exists(Tier2Path))
                {
                    var tier2 = Load(Tier2Path);
                    var source = tier2.GetPixels32();
                    int rows = ground.height / Frame, size = tier2.width * tier2.height;
                    var pixels = new Color32[size * rows];
                    var blue = Row(ground, 0);
                    for (int row = 0; row < rows; row++)
                    {
                        // A linha de cima da folha (y alto na textura) é a primeira cor: azul em cima, vermelho embaixo.
                        var colored = Recolor(source, Map(blue, Row(ground, row)));
                        System.Array.Copy(colored, 0, pixels, (rows - 1 - row) * size, size);
                    }
                    Save(Tier2ColorsPath, tier2.width, tier2.height * rows, pixels);
                    Object.DestroyImmediate(tier2);
                    Debug.Log($"[Setup] Cristal tier 2 nas {rows} cores em {Tier2ColorsPath} (M9m E3, D-386).");
                }
                if (File.Exists(Tier2ColorsPath)) configured += CrystalArtSetup.Configure(Tier2ColorsPath) + KeepSize(Tier2ColorsPath);
                if (File.Exists(Tier3ColorsPath)) configured += CrystalArtSetup.Configure(Tier3ColorsPath) + KeepSize(Tier3ColorsPath);

                // M9m E7 (D-385): a parede da descida nas 5 cores, pelo mesmo mapa (a linha amarela → a linha de cada cor).
                if (!File.Exists(WallColorsPath) && File.Exists(WallPath))
                {
                    var wall = Load(WallPath);
                    int rows = SaveWallRows(WallColorsPath, wall.GetPixels32(), wall.width, wall.height, ground);
                    Object.DestroyImmediate(wall);
                    Debug.Log($"[Setup] Parede da descida nas {rows} cores em {WallColorsPath} (M9m E7, D-385).");
                }
                if (File.Exists(WallColorsPath)) configured += CrystalArtSetup.Configure(WallColorsPath) + KeepSize(WallColorsPath);

                // M9m A4 (D-393): a mesma parede com o chãozinho dos cristais no pé, também nas 5 cores (a terra é igual em
                // todas as linhas da folha, então a troca de paleta não mexe nela).
                if (!File.Exists(WallGroundPath) && File.Exists(WallPath))
                {
                    var wall = Load(WallPath);
                    var source = WithGround(wall.GetPixels32(), wall.width, wall.height);
                    int rows = SaveWallRows(WallGroundPath, source, wall.width, wall.height, ground);
                    Object.DestroyImmediate(wall);
                    Debug.Log($"[Setup] Parede da descida com a terra no pé, nas {rows} cores, em {WallGroundPath} (M9m A4, D-393).");
                }
                if (File.Exists(WallGroundPath)) configured += CrystalArtSetup.Configure(WallGroundPath) + KeepSize(WallGroundPath);
                if (configured > 0) Debug.Log($"[Setup] Cristais com terra configurados (pixel art): {configured}.");
            }
            finally
            {
                Object.DestroyImmediate(ground);
            }
        }

        /// <summary>A parede numa linha por cor da folha com terra (a amarela, em que ela foi desenhada → cada linha).</summary>
        static int SaveWallRows(string path, Color32[] source, int width, int height, Texture2D ground)
        {
            int rows = ground.height / Frame, size = width * height;
            var pixels = new Color32[size * rows];
            var yellow = Row(ground, WallSourceRow);
            for (int row = 0; row < rows; row++)
            {
                // A linha de cima da folha (y alto na textura) é a primeira cor.
                var colored = Recolor(source, Map(yellow, Row(ground, row)));
                System.Array.Copy(colored, 0, pixels, (rows - 1 - row) * size, size);
            }
            Save(path, width, height * rows, pixels);
            return rows;
        }

        // A terra do pé da parede (D-393): as 4 cores do chãozinho dos cristais (D-381), da mais escura à mais clara.
        static readonly Color32 DirtDark = new Color32(0x4D, 0x2B, 0x32, 255);
        static readonly Color32 DirtShadow = new Color32(0x7A, 0x48, 0x41, 255);
        static readonly Color32 Dirt = new Color32(0xAD, 0x77, 0x57, 255);
        static readonly Color32 DirtLight = new Color32(0xC0, 0x94, 0x73, 255);
        /// <summary>A altura da terra, em pixels do desenho (≈ 0,2 m, como o chãozinho de um cristal da fila).</summary>
        const int DirtHeight = 8;
        /// <summary>
        /// O montinho das beiras (D-146), que a terra acompanha perto das paredes: a largura e a altura no corredor de 3 m
        /// (os valores do <c>DescentStage</c>), em que a parede é desenhada de lado a lado.
        /// </summary>
        const float WallMeters = 3f, MoundMeters = 0.5f, MoundRise = 0.2f;

        /// <summary>
        /// A parede com o chãozinho dos cristais no pé (M9m A4, D-393): uma faixa de terra que cobre o corte reto do
        /// desenho, com a borda de cima irregular, a linha escura do contato com os cristais, a terra clara em cima e
        /// escurecendo para baixo (como a dos cristais da fila). Perto das paredes ela sobe no arco do montinho do chão.
        /// </summary>
        static Color32[] WithGround(Color32[] source, int width, int height)
        {
            var pixels = (Color32[])source.Clone();
            float pixelsPerMeter = width / WallMeters, edge = MoundMeters * pixelsPerMeter;
            int TopOf(int x)
            {
                // Os calombos: duas ondas que, arredondadas, viram degraus de pixel art.
                int bump = Mathf.RoundToInt(1.2f * Mathf.Sin(x * 2f * Mathf.PI / 23f) + 0.8f * Mathf.Sin(x * 2f * Mathf.PI / 9f + 1.3f));
                float mound = 0f;
                foreach (float fromWall in new[] { x + 0.5f, width - x - 0.5f })
                    if (fromWall < edge) mound = Mathf.Max(mound, MoundRise * pixelsPerMeter * Mathf.Sin(Mathf.PI * fromWall / edge));
                return Mathf.Min(height - 1, DirtHeight + bump + Mathf.RoundToInt(mound));
            }

            for (int x = 0; x < width; x++)
            {
                int top = TopOf(x);
                // A linha de contato desce nos degraus da borda (até o alto da coluna vizinha), sem deixar buraco.
                int neighbour = Mathf.Min(x > 0 ? TopOf(x - 1) : top, x < width - 1 ? TopOf(x + 1) : top);
                for (int y = 0; y <= top; y++) // y = 0 é a linha de baixo da textura
                {
                    int depth = top - y;
                    pixels[y * width + x] = depth == 0 || y > neighbour ? DirtDark : DirtAt(x, y, depth);
                }
            }
            return pixels;
        }

        /// <summary>A cor da terra a <paramref name="depth"/> pixels da borda: clara em cima, escura embaixo, salpicada.</summary>
        static Color32 DirtAt(int x, int y, int depth)
        {
            int speck = Speck(x / 2, y) % 8; // salpicos de 2 px, como os torrões dos cristais
            if (depth == 1) return speck < 2 ? Dirt : DirtLight;
            if (depth == 2) return speck < 3 ? DirtLight : Dirt;
            if (depth <= 4) return speck < 2 ? DirtShadow : Dirt;
            if (depth <= 6) return speck < 2 ? Dirt : DirtShadow;
            if (y == 0) return DirtDark;
            return speck < 3 ? DirtDark : DirtShadow;
        }

        static int Speck(int x, int y)
        {
            unchecked
            {
                uint v = (uint)x * 73856093u ^ (uint)y * 19349663u;
                v = (v ^ (v >> 13)) * 1274126177u;
                return (int)((v ^ (v >> 16)) & 0xFFFF);
            }
        }

        static Texture2D Load(string path)
        {
            var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            texture.LoadImage(File.ReadAllBytes(path));
            return texture;
        }

        /// <summary>Os pixels de uma linha da folha (0 = a de cima).</summary>
        static Color32[] Row(Texture2D sheet, int row)
        {
            var strip = sheet.GetPixels(0, sheet.height - (row + 1) * Frame, sheet.width, Frame);
            var pixels = new Color32[strip.Length];
            for (int i = 0; i < strip.Length; i++) pixels[i] = strip[i];
            return pixels;
        }

        static int Key(Color32 c) => (c.r << 16) | (c.g << 8) | c.b;

        /// <summary>O mapa de cores de uma figura para a mesma figura recolorida, pixel a pixel.</summary>
        static Dictionary<int, Color32> Map(Color32[] from, Color32[] to)
        {
            var map = new Dictionary<int, Color32>();
            for (int i = 0; i < from.Length && i < to.Length; i++)
                if (from[i].a > 0 && to[i].a > 0) map[Key(from[i])] = to[i];
            return map;
        }

        /// <summary>Troca cada cor pelo mapa; a que não está no mapa (a terra no raro) fica.</summary>
        static Color32[] Recolor(Color32[] source, Dictionary<int, Color32> map)
        {
            var pixels = (Color32[])source.Clone();
            for (int i = 0; i < pixels.Length; i++)
                if (pixels[i].a > 0 && map.TryGetValue(Key(pixels[i]), out var to))
                    pixels[i] = new Color32(to.r, to.g, to.b, pixels[i].a);
            return pixels;
        }

        static void Save(string path, int width, int height, Color32[] pixels)
        {
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            texture.SetPixels32(pixels);
            File.WriteAllBytes(path, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(path);
        }

        /// <summary>Na cena: as folhas com terra no DescentStage e o botão "Cristal: com terra/antigo" no DBG → Andar.</summary>
        public static bool EnsureGroundInScene()
        {
            var stage = Object.FindAnyObjectByType<DescentStage>(FindObjectsInactive.Include);
            if (stage == null) return false;
            bool changed = false;

            var so = new SerializedObject(stage);
            changed |= SetIfEmpty(so, "groundCrystalSheet", GroundPath);
            changed |= SetIfEmpty(so, "groundRareCrystalSheet", GroundRarePath);
            bool wallSheet = SetIfEmpty(so, "floorWallSheet", WallColorsPath);
            wallSheet |= SetIfEmpty(so, "floorWallGroundSheet", WallGroundPath); // M9m A4 (D-393)
            bool tierSheets = SetIfEmpty(so, "tier2CrystalSheet", Tier2ColorsPath); // M9p E2 (D-411)
            tierSheets |= SetIfEmpty(so, "tier3CrystalSheet", Tier3ColorsPath);
            if (tierSheets)
            {
                so.ApplyModifiedPropertiesWithoutUndo();
                Debug.Log("[Setup] Os cristais tier 2 e 3 nas cores do bioma no DescentStage (M9p E2, D-411).");
                changed = true;
            }
            if (changed || wallSheet)
            {
                so.ApplyModifiedPropertiesWithoutUndo();
                if (changed) Debug.Log("[Setup] Cristais da fila com a terra do Apellon, sem a sombra oval (M9m E3, D-381).");
                if (wallSheet) Debug.Log("[Setup] A parede da descida nas cores do bioma (e com a terra no pé) no DescentStage (M9m E7, A4).");
                changed = true;
            }

            var debugPanel = Object.FindAnyObjectByType<DebugPanel>(FindObjectsInactive.Include);
            var menu = debugPanel != null ? debugPanel.transform.Find("CaveMenu") : null;
            var grid = menu != null ? menu.Find("Content/Buttons") : null;
            var debug = menu != null ? menu.GetComponent<CrystalCrackDebug>() : null;
            if (grid == null || debug == null || grid.Find(GroundButton) != null) return changed;

            var button = Button(grid, GroundButton, "Cristal: com terra");
            grid.Find("Close")?.SetAsLastSibling();
            GrayboxSetup.SetReferences(debug, ("groundToggle", button));
            Debug.Log("[Setup] Painel de debug: \"Cristal: com terra/antigo\" no menu Andar (M9m E3).");
            return true;
        }

        static bool SetIfEmpty(SerializedObject so, string field, string path)
        {
            var property = so.FindProperty(field);
            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (property == null || texture == null || property.objectReferenceValue != null) return false;
            property.objectReferenceValue = texture;
            return true;
        }

        static UnityEngine.UI.Button Button(Transform grid, string name, string label)
        {
            var existing = grid.Find(name);
            return existing != null ? existing.GetComponent<UnityEngine.UI.Button>()
                                    : DebugPanelSetup.CreateButton(grid, name, label);
        }
    }
}
