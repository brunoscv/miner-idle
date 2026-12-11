using System;
using MinersIdle.Core;
using MinersIdle.Persistence;
using UnityEngine;

namespace MinersIdle.Game
{
    /// <summary>
    /// Os AJUSTES da sessão (M9, E4, D-198): volume dos efeitos, tremor da tela e vibração. Quem toca o som, treme a câmera
    /// e vibra escuta <see cref="Changed"/> (o <c>SettingsEffects</c>, na apresentação); a tela AJUSTES só troca os valores.
    ///
    /// Arquivo (D-200): o <c>GameBootstrap</c> entrega o <see cref="SettingsStore"/> (<see cref="UseStore"/>), à parte do
    /// save; daí em diante os ajustes abrem dele e são gravados quando mudam (o volume, ao soltar o deslizador ou ao fechar a
    /// tela, para não gravar a cada passo do arraste). Aberta direto (Play na cena Game, testes), a cena usa os de fábrica e
    /// não grava nada. Apagar save não passa por aqui.
    /// </summary>
    public sealed class GameSettings : MonoBehaviour
    {
        SettingsStore _store;
        SettingsData _data = new SettingsData();
        bool _dirty;

        /// <summary>Algum ajuste mudou (ou abriu do arquivo). Quem obedece lê os valores de novo.</summary>
        public event Action Changed;

        /// <summary>Se estes ajustes vão para o arquivo (só quando vieram pelo <c>GameBootstrap</c>).</summary>
        public bool HasStore => _store != null;

        /// <summary>Volume dos efeitos, de 0 a 1 (fábrica: 0,8, o volume de antes dos AJUSTES).</summary>
        public float EffectsVolume
        {
            get => _data.effectsVolume;
            set
            {
                float volume = float.IsNaN(value) ? SettingsData.DefaultEffectsVolume : Mathf.Clamp01(value);
                if (Mathf.Approximately(volume, _data.effectsVolume)) return;
                _data.effectsVolume = volume;
                _dirty = true; // grava no Flush: o deslizador muda a cada passo do arraste
                Notify();
            }
        }

        /// <summary>M10a E3 (D-428): o volume da música, de 0 a 1 (fábrica: 0,6). Grava como o dos efeitos, no Flush.</summary>
        public float MusicVolume
        {
            get => _data.musicVolume;
            set
            {
                float volume = float.IsNaN(value) ? SettingsData.DefaultMusicVolume : Mathf.Clamp01(value);
                if (Mathf.Approximately(volume, _data.musicVolume)) return;
                _data.musicVolume = volume;
                _dirty = true;
                Notify();
            }
        }

        /// <summary>D-440 (temporário): o volume do efeito <paramref name="index"/> na aba EFEITOS; menor que 0 = o do catálogo.</summary>
        public float SfxVolume(int index) =>
            _data.sfxVolumes != null && index >= 0 && index < _data.sfxVolumes.Length ? _data.sfxVolumes[index] : -1f;

        /// <summary>D-440: muda o volume de um efeito (grava como os outros volumes, no Flush). Menor que 0 = volta ao catálogo.</summary>
        public void SetSfxVolume(int index, float volume)
        {
            if (index < 0) return;
            float value = float.IsNaN(volume) || volume < 0f ? -1f : Mathf.Clamp01(volume);
            if (_data.sfxVolumes == null || _data.sfxVolumes.Length <= index)
            {
                var grown = new float[index + 1];
                for (int i = 0; i < grown.Length; i++)
                    grown[i] = _data.sfxVolumes != null && i < _data.sfxVolumes.Length ? _data.sfxVolumes[i] : -1f;
                _data.sfxVolumes = grown;
            }
            if (Mathf.Approximately(_data.sfxVolumes[index], value)) return;
            _data.sfxVolumes[index] = value;
            _dirty = true;
            Notify();
        }

        /// <summary>D-440: volta todos os efeitos ao volume do catálogo.</summary>
        public void ClearSfxVolumes()
        {
            if (_data.sfxVolumes == null || _data.sfxVolumes.Length == 0) return;
            _data.sfxVolumes = new float[0];
            _dirty = true;
            Flush();
            Notify();
        }

        public bool ScreenShake
        {
            get => _data.screenShake;
            set
            {
                if (value == _data.screenShake) return;
                _data.screenShake = value;
                _dirty = true;
                Flush();
                Notify();
            }
        }

        public bool Vibration
        {
            get => _data.vibration;
            set
            {
                if (value == _data.vibration) return;
                _data.vibration = value;
                _dirty = true;
                Flush();
                Notify();
            }
        }

        /// <summary>
        /// O avanço automático (M9c E3, P6): ligado de fábrica. Só vale depois do marco do andar 5; antes, a linha dos AJUSTES
        /// fica travada. Quem passa ao jogo é o <c>SettingsEffects</c>.
        /// </summary>
        public bool AutoAdvance
        {
            get => _data.autoAdvance;
            set
            {
                if (value == _data.autoAdvance) return;
                _data.autoAdvance = value;
                _dirty = true;
                Flush();
                Notify();
            }
        }

        /// <summary>
        /// M9i E5 (#18): a bomba cheia lança com um toque na faixa; desligado (fábrica), com o deslize do M9g (D-310).
        /// </summary>
        public bool BombTap
        {
            get => _data.bombTap;
            set
            {
                if (value == _data.bombTap) return;
                _data.bombTap = value;
                _dirty = true;
                Flush();
                Notify();
            }
        }

        /// <summary>
        /// M9i #23 (D-344): a tela do aparelho fica acesa com o jogo aberto (fábrica: ligado). Desligado, o aparelho apaga
        /// no tempo dele. Quem passa ao aparelho é o <c>SettingsEffects</c>.
        /// </summary>
        public bool KeepScreenOn
        {
            get => _data.keepScreenOn;
            set
            {
                if (value == _data.keepScreenOn) return;
                _data.keepScreenOn = value;
                _dirty = true;
                Flush();
                Notify();
            }
        }

        /// <summary>
        /// M9q (D-424): a bomba automática (fábrica: ligada). Só vale do marco do 25 em diante; antes, a linha dos AJUSTES
        /// fica travada. Quem passa ao jogo é o <c>SettingsEffects</c>.
        /// </summary>
        public bool AutoBomb
        {
            get => _data.autoBomb;
            set
            {
                if (value == _data.autoBomb) return;
                _data.autoBomb = value;
                _dirty = true;
                Flush();
                Notify();
            }
        }

        /// <summary>M9q (D-418, D-420): a compra automática das melhorias do anão (fábrica: Sempre), do 30 em diante.</summary>
        public AutoBuyMode AutoBuy
        {
            get => _data.autoBuy;
            set
            {
                value = Valid(value, AutoBuyMode.Always);
                if (value == _data.autoBuy) return;
                _data.autoBuy = value;
                _dirty = true;
                Flush();
                Notify();
            }
        }

        /// <summary>M9q (D-418, D-420): a das melhorias do estagiário (fábrica: Só offline), do 40 em diante.</summary>
        public AutoBuyMode InternAutoBuy
        {
            get => _data.internAutoBuy;
            set
            {
                value = Valid(value, AutoBuyMode.OfflineOnly);
                if (value == _data.internAutoBuy) return;
                _data.internAutoBuy = value;
                _dirty = true;
                Flush();
                Notify();
            }
        }

        /// <summary>O botão de 3 opções troca a cada toque: SEMPRE → SÓ OFFLINE → NUNCA → SEMPRE (D-420).</summary>
        public static AutoBuyMode NextMode(AutoBuyMode mode) =>
            mode == AutoBuyMode.Always ? AutoBuyMode.OfflineOnly
            : mode == AutoBuyMode.OfflineOnly ? AutoBuyMode.Never
            : AutoBuyMode.Always;

        static AutoBuyMode Valid(AutoBuyMode mode, AutoBuyMode fallback) =>
            Enum.IsDefined(typeof(AutoBuyMode), mode) ? mode : fallback;

        /// <summary>
        /// Liga o arquivo dos ajustes e abre com o que está nele (chamado pelo <c>GameBootstrap</c>). Sem arquivo, ou com um
        /// ilegível, ficam os de fábrica.
        /// </summary>
        public void UseStore(SettingsStore store)
        {
            _store = store ?? throw new ArgumentNullException(nameof(store));
            var loaded = store.Load();
            _data = loaded ?? new SettingsData();
            _data.effectsVolume = float.IsNaN(_data.effectsVolume) ? SettingsData.DefaultEffectsVolume : Mathf.Clamp01(_data.effectsVolume);
            _data.musicVolume = float.IsNaN(_data.musicVolume) ? SettingsData.DefaultMusicVolume : Mathf.Clamp01(_data.musicVolume);
            _data.version = SettingsData.CurrentVersion;
            _data.autoBuy = Valid(_data.autoBuy, AutoBuyMode.Always);
            _data.internAutoBuy = Valid(_data.internAutoBuy, AutoBuyMode.OfflineOnly);
            _dirty = false;
            Debug.Log($"[Ajustes] Efeitos {Mathf.RoundToInt(_data.effectsVolume * 100f)}%, música {Mathf.RoundToInt(_data.musicVolume * 100f)}%, tremor {(_data.screenShake ? "ligado" : "desligado")}, " +
                      $"vibração {(_data.vibration ? "ligada" : "desligada")}, avanço automático {(_data.autoAdvance ? "ligado" : "desligado")}, " +
                      $"tela sempre acesa {(_data.keepScreenOn ? "ligada" : "desligada")}, " +
                      $"bomba automática {(_data.autoBomb ? "ligada" : "desligada")}, compra {_data.autoBuy}, do estagiário {_data.internAutoBuy}" +
                      (loaded == null ? " (de fábrica)." : "."));
            Notify();
        }

        /// <summary>Grava os ajustes, se mudaram (sem arquivo ligado, não faz nada). Um erro de disco vai para o log.</summary>
        public void Flush()
        {
            if (!_dirty || _store == null) return;
            try
            {
                _data.version = SettingsData.CurrentVersion;
                _store.Save(_data);
                _dirty = false;
            }
            catch (Exception e)
            {
                Debug.LogException(e, this);
            }
        }

        void OnApplicationPause(bool paused)
        {
            if (paused) Flush();
        }

        void OnApplicationQuit() => Flush();

        void OnDisable() => Flush();

        void Notify()
        {
            try { Changed?.Invoke(); }
            catch (Exception e) { Debug.LogException(e, this); }
        }
    }
}
