using System;

namespace MinersIdle.Core
{
    /// <summary>
    /// Atributos do anão calculados a partir dos valores base (<see cref="MiningRules"/>) e dos níveis das melhorias.
    /// Sempre recalculados do zero, nunca somados aos poucos: assim nenhum bônus acumula duas vezes.
    /// </summary>
    public readonly struct MinerStats
    {
        public MinerStats(double damage, double hitInterval, double walkSpeed, double rewardMultiplier,
                          double critBonus = 0)
        {
            CritBonus = critBonus;
            Damage = damage;
            HitInterval = hitInterval;
            WalkSpeed = walkSpeed;
            RewardMultiplier = rewardMultiplier;
        }

        /// <summary>Dano por golpe (DANO do HUD).</summary>
        public double Damage { get; }
        /// <summary>Segundos entre golpes (VELOCIDADE do HUD).</summary>
        public double HitInterval { get; }
        /// <summary>Unidades de mundo por segundo.</summary>
        public double WalkSpeed { get; }
        /// <summary>Multiplica as lascas de cada cristal (Mineração).</summary>
        public double RewardMultiplier { get; }
        /// <summary>
        /// Chance de crítico que a linha Chance de Crítico soma, no golpe automático e no toque (D-136; 0,05 = +5%). A
        /// chance base de cada um está nas <see cref="StrikeRules"/>.
        /// </summary>
        public double CritBonus { get; }

        /// <summary>
        /// Fórmulas (formato do GDD, REQ-ECO): dano = base × Picareta.efeito^n (até o GDD v5) ou base + Picareta.efeito × n +
        /// taxa^n (GDD v7 e v8, D-201: n = compras = nível da Picareta − 1; <see cref="MiningRules.PickaxeFormula"/>),
        /// × (Dupla.efeito se comprada); crítico = Crítico.efeito × n;
        /// intervalo = max(mínimo, base − Velocidade.efeito × n); caminhada = base × (1 + Botas.efeito × n);
        /// lascas = × (1 + Mineração.efeito × n + Coração Ardente + Mineração do estagiário, D-209). Desde o Marco 8b, as permanentes (D-158): o dano final ×
        /// Sangue da Montanha, o bônus do Coração Ardente somado ao da Mineração (D-208) e o crítico + Dedos Nervosos
        /// (<paramref name="permanents"/>; sem elas, nada).
        /// </summary>
        public static MinerStats Compute(MiningRules rules, EconomyRules economy, GameState state, Permanents permanents = null)
        {
            if (state == null) throw new ArgumentNullException(nameof(state));
            return Compute(rules, economy, state, raised: null, permanents);
        }

        /// <summary>
        /// Os atributos com os níveis de <paramref name="state"/>, mas com a linha <paramref name="raised"/> um nível acima:
        /// é o "depois da compra" da prévia da loja (<see cref="UpgradePreview"/>).
        /// </summary>
        internal static MinerStats Compute(MiningRules rules, EconomyRules economy, GameState state, UpgradeId? raised,
                                           Permanents permanents = null)
        {
            if (rules == null) throw new ArgumentNullException(nameof(rules));
            if (economy == null) throw new ArgumentNullException(nameof(economy));

            int Level(UpgradeId id) => state.LevelOf(id) + (raised == id ? 1 : 0);

            double pickaxe = economy.Get(UpgradeId.Pickaxe).Effect;
            int pickaxeLevel = Level(UpgradeId.Pickaxe);
            double damage;
            switch (rules.PickaxeFormula)
            {
                case PickaxeFormula.LevelScaled: // nível da Picareta − 1 = compras (D-201)
                    damage = rules.Damage + pickaxe * pickaxeLevel + Math.Pow(rules.PickaxeCaveGrowth, pickaxeLevel);
                    break;
                default:
                    damage = rules.Damage * Math.Pow(pickaxe, pickaxeLevel);
                    break;
            }
            if (Level(UpgradeId.DoublePickaxe) > 0) damage *= economy.Get(UpgradeId.DoublePickaxe).Effect;

            if (permanents != null) damage *= permanents.DamageMultiplier;

            // O Tempo Curto (GDD v8.4, M9j E3) soma com a Velocidade; o piso continua (D-371: 0,1 s).
            double interval = Math.Max(
                economy.MinHitInterval,
                rules.HitInterval - economy.Get(UpgradeId.Speed).Effect * Level(UpgradeId.Speed)
                - (permanents?.ShortTimeSeconds ?? 0));

            double walk = rules.WalkSpeed * (1 + economy.Get(UpgradeId.Boots).Effect * Level(UpgradeId.Boots));
            // D-208: os bônus somam, cada um no seu teto (Mineração +1000%, Coração Ardente +1000%). D-209: com o estagiário
            // contratado, a Mineração dele (+1000% no teto) entra na mesma soma, em todo cristal: no máximo ×31.
            double reward = 1 + economy.Get(UpgradeId.Mining).Effect * Level(UpgradeId.Mining);
            if (permanents != null) reward += permanents.RewardBonus;
            // M9l (D-354): no v8.4 as melhorias dele só valem no offline, e a Mineração dele sai desta soma.
            if (economy.HasIntern && Level(UpgradeId.Intern) > 0 && !rules.InternOfflineOnly)
                reward += economy.Get(UpgradeId.InternMining).Effect * Level(UpgradeId.InternMining);

            double crit = economy.Get(UpgradeId.Critical).Effect * Level(UpgradeId.Critical);
            if (permanents != null) crit += permanents.CritBonus;

            return new MinerStats(damage, interval, walk, reward, crit);
        }
    }
}
