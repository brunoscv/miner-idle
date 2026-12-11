using MinersIdle.Presentation;
using UnityEngine;

namespace MinersIdle.UI
{
    /// <summary>
    /// M10a (pedido do Bruno em 2026-12-11): o som de abrir e de fechar de uma janela (LOJA, AJUSTES, Boost, marcos…). Fica
    /// no objeto da tela, que as janelas ligam e desligam: ligar toca "Abrir", desligar toca "Fechar". Nada toca no
    /// começo da cena (as janelas se escondem no Awake) nem com o som desligado.
    /// </summary>
    public sealed class WindowSound : MonoBehaviour
    {
        [SerializeField] SoundBoard soundBoard;
        [Tooltip("M10a E3 (D-427): a música abaixa um pouco com a janela aberta.")]
        [SerializeField] MusicPlayer music;
        [Tooltip("Segundos do começo da cena sem som (as janelas se arrumam).")]
        [SerializeField, Min(0f)] float quietStartSeconds = 0.5f;

        bool _ducking;

        void OnEnable()
        {
            if (music != null && !_ducking)
            {
                music.WindowOpened();
                _ducking = true;
            }
            Play(Sfx.WindowOpen);
        }

        void OnDisable()
        {
            if (music != null && _ducking) music.WindowClosed();
            _ducking = false;
            Play(Sfx.WindowClose);
        }

        void Play(Sfx sfx)
        {
            if (soundBoard == null || !soundBoard.isActiveAndEnabled) return;
            if (Time.timeSinceLevelLoad < quietStartSeconds) return;
            soundBoard.Play(sfx);
        }
    }
}
