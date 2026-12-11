using System;

namespace MinersIdle.Presentation
{
    /// <summary>Os sons do feedback de mineração (M5, E4). A ordem é o índice no pool de clipes.</summary>
    public enum Sfx
    {
        Hit,
        Critical,
        Break,
        Purchase,
        Milestone,
        /// <summary>A descida de um andar (M9c E0, transição B): um "vum" grave caindo.</summary>
        FloorDown,
        /// <summary>A bomba explodindo (M9g E3, D-316): um "bum" grave com estrondo de terra e o estalo do começo.</summary>
        Explosion,

        // M10a: os sons novos (itens 8–20 da Lista de sons). Até a E2 ligar cada um no evento dele, só o DBG → Som toca;
        // sem arquivo no catálogo, tocam um bipe neutro. Não reordenar: o catálogo e o DBG seguem a ordem do enum.

        /// <summary>A quebra de um cristal tier 2 ou 3 (maior e mais cheia que a <see cref="Break"/>).</summary>
        TierBreak,
        /// <summary>A bomba saindo (o deslizar ou o toque).</summary>
        BombThrow,
        /// <summary>A bomba termina de carregar.</summary>
        BombReady,
        /// <summary>A parede da descida desabando.</summary>
        WallBreak,
        /// <summary>O toque num botão.</summary>
        Button,
        /// <summary>Uma janela abrindo (loja, AJUSTES, marcos, cartas).</summary>
        WindowOpen,
        /// <summary>Uma janela fechando.</summary>
        WindowClose,
        /// <summary>A carta do raro escolhida.</summary>
        CardPick,
        /// <summary>A placa "Liberou: …" na primeira chegada a um marco.</summary>
        MilestoneUnlocked,
        /// <summary>O COLETAR da volta (a cascata de moedas).</summary>
        Collect,
        /// <summary>O anão indo descansar.</summary>
        Rest,
        /// <summary>Uma compra sem saldo ou um item trancado.</summary>
        Denied,
    }

    /// <summary>
    /// Bipes provisórios (M5, E4) sintetizados por código: ondas simples com varredura de frequência e um pouco de ruído,
    /// no espírito dos jogos de 8 bits. Gerados uma vez ao abrir a cena, nunca durante o jogo; os sons de verdade entram
    /// com a arte, depois do Art Spike. Determinístico (o ruído usa uma semente fixa), para os testes.
    /// </summary>
    public static class SfxSynth
    {
        public static readonly int Count = Enum.GetValues(typeof(Sfx)).Length;

        const float AttackSeconds = 0.003f; // sem ataque, o começo da onda estala

        /// <summary>
        /// <see cref="Wave.Whoosh"/>: ruído com o grave cortado e o brilho subindo de <c>FromHz</c> a <c>ToHz</c>, num
        /// volume que cresce e some: o "shiiiu" da picareta cortando o ar (M6, pedido do Bruno: o "tum" soava como uma
        /// bolinha quicando).
        /// </summary>
        /// <see cref="Wave.Rumble"/>: ruído só com o grave, o corte descendo de <c>FromHz</c> a <c>ToHz</c>: o estrondo da
        /// explosão (M9g, D-316), que vai abafando.
        enum Wave { Square, Triangle, Noise, Whoosh, Rumble }

        /// <summary>O ruído só com o grave perde volume; isto o devolve ao nível das outras ondas.</summary>
        const double RumbleGain = 3.0;

        /// <summary>Abaixo disto o "shiiiu" fica sem grave (é o que o separa de um sopro abafado).</summary>
        const double WhooshLowCutHz = 700;

        readonly struct Note
        {
            public readonly float Start, Duration, FromHz, ToHz, Volume;
            public readonly Wave Wave;

            public Note(float start, float duration, Wave wave, float fromHz, float toHz, float volume)
            {
                Start = start;
                Duration = duration;
                Wave = wave;
                FromHz = fromHz;
                ToHz = toHz;
                Volume = volume;
            }
        }

        /// <summary>Amostras mono entre -1 e 1; começa e termina em silêncio.</summary>
        public static float[] Render(Sfx sfx, int sampleRate)
        {
            if (sampleRate <= 0) throw new ArgumentOutOfRangeException(nameof(sampleRate));
            return Mix(NotesOf(sfx), sampleRate);
        }

        static Note[] NotesOf(Sfx sfx)
        {
            switch (sfx)
            {
                case Sfx.Hit: // "shiiiu" da picareta do anão, com um "tim" fraquinho do cristal
                    return new[]
                    {
                        new Note(0f, 0.22f, Wave.Whoosh, 1400f, 5000f, 1.1f),
                        new Note(0f, 0.04f, Wave.Triangle, 2600f, 2400f, 0.06f),
                    };
                case Sfx.Critical: // duas notas subindo, com estalo
                    return new[]
                    {
                        new Note(0f, 0.06f, Wave.Square, 880f, 880f, 0.15f),
                        new Note(0.06f, 0.12f, Wave.Square, 1320f, 1400f, 0.15f),
                        new Note(0f, 0.05f, Wave.Noise, 0f, 0f, 0.2f),
                    };
                case Sfx.Break: // só os cacos do cristal tilintando (o golpe já tem o próprio som)
                    return new[]
                    {
                        new Note(0f, 0.12f, Wave.Triangle, 3100f, 3000f, 0.2f),
                        new Note(0.03f, 0.1f, Wave.Triangle, 4200f, 4150f, 0.17f),
                        new Note(0.06f, 0.14f, Wave.Triangle, 2650f, 2600f, 0.17f),
                        new Note(0.1f, 0.1f, Wave.Triangle, 5200f, 5150f, 0.13f),
                        new Note(0.14f, 0.12f, Wave.Triangle, 3700f, 3650f, 0.12f),
                        new Note(0.2f, 0.1f, Wave.Triangle, 4600f, 4550f, 0.09f),
                        new Note(0.26f, 0.08f, Wave.Triangle, 3300f, 3250f, 0.07f),
                    };
                case Sfx.Purchase: // "moeda": si e mi
                    return new[]
                    {
                        new Note(0f, 0.07f, Wave.Square, 988f, 988f, 0.14f),
                        new Note(0.07f, 0.2f, Wave.Square, 1319f, 1319f, 0.14f),
                    };
                case Sfx.Milestone: // arpejo de dó maior subindo
                    return new[]
                    {
                        new Note(0f, 0.08f, Wave.Square, 523f, 523f, 0.12f),
                        new Note(0.05f, 0.08f, Wave.Square, 659f, 659f, 0.12f),
                        new Note(0.1f, 0.08f, Wave.Square, 784f, 784f, 0.12f),
                        new Note(0.15f, 0.2f, Wave.Square, 1047f, 1047f, 0.12f),
                    };
                case Sfx.FloorDown: // "vum" grave descendo, com um pouco de terra
                    return new[]
                    {
                        new Note(0f, 0.45f, Wave.Triangle, 170f, 55f, 0.45f),
                        new Note(0f, 0.3f, Wave.Square, 85f, 42f, 0.07f),
                        new Note(0.02f, 0.12f, Wave.Noise, 0f, 0f, 0.08f),
                    };
                case Sfx.Explosion: // "bum": o estalo, o grave caindo e a terra abafando
                    return new[]
                    {
                        new Note(0f, 0.05f, Wave.Noise, 0f, 0f, 0.3f),
                        new Note(0f, 0.46f, Wave.Rumble, 1800f, 140f, 0.55f),
                        new Note(0f, 0.4f, Wave.Triangle, 110f, 34f, 0.55f),
                        new Note(0f, 0.22f, Wave.Square, 72f, 38f, 0.08f),
                    };
                default: // M10a: os sons novos sem bipe próprio (o arquivo vem do catálogo); um "blip" neutro e curto
                    if (sfx < 0 || (int)sfx >= Count) throw new ArgumentOutOfRangeException(nameof(sfx), sfx, null);
                    return new[] { new Note(0f, 0.06f, Wave.Square, 880f, 880f, 0.25f) };
            }
        }

        static float[] Mix(Note[] notes, int sampleRate)
        {
            float length = 0f;
            foreach (var note in notes) length = Math.Max(length, note.Start + note.Duration);

            var samples = new float[(int)Math.Ceiling(length * sampleRate)];
            uint noise = 0x9E3779B9u;
            foreach (var note in notes)
            {
                int first = (int)(note.Start * sampleRate);
                int count = (int)(note.Duration * sampleRate);
                double phase = 0;
                double bright = 0, dull = 0; // filtros do Whoosh e do Rumble (passa-baixa de um polo)
                double dullCoefficient = 1 - Math.Exp(-2 * Math.PI * WhooshLowCutHz / sampleRate);
                for (int i = 0; i < count && first + i < samples.Length; i++)
                {
                    float t = i / (float)count;
                    double hz = note.FromHz + (note.ToHz - note.FromHz) * t;
                    phase += hz / sampleRate;
                    phase -= Math.Floor(phase);

                    float value;
                    switch (note.Wave)
                    {
                        case Wave.Square: value = phase < 0.5 ? 1f : -1f; break;
                        case Wave.Triangle: value = (float)(4 * Math.Abs(phase - 0.5) - 1); break;
                        case Wave.Whoosh:
                        {
                            noise ^= noise << 13; noise ^= noise >> 17; noise ^= noise << 5; // xorshift32
                            double white = noise / (double)uint.MaxValue * 2 - 1;
                            // Passa-baixa com o corte subindo (o brilho abre), menos um passa-baixa fixo (sem grave).
                            bright += (1 - Math.Exp(-2 * Math.PI * hz / sampleRate)) * (white - bright);
                            dull += dullCoefficient * (white - dull);
                            value = (float)(bright - dull);
                            samples[first + i] += value * note.Volume * Swell(t);
                            continue;
                        }
                        case Wave.Rumble:
                        {
                            noise ^= noise << 13; noise ^= noise >> 17; noise ^= noise << 5; // xorshift32
                            double white = noise / (double)uint.MaxValue * 2 - 1;
                            bright += (1 - Math.Exp(-2 * Math.PI * hz / sampleRate)) * (white - bright);
                            value = (float)(bright * RumbleGain);
                            break;
                        }
                        default:
                            noise ^= noise << 13; noise ^= noise >> 17; noise ^= noise << 5; // xorshift32
                            value = noise / (float)uint.MaxValue * 2f - 1f;
                            break;
                    }

                    samples[first + i] += value * note.Volume * Envelope(i / (float)sampleRate, t);
                }
            }

            for (int i = 0; i < samples.Length; i++) samples[i] = Math.Max(-1f, Math.Min(1f, samples[i]));
            return samples;
        }

        /// <summary>Volume do "shiiiu": sobe rápido até um terço da nota e cai devagar até zero.</summary>
        static float Swell(float t) => t < 0.3f ? t / 0.3f : (1f - t) / 0.7f * ((1f - t) / 0.7f);

        /// <summary>Ataque curto e queda até zero no fim da nota (sem estalo no corte).</summary>
        static float Envelope(float seconds, float t)
        {
            float attack = Math.Min(1f, seconds / AttackSeconds);
            float decay = 1f - t;
            return attack * decay * decay;
        }
    }
}
