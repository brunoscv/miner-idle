using MinersIdle.Presentation;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MinersIdle.UI
{
    /// <summary>
    /// M10a E2: o clique de um botão do jogo. Posto pelo setup em todo botão da cena (menos os do DBG e da abertura): um
    /// componente só, sem código em cada tela. O <see cref="SoundBoard"/> só toca se o mesmo toque não tocou um som de
    /// interface próprio (compra, sem saldo, janela…), para nunca sair dois sons de um toque. Botão apagado não toca aqui
    /// (o "sem saldo" é do <see cref="DeniedClick"/>).
    /// </summary>
    public sealed class ButtonSound : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] SoundBoard soundBoard;
        [SerializeField] Selectable target;

        public void OnPointerClick(PointerEventData eventData)
        {
            if (soundBoard == null || target == null || !target.IsInteractable()) return;
            soundBoard.RequestButton();
        }
    }
}
