using System;

namespace MinersIdle.Core
{
    /// <summary>As linhas de melhoria do M3 (D-36) e as que vieram depois. A ordem é a de criação; a da loja vem do catálogo.</summary>
    public enum UpgradeId
    {
        /// <summary>Dano por golpe.</summary>
        Pickaxe,
        /// <summary>Intervalo entre golpes.</summary>
        Speed,
        /// <summary>Lascas por cristal.</summary>
        Mining,
        /// <summary>Picareta Dupla: compra única que multiplica o dano.</summary>
        DoublePickaxe,
        /// <summary>Velocidade de caminhada (linha nova, nasce do mapa).</summary>
        Boots,
        /// <summary>
        /// Letrado / Mapa (M8 até o GDD v7): saiu do jogo no v8 (D-256), junto com a parede. Fica aqui só para não mudar a
        /// numeração das linhas; nenhum balanço o vende e nada o lê.
        /// </summary>
        Letrado,
        /// <summary>
        /// Chance de Crítico (GDD v7 §4.1, D-136): cada nível soma <see cref="UpgradeDefinition.Effect"/> na chance de
        /// crítico do golpe automático e do toque.
        /// </summary>
        Critical,
        /// <summary>
        /// Estagiário (M7, GDD v7 §4.1, §5.1): compra única que contrata o segundo minerador. As linhas dele
        /// (<see cref="InternPickaxe"/>, <see cref="InternSpeed"/>, <see cref="InternMining"/>) só se compram depois dela.
        /// </summary>
        Intern,
        /// <summary>
        /// Picareta do estagiário (§5.4): dano = efeito × crescimento^(nível − 1) (GDD v7: 5 × 2^(nível − 1)), com nível =
        /// 1 + compras (D-205): contratado e sem compras, ele bate 5; a 1ª compra leva a 10.
        /// </summary>
        InternPickaxe,
        /// <summary>Velocidade do estagiário (§5.4): segundos a menos no intervalo dele por nível (GDD v7: 0,1; piso da D-165).</summary>
        InternSpeed,
        /// <summary>Mineração do estagiário (§5.4): fração a mais de lascas por nível, só no offline (D-166; GDD v7: 1 = +100%).</summary>
        InternMining,
        /// <summary>
        /// Crítico do estagiário (GDD v8.4, M9l, D-368): chance a mais por nível (0,01). Ele só trabalha offline, onde o
        /// crítico entra como média do dano (D-354). No fim do enum para não mudar a numeração das outras.
        /// </summary>
        InternCritical,
    }

    /// <summary>Como o custo cresce a cada compra (E3b do M8, D-143). O nível é o número de compras feitas (D-38).</summary>
    public enum CostFormula
    {
        /// <summary><c>inicial × crescimento^nível</c>: a de todas as linhas até o GDD v5 e da maioria no v7.</summary>
        Exponential,
        /// <summary>
        /// <c>inicial + passo × nível</c> (o passo fica em <see cref="UpgradeDefinition.CostGrowth"/>): a Picareta do anão
        /// no GDD v7, "2 × Dano Base" (D-133), com inicial 2 e passo 2.
        /// </summary>
        Linear,
        /// <summary>
        /// <c>inicial + crescimento^nível</c>: as melhorias permanentes do GDD v7 (§4.2, D-158), <c>10 + 2^(n−1)</c> com
        /// <i>n</i> a compra (11, 12, 14, 18…; 10 compras somam 1.123).
        /// </summary>
        OffsetExponential,
        /// <summary>
        /// <c>inicial × (deslocamento + efeito × nível + crescimento^nível)</c>: a Picareta do anão pela tabela do Apellon
        /// (D-202), o custo = 2,1 × o dano da Picareta no nível atual (Dano Base 1 + incremento × compras + taxa^compras).
        /// O inicial é o multiplicador (2,1), o crescimento é a taxa (1,2), o efeito é o incremento (0) e o deslocamento é o
        /// Dano Base (1): 4,20, 4,62, 5,15…
        /// </summary>
        DamageScaled,
    }

    /// <summary>
    /// Uma linha de melhoria, somente leitura (D-35: formato do GDD, números no asset). O nível é o número de compras
    /// feitas e começa em 0 (D-38): a próxima compra custa <c>custo inicial × crescimento^nível</c>, ou
    /// <c>inicial + passo × nível</c> na fórmula <see cref="CostFormula.Linear"/>, ou <c>inicial + crescimento^nível</c> na
    /// <see cref="CostFormula.OffsetExponential"/>, ou <c>inicial × (deslocamento + efeito × nível + crescimento^nível)</c> na
    /// <see cref="CostFormula.DamageScaled"/>.
    /// O significado de <see cref="Effect"/> depende da linha (ver <see cref="MinerStats"/>).
    /// </summary>
    public sealed class UpgradeDefinition
    {
        /// <param name="costOffset">Só na <see cref="CostFormula.DamageScaled"/>: o Dano Base somado dentro do custo.</param>
        public UpgradeDefinition(double baseCost, double costGrowth, int maxLevel, double effect,
                                 CostFormula costFormula = CostFormula.Exponential, double costOffset = 0)
        {
            if (baseCost < 0 || double.IsNaN(baseCost)) throw new ArgumentOutOfRangeException(nameof(baseCost));
            if (double.IsNaN(costGrowth) || costGrowth < 0 || (costGrowth == 0 && costFormula != CostFormula.Linear))
                throw new ArgumentOutOfRangeException(nameof(costGrowth));
            if (!Enum.IsDefined(typeof(CostFormula), costFormula)) throw new ArgumentOutOfRangeException(nameof(costFormula));
            if (maxLevel < 0) throw new ArgumentOutOfRangeException(nameof(maxLevel));
            if (double.IsNaN(effect)) throw new ArgumentOutOfRangeException(nameof(effect));
            if (double.IsNaN(costOffset)) throw new ArgumentOutOfRangeException(nameof(costOffset));

            BaseCost = baseCost;
            CostGrowth = costGrowth;
            MaxLevel = maxLevel;
            Effect = effect;
            CostFormula = costFormula;
            CostOffset = costOffset;
        }

        /// <summary>Custo da 1ª compra.</summary>
        public double BaseCost { get; }
        /// <summary>Quanto o custo multiplica a cada compra (ou, na fórmula linear, quanto soma).</summary>
        public double CostGrowth { get; }
        public CostFormula CostFormula { get; }
        /// <summary>Número máximo de compras. 0 = linha desligada.</summary>
        public int MaxLevel { get; }
        public double Effect { get; }
        /// <summary>Só na <see cref="CostFormula.DamageScaled"/>: o Dano Base dentro do custo (D-202: 1).</summary>
        public double CostOffset { get; }

        public bool IsEnabled => MaxLevel > 0;

        public bool IsMaxed(int level) => level >= MaxLevel;

        /// <summary>Custo da compra que leva do nível <paramref name="level"/> ao seguinte.</summary>
        public double CostAt(int level)
        {
            if (level < 0) throw new ArgumentOutOfRangeException(nameof(level));
            switch (CostFormula)
            {
                case CostFormula.Linear: return BaseCost + CostGrowth * level;
                case CostFormula.OffsetExponential: return BaseCost + Math.Pow(CostGrowth, level);
                case CostFormula.DamageScaled:
                    return BaseCost * (CostOffset + Effect * level + Math.Pow(CostGrowth, level));
                default: return BaseCost * Math.Pow(CostGrowth, level);
            }
        }
    }
}
