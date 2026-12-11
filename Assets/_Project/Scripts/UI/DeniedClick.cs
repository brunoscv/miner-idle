using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MinersIdle.UI
{
    /// <summary>
    /// M10a (pedido do Bruno em 2026-12-11): o toque num botão de compra apagado (sem saldo ou no máximo) avisa quem montou
    /// o botão, que toca o "sem saldo". O <see cref="Button"/> apagado ignora o toque; este componente, no mesmo objeto,
    /// recebe o mesmo clique e só age quando o botão está apagado. Criado uma vez pela linha da loja, no Bind.
    /// </summary>
    public sealed class DeniedClick : MonoBehaviour, IPointerClickHandler
    {
        Selectable _target;
        Action _denied;

        /// <summary>Põe (ou reaproveita) o aviso no botão.</summary>
        public static void Attach(Selectable target, Action denied)
        {
            if (target == null || denied == null) return;
            var click = target.GetComponent<DeniedClick>();
            if (click == null) click = target.gameObject.AddComponent<DeniedClick>();
            click._target = target;
            click._denied = denied;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (_target != null && !_target.interactable) _denied?.Invoke();
        }
    }
}
