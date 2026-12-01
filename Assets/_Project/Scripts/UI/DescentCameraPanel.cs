using System;
using MinersIdle.Core;
using MinersIdle.Game;
using MinersIdle.Presentation;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace MinersIdle.UI
{
    /// <summary>
    /// Controles da câmera da descida no DBG do jogo (M6, E3; D-61): os − e + da E1 para altura, inclinação, distância,
    /// campo de visão e largura do corredor (mais fáceis de acertar no celular que um slider), a intensidade dos efeitos
    /// (E4), Resolução (270/360/aparelho),
    /// Padrão (a câmera do v8, D-245), Câmera (v8 ⇄ F1, para comparar; Marco 9h) e Fechar. Uma linha mostra onde o anão fica na tela e quanto chão se vê à frente dele, para passar os
    /// números adiante. Abre pelo botão "Câmera" do DBG e fica aberto com o DBG fechado, para ajustar olhando o jogo.
    /// Os textos (rótulos e modelos) ficam na cena. Só no Editor e em Development Build.
    /// </summary>
    public sealed class DescentCameraPanel : MonoBehaviour
    {
        /// <summary>A ordem das linhas de ajuste no painel.</summary>
        public enum Setting
        {
            Height,
            Tilt,
            Distance,
            FieldOfView,
            CorridorWidth,
            EffectIntensity,
        }

        [Serializable]
        public sealed class Row
        {
            public TMP_Text label;
            [Tooltip("{0} = valor (formato pt-BR).")]
            public string format;
            public Button minus;
            public Button plus;
        }

        /// <summary>Passo de cada ajuste, na ordem de <see cref="Setting"/>.</summary>
        static readonly float[] Steps = { 0.1f, 1f, 0.1f, 1f, 0.1f, 0.25f };

        /// <summary>As resoluções do botão Resolução: a de referência (D-14), a do plano B e a do aparelho (0).</summary>
        static readonly int[] Resolutions = { 270, 360, 0 };

        const float RefreshSeconds = 0.5f;

        [SerializeField] DescentStage stage;
        [SerializeField] MiningRunner runner;
        [SerializeField] MiningFeedbackView feedback;
        [SerializeField] GameObject content;
        [SerializeField] Row[] rows = new Row[6];

        [SerializeField] TMP_Text readout;
        [Tooltip("{0} cabeça (% do topo) · {1} pés · {2} altura do anão (% da tela) · {3} chão à frente (m) · " +
                 "{4} segundos até o cristal · {5}×{6} resolução do render")]
        [SerializeField, TextArea(2, 5)] string readoutFormat;

        [SerializeField] Button resolution;
        [SerializeField] Button resetFraming;
        [SerializeField] Button close;
        [Tooltip("Passa pelos anões, para comparar: o do Apellon (M9m E6), o do PixelLab e o de 64 px (não fica salvo).")]
        [SerializeField] Button lowDwarf;
        [Tooltip("Rótulo do botão do anão para cada um, na ordem do DescentStage.DwarfLook.")]
        [SerializeField] string[] dwarfLabels = { "Anão: Apellon", "Anão: PixelLab", "Anão: 64px" };
        [Tooltip("Passa pelas 10 cavernas (M1b E8, D-102); o botão mostra o nome da caverna (não fica salvo).")]
        [SerializeField, FormerlySerializedAs("floor")] Button biome;
        [Tooltip("Passa pelas prévias da beira do caminho, A–D (M1b E11); o botão mostra a atual (não fica salvo).")]
        [SerializeField] Button edge;
        [Tooltip("Rótulo do botão da beira para cada prévia, na ordem A–D.")]
        [SerializeField] string[] edgeLabels;
        [Tooltip("Passa pelas alturas do esteio (4,5 m de hoje e as mais baixas da prévia); o botão mostra a atual (não fica salvo).")]
        [SerializeField] Button support;
        [Tooltip("Rótulo do botão do esteio para cada opção, na ordem do DescentStage.")]
        [SerializeField] string[] supportLabels;
        [Tooltip("Compara o golpe fluido (D-124, D-125): como era, só os efeitos, A1 e A2; o botão mostra o atual (não fica salvo).")]
        [SerializeField] Button strike;
        [Tooltip("Rótulo do botão do golpe para cada opção, na ordem de StrikeLooks: como era, só efeitos, A1, A2 (A1 e A2 com os efeitos).")]
        [SerializeField] string[] strikeLabels;
        [Tooltip("Passa pelas opções do montinho de areia nas beiras (D-146; só nos biomas com montinho): chão plano, arco e " +
                 "platô. Não fica salvo.")]
        [SerializeField] Button mound;
        [Tooltip("Rótulo do botão do montinho para cada opção, na ordem do DescentStage.MoundLook.")]
        [SerializeField] string[] moundLabels;
        [Tooltip("Passa pelos recuos do anão (D-148): 0, 20, 30, 40, 50, 60, 70 e 80% mais longe da câmera que os 5 m da F1, para " +
                 "caberem mais cristais à frente dele. Não fica salvo; a Distância ± e o Padrão F1 também mexem nisso.")]
        [SerializeField] Button setback;
        [Tooltip("Rótulo do botão do recuo para cada opção, na ordem de Setbacks, e mais um no fim para uma distância fora deles.")]
        [SerializeField] string[] setbackLabels;
        [Tooltip("Troca a câmera entre a do v8 (D-245, o padrão) e a F1 (D-69), para comparar. Não fica salvo.")]
        [SerializeField] Button preset;
        [Tooltip("Rótulo do botão da câmera para cada opção, na ordem de Presets, e mais um no fim para uma câmera fora deles.")]
        [SerializeField] string[] presetLabels;

        /// <summary>As opções do botão do golpe: quando sai o primeiro golpe (D-124) e se os efeitos estão ligados (D-125).</summary>
        static readonly (ArrivalStrike arrival, bool feel)[] StrikeLooks =
        {
            (ArrivalStrike.Wait, false), (ArrivalStrike.Wait, true), (ArrivalStrike.Charge, true), (ArrivalStrike.Immediate, true),
        };

        /// <summary>Os recuos do botão (D-148): quanto o anão fica mais longe da câmera que na F1 (0,2 = 20%).</summary>
        public static readonly float[] Setbacks = { 0f, 0.2f, 0.3f, 0.4f, 0.5f, 0.6f, 0.7f, 0.8f };

        /// <summary>As câmeras do botão Câmera (Marco 9h): a do v8, que é o padrão, e a F1 de antes.</summary>
        public static DescentFraming[] Presets => new[] { DescentFraming.GddV8, DescentFraming.F1 };

        UnityAction[] _minus;
        UnityAction[] _plus;
        float _refresh;
        TMP_Text _biomeLabel;
        TMP_Text _edgeLabel;
        TMP_Text _supportLabel;
        TMP_Text _strikeLabel;
        TMP_Text _moundLabel;
        TMP_Text _setbackLabel;
        TMP_Text _presetLabel;
        TMP_Text _dwarfLabel;

        public bool IsOpen => content.activeSelf;

        /// <summary>A câmera em uso (índice de <see cref="Presets"/>), ou −1 se foi mexida no ± ou no recuo.</summary>
        public int PresetLook
        {
            get
            {
                var framing = stage.Framing;
                var presets = Presets;
                for (int i = 0; i < presets.Length; i++)
                    if (framing.SameView(presets[i])) return i;
                return -1;
            }
        }

        /// <summary>
        /// Se a câmera é a F1 (altura, inclinação e campo de visão dela; a distância é a do recuo). Só nela o botão do
        /// recuo aparece (M9i E6, #5).
        /// </summary>
        public bool IsF1Camera
        {
            get
            {
                var framing = stage.Framing;
                var f1 = DescentFraming.F1;
                return Mathf.Abs(framing.height - f1.height) < 0.01f && Mathf.Abs(framing.tilt - f1.tilt) < 0.01f
                       && Mathf.Abs(framing.fieldOfView - f1.fieldOfView) < 0.01f;
            }
        }

        /// <summary>Se o botão do recuo está na tela (para testes).</summary>
        public bool IsSetbackShown => setback != null && setback.gameObject.activeSelf;

        /// <summary>O recuo em uso (índice de <see cref="Setbacks"/>), ou −1 se a distância não é nenhum deles.</summary>
        public int SetbackLook
        {
            get
            {
                float distance = stage.Framing.distance;
                for (int i = 0; i < Setbacks.Length; i++)
                    if (Mathf.Abs(distance - SetbackDistance(i)) < 0.01f) return i;
                return -1;
            }
        }

        /// <summary>
        /// A distância da câmera ao anão no recuo <paramref name="look"/>, em metros (5 m da F1 × (1 + recuo)). O recuo é uma
        /// ferramenta da F1 (D-148): na câmera do v8 o botão mostra "Recuo ?" e o primeiro clique leva o anão aos 5 m.
        /// </summary>
        public static float SetbackDistance(int look) => Round(DescentFraming.F1.distance * (1f + Setbacks[look]));

        /// <summary>A opção do golpe em uso (índice de <see cref="StrikeLooks"/>), ou −1 se não é nenhuma delas.</summary>
        public int StrikeLook
        {
            get
            {
                for (int i = 0; i < StrikeLooks.Length; i++)
                    if (StrikeLooks[i].arrival == runner.ArrivalStrike && StrikeLooks[i].feel == stage.StrikeFeel) return i;
                return -1;
            }
        }

        void Awake()
        {
            if (!Debug.isDebugBuild)
            {
                gameObject.SetActive(false); // evita o OnEnable antes da destruição
                Destroy(gameObject);
                return;
            }

            // Os delegados são criados uma vez, para poder tirar as mesmas instâncias no OnDisable.
            _minus = new UnityAction[rows.Length];
            _plus = new UnityAction[rows.Length];
            for (int i = 0; i < rows.Length; i++)
            {
                var setting = (Setting)i;
                _minus[i] = () => Change(setting, -1);
                _plus[i] = () => Change(setting, +1);
            }

            if (biome != null) _biomeLabel = biome.GetComponentInChildren<TMP_Text>();
            if (edge != null) _edgeLabel = edge.GetComponentInChildren<TMP_Text>();
            if (support != null) _supportLabel = support.GetComponentInChildren<TMP_Text>();
            if (strike != null) _strikeLabel = strike.GetComponentInChildren<TMP_Text>();
            if (mound != null) _moundLabel = mound.GetComponentInChildren<TMP_Text>();
            if (setback != null) _setbackLabel = setback.GetComponentInChildren<TMP_Text>();
            if (preset != null) _presetLabel = preset.GetComponentInChildren<TMP_Text>();
            if (lowDwarf != null) _dwarfLabel = lowDwarf.GetComponentInChildren<TMP_Text>();
            content.SetActive(false);
        }

        void OnEnable()
        {
            for (int i = 0; i < rows.Length; i++)
            {
                rows[i].minus.onClick.AddListener(_minus[i]);
                rows[i].plus.onClick.AddListener(_plus[i]);
            }
            resolution.onClick.AddListener(NextResolution);
            resetFraming.onClick.AddListener(ResetFraming);
            close.onClick.AddListener(Toggle);
            if (lowDwarf != null) lowDwarf.onClick.AddListener(ToggleLowDwarf);
            if (biome != null) biome.onClick.AddListener(NextBiome);
            if (edge != null) edge.onClick.AddListener(NextEdge);
            if (support != null) support.onClick.AddListener(NextSupport);
            if (strike != null) strike.onClick.AddListener(NextStrike);
            if (mound != null) mound.onClick.AddListener(NextMound);
            if (setback != null) setback.onClick.AddListener(NextSetback);
            if (preset != null) preset.onClick.AddListener(NextPreset);
        }

        void OnDisable()
        {
            for (int i = 0; i < rows.Length; i++)
            {
                rows[i].minus.onClick.RemoveListener(_minus[i]);
                rows[i].plus.onClick.RemoveListener(_plus[i]);
            }
            resolution.onClick.RemoveListener(NextResolution);
            resetFraming.onClick.RemoveListener(ResetFraming);
            close.onClick.RemoveListener(Toggle);
            if (lowDwarf != null) lowDwarf.onClick.RemoveListener(ToggleLowDwarf);
            if (biome != null) biome.onClick.RemoveListener(NextBiome);
            if (edge != null) edge.onClick.RemoveListener(NextEdge);
            if (support != null) support.onClick.RemoveListener(NextSupport);
            if (strike != null) strike.onClick.RemoveListener(NextStrike);
            if (mound != null) mound.onClick.RemoveListener(NextMound);
            if (setback != null) setback.onClick.RemoveListener(NextSetback);
            if (preset != null) preset.onClick.RemoveListener(NextPreset);
        }

        void Update()
        {
            if (!content.activeSelf) return;
            _refresh -= Time.unscaledDeltaTime;
            if (_refresh > 0f) return;
            _refresh = RefreshSeconds;
            Refresh();
        }

        /// <summary>Abre ou fecha (o botão "Câmera" do DBG e o "Fechar" daqui).</summary>
        void ToggleLowDwarf()
        {
            stage.NextDwarfLook();
            Refresh();
        }

        void NextBiome()
        {
            stage.NextBiome();
            _refresh = 0f;
        }

        void NextEdge()
        {
            stage.EdgeLook = (stage.EdgeLook + 1) % DescentStage.EdgeLooks;
            _refresh = 0f;
        }

        void NextSupport()
        {
            stage.SupportLook = (stage.SupportLook + 1) % stage.SupportLooks;
            _refresh = 0f;
        }

        void NextMound()
        {
            stage.MoundLook = (stage.MoundLook + 1) % DescentStage.MoundLooks;
            _refresh = 0f;
        }

        /// <summary>
        /// Próximo recuo do anão (D-148): 0 → 20 → 30 → 40 → 50 → 60 → 70 → 80% → 0. Só a distância muda; altura, inclinação e campo de
        /// visão ficam, então o anão sobe na tela, fica um pouco menor e o chão à frente dele cresce. Fora dos recuos (depois
        /// de um Distância ±), volta ao primeiro.
        /// </summary>
        public void NextSetback()
        {
            var framing = stage.Framing;
            framing.distance = SetbackDistance((SetbackLook + 1) % Setbacks.Length);
            stage.Framing = framing;
            _refresh = 0f;
        }

        /// <summary>
        /// Próxima câmera (Marco 9h): v8 → F1 → v8. Troca altura, inclinação, distância e campo de visão; a largura do
        /// corredor fica. Fora delas (depois de um ± ou de um recuo), volta para a do v8.
        /// </summary>
        public void NextPreset()
        {
            var next = Presets[(PresetLook + 1) % Presets.Length];
            next.corridorWidth = stage.Framing.corridorWidth;
            stage.Framing = next;
            _refresh = 0f;
        }

        /// <summary>Passa para a próxima opção do golpe (D-124, D-125): como era → só efeitos → A1 → A2.</summary>
        public void NextStrike()
        {
            var (arrival, feel) = StrikeLooks[(StrikeLook + 1) % StrikeLooks.Length];
            runner.ArrivalStrike = arrival;
            stage.StrikeFeel = feel;
            _refresh = 0f;
        }

        public void Toggle()
        {
            content.SetActive(!content.activeSelf);
            _refresh = 0f;
        }

        void Change(Setting setting, int direction)
        {
            float delta = Steps[(int)setting] * direction;
            var framing = stage.Framing;
            switch (setting)
            {
                case Setting.Height: framing.height = Round(framing.height + delta); break;
                case Setting.Tilt: framing.tilt = Round(framing.tilt + delta); break;
                case Setting.Distance: framing.distance = Round(framing.distance + delta); break;
                case Setting.FieldOfView: framing.fieldOfView = Round(framing.fieldOfView + delta); break;
                case Setting.CorridorWidth: framing.corridorWidth = Round(framing.corridorWidth + delta); break;
                case Setting.EffectIntensity: feedback.Intensity = feedback.Intensity + delta; break;
            }
            if (setting != Setting.EffectIntensity) stage.Framing = framing;
            _refresh = 0f;
        }

        /// <summary>Uma casa decimal: somar 0,1 dez vezes não pode virar 2,3999 (a intensidade anda em 0,25, exata em float).</summary>
        static float Round(float value) => Mathf.Round(value * 10f) / 10f;

        void NextResolution()
        {
            int current = Array.IndexOf(Resolutions, stage.InternalWidth);
            stage.InternalWidth = Resolutions[(current + 1) % Resolutions.Length];
            _refresh = 0f;
        }

        void ResetFraming()
        {
            stage.ResetFraming();
            _refresh = 0f;
        }

        void Refresh()
        {
            var framing = stage.Framing;
            float[] values =
            {
                framing.height, framing.tilt, framing.distance, framing.fieldOfView, framing.corridorWidth, feedback.Intensity,
            };
            for (int i = 0; i < rows.Length && i < values.Length; i++)
                rows[i].label.text = string.Format(rows[i].format, NumberFormatter.Format(values[i]));

            float aspect = stage.Aspect;
            float head = framing.FromTop(DescentFraming.DwarfHeight, framing.distance, aspect);
            float feet = framing.FromTop(0f, framing.distance, aspect);
            float ground = framing.GroundAhead(aspect);

            // Corrida e alcance da regra, em metros (D-58).
            var simulation = runner.Simulation;
            double speed = simulation != null ? simulation.Stats.WalkSpeed * stage.MetersPerUnit : 0;
            double reach = simulation != null ? simulation.Rules.MiningRange * stage.MetersPerUnit : 0;
            double seconds = speed > 0 ? Math.Max(0, ground - reach) / speed : 0;

            if (_biomeLabel != null && stage.Biome != null) _biomeLabel.text = stage.Biome.DisplayName;
            if (_edgeLabel != null && edgeLabels != null && stage.EdgeLook < edgeLabels.Length)
                _edgeLabel.text = edgeLabels[stage.EdgeLook];
            if (_supportLabel != null && supportLabels != null && stage.SupportLook < supportLabels.Length)
                _supportLabel.text = supportLabels[stage.SupportLook];
            int strikeLook = StrikeLook;
            if (_strikeLabel != null && strikeLabels != null && strikeLook >= 0 && strikeLook < strikeLabels.Length)
                _strikeLabel.text = strikeLabels[strikeLook];

            if (_moundLabel != null && moundLabels != null && stage.MoundLook < moundLabels.Length)
                _moundLabel.text = moundLabels[stage.MoundLook];
            // M9i E6 (#5): o recuo é da F1 (D-148); nas outras câmeras o botão some, em vez de mostrar "Recuo ?".
            bool setbackApplies = IsF1Camera;
            if (setback != null && setback.gameObject.activeSelf != setbackApplies) setback.gameObject.SetActive(setbackApplies);
            int setbackLook = SetbackLook;
            if (setbackLook < 0) setbackLook = Setbacks.Length; // o rótulo de "fora dos recuos"
            if (_setbackLabel != null && setbackLabels != null && setbackLook < setbackLabels.Length)
                _setbackLabel.text = setbackLabels[setbackLook];

            int dwarfLook = (int)stage.ShownDwarfLook;
            if (_dwarfLabel != null && dwarfLabels != null && dwarfLook < dwarfLabels.Length)
                _dwarfLabel.text = dwarfLabels[dwarfLook];

            int presetLook = PresetLook;
            if (presetLook < 0) presetLook = Presets.Length; // o rótulo de "outra câmera"
            if (_presetLabel != null && presetLabels != null && presetLook < presetLabels.Length)
                _presetLabel.text = presetLabels[presetLook];

            readout.text = string.Format(readoutFormat,
                Mathf.RoundToInt(head * 100f), Mathf.RoundToInt(feet * 100f), Mathf.RoundToInt((feet - head) * 100f),
                NumberFormatter.Format(Math.Round(ground, 1)), NumberFormatter.Format(Math.Round(seconds, 1)),
                stage.TargetWidth, stage.TargetHeight);
        }
    }
}
