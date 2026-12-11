using System.Collections.Generic;
using MinersIdle.Core;
using MinersIdle.Game;
using UnityEngine;

namespace MinersIdle.Presentation
{
    /// <summary>
    /// Som provisório da mineração (M5, E4): um bipe para golpe, crítico, quebra, compra e marco (o
    /// do toque e o do combo saíram no M9g, D-311; a faísca no dedo não tem som). Só
    /// escuta a simulação. Os clipes são sintetizados uma vez no <c>Awake</c> (<see cref="SfxSynth"/>) e tocam num pool
    /// fixo de <see cref="AudioSource"/>: nada é criado durante o jogo. Desligável no DBG; o volume vem dos AJUSTES (M9, E4).
    /// <para>M10a E1 (D-426…D-433): os sons de verdade vêm do <see cref="SoundCatalog"/>; o bipe fica de reserva para o som
    /// sem arquivo. O golpe acima de 6 por segundo toca um sim, outro não (D-430); a compra automática toca mais baixo
    /// (D-431). O DBG → Som troca a opção de cada som durante o Play (não fica salvo).</para>
    /// </summary>
    public sealed class SoundBoard : MiningViewBase
    {
        const int FallbackSampleRate = 48000;

        [Tooltip("Quantos sons podem tocar ao mesmo tempo; com todas ocupadas, um é cortado (rodízio).")]
        [SerializeField, Min(1)] int voices = 8;
        [SerializeField, Range(0f, 1f)] float volume = 0.8f;
        [Tooltip("Variação aleatória de altura no golpe e no toque, para a repetição não cansar o ouvido.")]
        [SerializeField, Range(0f, 0.2f)] float pitchJitter = 0.06f;
        [Tooltip("Intervalo mínimo, em segundos reais, para repetir o mesmo som (evita a parede de som com tempo ×20).")]
        [SerializeField, Min(0f)] float minRepeatSeconds = 0.03f;
        [Tooltip("M10a: os arquivos de cada som (vazio = os bipes de antes).")]
        [SerializeField] SoundCatalog catalog;
        [Tooltip("D-430: golpes mais próximos que isto (em segundos reais) tocam um sim, outro não (6 por segundo).")]
        [SerializeField, Min(0f)] float fastHitSeconds = 1f / 6f;
        [Tooltip("D-431: o volume da compra automática, em relação à compra à mão.")]
        [SerializeField, Range(0f, 1f)] float autoPurchaseVolume = 0.5f;

        AudioClip[] _clips;
        AudioSource[] _sources;
        float[] _lastPlayed;
        int[] _played;
        int _nextVoice;
        float[] _volumeOverride; // D-440 (temporário): o volume da aba EFEITOS dos AJUSTES (menor que 0 = o do catálogo)
        int[] _option;   // a opção de cada som (a de fábrica do catálogo; o DBG → Som troca)
        int[] _nextClip; // a próxima variação, nos sons em sequência
        float _lastHitAt = float.NegativeInfinity;
        int _fastHits;
        bool _buttonPending;   // E2: o clique de botão espera o fim do quadro
        int _uiSoundFrame = -1; // o quadro em que tocou um som de interface próprio (compra, janela, sem saldo…)
        bool _bombWasCharged;
        bool _bombKnown;
        bool _hadOffline;

        public bool SoundEnabled { get; set; } = true;

        /// <summary>O volume dos efeitos, de 0 a 1: o dos AJUSTES (M9, E4), aplicado pelo <c>SettingsEffects</c>.</summary>
        public float Volume
        {
            get => volume;
            set => volume = Mathf.Clamp01(value);
        }
        public int Voices => _sources.Length;

        /// <summary>Quantas vezes o som tocou nesta cena (para os testes; não depende de haver placa de som).</summary>
        public int PlayedCount(Sfx sfx) => _played[(int)sfx];

        /// <summary>O primeiro arquivo da opção de agora, ou o bipe quando o som não tem arquivo.</summary>
        public AudioClip ClipOf(Sfx sfx)
        {
            var clips = CurrentClips(sfx, out _);
            return clips != null ? clips[0] : _clips[(int)sfx];
        }

        public SoundCatalog Catalog => catalog;

        void Awake()
        {
            int rate = AudioSettings.outputSampleRate > 0 ? AudioSettings.outputSampleRate : FallbackSampleRate;
            _clips = new AudioClip[SfxSynth.Count];
            for (int i = 0; i < _clips.Length; i++)
            {
                var sfx = (Sfx)i;
                var samples = SfxSynth.Render(sfx, rate);
                _clips[i] = AudioClip.Create(sfx.ToString(), samples.Length, 1, rate, false);
                _clips[i].SetData(samples, 0);
            }

            _sources = new AudioSource[voices];
            for (int i = 0; i < _sources.Length; i++)
            {
                var source = gameObject.AddComponent<AudioSource>();
                source.playOnAwake = false;
                source.spatialBlend = 0f;
                _sources[i] = source;
            }

            _lastPlayed = new float[_clips.Length];
            for (int i = 0; i < _lastPlayed.Length; i++) _lastPlayed[i] = float.NegativeInfinity;
            _played = new int[_clips.Length];
            _option = new int[_clips.Length];
            _volumeOverride = new float[_clips.Length];
            for (int i = 0; i < _volumeOverride.Length; i++) _volumeOverride[i] = -1f;
            _nextClip = new int[_clips.Length];
            for (int i = 0; i < _option.Length; i++)
            {
                var entry = catalog != null ? catalog.Find((Sfx)i) : null;
                _option[i] = entry != null ? entry.Chosen : 0;
            }
        }

        /// <summary>
        /// D-442: a abertura do começo do jogo ainda na tela (a cena Game já roda por trás dela). Os efeitos ficam calados
        /// até ela sair; a música não (ela é do <see cref="MusicPlayer"/>). Procurada uma vez, no Start.
        /// </summary>
        OpeningScreens _opening;

        /// <summary>Os efeitos esperam a abertura sair (D-442).</summary>
        public bool IsHeldByOpening => _opening != null;

        void Start()
        {
            foreach (var opening in FindObjectsByType<OpeningScreens>(FindObjectsInactive.Exclude))
            {
                if (!opening.IsPlaying) continue;
                _opening = opening;
                opening.Finished += ReleaseOpening;
                break;
            }
        }

        void ReleaseOpening()
        {
            if (_opening != null) _opening.Finished -= ReleaseOpening;
            _opening = null;
        }

        void OnDestroy()
        {
            ReleaseOpening();
            if (_clips == null) return;
            foreach (var clip in _clips) Destroy(clip);
        }

        protected override void Subscribe(MiningSimulation simulation)
        {
            simulation.HitLanded += OnHit;
            simulation.CrystalBroken += OnBroken;
            simulation.UpgradePurchased += OnPurchased;
            simulation.RareWindowChanged += OnRareWindowChanged;
            simulation.AdBoostGranted += OnAdBoostGranted;
            simulation.BombThrown += OnBombThrown;
            simulation.RareCardApplied += OnCardApplied;
            simulation.OfflineReturnChanged += OnOfflineChanged;
            _hadOffline = simulation.PendingOffline.HasShards;
            _bombKnown = false;
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            if (runner != null) runner.Rested += OnRested;
        }

        protected override void OnDisable()
        {
            if (runner != null) runner.Rested -= OnRested;
            base.OnDisable();
        }

        protected override void Unsubscribe(MiningSimulation simulation)
        {
            simulation.HitLanded -= OnHit;
            simulation.CrystalBroken -= OnBroken;
            simulation.UpgradePurchased -= OnPurchased;
            simulation.RareWindowChanged -= OnRareWindowChanged;
            simulation.AdBoostGranted -= OnAdBoostGranted;
            simulation.BombThrown -= OnBombThrown;
            simulation.RareCardApplied -= OnCardApplied;
            simulation.OfflineReturnChanged -= OnOfflineChanged;
        }

        protected override void Rebuild(MiningSimulation simulation) { }

        void OnHit(MiningHit hit)
        {
            // D-430: acima de 6 golpes por segundo, um sim, outro não (o crítico e a quebra tocam sempre).
            float now = Time.unscaledTime;
            _fastHits = now - _lastHitAt < fastHitSeconds ? _fastHits + 1 : 0;
            _lastHitAt = now;
            if (_fastHits % 2 == 0) Play(Sfx.Hit, 1f + Random.Range(-pitchJitter, pitchJitter));
            if (hit.IsCritical) Play(Sfx.Critical);
        }

        /// <summary>E2: a parede da descida e os tiers 2 e 3 (D-349) têm som próprio; o resto, a quebra.</summary>
        void OnBroken(Crystal crystal) =>
            Play(crystal.IsWall ? Sfx.WallBreak : crystal.Tier >= 2 ? Sfx.TierBreak : Sfx.Break);

        void OnCardApplied(RareCard card) => Play(Sfx.CardPick);

        /// <summary>E2: o COLETAR (a volta do offline tinha lascas e foi coletada).</summary>
        void OnOfflineChanged(OfflineReturn offline)
        {
            if (_hadOffline && !offline.HasShards) Play(Sfx.Collect);
            _hadOffline = offline.HasShards;
        }

        void OnRested(RestSummary summary) => Play(Sfx.Rest);

        /// <summary>
        /// E2: "Liberou: …" na placa do andar (quem chama é a <c>CaveBanner</c>, que é quem sabe que um marco foi alcançado).
        /// </summary>
        public void PlayUnlocked() => Play(Sfx.MilestoneUnlocked);

        /// <summary>
        /// E2: o clique de um botão qualquer (o <c>ButtonSound</c>). Toca no fim do quadro e só se o mesmo toque não tocou
        /// um som de interface próprio (compra, sem saldo, janela, carta, COLETAR, descanso): um toque, um som.
        /// </summary>
        public void RequestButton() => _buttonPending = true;

        void LateUpdate()
        {
            if (_buttonPending)
            {
                _buttonPending = false;
                if (_uiSoundFrame != Time.frameCount) Play(Sfx.Button);
            }

            // E2: a bomba recarregou (a passagem de "carregando" para "pronta"; no começo da run ela já vem cheia).
            var simulation = Simulation;
            if (simulation == null || !simulation.HasBomb) return;
            bool charged = simulation.IsBombCharged;
            if (_bombKnown && charged && !_bombWasCharged) Play(Sfx.BombReady);
            _bombWasCharged = charged;
            _bombKnown = true;
        }

        static bool IsUiSound(Sfx sfx) =>
            sfx == Sfx.Purchase || sfx == Sfx.Denied || sfx == Sfx.WindowOpen || sfx == Sfx.WindowClose
            || sfx == Sfx.CardPick || sfx == Sfx.Collect || sfx == Sfx.Rest || sfx == Sfx.FloorDown;

        /// <summary>D-431: a compra automática toca o mesmo som, mais baixo.</summary>
        void OnPurchased(UpgradeId id, int level) =>
            Play(Sfx.Purchase, 1f, Simulation != null && Simulation.IsAutoPurchase ? autoPurchaseVolume : 1f);

        /// <summary>Um raro quebrou (D-225): a janela abre, ou ganha um na fila, com o som de marco.</summary>
        void OnRareWindowChanged(RareWindow window)
        {
            if (window.IsChoosing) Play(Sfx.Milestone);
        }

        /// <summary>O boost do AD entrou (D-231): o som de marco.</summary>
        void OnAdBoostGranted() => Play(Sfx.Milestone);

        /// <summary>M10a: a bomba sai da mão (o fim do deslize); o "bum" vem na chegada (BombFlightView).</summary>
        void OnBombThrown(IReadOnlyList<Crystal> targets) => Play(Sfx.BombThrow);

        public void Play(Sfx sfx, float pitch = 1f, float volumeScale = 1f)
        {
            if (!SoundEnabled || _opening != null) return;

            int index = (int)sfx;
            if (IsUiSound(sfx)) _uiSoundFrame = Time.frameCount;
            float now = Time.unscaledTime;
            if (now - _lastPlayed[index] < minRepeatSeconds) return;
            _lastPlayed[index] = now;
            _played[index]++;

            var clip = NextClip(sfx, out float entryVolume);
            if (_volumeOverride != null && _volumeOverride[index] >= 0f) entryVolume = _volumeOverride[index];
            var source = NextVoice();
            source.clip = clip;
            source.pitch = pitch;
            source.volume = volume * entryVolume * volumeScale;
            source.Play();
        }

        /// <summary>As variações da opção de agora (null sem arquivo) e o volume do som no catálogo.</summary>
        IReadOnlyList<AudioClip> CurrentClips(Sfx sfx, out float entryVolume)
        {
            entryVolume = 1f;
            var entry = catalog != null ? catalog.Find(sfx) : null;
            if (entry == null || entry.Options.Count == 0) return null;
            int option = _option != null ? Mathf.Clamp(_option[(int)sfx], 0, entry.Options.Count - 1) : entry.Chosen;
            var clips = entry.Options[option]?.Clips;
            if (clips == null || clips.Count == 0 || clips[0] == null) return null;
            entryVolume = entry.Volume;
            return clips;
        }

        /// <summary>O arquivo que toca agora: a próxima variação (em sequência ou sorteada), ou o bipe sem arquivo.</summary>
        AudioClip NextClip(Sfx sfx, out float entryVolume)
        {
            int index = (int)sfx;
            var clips = CurrentClips(sfx, out entryVolume);
            if (clips == null) return _clips[index];
            if (clips.Count == 1) return clips[0];
            var entry = catalog.Find(sfx);
            int pick = entry.Sequence ? _nextClip[index]++ % clips.Count : Random.Range(0, clips.Count);
            return clips[pick] != null ? clips[pick] : _clips[index];
        }

        // ── DBG → Som (M10a E1): ouvir cada opção durante o Play ─────────────────────────────────────────────────────

        /// <summary>D-440: o volume do som no catálogo (1 sem entrada).</summary>
        public float CatalogVolume(Sfx sfx)
        {
            var entry = catalog != null ? catalog.Find(sfx) : null;
            return entry != null ? entry.Volume : 1f;
        }

        /// <summary>D-440 (temporário): o volume escolhido na aba EFEITOS dos AJUSTES; menor que 0 = o do catálogo.</summary>
        public void SetVolumeOverride(int index, float volume)
        {
            if (_volumeOverride != null && index >= 0 && index < _volumeOverride.Length) _volumeOverride[index] = volume;
        }

        /// <summary>O volume que o som toca agora (o da aba EFEITOS, ou o do catálogo).</summary>
        public float VolumeOf(Sfx sfx)
        {
            int index = (int)sfx;
            return _volumeOverride != null && _volumeOverride[index] >= 0f ? _volumeOverride[index] : CatalogVolume(sfx);
        }

        /// <summary>Quantas opções o som tem no catálogo (0 = só o bipe).</summary>
        public int OptionCount(Sfx sfx)
        {
            var entry = catalog != null ? catalog.Find(sfx) : null;
            return entry != null ? entry.Options.Count : 0;
        }

        /// <summary>A opção de agora (0 = a primeira).</summary>
        public int OptionIndex(Sfx sfx) => _option != null ? _option[(int)sfx] : 0;

        /// <summary>O nome da opção de agora ("bipe" sem arquivo).</summary>
        public string OptionName(Sfx sfx)
        {
            var entry = catalog != null ? catalog.Find(sfx) : null;
            if (entry == null || entry.Options.Count == 0) return null;
            return entry.Options[Mathf.Clamp(OptionIndex(sfx), 0, entry.Options.Count - 1)]?.Name;
        }

        /// <summary>O nome curto do som no catálogo (null sem entrada).</summary>
        public string LabelOf(Sfx sfx) => catalog != null ? catalog.Find(sfx)?.Label : null;

        /// <summary>Passa para a próxima opção do som (volta à primeira depois da última), com as variações do começo.</summary>
        public void NextOption(Sfx sfx)
        {
            int count = OptionCount(sfx);
            if (count == 0 || _option == null) return;
            int index = (int)sfx;
            _option[index] = (_option[index] + 1) % count;
            _nextClip[index] = 0;
        }

        /// <summary>Toca o som como no jogo (o DBG → Som), mesmo logo depois de outro igual.</summary>
        public void Preview(Sfx sfx)
        {
            if (_lastPlayed != null) _lastPlayed[(int)sfx] = float.NegativeInfinity;
            Play(sfx);
        }

        /// <summary>A próxima voz livre, em rodízio; se todas estão tocando, corta a da vez.</summary>
        AudioSource NextVoice()
        {
            for (int i = 0; i < _sources.Length; i++)
            {
                var source = _sources[(_nextVoice + i) % _sources.Length];
                if (source.isPlaying) continue;
                _nextVoice = (_nextVoice + i + 1) % _sources.Length;
                return source;
            }

            var next = _sources[_nextVoice];
            _nextVoice = (_nextVoice + 1) % _sources.Length;
            return next;
        }
    }
}
