using System;

namespace MinersIdle.Core
{
    /// <summary>
    /// Os marcos de andar do GDD v8.4 que mexem nas permanentes (M9j E2, §4.3): valem para sempre a partir da primeira vez
    /// que o andar é alcançado (D-253, pelo recorde). 0 num andar = o marco não existe (o v8.2 e os balanços de antes).
    /// </summary>
    public sealed class FloorMilestones
    {
        /// <param name="internStartFloor">A partir deste recorde, todo dia novo começa com o estagiário (v8.4: 15; no lugar da Promoção).</param>
        /// <param name="redShardsDoubleFloor">A partir deste recorde, as lascas vermelhas do descanso dobram (v8.4: 45; D-370).</param>
        /// <param name="discountFloor">A partir deste recorde, todo andar pede <paramref name="discount"/> cristais a menos (v8.4: 60).</param>
        /// <param name="discount">Os cristais a menos no requisito de todo andar (v8.4: 100; soma com a Memória).</param>
        /// <param name="bombFloor">
        /// A partir deste recorde, a bomba existe, com a Pequena (v8.4: 5; M9n, D-351, D-397). 0 = desde o começo (v8.2).
        /// </param>
        /// <param name="bombTier2Floor">
        /// A partir deste recorde, a compra da bomba <paramref name="bombTier2Level"/> em diante abre (v8.4: 50; D-351).
        /// </param>
        /// <param name="bombTier2Level">
        /// A primeira bomba do tier 2 (v8.4: 4, a Dinamite): pede <paramref name="bombTier2Floor"/> para comprar e acerta todos
        /// os cristais no alcance; antes dela, a bomba acerta 1 cristal (D-350, D-395). 0 = sem tiers: todas em área (v8.2).
        /// </param>
        public FloorMilestones(int internStartFloor, int redShardsDoubleFloor, int discountFloor, double discount,
                               int bombFloor = 0, int bombTier2Floor = 0, int bombTier2Level = 0)
        {
            if (internStartFloor < 0) throw new ArgumentOutOfRangeException(nameof(internStartFloor));
            if (redShardsDoubleFloor < 0) throw new ArgumentOutOfRangeException(nameof(redShardsDoubleFloor));
            if (discountFloor < 0) throw new ArgumentOutOfRangeException(nameof(discountFloor));
            if (double.IsNaN(discount) || double.IsInfinity(discount) || discount < 0)
                throw new ArgumentOutOfRangeException(nameof(discount));
            if (bombFloor < 0) throw new ArgumentOutOfRangeException(nameof(bombFloor));
            if (bombTier2Floor < 0) throw new ArgumentOutOfRangeException(nameof(bombTier2Floor));
            if (bombTier2Level < 0) throw new ArgumentOutOfRangeException(nameof(bombTier2Level));
            InternStartFloor = internStartFloor;
            RedShardsDoubleFloor = redShardsDoubleFloor;
            DiscountFloor = discountFloor;
            Discount = discount;
            BombFloor = bombFloor;
            BombTier2Floor = bombTier2Floor;
            BombTier2Level = bombTier2Level;
        }

        public int InternStartFloor { get; }
        public int RedShardsDoubleFloor { get; }
        public int DiscountFloor { get; }
        public double Discount { get; }
        public int BombFloor { get; }
        public int BombTier2Floor { get; }
        public int BombTier2Level { get; }

        /// <summary>Com o recorde <paramref name="deepest"/>, a bomba já existe (sem o marco, sempre).</summary>
        public bool IsBombUnlocked(int deepest) => BombFloor <= 0 || deepest >= BombFloor;

        /// <summary>A bomba <paramref name="level"/> é do tier 2 e acerta todos no alcance (D-395). Sem tiers, todas são.</summary>
        public bool IsBombArea(int level) => BombTier2Level <= 0 || level >= BombTier2Level;

        /// <summary>
        /// O recorde que a compra que leva à bomba <paramref name="nextLevel"/> pede (0 = nenhum): o andar da bomba e, da
        /// Dinamite em diante, o do tier 2 (D-351).
        /// </summary>
        public int BombFloorFor(int nextLevel) =>
            BombTier2Level > 0 && BombTier2Floor > 0 && nextLevel >= BombTier2Level ? Math.Max(BombTier2Floor, BombFloor) : BombFloor;

        /// <summary>Se o marco do andar <paramref name="floor"/> já foi alcançado com o recorde <paramref name="deepest"/>.</summary>
        public static bool Reached(int floor, int deepest) => floor > 0 && deepest >= floor;

        /// <summary>Sem nenhum desses marcos (até o v8.2).</summary>
        public static FloorMilestones None { get; } = new FloorMilestones(0, 0, 0, 0);
    }
}
