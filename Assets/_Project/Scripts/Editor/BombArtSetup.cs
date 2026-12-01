using System.IO;
using UnityEditor;
using UnityEngine;

namespace MinersIdle.EditorTools
{
    /// <summary>
    /// Parte do <see cref="ProjectSetup"/> para o M9g (D-315): a partir do <c>icon_bomb.png</c> do Bruno (48×48 entregue
    /// ampliado 2×, com a sombra embaixo), gera a folha das 8 bombas em 1× (<c>bombs.png</c>, 8 quadros de 48 px, na
    /// ordem da D-240). Só o corpo da bomba muda de cor; o contorno, o brilho, o pavio e a sombra ficam. A Pequena e a
    /// Normal são o desenho do Bruno; as vermelhas, recoloridas de vermelho; o tier 2 (Dinamite, Pacote, Caixa, Barril)
    /// leva cores provisórias até o Bruno desenhar cada um (lista de ajustes, item 1). O tamanho de cada bomba na tela é
    /// dado da apresentação, não do desenho. Só gera o que falta: apagar o arquivo gera de novo.
    /// <para>M9m E2 (D-380): com os 8 desenhos do Apellon em <c>Art/UI/Bomb/</c>, as folhas saem deles: <c>bombs.png</c>
    /// com a sombra (onde a bomba é exibida) e <c>bombs_flight.png</c> sem (a bomba lançada).</para>
    /// </summary>
    static class BombArtSetup
    {
        internal const string SourcePath = "Assets/_Project/Art/UI/icon_bomb.png";
        internal const string SheetPath = "Assets/_Project/Art/UI/bombs.png";
        internal const int Frame = 48;

        /// <summary>As duas cores do corpo no desenho do Bruno: o tom médio e o escuro.</summary>
        static readonly Color32 BodyMid = new Color32(57, 74, 80, 255);
        static readonly Color32 BodyDark = new Color32(32, 46, 55, 255);

        /// <summary>As linhas do corpo no quadro de 48 (de cima para baixo): o gargalo de metal fica de fora, e a sombra também.</summary>
        const int BodyTop = 15, BodyBottom = 31;

        /// <summary>A cor de cada bomba (meio, escuro); <c>null</c> = a do Bruno, sem mudar.</summary>
        static readonly (Color32 mid, Color32 dark)?[] Colors =
        {
            null,                                                                     // Pequena
            (new Color32(176, 62, 54, 255), new Color32(112, 34, 38, 255)),           // Pequena Vermelha
            null,                                                                     // Normal
            (new Color32(176, 62, 54, 255), new Color32(112, 34, 38, 255)),           // Normal Vermelha
            (new Color32(214, 104, 44, 255), new Color32(140, 58, 30, 255)),          // Dinamite (provisória)
            (new Color32(176, 138, 86, 255), new Color32(116, 86, 54, 255)),          // Pacote (provisória)
            (new Color32(126, 112, 64, 255), new Color32(82, 72, 42, 255)),           // Caixa (provisória)
            (new Color32(206, 164, 64, 255), new Color32(140, 102, 38, 255)),         // Barril (provisória)
        };

        // ── M9m E2 (D-380): as 8 bombas do Apellon ─────────────────────────────────────────────────────────────────

        /// <summary>Os 8 desenhos do Apellon, sem sombra, na ordem da D-240 (<c>icon_bomb_1</c> … <c>_8</c>).</summary>
        internal const string ApellonFolder = "Assets/_Project/Art/UI/Bomb";
        /// <summary>A folha da bomba lançada: os 8 desenhos como vieram, <b>sem</b> sombra (D-380).</summary>
        internal const string FlightSheetPath = "Assets/_Project/Art/UI/bombs_flight.png";
        /// <summary>A cor da sombra do <c>icon_bomb</c> antigo.</summary>
        static readonly Color32 ShadowColor = new Color32(0x20, 0x2E, 0x37, 255);
        /// <summary>Quantas linhas do pé do desenho dão a largura dele (o pavio e o brilho de cima não contam).</summary>
        const int FootRows = 4;

        static string ApellonPath(int i) => $"{ApellonFolder}/icon_bomb_{i + 1}.png";

        /// <summary>A folha da bomba lançada: a sem sombra, se existir; senão a de sempre.</summary>
        internal static string FlightOrSheetPath => File.Exists(FlightSheetPath) ? FlightSheetPath : SheetPath;

        static bool HasApellon()
        {
            for (int i = 0; i < Colors.Length; i++)
                if (!File.Exists(ApellonPath(i))) return false;
            return true;
        }

        public static void EnsureAssets()
        {
            if (HasApellon())
            {
                EnsureApellonSheets();
                return;
            }
            if (!File.Exists(SourcePath) || File.Exists(SheetPath)) return;

            var source = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            source.LoadImage(File.ReadAllBytes(SourcePath));
            int scale = Mathf.Max(1, source.width / Frame); // o Bruno entrega 2×
            var sheet = new Texture2D(Frame * Colors.Length, Frame, TextureFormat.RGBA32, false);
            var clear = new Color32[sheet.width * sheet.height];
            sheet.SetPixels32(clear);

            for (int b = 0; b < Colors.Length; b++)
            {
                for (int y = 0; y < Frame; y++) // y = 0 é a linha de baixo na textura
                {
                    int row = Frame - 1 - y; // de cima para baixo, como no desenho
                    bool body = row >= BodyTop && row <= BodyBottom;
                    for (int x = 0; x < Frame; x++)
                    {
                        Color32 p = source.GetPixel(x * scale, y * scale);
                        if (body && Colors[b].HasValue)
                        {
                            if (Same(p, BodyMid)) p = Colors[b].Value.mid;
                            else if (Same(p, BodyDark)) p = Colors[b].Value.dark;
                        }
                        sheet.SetPixel(b * Frame + x, y, p);
                    }
                }
            }
            File.WriteAllBytes(SheetPath, sheet.EncodeToPNG());
            Object.DestroyImmediate(source);
            Object.DestroyImmediate(sheet);
            AssetDatabase.ImportAsset(SheetPath);
            Debug.Log($"[Setup] Folha das 8 bombas gerada do icon_bomb do Bruno em {SheetPath} (M9g, D-315).");
        }

        static bool Same(Color32 a, Color32 b) => a.r == b.r && a.g == b.g && a.b == b.b && a.a == b.a;

        /// <summary>
        /// As duas folhas da D-380 a partir dos desenhos do Apellon: <c>bombs.png</c> (onde a bomba é exibida: a faixa, a
        /// linha Bomba do descanso, menus) com a sombra do desenho antigo embaixo de cada uma, e <c>bombs_flight.png</c>
        /// (a bomba lançada) sem sombra. Só grava o arquivo que sair diferente do que está no disco.
        /// </summary>
        static void EnsureApellonSheets()
        {
            var frames = new Color32[Colors.Length][];
            for (int i = 0; i < Colors.Length; i++)
            {
                var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                texture.LoadImage(File.ReadAllBytes(ApellonPath(i)));
                if (texture.width != Frame || texture.height != Frame)
                {
                    Debug.LogError($"[Setup] {ApellonPath(i)} tem {texture.width}×{texture.height}; a bomba precisa de {Frame}×{Frame}.");
                    Object.DestroyImmediate(texture);
                    return;
                }
                frames[i] = texture.GetPixels32();
                Object.DestroyImmediate(texture);
            }

            int written = Write(FlightSheetPath, frames, shadow: false) + Write(SheetPath, frames, shadow: true);
            if (written > 0)
                Debug.Log($"[Setup] Folhas das 8 bombas do Apellon: bombs.png com sombra e bombs_flight.png sem (M9m E2, D-380).");
        }

        static int Write(string path, Color32[][] frames, bool shadow)
        {
            var sheet = new Texture2D(Frame * frames.Length, Frame, TextureFormat.RGBA32, false);
            sheet.SetPixels32(new Color32[sheet.width * sheet.height]);
            for (int b = 0; b < frames.Length; b++)
            {
                var pixels = frames[b];
                if (shadow) pixels = WithShadow(pixels);
                sheet.SetPixels32(b * Frame, 0, Frame, Frame, pixels);
            }
            var bytes = sheet.EncodeToPNG();
            Object.DestroyImmediate(sheet);
            if (File.Exists(path) && SameBytes(File.ReadAllBytes(path), bytes)) return 0;
            File.WriteAllBytes(path, bytes);
            AssetDatabase.ImportAsset(path);
            return 1;
        }

        /// <summary>
        /// A sombra do <c>icon_bomb</c> antigo, na largura do pé de cada desenho: uma linha 2 px abaixo do pé, um pixel
        /// mais larga de cada lado, e embaixo dela as duas pontas de 3 px. No Barril, que encosta no fim do quadro, ela
        /// sobe até caber (encosta no pé).
        /// </summary>
        static Color32[] WithShadow(Color32[] source)
        {
            var pixels = (Color32[])source.Clone();
            // Linhas contadas de cima (row) ↔ y da textura (de baixo): y = Frame − 1 − row.
            int bottom = -1;
            for (int row = Frame - 1; row >= 0 && bottom < 0; row--)
                for (int x = 0; x < Frame; x++)
                    if (pixels[(Frame - 1 - row) * Frame + x].a > 0) { bottom = row; break; }
            if (bottom < 0) return pixels;

            int left = Frame, right = -1;
            for (int row = Mathf.Max(0, bottom - FootRows + 1); row <= bottom; row++)
                for (int x = 0; x < Frame; x++)
                    if (pixels[(Frame - 1 - row) * Frame + x].a > 0)
                    {
                        left = Mathf.Min(left, x);
                        right = Mathf.Max(right, x);
                    }

            int top = Mathf.Min(bottom + 2, Frame - 2);
            Fill(pixels, top, left - 1, right + 1);
            Fill(pixels, top + 1, left - 4, left - 2);
            Fill(pixels, top + 1, right + 2, right + 4);
            return pixels;
        }

        /// <summary>Pinta a sombra na linha <paramref name="row"/> (de cima) entre as colunas, só onde está vazio.</summary>
        static void Fill(Color32[] pixels, int row, int from, int to)
        {
            if (row < 0 || row >= Frame) return;
            int y = Frame - 1 - row;
            for (int x = Mathf.Max(0, from); x <= Mathf.Min(Frame - 1, to); x++)
                if (pixels[y * Frame + x].a == 0) pixels[y * Frame + x] = ShadowColor;
        }

        static bool SameBytes(byte[] a, byte[] b)
        {
            if (a.Length != b.Length) return false;
            for (int i = 0; i < a.Length; i++)
                if (a[i] != b[i]) return false;
            return true;
        }

        /// <summary>
        /// A bomba lançada usa a folha sem sombra (D-380). Na cena, o <c>BombFlightView</c> troca a <c>bombs.png</c> pela
        /// <c>bombs_flight.png</c>; a faixa e a linha Bomba do descanso continuam na <c>bombs.png</c>, agora com a sombra.
        /// </summary>
        internal static bool EnsureFlightInScene()
        {
            if (!File.Exists(FlightSheetPath)) return false;
            UiSkinSetup.ConfigureSprite(FlightSheetPath, Vector4.zero);
            var flight = AssetDatabase.LoadAssetAtPath<Texture2D>(FlightSheetPath);
            var view = Object.FindAnyObjectByType<MinersIdle.Presentation.BombFlightView>(FindObjectsInactive.Include);
            if (flight == null || view == null) return false;
            var so = new SerializedObject(view);
            var sheet = so.FindProperty("bombSheet");
            if (sheet.objectReferenceValue == flight) return false;
            sheet.objectReferenceValue = flight;
            so.ApplyModifiedPropertiesWithoutUndo();
            Debug.Log("[Setup] A bomba lançada usa a folha sem sombra (M9m E2, D-380).");
            return true;
        }
    }
}
