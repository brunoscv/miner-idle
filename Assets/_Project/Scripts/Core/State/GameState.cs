using System;
using System.Collections.Generic;

namespace MinersIdle.Core
{
    /// <summary>
    /// Estado do jogo que vale guardar (Arquitetura Técnica, D-T3: classe simples, nunca dentro de ScriptableObject).
    /// Contadores do loop e níveis das melhorias; o save entra no M4.
    /// </summary>
    public sealed class GameState
    {
        readonly int[] _levels = new int[Enum.GetValues(typeof(UpgradeId)).Length];

        /// <summary>A moeda única (LASCAS do HUD).</summary>
        public double Shards { get; private set; }

        /// <summary>Golpes de picareta dados (D-30: o "contar picaretas", exibido no debug).</summary>
        public long Hits { get; private set; }

        /// <summary>Cristais quebrados.</summary>
        public long Breaks { get; private set; }

        /// <summary>A caverna em que o anão está (M8; 1 = a primeira).</summary>
        public int Cave { get; private set; } = 1;

        /// <summary>
        /// Cristais quebrados no andar atual: a barra do Próximo Andar (GDD v8, D-239); toda quebra conta (D-95) e volta a 0
        /// no andar seguinte (D-259).
        /// </summary>
        public long CaveBreaks { get; private set; }

        /// <summary>Segundos de jogo simulados desde o começo (M8, E3): a tela do coração da montanha mostra (D-112).</summary>
        public double PlaySeconds { get; private set; }

        /// <summary>Lascas ganhas nas quebras desde o começo (M8, E3; D-112). As do debug e as gastas não mudam a conta.</summary>
        public double ShardsEarned { get; private set; }

        /// <summary>
        /// O anão chegou ao coração da montanha (M8, D-112): no v8, a barra cheia do último andar (D-258). O jogo segue no
        /// último andar.
        /// </summary>
        public bool ReachedHeart { get; private set; }

        /// <summary>A volta do offline esperando o COLETAR (M9, E2, D-197); vazia quando não há.</summary>
        public OfflineReturn PendingOffline { get; private set; }

        /// <summary>
        /// Os bônus com tempo valendo agora (M9b): as cartas do raro e os do AD (o combo saiu no M9g, D-311). Vão para o save (D-181) e acabam com a run (D-213: o
        /// descanso começa um <see cref="GameState"/> novo).
        /// </summary>
        public ActiveBonuses Bonuses { get; } = new ActiveBonuses();

        /// <summary>
        /// A janela do cristal raro (M9b E4): as 2 cartas, o tempo para escolher e a fila. Vai para o save (D-222) e some
        /// no descanso (D-224). <c>default</c> = fechada.
        /// </summary>
        public RareWindow RareWindow { get; internal set; }

        /// <summary>
        /// O contador do raro (GDD v8, M9e, D-283): segundos de run desde o último raro, até o intervalo das regras. Cheio,
        /// o próximo cristal que nasce é raro e ele volta ao zero. Vai para o save (v10) e recomeça com a run.
        /// </summary>
        public double RareTimer { get; private set; }

        /// <summary>
        /// A parede da descida de pé (M9m E7, D-385): a vida que falta; 0 = sem parede. Vai para o save (v12): fechar o app
        /// no meio dela e voltar mantém a parede.
        /// </summary>
        public double FloorWallHealth { get; private set; }

        /// <summary>Nível da melhoria = compras feitas (D-38).</summary>
        public int LevelOf(UpgradeId id) => _levels[(int)id];

        /// <summary>
        /// Recria o estado a partir de um save (Marco 4; a descida desde o M8). Corrige o que estiver fora do lugar em vez
        /// de falhar: lascas negativas ou inválidas viram 0, contadores negativos viram 0, níveis ficam entre 0 e o limite
        /// da linha em <paramref name="economy"/> (um asset novo pode ter limite menor que o do save), a caverna fica entre
        /// 1 e <paramref name="caveCount"/>. O coração da montanha só vale no último andar. A árvore do estagiário fica no
        /// zero sem ele contratado (M7).
        /// </summary>
        public static GameState Restore(double shards, long hits, long breaks,
                                        Func<UpgradeId, int> levelOf, EconomyRules economy,
                                        int caveCount = 1, int cave = 1, long caveBreaks = 0, double playSeconds = 0,
                                        double shardsEarned = 0, bool reachedHeart = false,
                                        OfflineReturn pendingOffline = default, IEnumerable<ActiveBonus> bonuses = null,
                                        RareWindow rareWindow = default, double rareTimer = 0, double floorWallHealth = 0)
        {
            if (levelOf == null) throw new ArgumentNullException(nameof(levelOf));
            if (economy == null) throw new ArgumentNullException(nameof(economy));

            var state = new GameState
            {
                Shards = NonNegative(shards),
                Hits = Math.Max(0, hits),
                Breaks = Math.Max(0, breaks),
                Cave = Math.Min(Math.Max(1, cave), Math.Max(1, caveCount)),
                CaveBreaks = Math.Max(0, caveBreaks),
                PlaySeconds = NonNegative(playSeconds),
                ShardsEarned = NonNegative(shardsEarned),
                PendingOffline = pendingOffline,
                RareWindow = rareWindow,
                RareTimer = NonNegative(rareTimer),
                FloorWallHealth = NonNegative(floorWallHealth),
            };
            state.Bonuses.Restore(bonuses);
            foreach (UpgradeId id in Enum.GetValues(typeof(UpgradeId)))
                state._levels[(int)id] = Math.Min(Math.Max(0, levelOf(id)), economy.Get(id).MaxLevel);

            // A árvore do estagiário só existe com ele contratado (M7, §5.4).
            if (state._levels[(int)UpgradeId.Intern] == 0)
                foreach (UpgradeId id in Enum.GetValues(typeof(UpgradeId)))
                    if (EconomyRules.IsInternTree(id)) state._levels[(int)id] = 0;

            state.ReachedHeart = reachedHeart && state.Cave == caveCount;
            return state;
        }

        static double NonNegative(double value) => double.IsNaN(value) || double.IsInfinity(value) || value < 0 ? 0 : value;

        internal void RegisterHit() => Hits++;

        internal void AddShards(double amount) => Shards += amount;

        /// <summary>Gasta lascas; nunca deixa o saldo negativo (a folga de arredondamento da compra não vira dívida).</summary>
        internal void SpendShards(double amount) => Shards = Math.Max(0, Shards - amount);

        internal void RaiseLevel(UpgradeId id) => _levels[(int)id]++;

        /// <summary>Atalho do debug (M7): a linha volta ao zero (Demitir o estagiário).</summary>
        internal void ResetLevel(UpgradeId id) => _levels[(int)id] = 0;

        /// <param name="count">
        /// Quanto a quebra conta na barra do andar (a carta "Cristais ×2" do v8.4, D-357: 2); a sobra além do requisito se
        /// perde na troca de andar.
        /// </param>
        internal void RegisterBreak(double reward, long count = 1)
        {
            Breaks++;
            CaveBreaks += Math.Max(1, count);
            Shards += reward;
            ShardsEarned += reward;
        }

        /// <summary>
        /// As lascas de um golpe (GDD v8.4, M9k, D-348): entram no saldo e nas lascas do dia, sem contar quebra (a quebra
        /// conta à parte, com <see cref="RegisterBreak"/> de 0).
        /// </summary>
        internal void AddMinedShards(double amount)
        {
            Shards += amount;
            ShardsEarned += amount;
        }

        internal void AddPlayTime(double seconds) => PlaySeconds += seconds;

        /// <summary>O contador do raro anda, até <paramref name="interval"/> (cheio, espera o próximo cristal nascer).</summary>
        internal void AdvanceRareTimer(double seconds, double interval) => RareTimer = Math.Min(RareTimer + seconds, interval);

        /// <summary>Nasceu um raro: o contador recomeça (D-283).</summary>
        internal void ResetRareTimer() => RareTimer = 0;

        /// <summary>A vida que falta da parede da descida (M9m E7); 0 = ela saiu.</summary>
        internal void SetFloorWallHealth(double health) => FloorWallHealth = NonNegative(health);

        /// <summary>
        /// As lascas do offline (M9): entram no saldo e nas lascas ganhas do dia (D-197), mas não são quebras do jogador:
        /// não contam na barra do andar nem nas quebras (D-189; a barra no offline é a E4 do M9c, D-246).
        /// </summary>
        internal void AddOfflineShards(double amount)
        {
            Shards += amount;
            ShardsEarned += amount;
        }

        /// <summary>Uma volta com 60 s ou mais fora (D-195): as lascas esperam o COLETAR (D-197).</summary>
        internal void AddPendingOffline(OfflineReport report) => PendingOffline = PendingOffline.Add(report, Cave);

        /// <summary>
        /// COLETAR: as lascas da volta entram como as do offline direto; devolve quanto entrou. M9l E3 (D-378): o ×2 do
        /// anúncio passa <paramref name="multiplier"/> 2 e só as lascas dobram.
        /// </summary>
        internal double CollectPendingOffline(double multiplier = 1)
        {
            double shards = PendingOffline.Shards * multiplier;
            PendingOffline = default;
            if (shards > 0) AddOfflineShards(shards);
            return shards;
        }

        internal void ReachHeart() => ReachedHeart = true;

        /// <summary>Atalho do debug que sobe de andar: o coração fica para trás.</summary>
        internal void LeaveHeart() => ReachedHeart = false;

        /// <summary>Entra no andar: a barra recomeça do zero (D-259).</summary>
        internal void EnterCave(int cave)
        {
            Cave = cave;
            CaveBreaks = 0;
        }

        /// <summary>Atalho do debug: quebras do andar sem quebrar cristal.</summary>
        internal void SetCaveBreaks(long breaks) => CaveBreaks = Math.Max(0, breaks);
    }
}
