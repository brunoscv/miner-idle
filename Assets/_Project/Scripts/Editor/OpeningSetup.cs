using MinersIdle.Game;
using MinersIdle.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace MinersIdle.EditorTools
{
    /// <summary>
    /// A abertura nova (M10b, pedido do Bruno em 2026-12-11): a logo do Allumia Studio branca no fundo preto e, depois, a
    /// tela de início com a arte do jogo (3 versões; a primeira de fábrica). Na cena Bootstrap ela toma o lugar da arte
    /// única (<c>Art/Splash</c>); na cena Game fica uma cópia escondida para o DBG → "Abertura" (para o Apellon ver as 3).
    /// O splash do Unity continua desligado. Idempotente.
    /// </summary>
    static class OpeningSetup
    {
        const string ArtFolder = "Assets/_Project/Art/Opening";
        const string LogoPath = ArtFolder + "/studio_logo.png";
        static readonly string[] TitlePaths =
            { ArtFolder + "/title_1.jpg", ArtFolder + "/title_2.jpg", ArtFolder + "/title_3.jpg" };

        /// <summary>D-434: a tela de início de fábrica é a 2 (o anão no carrinho).</summary>
        const int DefaultScreen = 1;

        const string OpeningName = "Opening";
        const string DebugButtonName = "Opening";

        static bool HasArt()
        {
            if (AssetDatabase.LoadAssetAtPath<Texture2D>(LogoPath) == null) return false;
            foreach (var path in TitlePaths)
                if (AssetDatabase.LoadAssetAtPath<Texture2D>(path) == null) return false;
            return true;
        }

        /// <summary>Arte de interface (não é pixel art): sprite, sem mipmap, filtro suave.</summary>
        static void ConfigureImporters()
        {
            foreach (var path in System.Linq.Enumerable.Append(TitlePaths, LogoPath))
            {
                if (!(AssetImporter.GetAtPath(path) is TextureImporter importer)) continue;
                if (importer.textureType == TextureImporterType.Sprite && !importer.mipmapEnabled
                    && importer.filterMode == FilterMode.Bilinear && importer.maxTextureSize == 2048) continue;
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.mipmapEnabled = false;
                importer.filterMode = FilterMode.Bilinear;
                importer.alphaIsTransparency = path == LogoPath;
                importer.maxTextureSize = 2048;
                importer.SaveAndReimport();
            }
        }

        /// <summary>
        /// A cena Bootstrap com a abertura nova no lugar da arte única. Devolve false sem a arte (aí vale a arte antiga).
        /// </summary>
        public static bool EnsureBootstrap(string bootstrapScenePath)
        {
            if (!HasArt()) return false;
            PlayerSettings.SplashScreen.show = false;
            PlayerSettings.SplashScreen.showUnityLogo = false;
            ConfigureImporters();

            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return true;
            var scene = EditorSceneManager.OpenScene(bootstrapScenePath, OpenSceneMode.Single);
            var bootstrap = Object.FindAnyObjectByType<GameBootstrap>();
            if (bootstrap == null) return true;
            var existing = Object.FindAnyObjectByType<OpeningScreens>(FindObjectsInactive.Include);
            if (existing != null)
            {
                if (EnsureDefaultScreen(existing))
                {
                    EditorSceneManager.SaveScene(scene);
                    Debug.Log($"[Setup] Abertura: a tela de início de fábrica é a {DefaultScreen + 1} (D-434).");
                }
                return true;
            }

            var oldSplash = GameObject.Find("Splash");
            if (oldSplash != null) Object.DestroyImmediate(oldSplash);

            var opening = Build(previewOnly: false, sortingOrder: 100);
            GrayboxSetup.SetReferences(bootstrap, ("opening", opening), ("splash", null));
            EditorSceneManager.SaveScene(scene);
            Debug.Log("[Setup] Abertura nova na cena Bootstrap: logo do estúdio no preto e a tela de início (M10b).");
            return true;
        }

        /// <summary>Na cena Game (aberta pelo GrayboxSetup): a cópia escondida e o botão "Abertura" do DBG.</summary>
        public static bool EnsureInScene()
        {
            if (!HasArt()) return false;
            ConfigureImporters();
            bool changed = false;

            var opening = Object.FindAnyObjectByType<OpeningScreens>(FindObjectsInactive.Include);
            if (opening == null)
            {
                opening = Build(previewOnly: true, sortingOrder: 500);
                Debug.Log("[Setup] Abertura: cópia escondida na cena Game para o DBG (M10b).");
                changed = true;
            }
            changed |= EnsureDefaultScreen(opening);

            var debugPanel = Object.FindAnyObjectByType<DebugPanel>(FindObjectsInactive.Include);
            var grid = debugPanel != null ? debugPanel.transform.Find("Content/Buttons") : null;
            if (grid == null || grid.Find(DebugButtonName) != null) return changed;

            var button = DebugPanelSetup.CreateButton(grid, DebugButtonName, "Abertura");
            var debug = button.gameObject.AddComponent<OpeningDebug>();
            GrayboxSetup.SetReferences(debug, ("button", button), ("opening", opening));
            Debug.Log("[Setup] Painel de debug: botão \"Abertura\" (as 3 telas de início, M10b).");
            return true;
        }

        /// <summary>A tela de início de fábrica (D-434) no componente e só ela ligada. Devolve se mudou.</summary>
        static bool EnsureDefaultScreen(OpeningScreens opening)
        {
            var so = new SerializedObject(opening);
            var index = so.FindProperty("screenIndex");
            var titles = so.FindProperty("titleScreens");
            bool changed = index.intValue != DefaultScreen;
            index.intValue = DefaultScreen;
            so.ApplyModifiedPropertiesWithoutUndo();
            for (int i = 0; i < titles.arraySize; i++)
            {
                var title = titles.GetArrayElementAtIndex(i).objectReferenceValue as GameObject;
                if (title == null || title.activeSelf == (i == DefaultScreen)) continue;
                title.SetActive(i == DefaultScreen);
                changed = true;
            }
            return changed;
        }

        static OpeningScreens Build(bool previewOnly, int sortingOrder)
        {
            var root = new GameObject(OpeningName, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster),
                                      typeof(CanvasGroup), typeof(OpeningScreens));
            var canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = sortingOrder;
            var scaler = root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(270f, 480f);
            scaler.matchWidthOrHeight = 0.5f;

            // Tudo dentro de "Screens": um fundo preto que também recebe o toque (fecha a cópia do DBG).
            var screens = NewImage("Screens", root.transform, Color.black, raycast: true);
            var skip = screens.gameObject.AddComponent<Button>();
            skip.transition = Selectable.Transition.None;

            var titles = new GameObject[TitlePaths.Length];
            for (int i = 0; i < TitlePaths.Length; i++)
            {
                var title = NewImage($"Title{i + 1}", screens.transform, Color.white, raycast: false);
                title.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(TitlePaths[i]);
                var fitter = title.gameObject.AddComponent<AspectRatioFitter>();
                fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent; // cobre a tela; corta o que sobrar
                fitter.aspectRatio = title.sprite.rect.width / title.sprite.rect.height;
                titles[i] = title.gameObject;
                title.gameObject.SetActive(i == DefaultScreen);
            }

            var studio = NewImage("Studio", screens.transform, Color.black, raycast: false);
            var studioGroup = studio.gameObject.AddComponent<CanvasGroup>();
            studioGroup.blocksRaycasts = false;

            var logo = NewImage("Logo", studio.transform, Color.white, raycast: false);
            logo.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(LogoPath);
            logo.preserveAspect = true;
            var logoRect = (RectTransform)logo.transform;
            logoRect.anchorMin = new Vector2(0.12f, 0.3f);
            logoRect.anchorMax = new Vector2(0.88f, 0.7f);
            var logoGroup = logo.gameObject.AddComponent<CanvasGroup>();
            logoGroup.blocksRaycasts = false;

            var opening = root.GetComponent<OpeningScreens>();
            GrayboxSetup.SetReferences(opening, ("screens", screens.gameObject), ("root", root.GetComponent<CanvasGroup>()),
                                       ("studio", studioGroup), ("logo", logoGroup), ("skip", skip));
            var so = new SerializedObject(opening);
            var array = so.FindProperty("titleScreens");
            array.arraySize = titles.Length;
            for (int i = 0; i < titles.Length; i++) array.GetArrayElementAtIndex(i).objectReferenceValue = titles[i];
            so.FindProperty("previewOnly").boolValue = previewOnly;
            so.FindProperty("screenIndex").intValue = DefaultScreen;
            so.ApplyModifiedPropertiesWithoutUndo();
            if (previewOnly) screens.gameObject.SetActive(false);
            return opening;
        }

        static Image NewImage(string name, Transform parent, Color color, bool raycast)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var rect = (RectTransform)go.transform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            var image = go.GetComponent<Image>();
            image.color = color;
            image.raycastTarget = raycast;
            return image;
        }
    }
}
