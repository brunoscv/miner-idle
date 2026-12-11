using System;
using MinersIdle.Core;
using UnityEngine;

namespace MinersIdle.Persistence
{
    /// <summary>
    /// Os AJUSTES como ficam no arquivo (M9, E4, D-198): o volume dos efeitos (0 a 1), o tremor da tela e a vibração.
    /// Campos públicos para o <c>JsonUtility</c>; os valores de fábrica são os do jogo antes dos AJUSTES (volume 80%, tremor
    /// e vibração ligados), então um arquivo sem um campo abre como o jogo sempre foi.
    /// </summary>
    [Serializable]
    public sealed class SettingsData
    {
        /// <summary>
        /// 2 = a automação do M9q (D-420); 3 = o volume da música (M10a E3, D-428). Um arquivo de versão anterior abre com os
        /// padrões novos e os ajustes de antes (o campo que falta fica com o valor de fábrica).
        /// </summary>
        public const int CurrentVersion = 3;
        public const float DefaultEffectsVolume = 0.8f;
        public const float DefaultMusicVolume = 0.6f;

        public int version = CurrentVersion;
        public float effectsVolume = DefaultEffectsVolume;
        /// <summary>M10a E3 (D-428): o volume da música, de 0 a 1. Fábrica: 60%.</summary>
        public float musicVolume = DefaultMusicVolume;
        /// <summary>
        /// M10a (D-440, temporário): o volume de cada efeito escolhido na aba EFEITOS dos AJUSTES, na ordem do enum Sfx
        /// (0 a 1; menor que 0 ou faltando = o do catálogo). Serve para acertar a mistura; no fim vira o volume do catálogo.
        /// </summary>
        public float[] sfxVolumes = new float[0];
        public bool screenShake = true;
        public bool vibration = true;
        /// <summary>O avanço automático do Próximo Andar (M9c E3, P6): ligado de fábrica; só vale depois do andar 5.</summary>
        public bool autoAdvance = true;

        /// <summary>M9i E5 (#18): a bomba lança com um toque (senão, deslizando, como desde o M9g). Fábrica: deslizar.</summary>
        public bool bombTap;

        /// <summary>
        /// M9i #23 (D-344): a tela não apaga sozinha com o jogo aberto. Fábrica: ligado (um arquivo antigo, sem o campo,
        /// abre ligado, como o jogo ficou desde a D-344).
        /// </summary>
        public bool keepScreenOn = true;

        /// <summary>M9q (D-420): a bomba sai sozinha quando enche, do marco do 25 em diante. Fábrica: ligado.</summary>
        public bool autoBomb = true;

        /// <summary>M9q (D-418, D-420): a compra automática das melhorias do anão, do 30 em diante. Fábrica: Sempre.</summary>
        public AutoBuyMode autoBuy = AutoBuyMode.Always;

        /// <summary>M9q (D-418, D-420): a das melhorias do estagiário, do 40 em diante. Fábrica: Só offline.</summary>
        public AutoBuyMode internAutoBuy = AutoBuyMode.OfflineOnly;
    }

    /// <summary>
    /// Guarda os AJUSTES no aparelho, num arquivo à parte do save (<c>settings.json</c>, D-200): Apagar save não mexe
    /// neles. Um arquivo ilegível vale como "nenhum ajuste" (o jogo abre com os de fábrica), sem travar.
    /// </summary>
    public sealed class SettingsStore
    {
        public const string FileName = "settings.json";

        readonly ISaveStore _store;

        public SettingsStore(ISaveStore store) => _store = store ?? throw new ArgumentNullException(nameof(store));

        /// <summary>Os ajustes gravados, ou <c>null</c> se não houver (ou se o arquivo não se lê).</summary>
        public SettingsData Load()
        {
            string text;
            try
            {
                text = _store.Read();
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[Ajustes] Não deu para ler os ajustes: {e.Message}. Abre com os de fábrica.");
                return null;
            }
            if (string.IsNullOrWhiteSpace(text)) return null;

            try
            {
                return JsonUtility.FromJson<SettingsData>(text);
            }
            catch (ArgumentException e)
            {
                Debug.LogWarning($"[Ajustes] Ajustes ilegíveis ({e.Message}). Abre com os de fábrica.");
                return null;
            }
        }

        public void Save(SettingsData data)
        {
            if (data == null) throw new ArgumentNullException(nameof(data));
            _store.Write(JsonUtility.ToJson(data, prettyPrint: true));
        }
    }
}
