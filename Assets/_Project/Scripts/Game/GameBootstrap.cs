using System.Collections;
using MinersIdle.Persistence;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MinersIdle.Game
{
    /// <summary>
    /// Ponto de entrada do app (cena Bootstrap): configura os quadros, carrega a cena Game e entrega a ela o save (M4) e
    /// o arquivo dos AJUSTES (M9, E4).
    /// É aqui que a sessão é montada (CLAUDE.md: composição no GameBootstrap, sem singletons). Abrir a cena Game direto
    /// pula este passo: a partida roda sem save.
    ///
    /// Splash (2026-10-22): enquanto a cena Game carrega, a arte de abertura fica na tela por pelo menos
    /// <see cref="splashSeconds"/> e some num esmaecer antes do jogo aparecer.
    /// M10b (2026-12-11): a abertura nova (<see cref="OpeningScreens"/>: a logo do estúdio no preto e a tela de início)
    /// toma o lugar da arte única quando está na cena.
    /// M10b E2 (D-436): com a abertura, a barra segue os passos de verdade: a cena Game carregando por trás (até 70%), a
    /// troca de cena com o save e os AJUSTES, o offline (se houve) e um quadro para a mina se montar. A abertura atravessa
    /// a troca de cena (<c>DontDestroyOnLoad</c>) e só sai com o jogo pronto.
    /// </summary>
    public class GameBootstrap : MonoBehaviour
    {
        public const string GameSceneName = "Game";

        /// <summary>Meta de quadros: o padrão do Unity no Android é 30 fps (medido no Moto G75, 2026-10-21).</summary>
        public const int TargetFrameRate = 60;

        [Tooltip("A arte de abertura (opcional: sem ela, o jogo abre direto).")]
        [SerializeField] CanvasGroup splash;
        [Tooltip("Tempo mínimo da arte de abertura na tela, em segundos.")]
        [SerializeField] float splashSeconds = 2f;
        [SerializeField] float splashFadeSeconds = 0.3f;
        [Tooltip("M10b: a abertura nova (logo do estúdio e tela de início). Com ela, a arte única acima não é usada.")]
        [SerializeField] OpeningScreens opening;

        void Awake()
        {
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = TargetFrameRate;
            // A tela sempre acesa (M9i #23, D-344) é um dos AJUSTES: quem a aplica é o SettingsEffects, na cena Game.
        }

        void Start()
        {
            // Sobrevive à troca de cena só até entregar o save.
            DontDestroyOnLoad(gameObject);
            StartCoroutine(LoadGame());
        }

        IEnumerator LoadGame()
        {
            var load = SceneManager.LoadSceneAsync(GameSceneName);
            if (opening != null)
            {
                yield return LoadWithOpening(load);
                yield break;
            }
            load.completed += _ => HandOverSave();
            load.completed += _ => Destroy(gameObject);
            if (splash == null) yield break;

            // A cena carrega por trás da arte; só entra quando a arte já ficou o tempo mínimo e esmaeceu.
            load.allowSceneActivation = false;
            float shownAt = Time.unscaledTime;
            while (load.progress < 0.9f || Time.unscaledTime - shownAt < splashSeconds) yield return null;

            for (float t = 0f; t < splashFadeSeconds; t += Time.unscaledDeltaTime)
            {
                splash.alpha = 1f - t / splashFadeSeconds;
                yield return null;
            }
            splash.alpha = 0f;
            load.allowSceneActivation = true;
        }

        /// <summary>
        /// D-445: o volume dos efeitos gravado, para o som da logo (os ajustes do jogo só são lidos na cena Game, depois
        /// dela). Sem arquivo, o de fábrica.
        /// </summary>
        static float ReadEffectsVolume()
        {
            var data = new SettingsStore(new FileSaveStore(Application.persistentDataPath, SettingsStore.FileName)).Load();
            float volume = data != null ? data.effectsVolume : SettingsData.DefaultEffectsVolume;
            return float.IsNaN(volume) ? SettingsData.DefaultEffectsVolume : Mathf.Clamp01(volume);
        }

        /// <summary>
        /// M10b E2 (D-436): a barra de verdade. Até 70%, a cena Game carregando (o Unity para em 0,9 até poder entrar);
        /// a troca de cena só acontece com a tela de início à vista (a logo do estúdio fica limpa); depois o save, o offline
        /// e um quadro para a mina se montar. A abertura esmaece sozinha quando a barra enche.
        /// </summary>
        IEnumerator LoadWithOpening(AsyncOperation load)
        {
            const float SceneShare = 0.7f, SaveShare = 0.85f, OfflineShare = 0.95f;

            DontDestroyOnLoad(opening.gameObject); // atravessa a troca de cena
            load.allowSceneActivation = false;
            bool ready = false, swapped = false;
            load.completed += _ =>
            {
                HandOverSave();
                swapped = true;
            };
            opening.EffectsVolume = ReadEffectsVolume(); // D-445: o som da logo respeita o volume dos efeitos
            opening.StartBoot(() => ready);

            while (load.progress < 0.9f)
            {
                opening.SetProgress(SceneShare * load.progress / 0.9f, OpeningScreens.StepOpenScene);
                yield return null;
            }
            opening.SetProgress(SceneShare, OpeningScreens.StepOpenScene);
            while (!opening.IsTitleShown) yield return null;

            opening.SetProgress(SaveShare, OpeningScreens.StepReadSave);
            yield return null; // o texto do passo aparece antes do tranco da troca
            load.allowSceneActivation = true;
            while (!swapped) yield return null;

            var runner = FindAnyObjectByType<MiningRunner>();
            if (runner != null && runner.Simulation != null && runner.Simulation.PendingOffline.HasShards)
                opening.SetProgress(OfflineShare, OpeningScreens.StepOffline);
            yield return null; // o Start da cena Game (a mina se monta)
            opening.SetProgress(1f, OpeningScreens.StepPrepare);
            ready = true;

            while (opening != null && opening.IsPlaying) yield return null;
            if (opening != null) Destroy(opening.gameObject);
            Destroy(gameObject);
        }

        void HandOverSave()
        {
            // Os AJUSTES num arquivo à parte (M9, E4, D-200): Apagar save não mexe neles. Antes do save (M9c E4): o offline
            // da abertura já desce andares com o avanço automático que o jogador escolheu.
            var settings = FindAnyObjectByType<GameSettings>();
            if (settings != null)
                settings.UseStore(new SettingsStore(new FileSaveStore(Application.persistentDataPath, SettingsStore.FileName)));
            else
                Debug.LogError("[Bootstrap] A cena Game não tem GameSettings: os ajustes não ficam gravados.");

            var runner = FindAnyObjectByType<MiningRunner>(); // uma vez, na troca de cena
            if (runner != null)
                runner.UseSave(new SaveService(new FileSaveStore(Application.persistentDataPath)),
                               new CalculationStore(new FileSaveStore(Application.persistentDataPath, CalculationStore.FileName)));
            else
                Debug.LogError("[Bootstrap] A cena Game não tem MiningRunner: o jogo vai rodar sem save.");
        }
    }
}
