using System;
using System.Globalization;

namespace MinersIdle.Core
{
    /// <summary>
    /// O único formatador de números do jogo (Arquitetura Técnica, D-T4): arredonda só na exibição.
    /// pt-BR (D-41): milhar com ponto e decimal com vírgula ("1.234,5"). Desde a D-144 (2026-11-04), a partir de mil o
    /// número é abreviado com duas casas e sufixo K, M, B, T, Qa ou Qi ("1,23K", "12,35M", "3,93B"); acima do
    /// quintilhão, notação científica. Não depende da cultura do aparelho: os separadores são fixos aqui.
    /// </summary>
    public static class NumberFormatter
    {
        const double AbbreviationThreshold = 1000;
        /// <summary>Um sufixo por grupo de três algarismos: 1 = mil, 2 = milhão … 6 = quintilhão.</summary>
        static readonly string[] Suffixes = { "", "K", "M", "B", "T", "Qa", "Qi" };
        /// <summary>Centésimos do grupo: "999,99" = 99.999; a partir daqui o número sobe de grupo.</summary>
        const double GroupOverflow = 100000;

        static readonly NumberFormatInfo PtBr = new NumberFormatInfo
        {
            NumberGroupSeparator = ".",
            NumberDecimalSeparator = ",",
            NumberGroupSizes = new[] { 3 },
            NegativeSign = "-",
            PositiveInfinitySymbol = "∞",
            NegativeInfinitySymbol = "-∞",
            NaNSymbol = "?",
        };

        /// <summary>
        /// Quantidades (dano, vida, custos): abaixo de mil, até duas casas decimais, só se houver fração ("12,5"); a
        /// partir de mil, abreviado com duas casas, arredondado (meio para longe do zero).
        /// </summary>
        public static string Format(double value)
        {
            if (double.IsNaN(value) || double.IsInfinity(value)) return value.ToString(PtBr);

            double abs = Math.Abs(value);
            string sign = value < 0 ? "-" : "";

            if (Math.Round(abs, 2) < AbbreviationThreshold) return sign + abs.ToString("#,0.##", PtBr);
            return sign + Abbreviate(abs, truncate: false);
        }

        /// <summary>
        /// Lascas (D-206, revê a D-68): até duas casas decimais, cortadas para baixo ("4,57" para 4,579), para a tela nunca
        /// mostrar mais lascas do que se tem; inteiros sem vírgula ("12"). A partir de mil, a abreviação também trunca:
        /// 1.239 lascas = "1,23K", 999.999 = "999,99K".
        /// </summary>
        public static string FormatShards(double shards)
        {
            if (double.IsNaN(shards) || double.IsInfinity(shards)) return shards.ToString(PtBr);

            // Em centésimos inteiros: o Round tira o ruído do double (0,29 × 100 = 28,999…) antes de cortar.
            double cents = Math.Floor(Math.Round(shards * 100, 6));
            double truncated = cents / 100;
            if (truncated < 0) return Format(truncated);
            if (truncated < AbbreviationThreshold) return truncated.ToString("#,0.##", PtBr);
            return Abbreviate(Math.Floor(shards), truncate: true);
        }

        /// <summary>
        /// Custo de uma compra em lascas (D-203): abaixo de mil, com até duas casas decimais como o <see cref="Format"/>
        /// ("4,2", "12,94"; os inteiros seguem sem vírgula), porque desde a D-202 a Picareta cobra a fração. A partir de mil,
        /// igual às lascas (<see cref="FormatShards"/>, D-144).
        /// </summary>
        public static string FormatCost(double cost)
        {
            if (double.IsNaN(cost) || double.IsInfinity(cost)) return cost.ToString(PtBr);
            return Math.Abs(cost) < AbbreviationThreshold ? Format(cost) : FormatShards(cost);
        }

        /// <summary>
        /// "1,23K" … "999,99Qi" para <paramref name="abs"/> ≥ 1000 (ou que arredonda para 1000). Conta em centésimos
        /// inteiros do grupo (valor ÷ 10^(3·grupo − 2)): a divisão por potência de 10 é exata quando o resultado é
        /// inteiro, e assim 12.345 vira 1.234,5 centésimos e arredonda para "12,35", sem o erro de 12,345 em binário.
        /// </summary>
        static string Abbreviate(double abs, bool truncate)
        {
            int group = Math.Max(1, (int)Math.Floor(Math.Log10(abs) / 3));
            double hundredths = Hundredths(abs, group, truncate);
            if (hundredths >= GroupOverflow)
            {
                group++;
                hundredths = Hundredths(abs, group, truncate);
            }

            if (group >= Suffixes.Length) return abs.ToString("0.00e0", PtBr);

            long units = (long)hundredths;
            return (units / 100).ToString(PtBr) + "," + (units % 100).ToString("00") + Suffixes[group];
        }

        static double Hundredths(double abs, int group, bool truncate)
        {
            double scaled = abs / Math.Pow(10, 3 * group - 2);
            return truncate ? Math.Floor(scaled) : Math.Round(scaled, MidpointRounding.AwayFromZero);
        }

        /// <summary>Tempo em segundos com duas casas ("1,00s"), como a VELOCIDADE do HUD.</summary>
        public static string FormatSeconds(double seconds) => seconds.ToString("0.00", PtBr) + "s";

        /// <summary>
        /// Uma fração como porcentagem (M9b, os bônus): 0,1 → "10%", 0,125 → "12,5%", 1,8 → "180%". Até uma casa, sem o
        /// zero que sobra.
        /// </summary>
        public static string FormatPercent(double fraction)
        {
            if (double.IsNaN(fraction) || double.IsInfinity(fraction)) return "0%";
            return Math.Round(fraction * 100, 1, MidpointRounding.AwayFromZero).ToString("#,0.#", PtBr) + "%";
        }

        /// <summary>
        /// O efeito de um bônus ou carta do raro (M9e E1): "×2" nos multiplicadores (e no divisor do intervalo), "+10%" na
        /// chance de crítico e no dano a mais. É o <c>{0}</c> dos textos das cartas no catálogo (D-243: ×2 no tier 1, ×4 no 2).
        /// </summary>
        public static string FormatEffect(BonusKind kind, double value)
        {
            switch (kind)
            {
                case BonusKind.CritChance:
                case BonusKind.DamagePercent: return "+" + FormatPercent(value);
                case BonusKind.BombChargeReduction: return "−" + Format(value) + " s"; // a carta da bomba do v8.4 (M9o)
                case BonusKind.OfflineSeconds: return "+" + FormatSpan(value); // o tema Descanso do v8.4 (M9o)
                default: return "×" + Format(value);
            }
        }

        /// <summary>
        /// O tempo curto dos bônus (M9e E3, P7): "45s" no último minuto, "19m" até uma hora, "1h18" depois. Os segundos
        /// arredondam para cima (como a coluna sempre fez); minutos e horas, para baixo.
        /// </summary>
        public static string FormatTimer(double seconds)
        {
            long total = double.IsNaN(seconds) || seconds <= 0 ? 0 : (long)Math.Min(Math.Ceiling(seconds - 1e-9), long.MaxValue);
            if (total < 60) return total + "s";
            if (total < 3600) return total / 60 + "m";
            return (total / 3600).ToString("#,0", PtBr) + "h" + (total / 60 % 60).ToString("00");
        }

        /// <summary>
        /// Uma duração redonda (M9e E3, o menu do Boost): "20 min", "1 h 20 min", "1 h", "45 s", "1 min 20 s" — sem as
        /// partes zeradas. Arredonda para baixo, como o <see cref="FormatDuration(double)"/>.
        /// </summary>
        public static string FormatSpan(double seconds)
        {
            long total = double.IsNaN(seconds) || seconds < 0 ? 0 : (long)Math.Min(Math.Floor(seconds + 1e-9), long.MaxValue);
            long hours = total / 3600, minutes = total / 60 % 60, rest = total % 60;
            var parts = new System.Collections.Generic.List<string>(3);
            if (hours > 0) parts.Add(hours.ToString("#,0", PtBr) + " h");
            if (minutes > 0) parts.Add(minutes + " min");
            if (rest > 0 || parts.Count == 0) parts.Add(rest + " s");
            return string.Join(" ", parts);
        }

        /// <summary>A chave do que <see cref="FormatTimer"/> mostra: muda só quando o texto muda (sem alocar à toa).</summary>
        public static long TimerKey(double seconds)
        {
            long total = double.IsNaN(seconds) || seconds <= 0 ? 0 : (long)Math.Min(Math.Ceiling(seconds - 1e-9), long.MaxValue);
            return total < 60 ? total : -(total / 60);
        }

        /// <summary>
        /// Tempo de jogo (M8, E3): "45 s", "12 min 05 s", "3 h 07 min"; a partir de uma hora, sem os segundos. Arredonda
        /// para baixo, como as lascas.
        /// </summary>
        public static string FormatDuration(double seconds) => FormatDuration(seconds, trimWholeHours: false);

        /// <summary>
        /// Como <see cref="FormatDuration(double)"/>; com <paramref name="trimWholeHours"/>, hora cheia sai sem os minutos
        /// ("6 h", o teto do offline no "Bem-vindo de volta", M9 E2).
        /// </summary>
        public static string FormatDuration(double seconds, bool trimWholeHours)
        {
            long total = double.IsNaN(seconds) || seconds < 0 ? 0 : (long)Math.Min(Math.Floor(seconds), long.MaxValue);
            long hours = total / 3600, minutes = total / 60 % 60, rest = total % 60;
            if (hours > 0 && trimWholeHours && minutes == 0) return hours.ToString("#,0", PtBr) + " h";
            if (hours > 0) return hours.ToString("#,0", PtBr) + " h " + minutes.ToString("00") + " min";
            if (minutes > 0) return minutes + " min " + rest.ToString("00") + " s";
            return rest + " s";
        }
    }
}
