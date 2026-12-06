using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MinersIdle.UI
{
    /// <summary>
    /// Uma linha da lista dos marcos (M9q E2, D-423): o andar, o nome, a frase e, à direita, o ✓ (já liberado) ou
    /// "PRÓXIMO". Quem preenche é a <see cref="MilestonesScreen"/>.
    /// </summary>
    public sealed class MilestoneRowView : MonoBehaviour
    {
        [SerializeField] CanvasGroup group;
        [SerializeField] TMP_Text floor;
        [SerializeField] TMP_Text title;
        [SerializeField] TMP_Text description;
        [SerializeField] Image check;
        [SerializeField] TMP_Text next;
        [SerializeField] Image highlight;

        public string FloorText => floor != null ? floor.text : "";
        public string TitleText => title != null ? title.text : "";
        public bool IsDone => check != null && check.gameObject.activeSelf;
        public bool IsNext => next != null && next.gameObject.activeSelf;

        /// <param name="done">Já liberado: apagado de leve, com o ✓.</param>
        /// <param name="isNext">O próximo: em destaque, com "PRÓXIMO".</param>
        public void Show(string floorText, string titleText, string descriptionText, string nextText, bool done, bool isNext,
                         Color textColor, Color doneColor, Color nextColor, float doneAlpha)
        {
            if (floor != null)
            {
                floor.text = floorText;
                floor.color = isNext ? nextColor : done ? doneColor : textColor;
            }
            if (title != null)
            {
                title.text = titleText;
                title.color = isNext ? nextColor : textColor;
            }
            if (description != null) description.text = descriptionText;
            if (check != null && check.gameObject.activeSelf != done) check.gameObject.SetActive(done);
            if (next != null)
            {
                if (next.gameObject.activeSelf != isNext) next.gameObject.SetActive(isNext);
                next.text = nextText;
            }
            if (highlight != null && highlight.gameObject.activeSelf != isNext) highlight.gameObject.SetActive(isNext);
            if (group != null) group.alpha = done ? doneAlpha : 1f;
        }
    }
}
