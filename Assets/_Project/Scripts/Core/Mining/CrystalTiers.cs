using System;
using System.Collections.Generic;

namespace MinersIdle.Core
{
    /// <summary>Uma faixa de andares de um tier (M9p, D-349): a partir de <see cref="FromFloor"/>, a chance <see cref="Chance"/>.</summary>
    public sealed class CrystalTierBand
    {
        public CrystalTierBand(int fromFloor, double chance)
        {
            if (fromFloor < 1) throw new ArgumentOutOfRangeException(nameof(fromFloor));
            if (double.IsNaN(chance) || chance < 0 || chance > 1) throw new ArgumentOutOfRangeException(nameof(chance));
            FromFloor = fromFloor;
            Chance = chance;
        }

        public int FromFloor { get; }
        public double Chance { get; }
    }

    /// <summary>
    /// Um tier de cristal (M9p, GDD v8.4 §3.1): a vida em cristais base do andar (<see cref="HealthFactor"/>), quanto conta
    /// na barra do andar (<see cref="BarWeight"/>) e a chance por faixa de andar.
    /// </summary>
    public sealed class CrystalTierRule
    {
        public CrystalTierRule(int tier, double healthFactor, long barWeight, IEnumerable<CrystalTierBand> bands)
        {
            if (tier < 2) throw new ArgumentOutOfRangeException(nameof(tier), "O tier 1 é o cristal base.");
            if (double.IsNaN(healthFactor) || healthFactor < 1) throw new ArgumentOutOfRangeException(nameof(healthFactor));
            if (barWeight < 1) throw new ArgumentOutOfRangeException(nameof(barWeight));
            if (bands == null) throw new ArgumentNullException(nameof(bands));
            var list = new List<CrystalTierBand>(bands);
            list.Sort((a, b) => a.FromFloor.CompareTo(b.FromFloor));
            Tier = tier;
            HealthFactor = healthFactor;
            BarWeight = barWeight;
            Bands = list;
        }

        public int Tier { get; }
        public double HealthFactor { get; }
        public long BarWeight { get; }
        public IReadOnlyList<CrystalTierBand> Bands { get; }

        /// <summary>A chance da faixa do andar (a última faixa que começa até ele); 0 antes da primeira.</summary>
        public double ChanceAt(int floor)
        {
            double chance = 0;
            for (int i = 0; i < Bands.Count; i++)
                if (Bands[i].FromFloor <= floor) chance = Bands[i].Chance;
            return chance;
        }
    }

    /// <summary>
    /// Os cristais tier 2 e tier 3 (M9p, GDD v8.4 §3.1, D-349): o sorteio começa pelo tier mais alto; se não sair, o de
    /// baixo, no que sobrou; o resto é o cristal base. Um tier tem a vida × <see cref="CrystalTierRule.HealthFactor"/>,
    /// paga as lascas do dano nos golpes e a vida inteira de novo na quebra (<see cref="PaysAgainOnBreak"/>), e conta
    /// <see cref="CrystalTierRule.BarWeight"/> na barra. Sem regras (<see cref="None"/>), todo cristal é base.
    /// </summary>
    public sealed class CrystalTiers
    {
        readonly List<CrystalTierRule> _rules; // do tier mais alto ao mais baixo

        public CrystalTiers(IEnumerable<CrystalTierRule> rules)
        {
            if (rules == null) throw new ArgumentNullException(nameof(rules));
            _rules = new List<CrystalTierRule>(rules);
            _rules.Sort((a, b) => b.Tier.CompareTo(a.Tier));
            for (int i = 1; i < _rules.Count; i++)
                if (_rules[i].Tier == _rules[i - 1].Tier) throw new ArgumentException("Tier repetido.", nameof(rules));
        }

        public static CrystalTiers None() => new CrystalTiers(Array.Empty<CrystalTierRule>());

        public bool IsEnabled => _rules.Count > 0;

        /// <summary>Os tiers, do mais alto ao mais baixo.</summary>
        public IReadOnlyList<CrystalTierRule> Rules => _rules;

        /// <summary>
        /// GDD v8.4 (D-349): a quebra de um tier paga a vida inteira de novo (o "dobro de lascas"). Vale para todo tier
        /// acima do base.
        /// </summary>
        public static bool PaysAgainOnBreak(int tier) => tier > 1;

        CrystalTierRule RuleOf(int tier)
        {
            for (int i = 0; i < _rules.Count; i++)
                if (_rules[i].Tier == tier) return _rules[i];
            return null;
        }

        /// <summary>A vida do tier em cristais base do andar (1 no base e num tier que o balanço não tem).</summary>
        public double HealthFactor(int tier) => RuleOf(tier)?.HealthFactor ?? 1;

        /// <summary>Quanto a quebra do tier conta na barra do andar (1 no base).</summary>
        public long BarWeight(int tier) => RuleOf(tier)?.BarWeight ?? 1;

        /// <summary>
        /// A chance de cada cristal que nasce no andar ser do <paramref name="tier"/>, já com o sorteio de cima para baixo
        /// (D-349). <paramref name="tier"/> 1 = o base. No andar 55 do v8.4: tier 3 = 0,4; tier 2 = 0,6 × 0,8 = 0,48;
        /// base = 0,12.
        /// </summary>
        public double ProbabilityAt(int tier, int floor)
        {
            double left = 1;
            for (int i = 0; i < _rules.Count; i++)
            {
                double chance = _rules[i].ChanceAt(floor);
                if (_rules[i].Tier == tier) return left * chance;
                left *= 1 - chance;
            }
            return tier == 1 ? left : 0;
        }

        /// <summary>
        /// Sorteia o tier de um cristal que nasce no andar: do mais alto ao mais baixo, um número por tier enquanto não
        /// sair (uma chance de 0 ou 1 não gasta número). Sem regras, 1 sem gastar nada.
        /// </summary>
        public int Roll(int floor, IRandom random)
        {
            if (random == null) throw new ArgumentNullException(nameof(random));
            for (int i = 0; i < _rules.Count; i++)
            {
                double chance = _rules[i].ChanceAt(floor);
                if (chance <= 0) continue;
                if (chance >= 1 || random.NextDouble() < chance) return _rules[i].Tier;
            }
            return 1;
        }

        /// <summary>
        /// A média de um cristal do andar, para o offline (M9p, D-415): <paramref name="valueOf"/> do tier pesado pela
        /// chance de cada um, com o base incluído.
        /// </summary>
        public double Average(int floor, Func<int, double> valueOf)
        {
            if (valueOf == null) throw new ArgumentNullException(nameof(valueOf));
            double sum = ProbabilityAt(1, floor) * valueOf(1);
            for (int i = 0; i < _rules.Count; i++)
                sum += ProbabilityAt(_rules[i].Tier, floor) * valueOf(_rules[i].Tier);
            return sum;
        }
    }
}
