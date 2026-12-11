using UnityEditor;
using UnityEditor.Android;
using UnityEditor.Build;
using UnityEngine;

namespace MinersIdle.EditorTools
{
    /// <summary>
    /// O ícone do app (M10b E3, pedido do Bruno em 2026-12-11, D-441): uma das 3 artes do Bruno (<c>ArtSource/logo/iconeN</c>,
    /// convertidas para PNG em <c>Art/AppIcon</c>), a <see cref="DefaultIcon"/> de fábrica. No Unity 6 o Android só tem o ícone
    /// adaptativo (Android 8+; o comum e o redondo saíram): a camada de fundo é a arte com "zoom out" (D-444,
    /// <c>app_icon_N_android</c>) e a da frente é transparente; o sistema mostra o miolo, com a máscara. Trocar de ícone = mudar a constante e rodar o setup (o ícone não muda com o
    /// jogo aberto). Idempotente.
    /// </summary>
    static class AppIconSetup
    {
        /// <summary>D-441: o ícone 2 (o anão rindo com a picareta e o cristal) de fábrica.</summary>
        internal const int DefaultIcon = 2;

        const string Folder = "Assets/_Project/Art/AppIcon";
        static string IconPath(int number) => $"{Folder}/app_icon_{number}.png";
        /// <summary>
        /// D-444: a camada do Android, com "zoom out" (a arte em 80 dp de 108, feita por <c>tools/art/app_icon.py</c>);
        /// o launcher mostra só o miolo, e com a arte inteira na camada sobrava só a cara do anão.
        /// </summary>
        static string AndroidPath(int number) => $"{Folder}/app_icon_{number}_android.png";
        const string ClearPath = Folder + "/app_icon_foreground_clear.png";

        public static void EnsureAssets()
        {
            var icon = Configure(IconPath(DefaultIcon));
            var android = Configure(AndroidPath(DefaultIcon));
            var clear = Configure(ClearPath);
            if (icon == null || android == null || clear == null) return;
            for (int i = 1; i <= 3; i++)
            {
                if (i == DefaultIcon) continue;
                Configure(IconPath(i));
                Configure(AndroidPath(i));
            }

            bool changed = false;
            var defaults = PlayerSettings.GetIcons(NamedBuildTarget.Unknown, IconKind.Any);
            if (defaults.Length == 0 || defaults[0] != icon)
            {
                PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { icon }, IconKind.Any);
                changed = true;
            }
            changed |= SetAll(AndroidPlatformIconKind.Adaptive, android, clear);
            if (changed) Debug.Log($"[Setup] Ícone do app: o {DefaultIcon} (comum, e adaptativo no Android, D-441).");
        }

        /// <summary>Todos os tamanhos de um tipo de ícone com a mesma arte (o Unity redimensiona). Devolve se mudou.</summary>
        static bool SetAll(PlatformIconKind kind, Texture2D background, Texture2D foreground)
        {
            var icons = PlayerSettings.GetPlatformIcons(NamedBuildTarget.Android, kind);
            if (icons.Length == 0) return false;
            bool changed = false;
            foreach (var icon in icons)
            {
                var current = icon.GetTextures();
                bool same = current.Length > 0 && current[0] == background
                            && (foreground == null || (current.Length > 1 && current[1] == foreground));
                if (same) continue;
                if (foreground != null) icon.SetTextures(background, foreground);
                else icon.SetTexture(background);
                changed = true;
            }
            if (changed) PlayerSettings.SetPlatformIcons(NamedBuildTarget.Android, kind, icons);
            return changed;
        }

        /// <summary>Ícone: textura comum, sem mipmap nem compressão, até 1024.</summary>
        static Texture2D Configure(string path)
        {
            if (!(AssetImporter.GetAtPath(path) is TextureImporter importer)) return null;
            if (importer.textureType != TextureImporterType.Default || importer.mipmapEnabled
                || importer.textureCompression != TextureImporterCompression.Uncompressed || importer.maxTextureSize != 1024)
            {
                importer.textureType = TextureImporterType.Default;
                importer.mipmapEnabled = false;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.maxTextureSize = 1024;
                importer.alphaIsTransparency = path == ClearPath;
                importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }
    }
}
