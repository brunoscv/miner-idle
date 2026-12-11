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
        [Tooltip("Segundos do começo da cena sem som (as janelas se arrumam).")]
        [SerializeField, Min(0f)] float quietStartSeconds = 0.5f;

        void OnEnable() => Play(Sfx.WindowOpen);
        void OnDisable() => Play(Sfx.WindowClose);

        void Play(Sfx sfx)
        {
            if (soundBoard == null || !soundBoard.isActiveAndEnabled) return;
            if (Time.timeSinceLevelLoad < quietStartSeconds) return;
            soundBoard.Play(sfx);
        }
    }
}
