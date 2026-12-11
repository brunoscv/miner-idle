using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace MinersIdle.Game
{
    /// <summary>
    /// A abertura do jogo (M10b, pedido do Bruno em 2026-12-11): a logo do estúdio (Allumia Studio) branca no fundo preto,
    /// que some revelando a tela de início com a arte do jogo; a tela fica até o jogo estar pronto (e um tempo mínimo) e
    /// esmaece. Na cena Bootstrap, o <see cref="GameBootstrap"/> toca a abertura enquanto a cena Game carrega por trás. Na
    /// cena Game há uma cópia escondida que o DBG → "Abertura" toca para mostrar (ao Apellon) cada uma das telas de início.
    /// O tempo é o real (<see cref="Time.unscaledDeltaTime"/>): o ×20 do DBG não acelera a abertura.
    /// <para>M10b E2 (D-436): a barra de carregamento. Quem carrega (o <see cref="GameBootstrap"/>) diz até onde chegou e
    /// em que passo está (<see cref="SetProgress"/>); a barra anda até lá numa velocidade máxima (<see cref="fillSeconds"/>
    /// do vazio ao cheio), para nada pular, e a tela só sai com a barra cheia e o jogo pronto. O texto do passo troca
    /// quando a barra chega ao começo dele. Quem desenha é o <c>OpeningBar</c> (na UI).</para>
    /// </summary>
    public sealed class OpeningScreens : MonoBehaviour
    {
        [Tooltip("Tudo da abertura (liga e desliga junto).")]
        [SerializeField] GameObject screens;
        [Tooltip("O todo, para o esmaecer do fim.")]
        [SerializeField] CanvasGroup root;
        [Tooltip("O fundo preto com a logo do estúdio, por cima da tela de início.")]
        [SerializeField] CanvasGroup studio;
        [Tooltip("Só a logo (entra num esmaecer sobre o preto).")]
        [SerializeField] CanvasGroup logo;
        [Tooltip("As telas de início; aparece uma (a escolhida).")]
        [SerializeField] GameObject[] titleScreens = new GameObject[0];
        [Tooltip("A tela de início que aparece (0 = a primeira).")]
        [SerializeField, Min(0)] int screenIndex;
        [Tooltip("A cópia da cena Game (só o DBG toca): começa escondida e um toque fecha.")]
        [SerializeField] bool previewOnly;
        [Tooltip("O toque em qualquer lugar (só na cópia do DBG).")]
        [SerializeField] Button skip;

        [Tooltip("D-445: o aparecer da logo no preto (aos poucos, enquanto cresce).")]
        [SerializeField, Min(0f)] float logoFadeSeconds = 1f;
        [Tooltip("D-445: o tamanho da logo no começo (1 = o tamanho final); ela cresce até 1 durante toda a tela, " +
                 "como quem chega perto.")]
        [SerializeField, Range(0.1f, 1f)] float logoStartScale = 0.6f;
        [Tooltip("D-446: a lamparina da logo (com os tracinhos dentro). Ela aparece e cresce; o nome fica parado. " +
                 "Vazio = a logo inteira cresce (como na D-445).")]
        [SerializeField] CanvasGroup logoLamp;
        [Tooltip("D-446: os tracinhos de luz em volta da lamparina, que piscam como chama.")]
        [SerializeField] CanvasGroup logoRays;
        [Tooltip("D-446: o aparecer da lamparina (o nome aparece no logoFadeSeconds).")]
        [SerializeField, Min(0.01f)] float lampFadeSeconds = 1.5f;
        [Tooltip("D-446: quando os tracinhos começam a acender, depois do começo.")]
        [SerializeField, Min(0f)] float raysDelay = 0.6f;
        [Tooltip("D-446: o mais apagado que os tracinhos ficam ao piscar (1 = não piscam).")]
        [SerializeField, Range(0f, 1f)] float raysMin = 0.2f;
        [Tooltip("D-446: a rapidez do piscar.")]
        [SerializeField, Min(0f)] float raysSpeed = 6f;
        [Tooltip("D-445: o som da tela da logo (a fogueira estalando). Sem som = a logo em silêncio.")]
        [SerializeField] AudioSource logoSound;
        [Tooltip("D-445: o volume do som da logo, vezes o volume dos efeitos do jogador.")]
        [SerializeField, Range(0f, 1f)] float logoSoundVolume = 0.8f;
        [Tooltip("D-445: na cópia do DBG, os ajustes do jogador (o volume dos efeitos). Na Bootstrap quem diz é o " +
                 "GameBootstrap (EffectsVolume), porque ali os ajustes ainda não foram lidos.")]
        [SerializeField] GameSettings settings;
        [Tooltip("Tempo da logo do estúdio inteira na tela.")]
        [SerializeField, Min(0f)] float studioSeconds = 3f; // D-443: a logo parada 3 s
        [SerializeField, Min(0f)] float fadeSeconds = 0.3f;
        [Tooltip("Tempo mínimo da tela de início no começo do jogo (ela fica mais se a cena Game ainda não carregou).")]
        [SerializeField, Min(0f)] float titleSeconds = 1f; // D-436: título ~1 s (P4)
        [Tooltip("Tempo da tela de início no DBG (para dar para olhar).")]
        [SerializeField, Min(0f)] float previewTitleSeconds = 3f;
        [Tooltip("D-436: a barra leva no mínimo isto do vazio ao cheio (a velocidade máxima; não é espera inventada).")]
        [SerializeField, Min(0.01f)] float fillSeconds = 1f;
        [Tooltip("D-442: no começo do jogo, com tudo carregado, a barra para aqui e espera holdSeconds (para a dica, a barra e " +
                 "a arte serem vistas); depois vai a 100% e o jogo entra.")]
        [SerializeField, Range(0f, 1f)] float holdAt = 0.95f;
        [Tooltip("D-442: a espera em holdAt, em segundos (0 = sem espera, como na D-436).")]
        [SerializeField, Min(0f)] float holdSeconds = 5f;

        /// <summary>Os passos do carregamento (os textos estão nos <c>OpeningTexts</c>, na mesma ordem).</summary>
        public const int StepOpenScene = 0, StepReadSave = 1, StepOffline = 2, StepPrepare = 3, StepCount = 4;

        float _target;
        float _cap = 1f; // D-442: até onde a barra pode ir antes da espera
        readonly float[] _stepStart = new float[StepCount];

        public int ScreenCount => titleScreens.Length;

        /// <summary>A tela de início escolhida (vale para a próxima abertura).</summary>
        public int ScreenIndex
        {
            get => screenIndex;
            set => screenIndex = ScreenCount == 0 ? 0 : ((value % ScreenCount) + ScreenCount) % ScreenCount;
        }

        public bool IsPlaying { get; private set; }

        /// <summary>D-445: o volume dos efeitos do jogador para o som da logo (a Bootstrap lê do arquivo de ajustes).</summary>
        public float EffectsVolume { get; set; } = 1f;

        /// <summary>A logo já saiu e a tela de início está à vista (a hora de trocar de cena por trás).</summary>
        public bool IsTitleShown { get; private set; }

        /// <summary>A barra como está na tela (0 a 1).</summary>
        public float Progress { get; private set; }

        /// <summary>O passo que a barra mostra agora (o último cujo começo ela já passou).</summary>
        public int Step
        {
            get
            {
                int step = StepOpenScene;
                for (int i = 0; i < StepCount; i++)
                    if (Progress + 1e-4f >= _stepStart[i]) step = i;
                return step;
            }
        }

        /// <summary>
        /// O carregamento chegou a <paramref name="target"/> (0 a 1; só cresce) no passo <paramref name="step"/>. O passo
        /// começa onde a barra estava pedindo para ir até aqui.
        /// </summary>
        public void SetProgress(float target, int step)
        {
            if (step >= 0 && step < StepCount && _stepStart[step] > 1f) _stepStart[step] = _target;
            _target = Mathf.Clamp(Mathf.Max(_target, target), 0f, 1f);
        }

        void ResetProgress()
        {
            Progress = _target = 0f;
            _cap = 1f;
            for (int i = 0; i < StepCount; i++) _stepStart[i] = float.PositiveInfinity;
            _stepStart[StepOpenScene] = 0f;
        }

        void Update()
        {
            float goal = Mathf.Min(_target, _cap);
            if (Progress < goal) Progress = Mathf.MoveTowards(Progress, goal, Time.unscaledDeltaTime / fillSeconds);
        }

        void Awake()
        {
            ResetProgress();
            if (previewOnly) Hide();
        }

        void OnEnable()
        {
            if (skip != null && previewOnly) skip.onClick.AddListener(Hide);
        }

        void OnDisable()
        {
            if (skip != null) skip.onClick.RemoveListener(Hide);
        }

        /// <summary>
        /// A abertura inteira: a logo, a tela de início até <paramref name="ready"/> (null = já pronto) e o tempo mínimo,
        /// e o esmaecer do fim. Termina com tudo escondido.
        /// </summary>
        public IEnumerator Run(Func<bool> ready, float titleMinSeconds)
        {
            IsPlaying = true;
            IsTitleShown = false;
            ShowChosenScreen();
            if (screens != null) screens.SetActive(true);
            SetAlpha(root, 1f);
            SetAlpha(studio, 1f);
            SetAlpha(logo, 0f);

            // D-445: a logo aparece pequena e vai crescendo a tela toda (o "chegar perto"), com a fogueira estalando.
            StartCoroutine(Grow(logoFadeSeconds + studioSeconds + fadeSeconds));
            StartLogoSound();
            yield return Fade(logo, 0f, 1f, logoFadeSeconds);
            yield return Wait(studioSeconds);
            StartCoroutine(FadeSound(fadeSeconds + LogoSoundTail));
            yield return Fade(studio, 1f, 0f, fadeSeconds); // o preto some e revela a tela de início
            IsTitleShown = true;

            float shownAt = Time.unscaledTime;
            // D-442: com tudo carregado, a barra espera em holdAt antes do fim.
            if (_cap < 1f)
            {
                while ((ready != null && !ready()) || Progress < _cap - 1e-4f) yield return null;
                yield return Wait(holdSeconds);
                _cap = 1f;
            }
            while ((ready != null && !ready()) || Progress < 1f || Time.unscaledTime - shownAt < titleMinSeconds)
                yield return null;

            yield return Fade(root, 1f, 0f, fadeSeconds);
            Hide();
        }

        /// <summary>O começo do jogo (o <see cref="GameBootstrap"/>), com o tempo mínimo da tela de início.</summary>
        public IEnumerator RunBoot(Func<bool> ready) => Run(ready, titleSeconds);

        /// <summary>
        /// O começo do jogo com a barra (M10b E2): a abertura corre aqui, à parte; quem carrega vai chamando
        /// <see cref="SetProgress"/> e diz quando o jogo está pronto (<paramref name="ready"/>).
        /// </summary>
        public void StartBoot(Func<bool> ready)
        {
            StopAllCoroutines();
            ResetProgress();
            if (holdSeconds > 0f) _cap = holdAt; // D-442: só no começo do jogo, não no DBG
            StartCoroutine(Run(ready, titleSeconds));
        }

        /// <summary>DBG: toca a abertura com a tela escolhida, por cima do jogo, com a barra passando pelos 4 passos.</summary>
        public void Preview()
        {
            StopAllCoroutines();
            ResetProgress();
            StartCoroutine(Run(null, previewTitleSeconds));
            StartCoroutine(FakeLoading());
        }

        /// <summary>DBG: os passos de um em um, para ver a barra andando (no Editor tudo carrega rápido demais).</summary>
        IEnumerator FakeLoading()
        {
            while (!IsTitleShown) yield return null;
            float stepSeconds = previewTitleSeconds / StepCount;
            for (int i = 0; i < StepCount; i++)
            {
                SetProgress((i + 1f) / StepCount, i);
                yield return Wait(stepSeconds);
            }
        }

        /// <summary>Para e esconde (o toque na abertura do DBG).</summary>
        /// <summary>A abertura acabou (esmaeceu ou foi fechada). O <c>SoundBoard</c> solta os efeitos aqui (D-442).</summary>
        public event Action Finished;

        public void Hide()
        {
            StopAllCoroutines();
            bool wasPlaying = IsPlaying;
            IsPlaying = false;
            if (logoSound != null) logoSound.Stop();
            if (logo != null) logo.transform.localScale = Vector3.one;
            if (logoLamp != null) logoLamp.transform.localScale = Vector3.one;
            IsTitleShown = false;
            if (screens != null) screens.SetActive(false);
            if (wasPlaying) Finished?.Invoke();
        }

        /// <summary>D-445: o som da logo ainda some um pouco depois do preto (em vez de cortar seco).</summary>
        const float LogoSoundTail = 0.6f;

        /// <summary>
        /// D-445/D-446: a lamparina (ou a logo inteira, sem as camadas) de <see cref="logoStartScale"/> a 1, rápido no
        /// começo e devagar no fim, aparecendo em <see cref="lampFadeSeconds"/>; os tracinhos acendem depois de
        /// <see cref="raysDelay"/> e piscam como chama até a logo sumir.
        /// </summary>
        IEnumerator Grow(float seconds)
        {
            var target = logoLamp != null ? logoLamp.transform : logo != null ? logo.transform : null;
            if (target == null) yield break;
            SetAlpha(logoLamp, 0f);
            SetAlpha(logoRays, 0f);
            float seed = UnityEngine.Random.value * 100f;
            for (float t = 0f; t < seconds; t += Time.unscaledDeltaTime)
            {
                float k = 1f - (1f - t / seconds) * (1f - t / seconds); // ease-out
                target.localScale = Vector3.one * Mathf.Lerp(logoStartScale, 1f, k);
                SetAlpha(logoLamp, Mathf.Clamp01(t / lampFadeSeconds));
                SetAlpha(logoRays, Mathf.Clamp01((t - raysDelay) / RaysFadeSeconds) * Flicker(t, seed));
                yield return null;
            }
            target.localScale = Vector3.one;
            SetAlpha(logoLamp, 1f);
        }

        const float RaysFadeSeconds = 0.5f;

        /// <summary>D-446: o brilho dos tracinhos (ruído suave, como a luz de uma chama), de raysMin a 1.</summary>
        float Flicker(float t, float seed)
        {
            float noise = Mathf.Clamp01((Mathf.PerlinNoise(t * raysSpeed, seed) - 0.2f) / 0.6f);
            return Mathf.Lerp(raysMin, 1f, noise);
        }

        void StartLogoSound()
        {
            if (logoSound == null || logoSound.clip == null) return;
            float effects = settings != null ? settings.EffectsVolume : EffectsVolume;
            logoSound.volume = logoSoundVolume * Mathf.Clamp01(effects);
            if (logoSound.volume <= 0f) return;
            logoSound.time = 0f;
            logoSound.Play();
        }

        IEnumerator FadeSound(float seconds)
        {
            if (logoSound == null || !logoSound.isPlaying) yield break;
            float from = logoSound.volume;
            for (float t = 0f; t < seconds; t += Time.unscaledDeltaTime)
            {
                logoSound.volume = Mathf.Lerp(from, 0f, t / seconds);
                yield return null;
            }
            logoSound.Stop();
        }

        void ShowChosenScreen()
        {
            int chosen = ScreenIndex;
            for (int i = 0; i < titleScreens.Length; i++)
                if (titleScreens[i] != null) titleScreens[i].SetActive(i == chosen);
        }

        static void SetAlpha(CanvasGroup group, float alpha)
        {
            if (group != null) group.alpha = alpha;
        }

        static IEnumerator Wait(float seconds)
        {
            for (float t = 0f; t < seconds; t += Time.unscaledDeltaTime) yield return null;
        }

        static IEnumerator Fade(CanvasGroup group, float from, float to, float seconds)
        {
            for (float t = 0f; t < seconds; t += Time.unscaledDeltaTime)
            {
                SetAlpha(group, Mathf.Lerp(from, to, t / seconds));
                yield return null;
            }
            SetAlpha(group, to);
        }
    }
}
