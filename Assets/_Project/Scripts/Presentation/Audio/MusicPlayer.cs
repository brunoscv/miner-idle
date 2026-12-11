using MinersIdle.Core;
using UnityEngine;

namespace MinersIdle.Presentation
{
    /// <summary>
    /// A música (M10a E3, D-426, D-427): a faixa do bioma de agora (no <see cref="BiomeDefinition"/>) e a do descanso. Duas
    /// fontes que trocam suave (<see cref="crossfadeSeconds"/>) quando a faixa muda; dentro do mesmo grupo de biomas a faixa é
    /// a mesma e não reinicia. Com uma janela aberta (loja, AJUSTES, cartas…) a música só abaixa um pouco
    /// (<see cref="windowVolume"/>). O volume vem dos AJUSTES ("Música", D-428). O tempo é o real: o ×20 do DBG não acelera
    /// a troca. Nada é criado durante o jogo: as duas fontes nascem no Awake.
    /// </summary>
    public sealed class MusicPlayer : MiningViewBase
    {
        [Tooltip("Os biomas, na ordem (o mesmo array do DescentStage): cada um diz a sua faixa.")]
        [SerializeField] BiomeDefinition[] biomes = new BiomeDefinition[0];
        [Tooltip("A faixa do descanso (o resumo do dia e a loja do descanso, D-432).")]
        [SerializeField] AudioClip restMusic;
        [Tooltip("D-427: a troca suave entre duas faixas, em segundos.")]
        [SerializeField, Min(0f)] float crossfadeSeconds = 1.5f;
        [Tooltip("D-427: o volume com uma janela aberta, em relação ao normal.")]
        [SerializeField, Range(0f, 1f)] float windowVolume = 0.6f;
        [Tooltip("A mistura: a música por baixo dos efeitos (E4 acerta).")]
        [SerializeField, Range(0f, 1f)] float mixVolume = 0.7f;

        AudioSource _a, _b;   // _a = a faixa de agora; _b = a que está saindo
        float _fade = 1f;     // 0 → 1 durante a troca
        int _windows;
        float _duck = 1f;
        AudioClip _override;  // DBG: "Música: próxima"

        /// <summary>O volume dos AJUSTES (0 a 1).</summary>
        public float Volume { get; set; } = 0.6f;

        /// <summary>DBG: "Música: sim/não".</summary>
        public bool MusicEnabled { get; set; } = true;

        public AudioClip Current => _a != null ? _a.clip : null;

        void Awake()
        {
            _a = NewSource();
            _b = NewSource();
        }

        AudioSource NewSource()
        {
            var source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = true;
            source.volume = 0f;
            return source;
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            if (runner != null)
            {
                runner.Rested += OnRested;
                runner.RunStarted += Choose;
            }
        }

        protected override void OnDisable()
        {
            if (runner != null)
            {
                runner.Rested -= OnRested;
                runner.RunStarted -= Choose;
            }
            base.OnDisable();
        }

        protected override void Subscribe(MiningSimulation simulation) => simulation.CaveChanged += OnCaveChanged;
        protected override void Unsubscribe(MiningSimulation simulation) => simulation.CaveChanged -= OnCaveChanged;
        protected override void Rebuild(MiningSimulation simulation) => Choose();

        void OnCaveChanged(int cave) => Choose();
        void OnRested(RestSummary summary) => Choose();

        /// <summary>A faixa que devia tocar agora: a do DBG, a do descanso ou a do bioma.</summary>
        AudioClip Wanted()
        {
            if (_override != null) return _override;
            var simulation = Simulation;
            if (simulation == null) return null;
            if (simulation.IsResting && restMusic != null) return restMusic;
            int biome = simulation.Rules.BiomeOf(simulation.State.Cave);
            // Bioma sem faixa: a do bioma anterior mais próximo que tenha (as faixas chegam por grupo, D-426).
            for (int i = Mathf.Min(biome, biomes.Length - 1); i >= 0; i--)
                if (biomes[i] != null && biomes[i].Music != null) return biomes[i].Music;
            return null;
        }

        void Choose()
        {
            var clip = Wanted();
            if (clip == null || _a == null || clip == _a.clip) return;

            // A de agora vira a que sai; a nova entra do zero.
            (_a, _b) = (_b, _a);
            _a.clip = clip;
            _a.time = 0f;
            _a.volume = 0f;
            _a.Play();
            _fade = crossfadeSeconds > 0f ? 0f : 1f;
        }

        void Update()
        {
            if (_a == null) return;
            float dt = Time.unscaledDeltaTime;
            if (_fade < 1f) _fade = Mathf.Min(1f, _fade + dt / crossfadeSeconds);
            float duckTarget = _windows > 0 ? windowVolume : 1f;
            _duck = Mathf.MoveTowards(_duck, duckTarget, dt / 0.3f);

            float level = MusicEnabled ? Volume * mixVolume * _duck : 0f;
            _a.volume = level * _fade;
            _b.volume = level * (1f - _fade);
            if (_fade >= 1f && _b.isPlaying) _b.Stop();
        }

        /// <summary>Uma janela abriu (o <c>WindowSound</c>): a música abaixa um pouco até todas fecharem.</summary>
        public void WindowOpened() => _windows++;

        public void WindowClosed() => _windows = Mathf.Max(0, _windows - 1);

        // ── DBG → Som ──────────────────────────────────────────────────────────────────────────────────────────────

        /// <summary>As faixas que o DBG percorre: as dos biomas (sem repetir) e a do descanso.</summary>
        public int TrackCount
        {
            get
            {
                int count = 0;
                for (int i = 0; i < TracksLength; i++) if (TrackAt(i) != null) count++;
                return count;
            }
        }

        int TracksLength => biomes.Length + 1;

        AudioClip TrackAt(int i)
        {
            var clip = i < biomes.Length ? (biomes[i] != null ? biomes[i].Music : null) : restMusic;
            if (clip == null) return null;
            for (int j = 0; j < i; j++)
            {
                var earlier = j < biomes.Length ? (biomes[j] != null ? biomes[j].Music : null) : restMusic;
                if (earlier == clip) return null; // a mesma faixa em outro bioma
            }
            return clip;
        }

        /// <summary>DBG: toca a próxima faixa (depois da última, volta à do jogo de agora).</summary>
        public void DebugNext()
        {
            int start = -1;
            for (int i = 0; i < TracksLength; i++)
                if (TrackAt(i) != null && TrackAt(i) == _override) start = i;
            _override = null;
            for (int i = start + 1; i < TracksLength; i++)
            {
                if (TrackAt(i) == null) continue;
                _override = TrackAt(i);
                break;
            }
            Choose();
        }
    }
}
