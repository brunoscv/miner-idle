using System;
using System.Collections.Generic;

namespace MinersIdle.Core
{
    /// <summary>
    /// A fila de cristais da descida (M6, D-52, D-54, D-60): cristais em ordem de distância na trilha. O que nasce entra no
    /// <b>fim da fila</b>, a pelo menos <see cref="MiningRules.SpawnDistance"/> à frente do anão (fora da tela) e a
    /// <see cref="MiningRules.MinCrystalSpacing"/> do último. Os iniciais começam na tela, a partir de
    /// <see cref="MiningRules.FirstCrystalDistance"/>. Sem sorteio: a mesma partida se repete. Ao mudar de
    /// andar (M9c), a fila inteira sai (<see cref="Clear"/>) e a do andar novo nasce como a do começo.
    /// </summary>
    public sealed class CrystalTrack
    {
        readonly MiningRules _rules;
        readonly List<Crystal> _crystals;
        int _nextId = 1;
        double _health;
        double _reward;

        public CrystalTrack(MiningRules rules)
        {
            _rules = rules ?? throw new ArgumentNullException(nameof(rules));
            _crystals = new List<Crystal>(rules.MaxCrystals);
            _health = rules.CrystalHealth;
            _reward = rules.CrystalReward;
            Spacing = rules.MinCrystalSpacing;
        }

        /// <summary>
        /// A distância entre um cristal e o seguinte (M9d): a do balanço, menos o Atalho (<see cref="Permanents.CrystalSpacing"/>).
        /// Vale para os que nascem depois de mudar.
        /// </summary>
        public double Spacing { get; set; }

        /// <summary>
        /// Vida e lascas dos cristais que nascerem daqui em diante (M8: os da caverna atual). Os que já estão na fila não
        /// mudam.
        /// </summary>
        public void SetCrystalValues(double health, double reward)
        {
            if (health <= 0 || double.IsNaN(health)) throw new ArgumentOutOfRangeException(nameof(health));
            if (reward < 0 || double.IsNaN(reward)) throw new ArgumentOutOfRangeException(nameof(reward));
            _health = health;
            _reward = reward;
        }

        /// <summary>Cristais inteiros, do mais perto (o da frente) ao mais longe.</summary>
        public IReadOnlyList<Crystal> Crystals => _crystals;

        public int Count => _crystals.Count;
        public bool IsFull => _crystals.Count >= _rules.MaxCrystals;

        /// <summary>A fila está abaixo do mínimo (D-80): o próximo nasce já.</summary>
        public bool IsBelowMinimum => _crystals.Count < _rules.MinCrystals;

        /// <summary>
        /// Decide, para cada cristal que nasce na fila (os do começo também), se ele é raro (M9b E4, D-184). <c>null</c> =
        /// nenhum raro. Os postos à mão (<see cref="SpawnAt"/>, testes e debug) não sorteiam.
        /// </summary>
        internal Func<bool> RollRare { get; set; }

        /// <summary>
        /// O tier de cada cristal que nasce e não é raro (M9p, D-349): 1 = o base. <c>null</c> = todos base. A vida e as
        /// lascas saem dos valores do andar × <see cref="CrystalTiers.HealthFactor"/>.
        /// </summary>
        internal Func<int> RollTier { get; set; }

        /// <summary>O primeiro da fila (o alvo do anão), ou <c>null</c> com a fila vazia.</summary>
        public Crystal Front => _crystals.Count > 0 ? _crystals[0] : null;

        /// <summary>Algum cristal da fila é raro (D-283: nunca dois raros na fila).</summary>
        public bool HasRare
        {
            get
            {
                for (int i = 0; i < _crystals.Count; i++)
                    if (_crystals[i].IsRare) return true;
                return false;
            }
        }

        /// <summary>A fila do início da partida, já na tela: o primeiro a <c>FirstCrystalDistance</c>, os outros a cada espaço.</summary>
        public void SpawnInitial(double minerDistance)
        {
            for (int i = 0; i < _rules.InitialCrystals && !IsFull; i++)
                Add(minerDistance + _rules.FirstCrystalDistance + i * Spacing);
        }

        /// <summary>
        /// Um cristal no fim da fila. <c>null</c> se a fila está cheia, a menos de <paramref name="ignoreMax"/> (usado pelo
        /// debug).
        /// </summary>
        public Crystal TrySpawn(double minerDistance, bool ignoreMax = false)
        {
            if (IsFull && !ignoreMax) return null;

            double at = minerDistance + _rules.SpawnDistance;
            if (_crystals.Count > 0) at = Math.Max(at, _crystals[_crystals.Count - 1].Distance + Spacing);
            return Add(at);
        }

        /// <summary>Cria um cristal na distância dada, no seu lugar da fila, sem checar espaço nem máximo (testes e debug).</summary>
        public Crystal SpawnAt(double distance)
        {
            var crystal = new Crystal(_nextId++, distance, _health, _reward);
            int index = _crystals.Count;
            while (index > 0 && _crystals[index - 1].Distance > distance) index--;
            _crystals.Insert(index, crystal);
            return crystal;
        }

        internal void Remove(Crystal crystal) => _crystals.Remove(crystal);

        /// <summary>
        /// A parede da descida (M9m E7, D-385) em <paramref name="distance"/>, com a vida e as lascas dadas: não sorteia raro.
        /// Quem chama limpa a fila antes; a parede fica sozinha nela até quebrar.
        /// </summary>
        internal Crystal AddWall(double distance, double health, double reward)
        {
            var wall = new Crystal(_nextId++, distance, health, reward);
            wall.MarkWall();
            int index = _crystals.Count;
            while (index > 0 && _crystals[index - 1].Distance > distance) index--;
            _crystals.Insert(index, wall);
            return wall;
        }

        /// <summary>A parede da descida de pé na fila (M9m E7), ou <c>null</c>.</summary>
        public Crystal Wall
        {
            get
            {
                for (int i = 0; i < _crystals.Count; i++)
                    if (_crystals[i].IsWall) return _crystals[i];
                return null;
            }
        }

        /// <summary>A fila inteira sai (a troca de andar, M9c); os ids continuam subindo.</summary>
        internal void Clear() => _crystals.Clear();

        Crystal Add(double distance)
        {
            bool rare = RollRare != null && RollRare();
            int tier = rare || RollTier == null ? 1 : RollTier(); // D-349: o raro é sempre base
            var crystal = NewCrystal(distance, tier);
            if (rare) crystal.MarkRare();
            _crystals.Add(crystal);
            return crystal;
        }

        Crystal NewCrystal(double distance, int tier)
        {
            if (tier <= 1) return new Crystal(_nextId++, distance, _health, _reward);
            var tiers = _rules.Tiers;
            double factor = tiers.HealthFactor(tier);
            return new Crystal(_nextId++, distance, _health * factor, _reward * factor, tier, tiers.BarWeight(tier));
        }

        /// <summary>
        /// Atalho do debug (M9p, DBG → Cristal → Tier): troca o cristal pelo mesmo lugar com o tier dado, inteiro. O raro e a
        /// parede não trocam. Devolve o novo, ou <c>null</c>.
        /// </summary>
        internal Crystal ReplaceTier(Crystal crystal, int tier)
        {
            int index = _crystals.IndexOf(crystal);
            if (index < 0 || crystal.IsRare || crystal.IsWall) return null;
            var replacement = NewCrystal(crystal.Distance, tier);
            _crystals[index] = replacement;
            return replacement;
        }
    }
}
