using System;
using System.Collections.Generic;
using UnityEngine;

namespace MinersIdle.Presentation
{
    /// <summary>
    /// Os sons do jogo em dados (M10a, D-426…D-433): para cada <see cref="Sfx"/>, as opções de arquivo (cada opção pode ter
    /// várias variações, como as 5 do golpe), qual delas vale de fábrica, o volume e se as variações tocam em sequência ou
    /// sorteadas. O <see cref="SoundBoard"/> toca daqui; sem entrada (ou sem arquivo), toca o bipe do <see cref="SfxSynth"/>.
    /// Definição imutável: a troca de opção no DBG → Som fica no <see cref="SoundBoard"/>, não aqui. O setup
    /// (<c>SoundSetup</c>) monta este asset a partir dos arquivos em <c>Assets/_Vendor/Audio</c>.
    /// </summary>
    [CreateAssetMenu(menuName = "Miners Idle/Sound Catalog", fileName = "SoundCatalog")]
    public sealed class SoundCatalog : ScriptableObject
    {
        /// <summary>Uma opção de um som: um nome (para o DBG) e as variações que tocam.</summary>
        [Serializable]
        public sealed class Option
        {
            [SerializeField] string name;
            [SerializeField] AudioClip[] clips = new AudioClip[0];

            public Option() { }

            public Option(string name, AudioClip[] clips)
            {
                this.name = name;
                this.clips = clips ?? new AudioClip[0];
            }

            public string Name => name;
            public IReadOnlyList<AudioClip> Clips => clips;
        }

        /// <summary>Um som do jogo e as opções dele.</summary>
        [Serializable]
        public sealed class Entry
        {
            [SerializeField] Sfx sfx;
            [Tooltip("O nome curto no DBG → Som.")]
            [SerializeField] string label;
            [SerializeField, Range(0f, 1f)] float volume = 1f;
            [Tooltip("As variações tocam em sequência (uma depois da outra); desligado, são sorteadas a cada vez (D-430).")]
            [SerializeField] bool sequence;
            [SerializeField] Option[] options = new Option[0];
            [Tooltip("A opção que vale de fábrica (o DBG → Som troca só durante o Play).")]
            [SerializeField] int chosen;

            public Entry() { }

            public Entry(Sfx sfx, string label, float volume, bool sequence, Option[] options, int chosen)
            {
                this.sfx = sfx;
                this.label = label;
                this.volume = volume;
                this.sequence = sequence;
                this.options = options ?? new Option[0];
                this.chosen = chosen;
            }

            public Sfx Sfx => sfx;
            public string Label => label;
            public float Volume => volume;
            public bool Sequence => sequence;
            public IReadOnlyList<Option> Options => options;
            public int Chosen => options.Length == 0 ? 0 : Mathf.Clamp(chosen, 0, options.Length - 1);
        }

        [SerializeField] Entry[] entries = new Entry[0];

        public IReadOnlyList<Entry> Entries => entries;

        /// <summary>A entrada do som, ou null se o catálogo não tem.</summary>
        public Entry Find(Sfx sfx)
        {
            foreach (var entry in entries)
                if (entry != null && entry.Sfx == sfx) return entry;
            return null;
        }

#if UNITY_EDITOR
        /// <summary>Só o setup: troca as entradas (o asset é gerado pelo código, como os balanços).</summary>
        public void SetEntriesFromSetup(Entry[] value) => entries = value ?? new Entry[0];
#endif
    }
}
