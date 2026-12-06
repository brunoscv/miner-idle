using System;
using MinersIdle.Presentation;
using TMPro;
using UnityEngine;

namespace MinersIdle.UI
{
    /// <summary>
    /// A ampulheta do raro (M9o E2; D-355, D-400, D-407; mockup <c>tools/ci/out/m9o-e0-ampulheta*.png</c>): o primeiro slot
    /// da coluna dos bônus, com o anel roxo das cartas do raro esvaziando e o tempo embaixo ("0:42"). A areia de cima
    /// acompanha o anel. Com o raro na fila, o halo pisca e o rótulo vira "RARO!"; com a janela aberta, fica cheia, parada
    /// (o Núcleo para o contador, <see cref="Core.MiningSimulation.IsRareWaiting"/>). Antes do andar do raro, não existe.
    /// Fica no objeto da coluna (sempre ligado) e liga e desliga o slot. Só lê a simulação; o texto muda uma vez por
    /// segundo, sem alocar (os textos de cada segundo ficam prontos).
    /// </summary>
    public sealed class RareHourglass : MiningViewBase
    {
        const float BlinkPeriod = 0.5f;

        [Tooltip("O slot da ampulheta, o primeiro filho da lista dos ícones (liga só com o contador andando).")]
        [SerializeField] GameObject slot;
        [SerializeField] UnityEngine.UI.Image ring;
        [SerializeField] UnityEngine.UI.Image icon;
        [SerializeField] TMP_Text label;
        [Tooltip("O halo atrás do slot: pisca com o raro na fila.")]
        [SerializeField] UnityEngine.UI.Image halo;
        [Tooltip("A ampulheta da vazia (areia toda embaixo) à cheia (toda em cima).")]
        [SerializeField] Sprite[] frames = Array.Empty<Sprite>();

        [Header("Textos")]
        [Tooltip("O tempo até o raro. {0} = minutos · {1} = segundos (\"0:42\").")]
        [SerializeField] string timeFormat = "{0}:{1:00}";
        [Tooltip("No lugar do tempo, com o raro na fila.")]
        [SerializeField] string rareLabel;

        [Header("Cores")]
        [Tooltip("D-407: o roxo das cartas do raro, para separar dos bônus.")]
        [SerializeField] Color ringColor = new Color32(0xB8, 0x6B, 0xFF, 0xFF);
        [SerializeField] Color timeColor = new Color32(0xF5, 0xF7, 0xF8, 0xFF);
        [SerializeField] Color rareColor = new Color32(0xF2, 0xA9, 0x00, 0xFF);
        [SerializeField, Range(0f, 1f)] float haloDimAlpha = 0.2f;

        string[] _times = Array.Empty<string>();
        double _timesFor = -1;
        int _shownSecond = int.MinValue;
        int _shownFrame = -1;

        public bool IsShown => slot != null && slot.activeSelf;
        public string LabelText => label != null ? label.text : "";
        public float Fill => ring != null ? ring.fillAmount : 0f;
        public bool IsBlinking => halo != null && halo.gameObject.activeSelf;

        void Awake()
        {
            if (ring != null) ring.color = ringColor;
            if (slot != null) slot.SetActive(false);
        }

        protected override void Rebuild(Core.MiningSimulation simulation)
        {
            _shownSecond = int.MinValue;
            _shownFrame = -1;
        }

        void Update()
        {
            var simulation = Simulation;
            bool counting = simulation != null && simulation.IsRareCounting && simulation.RareInterval > 0;
            if (slot != null && slot.activeSelf != counting) slot.SetActive(counting);
            if (!counting) return;

            double interval = simulation.RareInterval;
            double left = simulation.IsRareWaiting ? interval : Math.Min(interval, simulation.RareCountdown);
            float fraction = Mathf.Clamp01((float)(left / interval));
            if (ring != null) ring.fillAmount = fraction;
            if (frames.Length > 0)
            {
                int frame = Mathf.Clamp(Mathf.RoundToInt(fraction * (frames.Length - 1)), 0, frames.Length - 1);
                if (frame != _shownFrame && icon != null)
                {
                    _shownFrame = frame;
                    icon.sprite = frames[frame];
                }
            }

            bool onTrack = simulation.IsRareOnTrack;
            if (halo != null)
            {
                if (halo.gameObject.activeSelf != onTrack) halo.gameObject.SetActive(onTrack);
                if (onTrack)
                {
                    var color = halo.color;
                    color.a = Mathf.Repeat(Time.unscaledTime, BlinkPeriod) < BlinkPeriod * 0.5f ? 1f : haloDimAlpha;
                    halo.color = color;
                }
            }

            int second = onTrack ? -1 : (int)Math.Ceiling(left - 1e-9);
            if (second == _shownSecond || label == null) return;
            _shownSecond = second;
            if (onTrack)
            {
                label.text = rareLabel;
                label.color = rareColor;
                return;
            }
            label.text = TimeText(second, interval);
            label.color = timeColor;
        }

        /// <summary>O texto do segundo, dos prontos (refeitos só quando o intervalo muda: o "Contador 5 s" do DBG).</summary>
        string TimeText(int second, double interval)
        {
            if (_timesFor != interval)
            {
                _timesFor = interval;
                int count = (int)Math.Ceiling(interval) + 1;
                _times = new string[count];
                for (int i = 0; i < count; i++) _times[i] = string.Format(timeFormat, i / 60, i % 60);
            }
            return _times[Mathf.Clamp(second, 0, _times.Length - 1)];
        }
    }
}
