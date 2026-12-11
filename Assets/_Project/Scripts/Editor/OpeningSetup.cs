using MinersIdle.Game;
using MinersIdle.UI;
using TMPro;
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
        /// <summary>
        /// D-446: a logo em 3 camadas do mesmo tamanho (feitas por <c>tools/art/split_studio_logo.py</c>): o nome (fica
        /// parado), a lamparina (aparece crescendo) e os tracinhos (piscam).
        /// </summary>
        const string LogoNamePath = ArtFolder + "/studio_logo_name.png";
        const string LogoLampPath = ArtFolder + "/studio_logo_lamp.png";
        const string LogoRaysPath = ArtFolder + "/studio_logo_rays.png";
        static readonly string[] LogoPaths = { LogoPath, LogoNamePath, LogoLampPath, LogoRaysPath };
        /// <summary>D-446: o centro da luz (a chama) na arte de 1024, de baixo para cima: a lamparina cresce a partir dele.</summary>
        static readonly Vector2 LampPivot = new Vector2(0.5f, 1f - 463f / 1024f);
        static readonly string[] TitlePaths =
            { ArtFolder + "/title_1.jpg", ArtFolder + "/title_2.jpg", ArtFolder + "/title_3.jpg" };

        /// <summary>D-434: a tela de início de fábrica é a 2 (o anão no carrinho).</summary>
        const int DefaultScreen = 1;

        const string OpeningName = "Opening";
        const string TextsPath = "Assets/_Project/Data/OpeningTexts.asset";
        const string LoadingName = "Loading";
        /// <summary>A abertura fica por cima de tudo (a da Bootstrap atravessa a troca de cena, D-436).</summary>
        const int BootSortingOrder = 1000, PreviewSortingOrder = 1000;

        static readonly string[] Steps =
        {
            "Abrindo a mina…", "Lendo o save…", "Contando o que o estagiário minerou…", "Preparando a mina…",
        };

        /// <summary>D-437: as dicas (uma por abertura). Primeira lista; o Bruno corta e muda no asset.</summary>
        static readonly string[] Tips =
        {
            "Toque na barra do andar para ver os marcos.",
            "O estagiário continua minerando com o jogo fechado.",
            "Os cristais grandes contam mais na barra do andar.",
            "O cristal raro abre a escolha entre duas cartas.",
            "Deslize a bomba até os cristais: ela quebra vários de uma vez.",
            "Nos AJUSTES dá para lançar a bomba com um toque.",
            "Descansar fecha o dia: as lascas vermelhas compram melhorias para sempre.",
            "Com a barra do andar cheia, o DESCER leva ao andar seguinte.",
            "No andar 25 a bomba passa a sair sozinha.",
            "No andar 30 o jogo começa a comprar as melhorias por você.",
            "Volte depois: o COLETAR junta o que foi minerado com o jogo fechado.",
            "Os golpes críticos dão muito mais dano.",
            "Cada bioma novo traz uma caverna e uma cor de cristal.",
        };

        static readonly Color ShadeColor = new Color(0f, 0f, 0f, 0.55f);
        static readonly Color StepColor = new Color32(0xF5, 0xF7, 0xF8, 0xFF);
        static readonly Color TipColor = new Color32(0xE8, 0xD9, 0xB8, 0xFF);
        static readonly Color VersionColor = new Color32(0xB8, 0xA8, 0x88, 0xFF);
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
            foreach (var path in System.Linq.Enumerable.Concat(TitlePaths, LogoPaths))
            {
                if (!(AssetImporter.GetAtPath(path) is TextureImporter importer)) continue;
                if (importer.textureType == TextureImporterType.Sprite && !importer.mipmapEnabled
                    && importer.filterMode == FilterMode.Bilinear && importer.maxTextureSize == 2048) continue;
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.mipmapEnabled = false;
                importer.filterMode = FilterMode.Bilinear;
                importer.alphaIsTransparency = System.Array.IndexOf(LogoPaths, path) >= 0;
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
            var texts = EnsureTexts();
            if (existing != null)
            {
                bool changed = EnsureDefaultScreen(existing);
                changed |= EnsureBootTiming(existing, BootSortingOrder);
                changed |= EnsureLoading(existing, texts);
                if (changed)
                {
                    EditorSceneManager.SaveScene(scene);
                    Debug.Log($"[Setup] Abertura da Bootstrap atualizada: a tela {DefaultScreen + 1} (D-434) e a barra (D-436).");
                }
                return true;
            }

            var oldSplash = GameObject.Find("Splash");
            if (oldSplash != null) Object.DestroyImmediate(oldSplash);

            var opening = Build(previewOnly: false, sortingOrder: BootSortingOrder);
            EnsureLoading(opening, texts);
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
                opening = Build(previewOnly: true, sortingOrder: PreviewSortingOrder);
                Debug.Log("[Setup] Abertura: cópia escondida na cena Game para o DBG (M10b).");
                changed = true;
            }
            changed |= EnsureDefaultScreen(opening);
            changed |= EnsureBootTiming(opening, PreviewSortingOrder);
            changed |= EnsureLoading(opening, EnsureTexts());

            var debugPanel = Object.FindAnyObjectByType<DebugPanel>(FindObjectsInactive.Include);
            var grid = debugPanel != null ? debugPanel.transform.Find("Content/Buttons") : null;
            if (grid == null || grid.Find(DebugButtonName) != null) return changed;

            var button = DebugPanelSetup.CreateButton(grid, DebugButtonName, "Abertura");
            var debug = button.gameObject.AddComponent<OpeningDebug>();
            GrayboxSetup.SetReferences(debug, ("button", button), ("opening", opening));
            Debug.Log("[Setup] Painel de debug: botão \"Abertura\" (as 3 telas de início, M10b).");
            return true;
        }

        /// <summary>Os textos da tela de início (D-437), criados uma vez; depois, o que o Bruno mudar no asset fica.</summary>
        static OpeningTexts EnsureTexts()
        {
            var texts = AssetDatabase.LoadAssetAtPath<OpeningTexts>(TextsPath);
            if (texts != null) return texts;
            texts = ScriptableObject.CreateInstance<OpeningTexts>();
            texts.SetFromSetup(Steps, Tips, "v{0}");
            AssetDatabase.CreateAsset(texts, TextsPath);
            AssetDatabase.SaveAssets();
            Debug.Log($"[Setup] Abertura: textos dos passos e {Tips.Length} dicas em {TextsPath} (D-437).");
            return texts;
        }

        /// <summary>D-445: o aparecer da logo, crescendo de 60% a 100% durante a tela toda.</summary>
        const float LogoFadeSeconds = 1f;

        /// <summary>
        /// D-445: o som da logo (a fogueira estalando). O Bruno põe o arquivo (de licença livre) em
        /// <c>ArtSource/audio/fogueira/</c>, com a licença; o setup copia o primeiro áudio de lá (e os .txt) para
        /// <see cref="FireFolder"/>. Sem arquivo, a logo fica em silêncio.
        /// </summary>
        const string FireSource = "ArtSource/audio/fogueira";
        const string FireFolder = "Assets/_Vendor/Audio/Fire";

        static AudioClip EnsureFireClip()
        {
            string[] audio = { ".wav", ".ogg", ".mp3" };
            if (System.IO.Directory.Exists(FireFolder))
                foreach (var file in System.IO.Directory.GetFiles(FireFolder))
                    if (System.Array.IndexOf(audio, System.IO.Path.GetExtension(file).ToLowerInvariant()) >= 0)
                        return AssetDatabase.LoadAssetAtPath<AudioClip>(file.Replace('\\', '/'));
            if (!System.IO.Directory.Exists(FireSource)) return null;
            string chosen = null;
            foreach (var file in System.IO.Directory.GetFiles(FireSource))
                if (System.Array.IndexOf(audio, System.IO.Path.GetExtension(file).ToLowerInvariant()) >= 0)
                {
                    chosen = file;
                    break;
                }
            if (chosen == null) return null;
            System.IO.Directory.CreateDirectory(FireFolder);
            string target = FireFolder + "/" + System.IO.Path.GetFileName(chosen);
            System.IO.File.Copy(chosen, target, overwrite: false);
            foreach (var file in System.IO.Directory.GetFiles(FireSource, "*.txt"))
                System.IO.File.Copy(file, FireFolder + "/" + System.IO.Path.GetFileName(file), overwrite: true);
            AssetDatabase.ImportAsset(target);
            if (AssetImporter.GetAtPath(target) is AudioImporter importer)
            {
                importer.forceToMono = true;
                var settings = importer.defaultSampleSettings;
                settings.loadType = AudioClipLoadType.CompressedInMemory;
                settings.compressionFormat = AudioCompressionFormat.Vorbis;
                settings.quality = 0.6f;
                importer.defaultSampleSettings = settings;
                importer.SaveAndReimport();
            }
            Debug.Log($"[Setup] Abertura: o som da logo é {System.IO.Path.GetFileName(chosen)} (D-445).");
            return AssetDatabase.LoadAssetAtPath<AudioClip>(target);
        }

        /// <summary>
        /// D-446: a logo em camadas. A imagem "Logo" passa a ser só o nome (parado); dentro dela, um quadrado do tamanho da
        /// arte ("LampFrame") com a lamparina (que cresce a partir da chama) e, dentro dela, os tracinhos (que piscam).
        /// Sem as camadas, fica a logo inteira (D-445).
        /// </summary>
        static bool EnsureLogoLayers(OpeningScreens opening)
        {
            var so = new SerializedObject(opening);
            if (so.FindProperty("logoLamp").objectReferenceValue != null) return false;
            var logoGroup = so.FindProperty("logo").objectReferenceValue as CanvasGroup;
            var name = AssetDatabase.LoadAssetAtPath<Sprite>(LogoNamePath);
            var lampSprite = AssetDatabase.LoadAssetAtPath<Sprite>(LogoLampPath);
            var raysSprite = AssetDatabase.LoadAssetAtPath<Sprite>(LogoRaysPath);
            if (logoGroup == null || name == null || lampSprite == null || raysSprite == null) return false;

            var logoImage = logoGroup.GetComponent<Image>();
            if (logoImage != null) logoImage.sprite = name;

            var frame = new GameObject("LampFrame", typeof(RectTransform), typeof(AspectRatioFitter));
            frame.transform.SetParent(logoGroup.transform, false);
            var fitter = frame.GetComponent<AspectRatioFitter>();
            fitter.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
            fitter.aspectRatio = 1f;

            var lamp = NewImage("Lamp", frame.transform, Color.white, raycast: false);
            lamp.sprite = lampSprite;
            lamp.preserveAspect = true;
            var lampRect = (RectTransform)lamp.transform;
            lampRect.pivot = LampPivot;
            lampRect.offsetMin = lampRect.offsetMax = Vector2.zero;
            var lampGroup = lamp.gameObject.AddComponent<CanvasGroup>();
            lampGroup.blocksRaycasts = false;
            lampGroup.alpha = 0f;

            var rays = NewImage("Rays", lamp.transform, Color.white, raycast: false);
            rays.sprite = raysSprite;
            rays.preserveAspect = true;
            var raysGroup = rays.gameObject.AddComponent<CanvasGroup>();
            raysGroup.blocksRaycasts = false;
            raysGroup.alpha = 0f;

            so.FindProperty("logoLamp").objectReferenceValue = lampGroup;
            so.FindProperty("logoRays").objectReferenceValue = raysGroup;
            so.ApplyModifiedPropertiesWithoutUndo();
            Debug.Log("[Setup] Abertura: a logo em camadas, o nome parado, a lamparina chegando e os tracinhos piscando (D-446).");
            return true;
        }

        /// <summary>D-445: o AudioSource da logo, na abertura, com o som da fogueira (se houver).</summary>
        static bool EnsureLogoSound(OpeningScreens opening)
        {
            var clip = EnsureFireClip();
            var so = new SerializedObject(opening);
            var source = so.FindProperty("logoSound").objectReferenceValue as AudioSource;
            bool changed = false;
            if (source == null)
            {
                source = opening.gameObject.AddComponent<AudioSource>();
                source.playOnAwake = false;
                source.loop = true;
                source.spatialBlend = 0f;
                so.FindProperty("logoSound").objectReferenceValue = source;
                changed = true;
            }
            if (source.clip != clip)
            {
                source.clip = clip;
                changed = true;
            }
            var settings = so.FindProperty("settings");
            if (opening.gameObject.scene.name != "Bootstrap" && settings.objectReferenceValue == null)
            {
                settings.objectReferenceValue = Object.FindAnyObjectByType<GameSettings>(FindObjectsInactive.Include);
                changed |= settings.objectReferenceValue != null;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
            return changed;
        }

        /// <summary>D-443: a logo do estúdio fica parada 3 s (sem contar o aparecer e o sumir).</summary>
        const float StudioSeconds = 3f;

        /// <summary>D-436: a tela de início fica ~1 s no mínimo (P4) e a abertura vai por cima de tudo.</summary>
        static bool EnsureBootTiming(OpeningScreens opening, int sortingOrder)
        {
            bool changed = false;
            var so = new SerializedObject(opening);
            var title = so.FindProperty("titleSeconds");
            if (!Mathf.Approximately(title.floatValue, 1f))
            {
                title.floatValue = 1f;
                so.ApplyModifiedPropertiesWithoutUndo();
                changed = true;
            }
            // D-445: a logo aparece devagar, crescendo, com o som da fogueira.
            var logoFade = so.FindProperty("logoFadeSeconds");
            if (!Mathf.Approximately(logoFade.floatValue, LogoFadeSeconds))
            {
                logoFade.floatValue = LogoFadeSeconds;
                so.ApplyModifiedPropertiesWithoutUndo();
                changed = true;
            }
            changed |= EnsureLogoSound(opening);
            changed |= EnsureLogoLayers(opening);
            var studio = so.FindProperty("studioSeconds");
            if (!Mathf.Approximately(studio.floatValue, StudioSeconds))
            {
                studio.floatValue = StudioSeconds; // D-443
                so.ApplyModifiedPropertiesWithoutUndo();
                changed = true;
            }
            // E1: o primeiro quadro já é só preto (a logo entra no esmaecer; sem piscar antes dele).
            var logo = so.FindProperty("logo").objectReferenceValue as CanvasGroup;
            if (logo != null && logo.alpha > 0f)
            {
                logo.alpha = 0f;
                changed = true;
            }
            var camera = Object.FindAnyObjectByType<Camera>();
            if (camera != null && opening.gameObject.scene.name == "Bootstrap" && camera.backgroundColor != Color.black)
            {
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = Color.black; // emenda com o preto do começo do Android
                changed = true;
            }
            var canvas = opening.GetComponent<Canvas>();
            if (canvas != null && canvas.sortingOrder != sortingOrder)
            {
                canvas.sortingOrder = sortingOrder;
                changed = true;
            }
            return changed;
        }

        /// <summary>
        /// A barra de carregamento (D-436…D-438), embaixo da tela de início: uma faixa escura para ler, o passo, a barra
        /// de madeira, a dica e a versão no canto. Fica abaixo do preto da logo (que a cobre no começo).
        /// </summary>
        static bool EnsureLoading(OpeningScreens opening, OpeningTexts texts)
        {
            var screens = new SerializedObject(opening).FindProperty("screens").objectReferenceValue as GameObject;
            if (screens == null || screens.transform.Find(LoadingName) != null) return false;
            var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(UiSkinSetup.GameFontPath);
            var numbers = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(UiSkinSetup.NumbersFontPath);

            var loading = new GameObject(LoadingName, typeof(RectTransform));
            loading.transform.SetParent(screens.transform, false);
            var loadingRect = (RectTransform)loading.transform;
            loadingRect.anchorMin = Vector2.zero;
            loadingRect.anchorMax = Vector2.one;
            loadingRect.offsetMin = loadingRect.offsetMax = Vector2.zero;
            var studio = screens.transform.Find("Studio");
            if (studio != null) loading.transform.SetSiblingIndex(studio.GetSiblingIndex()); // abaixo do preto da logo

            var shade = NewImage("Shade", loading.transform, ShadeColor, raycast: false);
            Bottom(shade.rectTransform, 0f, 0f, 1f, 80f, stretch: true);

            var step = NewText("Step", loading.transform, font, 8f, StepColor, TextAlignmentOptions.Center);
            Bottom(step.rectTransform, 0f, 58f, 240f, 12f);

            var frame = NewImage("Frame", loading.transform, Color.white, raycast: false);
            frame.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(UiSkinSetup.WoodFolder + "/bars/bar_frame_large.png");
            frame.type = Image.Type.Sliced;
            Bottom(frame.rectTransform, 0f, 38f, 200f, 16f);
            var fillArea = new GameObject("FillArea", typeof(RectTransform));
            fillArea.transform.SetParent(frame.transform, false);
            var areaRect = (RectTransform)fillArea.transform;
            areaRect.anchorMin = Vector2.zero;
            areaRect.anchorMax = Vector2.one;
            areaRect.offsetMin = new Vector2(3f, 3f);
            areaRect.offsetMax = new Vector2(-3f, -3f);
            var fill = NewImage("Fill", fillArea.transform, Color.white, raycast: false);
            fill.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(UiSkinSetup.WoodFolder + "/bars/bar_fill_xp_large.png");
            fill.type = Image.Type.Sliced;
            fill.rectTransform.anchorMax = new Vector2(0f, 1f); // o OpeningBar abre conforme carrega

            var tip = NewText("Tip", loading.transform, font, 7f, TipColor, TextAlignmentOptions.Top);
            tip.textWrappingMode = TextWrappingModes.Normal;
            Bottom(tip.rectTransform, 0f, 10f, 236f, 24f);

            var version = NewText("Version", loading.transform, numbers != null ? numbers : font, 5f, VersionColor,
                                  TextAlignmentOptions.BottomRight);
            var versionRect = version.rectTransform;
            versionRect.anchorMin = versionRect.anchorMax = versionRect.pivot = new Vector2(1f, 0f);
            versionRect.anchoredPosition = new Vector2(-4f, 2f);
            versionRect.sizeDelta = new Vector2(80f, 8f);

            var bar = loading.AddComponent<OpeningBar>();
            GrayboxSetup.SetReferences(bar, ("opening", opening), ("texts", texts), ("fill", fill.rectTransform),
                                       ("step", step), ("tip", tip), ("version", version));
            Debug.Log("[Setup] Abertura: a barra de carregamento embaixo, com o passo, a dica e a versão (M10b E2).");
            return true;
        }

        /// <summary>Um retângulo preso embaixo, centrado (ou esticado na largura).</summary>
        static void Bottom(RectTransform rect, float x, float y, float width, float height, bool stretch = false)
        {
            rect.anchorMin = new Vector2(stretch ? 0f : 0.5f, 0f);
            rect.anchorMax = new Vector2(stretch ? 1f : 0.5f, 0f);
            rect.pivot = new Vector2(0.5f, 0f);
            rect.anchoredPosition = new Vector2(x, y);
            rect.sizeDelta = new Vector2(stretch ? 0f : width, height);
        }

        static TMP_Text NewText(string name, Transform parent, TMP_FontAsset font, float size, Color color,
                                TextAlignmentOptions alignment)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            var text = go.GetComponent<TextMeshProUGUI>();
            if (font != null) text.font = font;
            text.fontSize = size;
            text.color = color;
            text.alignment = alignment;
            text.raycastTarget = false;
            text.textWrappingMode = TextWrappingModes.NoWrap;
            return text;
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
