using System;
using System.Collections.Generic;

namespace MinersIdle.Core
{
    /// <summary>Quando a compra automática de um grupo de linhas compra (M9q, D-418): o botão de 3 opções dos AJUSTES.</summary>
    public enum AutoBuyMode
    {
        /// <summary>Com o jogo aberto (uma a cada 0,5 s, D-417) e no COLETAR da volta.</summary>
        Always = 0,
        /// <summary>Só no COLETAR da volta, de uma vez (D-418).</summary>
        OfflineOnly = 1,
        /// <summary>Nunca.</summary>
        Never = 2,
    }

    /// <summary>O que a compra automática faz agora (<see cref="AutoBuyer.Decide"/>).</summary>
    public enum AutoBuyDecision
    {
        /// <summary>Nenhuma linha à venda no grupo (todas no MÁX, trancadas ou fora da sequência).</summary>
        Idle,
        /// <summary>A linha da vez não é muito cara, mas o saldo não paga: espera nela.</summary>
        Waiting,
        /// <summary>Comprar um nível da linha da vez, agora.</summary>
        Buy,
    }

    /// <summary>
    /// A compra automática das melhorias da run (M9q, GDD v8.4 §3.5, a regra do Bruno na D-359), sobre uma sequência só
    /// (D-419): as linhas do anão na ordem da loja (<see cref="DwarfLines"/>) e depois as 4 do estagiário
    /// (<see cref="InternLines"/>). As que estão no MÁX ou trancadas ficam de fora; um grupo desligado também.
    /// <list type="number">
    /// <item>O auto tem uma vez: a linha em que ele está (começa na primeira).</item>
    /// <item>Se a linha da vez custa mais que o dobro da mais barata de todas, ela é "muito cara": a vez vai para a mais
    /// barata.</item>
    /// <item>Se dá para pagar, compra um nível e a vez passa à linha seguinte (depois da última, a primeira).</item>
    /// <item>Se não dá, espera na mesma vez.</item>
    /// </list>
    /// Só decide: quem compra é a simulação (com os eventos da compra), que depois chama <see cref="Passed"/>. Não aloca.
    /// A vez não vai para o save (fora do M9q): ela recomeça na primeira linha ao abrir o jogo.
    /// </summary>
    public sealed class AutoBuyer
    {
        /// <summary>As linhas do anão na ordem da loja, com o contratar do estagiário no fim (o marco do 30).</summary>
        public static readonly IReadOnlyList<UpgradeId> DwarfLines = new[]
        {
            UpgradeId.Pickaxe, UpgradeId.Speed, UpgradeId.Mining, UpgradeId.Critical, UpgradeId.Intern,
        };

        /// <summary>As 4 linhas do estagiário, na ordem da loja (o marco do 40).</summary>
        public static readonly IReadOnlyList<UpgradeId> InternLines = new[]
        {
            UpgradeId.InternPickaxe, UpgradeId.InternSpeed, UpgradeId.InternMining, UpgradeId.InternCritical,
        };

        /// <summary>"Muito cara" = custa mais que este tanto de vezes a mais barata (D-359: o dobro).</summary>
        public const double TooExpensiveFactor = 2;

        static int LineCount => DwarfLines.Count + InternLines.Count;

        int _turn; // índice na sequência inteira (anão e estagiário)

        /// <summary>A linha da vez (a última decidida); a primeira antes de qualquer decisão.</summary>
        public UpgradeId Turn => LineAt(_turn);

        /// <summary>O custo da linha da vez na última decisão (0 sem linha à venda), para o DBG.</summary>
        public double TurnCost { get; private set; }

        /// <summary>A última decisão (<see cref="AutoBuyDecision.Idle"/> antes da primeira).</summary>
        public AutoBuyDecision LastDecision { get; private set; }

        /// <summary>A vez volta à primeira linha (uma run nova).</summary>
        public void Reset()
        {
            _turn = 0;
            TurnCost = 0;
            LastDecision = AutoBuyDecision.Idle;
        }

        static UpgradeId LineAt(int index) =>
            index < DwarfLines.Count ? DwarfLines[index] : InternLines[index - DwarfLines.Count];

        static bool InGroup(int index, bool dwarf, bool intern) => index < DwarfLines.Count ? dwarf : intern;

        /// <summary>O custo da próxima compra da linha, se ela está à venda agora (no grupo, fora do MÁX, destrancada).</summary>
        static double? CostOf(int index, bool dwarf, bool intern, GameState state, EconomyRules economy, MiningRules rules,
                              Permanents permanents)
        {
            if (!InGroup(index, dwarf, intern)) return null;
            var id = LineAt(index);
            if (Purchases.Blocked(state, rules, id, permanents) != null) return null;
            return Purchases.NextCost(state, economy, id, rules, permanents);
        }

        /// <summary>
        /// A regra da D-359 sobre o saldo de agora: <see cref="AutoBuyDecision.Buy"/> com a linha em
        /// <paramref name="line"/> (a simulação compra e chama <see cref="Passed"/>), <see cref="AutoBuyDecision.Waiting"/>
        /// (a vez não paga ainda) ou <see cref="AutoBuyDecision.Idle"/> (nada à venda nos grupos ligados).
        /// </summary>
        public AutoBuyDecision Decide(GameState state, EconomyRules economy, MiningRules rules, Permanents permanents,
                                      bool dwarf, bool intern, out UpgradeId line)
        {
            if (state == null) throw new ArgumentNullException(nameof(state));
            if (economy == null) throw new ArgumentNullException(nameof(economy));
            line = Turn;
            int count = LineCount;

            // A mais barata de todas as linhas à venda (a primeira, no empate).
            int cheapest = -1;
            double cheapestCost = double.PositiveInfinity;
            for (int i = 0; i < count; i++)
            {
                double? cost = CostOf(i, dwarf, intern, state, economy, rules, permanents);
                if (cost != null && cost.Value < cheapestCost)
                {
                    cheapest = i;
                    cheapestCost = cost.Value;
                }
            }
            if (cheapest < 0)
            {
                TurnCost = 0;
                return LastDecision = AutoBuyDecision.Idle;
            }

            // A vez numa linha que saiu da venda (MÁX, trancada, grupo desligado) anda para a próxima à venda.
            int turn = _turn;
            double? turnCost = null;
            for (int k = 0; k < count; k++)
            {
                int i = (_turn + k) % count;
                turnCost = CostOf(i, dwarf, intern, state, economy, rules, permanents);
                if (turnCost == null) continue;
                turn = i;
                break;
            }

            // Muito cara: a vez vai para a mais barata (D-359).
            double tolerance = Math.Max(Purchases.CostTolerance, cheapestCost * Purchases.RelativeCostTolerance);
            if (turnCost == null || turnCost.Value > TooExpensiveFactor * cheapestCost + tolerance)
            {
                turn = cheapest;
                turnCost = cheapestCost;
            }

            _turn = turn;
            TurnCost = turnCost.Value;
            line = LineAt(turn);
            return LastDecision = Purchases.CanAfford(state.Shards, turnCost.Value) ? AutoBuyDecision.Buy : AutoBuyDecision.Waiting;
        }

        /// <summary>A compra da linha da vez saiu: a vez passa à linha seguinte da sequência (depois da última, a primeira).</summary>
        public void Passed(UpgradeId line)
        {
            int count = LineCount;
            for (int i = 0; i < count; i++)
            {
                if (LineAt(i) != line) continue;
                _turn = (i + 1) % count;
                return;
            }
        }
    }
}
