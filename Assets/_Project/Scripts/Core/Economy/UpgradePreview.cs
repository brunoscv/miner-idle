using System;

namespace MinersIdle.Core
{
    /// <summary>Como o botão Comprar de uma linha da loja deve aparecer (S03).</summary>
    public enum UpgradeButtonState
    {
        Purchasable,
        /// <summary>Apagado, mostrando o custo que falta.</summary>
        NotEnoughShards,
        /// <summary>No limite ("máx."), ou compra única já feita ("comprada"), ou linha desligada.</summary>
        Maxed,
        /// <summary>Travada: as linhas do estagiário antes de contratá-lo (M7), e contratá-lo antes do andar 5 (M9c E3).</summary>
        Locked,
    }

    /// <summary>
    /// O que a loja mostra de uma melhoria (Marco 4, E1): nível, limite, custo da próxima compra, estado do botão e o efeito
    /// "de → para". Calculada pelas mesmas regras da compra (<see cref="Purchases"/>) e dos atributos
    /// (<see cref="MinerStats"/>), então o que a loja promete é o que a compra entrega.
    /// </summary>
    public readonly struct UpgradePreview
    {
        UpgradePreview(UpgradeId id, int level, int maxLevel, double? nextCost, UpgradeButtonState state,
                       double currentValue, double nextValue, int requiredFloor = 0)
        {
            RequiredFloor = requiredFloor;
            Id = id;
            Level = level;
            MaxLevel = maxLevel;
            NextCost = nextCost;
            State = state;
            CurrentValue = currentValue;
            NextValue = nextValue;
        }

        public UpgradeId Id { get; }
        public int Level { get; }
        public int MaxLevel { get; }
        /// <summary>Custo da próxima compra; <c>null</c> no limite.</summary>
        public double? NextCost { get; }
        public UpgradeButtonState State { get; }
        /// <summary>Travada por um marco de andar (o Estagiário, GDD v8: 5, P7): o andar que libera. 0 = não é isso.</summary>
        public int RequiredFloor { get; }

        /// <summary>
        /// O atributo que a linha melhora, agora: dano (Picareta e Dupla), intervalo em segundos (Velocidade), multiplicador
        /// de lascas (Mineração, 1,08 = +8%), caminhada (Botas) ou a chance de crítico que a linha soma (Crítico, 0,05 = +5%).
        /// Nas do estagiário (M7): 1 contratado / 0 não, o dano, o intervalo ou as lascas offline dele (<see cref="InternStats"/>).
        /// </summary>
        public double CurrentValue { get; }
        /// <summary>O mesmo atributo depois da próxima compra (igual a <see cref="CurrentValue"/> no limite).</summary>
        public double NextValue { get; }


        /// <summary>Linha que só se compra uma vez (Picareta Dupla): no limite, a loja mostra "comprada".</summary>
        public bool IsSinglePurchase => MaxLevel == 1;
        /// <summary>Linha desligada no asset (limite 0), como as Botas no GDD v1.</summary>
        public bool IsEnabled => MaxLevel > 0;

        /// <param name="permanents">As melhorias permanentes (Marco 8b): entram nos atributos.</param>
        public static UpgradePreview For(MiningRules rules, EconomyRules economy, GameState state, UpgradeId id,
                                         Permanents permanents = null)
        {
            if (state == null) throw new ArgumentNullException(nameof(state));

            var line = economy?.Get(id) ?? throw new ArgumentNullException(nameof(economy));
            int level = state.LevelOf(id);
            double? cost = Purchases.NextCost(state, economy, id, rules, permanents); // com o piso do golpe (D-371)

            var blocked = cost == null ? null : Purchases.Blocked(state, rules, id, permanents);
            var buttonState = cost == null ? UpgradeButtonState.Maxed
                : blocked == PurchaseResult.Locked ? UpgradeButtonState.Locked
                : Purchases.CanAfford(state.Shards, cost.Value) ? UpgradeButtonState.Purchasable
                : UpgradeButtonState.NotEnoughShards;


            if (id == UpgradeId.Intern || EconomyRules.IsInternTree(id))
            {
                double now = InternValueOf(id, InternStats.Compute(rules, economy, state, permanents));
                double then = cost == null ? now : InternValueOf(id, InternStats.Compute(rules, economy, state, id, permanents));
                int requiredFloor = id == UpgradeId.Intern && buttonState == UpgradeButtonState.Locked ? rules.InternFloor : 0;
                return new UpgradePreview(id, level, line.MaxLevel, cost, buttonState, now, then, requiredFloor);
            }

            double current = ValueOf(id, MinerStats.Compute(rules, economy, state, permanents));
            double next = cost == null ? current : ValueOf(id, MinerStats.Compute(rules, economy, state, id, permanents));

            return new UpgradePreview(id, level, line.MaxLevel, cost, buttonState, current, next);
        }

        static double ValueOf(UpgradeId id, MinerStats stats)
        {
            switch (id)
            {
                case UpgradeId.Pickaxe:
                case UpgradeId.DoublePickaxe:
                    return stats.Damage;
                case UpgradeId.Speed:
                    return stats.HitInterval;
                case UpgradeId.Mining:
                    return stats.RewardMultiplier;
                case UpgradeId.Boots:
                    return stats.WalkSpeed;
                case UpgradeId.Critical:
                    return stats.CritBonus;
                case UpgradeId.Letrado: // fora do jogo desde o v8 (D-256): nada a mostrar
                    return 0;
                default:
                    throw new ArgumentOutOfRangeException(nameof(id), id, null);
            }
        }

        /// <summary>Do estagiário (M7): 1 contratado / 0 não (Estagiário), dano, intervalo ou multiplicador das lascas offline.</summary>
        static double InternValueOf(UpgradeId id, InternStats stats)
        {
            switch (id)
            {
                case UpgradeId.Intern: return stats.IsHired ? 1 : 0;
                case UpgradeId.InternPickaxe: return stats.Damage;
                case UpgradeId.InternSpeed: return stats.HitInterval;
                case UpgradeId.InternMining: return stats.OfflineRewardMultiplier;
                case UpgradeId.InternCritical: return stats.CritChance;
                default: throw new ArgumentOutOfRangeException(nameof(id), id, null);
            }
        }
    }
}
