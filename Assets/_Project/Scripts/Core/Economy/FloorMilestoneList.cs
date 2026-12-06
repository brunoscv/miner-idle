using System;
using System.Collections.Generic;

namespace MinersIdle.Core
{
    /// <summary>
    /// Os marcos de andar (M9q, D-363, D-423): o que o recorde libera para sempre. A ordem é a do v8.4 no mesmo andar; o
    /// texto de cada um fica em dados (os <c>FeedbackTexts</c>), pelo nome. Não reordenar: a tela lê pelo número.
    /// </summary>
    public enum MilestoneKind
    {
        /// <summary>O avanço automático do Próximo Andar (v8.4: 3).</summary>
        AutoAdvance,
        /// <summary>A bomba, com a Pequena (v8.4: 5).</summary>
        Bomb,
        /// <summary>O cristal raro (v8.4: 10).</summary>
        Rare,
        /// <summary>O dia começa com o estagiário contratado (v8.4: 15).</summary>
        InternStart,
        /// <summary>O teto maior do offline (v8.4: 20, 6 h).</summary>
        OfflineDeep,
        /// <summary>A bomba automática (v8.4: 25).</summary>
        AutoBomb,
        /// <summary>A compra automática das melhorias do anão (v8.4: 30).</summary>
        AutoBuy,
        /// <summary>A compra automática das melhorias do estagiário (v8.4: 40).</summary>
        InternAutoBuy,
        /// <summary>As lascas vermelhas do descanso em dobro (v8.4: 45).</summary>
        RedShardsDouble,
        /// <summary>A bomba tier 2, da Dinamite em diante, em área (v8.4: 50).</summary>
        BombTier2,
        /// <summary>Todo andar pede menos cristais (v8.4: 60, −100).</summary>
        FloorDiscount,
    }

    /// <summary>Um marco: o andar do recorde que o libera e o que ele é.</summary>
    public readonly struct FloorMilestone
    {
        public FloorMilestone(int floor, MilestoneKind kind)
        {
            Floor = floor;
            Kind = kind;
        }

        public int Floor { get; }
        public MilestoneKind Kind { get; }

        /// <summary>Se o recorde <paramref name="deepest"/> já liberou este marco.</summary>
        public bool IsReached(int deepest) => deepest >= Floor;
    }

    /// <summary>
    /// A lista dos marcos de um balanço (M9q, D-363), montada das regras: os andares espalhados pelo
    /// <see cref="MiningRules"/> (avanço automático, raro, offline de 6 h) e pelos <see cref="FloorMilestones"/>. Um marco
    /// em 0 (ou no andar 1, que já começa liberado) fica de fora, então os balanços de antes do v8.4 têm menos linhas.
    /// </summary>
    public static class FloorMilestoneList
    {
        /// <summary>Os marcos do balanço, do andar mais raso ao mais fundo (no mesmo andar, na ordem do enum).</summary>
        public static IReadOnlyList<FloorMilestone> Build(MiningRules rules, FloorMilestones marks)
        {
            if (rules == null) throw new ArgumentNullException(nameof(rules));
            marks = marks ?? FloorMilestones.None;
            var list = new List<FloorMilestone>();
            Add(list, rules.AutoAdvanceFloor, MilestoneKind.AutoAdvance, rules);
            Add(list, marks.BombFloor, MilestoneKind.Bomb, rules);
            Add(list, rules.RareFloor, MilestoneKind.Rare, rules);
            Add(list, marks.InternStartFloor, MilestoneKind.InternStart, rules);
            if (rules.OfflineDeepMaxSeconds > 0) Add(list, rules.OfflineDeepFloor, MilestoneKind.OfflineDeep, rules);
            Add(list, marks.AutoBombFloor, MilestoneKind.AutoBomb, rules);
            Add(list, marks.AutoBuyFloor, MilestoneKind.AutoBuy, rules);
            Add(list, marks.InternAutoBuyFloor, MilestoneKind.InternAutoBuy, rules);
            Add(list, marks.RedShardsDoubleFloor, MilestoneKind.RedShardsDouble, rules);
            if (marks.BombTier2Level > 0) Add(list, marks.BombTier2Floor, MilestoneKind.BombTier2, rules);
            if (marks.Discount > 0) Add(list, marks.DiscountFloor, MilestoneKind.FloorDiscount, rules);
            // Estável: no mesmo andar, fica a ordem do enum (a de cima).
            var sorted = new List<FloorMilestone>(list.Count);
            for (int floor = 0, left = list.Count; left > 0; floor++)
                for (int i = 0; i < list.Count; i++)
                    if (list[i].Floor == floor)
                    {
                        sorted.Add(list[i]);
                        left--;
                    }
            return sorted;
        }

        static void Add(List<FloorMilestone> list, int floor, MilestoneKind kind, MiningRules rules)
        {
            if (floor > 1 && floor <= rules.CaveCount) list.Add(new FloorMilestone(floor, kind));
        }

        /// <summary>
        /// O índice do próximo marco a liberar com o recorde <paramref name="deepest"/> (o primeiro ainda não alcançado), ou
        /// −1 se todos já foram.
        /// </summary>
        public static int NextIndex(IReadOnlyList<FloorMilestone> list, int deepest)
        {
            if (list == null) throw new ArgumentNullException(nameof(list));
            for (int i = 0; i < list.Count; i++)
                if (!list[i].IsReached(deepest)) return i;
            return -1;
        }

        /// <summary>
        /// Os marcos que um recorde novo libera ao ir de <paramref name="deepest"/> para <paramref name="floor"/> (andar
        /// acima de <paramref name="deepest"/> e até <paramref name="floor"/>), postos em <paramref name="into"/> (limpa
        /// antes, sem alocar). Devolve quantos.
        /// </summary>
        public static int NewlyReached(IReadOnlyList<FloorMilestone> list, int deepest, int floor, List<FloorMilestone> into)
        {
            if (list == null) throw new ArgumentNullException(nameof(list));
            if (into == null) throw new ArgumentNullException(nameof(into));
            into.Clear();
            for (int i = 0; i < list.Count; i++)
                if (list[i].Floor > deepest && list[i].Floor <= floor) into.Add(list[i]);
            return into.Count;
        }
    }
}
