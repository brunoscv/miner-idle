using System;
using System.Globalization;

namespace MinersIdle.Core
{
    /// <summary>
    /// Um cristal da fila da descida (M6, D-52): um alvo, com uma vida e uma recompensa. <see cref="Id"/> é a ordem de
    /// nascimento; <see cref="Distance"/> é onde ele está na trilha, em unidades (1 un = 0,5 m na tela, D-58). (A parede
    /// da passagem do M8 saiu no v8, D-256.)
    /// </summary>
    public sealed class Crystal
    {
        /// <summary>Vida abaixo desta fração da vida máxima conta como zero (arredondamento de <c>double</c>).</summary>
        const double BrokenFraction = 1e-9;

        /// <param name="tier">M9p (D-349): 1 = o cristal base; 2 e 3, os maiores (a vida e as lascas já vêm com o fator).</param>
        /// <param name="barWeight">Quanto a quebra conta na barra do andar (M9p: 1 no base, 4 no tier 2, 10 no tier 3).</param>
        public Crystal(int id, double distance, double maxHealth, double reward, int tier = 1, long barWeight = 1)
        {
            if (double.IsNaN(distance) || double.IsInfinity(distance)) throw new ArgumentOutOfRangeException(nameof(distance));
            if (maxHealth <= 0) throw new ArgumentOutOfRangeException(nameof(maxHealth), "A vida precisa ser positiva.");
            if (reward < 0) throw new ArgumentOutOfRangeException(nameof(reward), "A recompensa não pode ser negativa.");

            if (tier < 1) throw new ArgumentOutOfRangeException(nameof(tier));
            if (barWeight < 1) throw new ArgumentOutOfRangeException(nameof(barWeight));

            Id = id;
            Tier = tier;
            BarWeight = barWeight;
            Distance = distance;
            MaxHealth = maxHealth;
            Health = maxHealth;
            Reward = reward;
        }

        public int Id { get; }
        public double Distance { get; }
        public double MaxHealth { get; }
        public double Health { get; private set; }
        public double Reward { get; }

        /// <summary>O tier (M9p, D-349): 1 = o base; 2 e 3, os maiores, que pagam a vida de novo na quebra.</summary>
        public int Tier { get; }

        /// <summary>Quanto a quebra conta na barra do andar, antes da carta Cristais ×2 (M9p: 1, 4 ou 10).</summary>
        public long BarWeight { get; }

        /// <summary>
        /// Cristal raro (M9b E4, D-184, D-220): a mesma vida e as mesmas lascas; ao quebrar, a janela das cartas.
        /// </summary>
        public bool IsRare { get; private set; }

        internal void MarkRare() => IsRare = true;

        /// <summary>
        /// A parede da descida (M9m E7, D-385): um alvo como o cristal (golpes, crítico e bomba; no v8.4 cada golpe paga o
        /// dano), mas a quebra não conta na barra, não abre janela de raro e começa a transição de andar.
        /// </summary>
        public bool IsWall { get; private set; }

        internal void MarkWall() => IsWall = true;

        public bool IsBroken => Health <= 0;

        /// <summary>Tira vida (nunca abaixo de zero). Devolve <c>true</c> só no golpe que quebra o cristal.</summary>
        public bool ApplyDamage(double damage)
        {
            if (damage < 0) throw new ArgumentOutOfRangeException(nameof(damage), "O dano não pode ser negativo.");
            if (IsBroken) return false;

            Health = Math.Max(0, Health - damage);
            // Toques de 10% somados em double deixam restos como 1e-16 (0,1 × 10 ≠ 1): resto desprezível conta como zero.
            if (Health <= MaxHealth * BrokenFraction) Health = 0;
            return IsBroken;
        }

        public override string ToString() =>
            string.Format(CultureInfo.InvariantCulture, "{0}#{1} a {2:0.###} un {3}/{4}",
                          IsWall ? "Wall" : IsRare ? "Rare" : Tier > 1 ? "Tier" + Tier : "Crystal", Id, Distance, Health,
                          MaxHealth);
    }
}
