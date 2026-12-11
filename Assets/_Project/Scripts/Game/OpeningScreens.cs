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

        [SerializeField, Min(0f)] float logoFadeSeconds = 0.4f;
        [Tooltip("Tempo da logo do estúdio inteira na tela.")]
        [SerializeField, Min(0f)] float studioSeconds = 1.5f;
        [SerializeField, Min(0f)] float fadeSeconds = 0.3f;
        [Tooltip("Tempo mínimo da tela de início no começo do jogo (ela fica mais se a cena Game ainda não carregou).")]
        [SerializeField, Min(0f)] float titleSeconds = 1.5f;
        [Tooltip("Tempo da tela de início no DBG (para dar para olhar).")]
        [SerializeField, Min(0f)] float previewTitleSeconds = 3f;

        public int ScreenCount => titleScreens.Length;

        /// <summary>A tela de início escolhida (vale para a próxima abertura).</summary>
        public int ScreenIndex
        {
            get => screenIndex;
            set => screenIndex = ScreenCount == 0 ? 0 : ((value % ScreenCount) + ScreenCount) % ScreenCount;
        }

        public bool IsPlaying { get; private set; }

        void Awake()
        {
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
            ShowChosenScreen();
            if (screens != null) screens.SetActive(true);
            SetAlpha(root, 1f);
            SetAlpha(studio, 1f);
            SetAlpha(logo, 0f);

            yield return Fade(logo, 0f, 1f, logoFadeSeconds);
            yield return Wait(studioSeconds);
            yield return Fade(studio, 1f, 0f, fadeSeconds); // o preto some e revela a tela de início

            float shownAt = Time.unscaledTime;
            while ((ready != null && !ready()) || Time.unscaledTime - shownAt < titleMinSeconds) yield return null;

            yield return Fade(root, 1f, 0f, fadeSeconds);
            Hide();
        }

        /// <summary>O começo do jogo (o <see cref="GameBootstrap"/>), com o tempo mínimo da tela de início.</summary>
        public IEnumerator RunBoot(Func<bool> ready) => Run(ready, titleSeconds);

        /// <summary>DBG: toca a abertura com a tela escolhida, por cima do jogo.</summary>
        public void Preview()
        {
            StopAllCoroutines();
            StartCoroutine(Run(null, previewTitleSeconds));
        }

        /// <summary>Para e esconde (o toque na abertura do DBG).</summary>
        public void Hide()
        {
            StopAllCoroutines();
            IsPlaying = false;
            if (screens != null) screens.SetActive(false);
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
