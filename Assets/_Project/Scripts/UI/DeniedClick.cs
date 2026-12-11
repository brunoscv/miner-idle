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
    /// <para>Vale o estado do botão <b>quando o dedo encostou</b> (2026-12-11): o clique do <see cref="Button"/> roda antes
    /// deste, a compra acontece e a loja se atualiza na hora; se o saldo que sobrou não paga o próximo nível, o botão já
    /// está apagado quando este clique chega. Olhando só o estado do fim, a compra tocava também o "sem saldo".</para>
    /// </summary>
    public sealed class DeniedClick : MonoBehaviour, IPointerDownHandler, IPointerClickHandler
    {
        Selectable _target;
        Action _denied;
        bool _deniedAtPress;

        /// <summary>Põe (ou reaproveita) o aviso no botão.</summary>
        public static void Attach(Selectable target, Action denied)
        {
            if (target == null || denied == null) return;
            var click = target.GetComponent<DeniedClick>();
            if (click == null) click = target.gameObject.AddComponent<DeniedClick>();
            click._target = target;
            click._denied = denied;
        }

        public void OnPointerDown(PointerEventData eventData) =>
            _deniedAtPress = _target != null && !_target.interactable;

        public void OnPointerClick(PointerEventData eventData)
        {
            // Apagado ao encostar e ainda apagado ao soltar: o toque foi mesmo sem saldo. Se acendeu no meio (o saldo chegou),
            // o Button já comprou e toca a compra.
            bool denied = _deniedAtPress && _target != null && !_target.interactable;
            _deniedAtPress = false;
            if (denied) _denied?.Invoke();
        }
    }
}
