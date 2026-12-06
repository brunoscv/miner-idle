using System;
using System.Collections.Generic;
using MinersIdle.Core;
using UnityEngine;
using UnityEngine.Serialization;

namespace MinersIdle.Game
{
    /// <summary>
    /// Os valores do jogo editáveis no Inspector (Arquitetura Técnica, D-T3): o loop de mineração (M2) e as melhorias (M3).
    /// Os padrões abaixo são os valores de protótipo (<c>Data/Balance_Prototipo</c>, D-29, D-35), das tabelas dos planos
    /// dos Marcos 2 e 3. Desde a E3b do M8 (D-130) o asset ativo é <c>Data/Balance_GDD_v7</c> (os números do GDD v7);
    /// <c>Data/Balance_GDD_v5</c>, <c>Data/Balance_GDD_v1</c> e o protótipo ficam para comparação. O Núcleo recebe cópias somente leitura (<see cref="ToRules"/>, <see cref="ToEconomy"/>).
    /// </summary>
    [CreateAssetMenu(menuName = "Miners Idle/Valores de mineração", fileName = "Balance_Prototipo")]
    public sealed class MiningRulesAsset : ScriptableObject
    {
        [Header("Fila de cristais (unidades da trilha; 1 un = 0,5 m na tela, D-58)")]
        [Tooltip("Cristais na fila no início, já na tela.")]
        [SerializeField] int initialCrystals = 10;
        [Tooltip("Distância do anão ao primeiro cristal inicial (D-60).")]
        [SerializeField] double firstCrystalDistance = 3;
        [Tooltip("Com este número na fila, para de nascer até alguém quebrar.")]
        [SerializeField] int maxCrystals = 12;
        [Tooltip("Segundos entre nascimentos.")]
        [SerializeField] double spawnInterval = 5;
        [Tooltip("A fila nunca fica com menos que isto: abaixo, nasce um cristal na hora (D-80). 0 desliga.")]
        [SerializeField] int minCrystals = 4;
        [Tooltip("Espaço mínimo entre dois cristais da fila (D-60).")]
        [SerializeField] double minCrystalSpacing = 2;

        /// <summary>A distância entre cristais do balanço, em unidades (GDD v8.2: 3 m = 6, D-277).</summary>
        public double MinCrystalSpacing => minCrystalSpacing;
        [Tooltip("O cristal novo nasce no fim da fila, a pelo menos esta distância à frente do anão: fora da tela (D-60).")]
        [SerializeField] double spawnDistance = 12;

        [Header("Cristal")]
        [SerializeField] double crystalHealth = 10;
        [SerializeField] double crystalReward = 1;

        [Header("Andares (o cristal do andar n = vida base × crescimento^(n−1))")]
        [Tooltip("Número de andares. 1 = o jogo não passa de andar. GDD v8: 100.")]
        [SerializeField] int caveCount = 1;
        [Tooltip("A vida do cristal multiplica por isto a cada andar. GDD v8: 1,5.")]
        [SerializeField] double caveHealthGrowth = 1;
        [Tooltip("Growth (até o v7): as lascas multiplicam por isto a cada andar. FloorScaled (GDD v8, D-238): lascas = vida " +
                 "do andar × lascas base × max(1, andar − 1), e este crescimento não vale.")]
        [SerializeField] RewardFormula rewardFormula = RewardFormula.Growth;
        [Tooltip("As lascas do cristal multiplicam por isto a cada andar (só na fórmula Growth).")]
        [SerializeField] double caveRewardGrowth = 1;
        [Tooltip("Cristais por andar no Próximo Andar: o andar n pede n × isto, menos a Memória (GDD v8: 10, D-239).")]
        [FormerlySerializedAs("letradoBreaks")]
        [SerializeField] int floorBreaks = 100;
        [Tooltip("Andares seguidos no mesmo bioma: 1 = um bioma por andar (v5); 10 = um a cada 10 (v7 e v8, D-129).")]
        [SerializeField] int levelsPerBiome = 1;
        [Tooltip("Offline: até quantas horas fora contam para o estagiário; o resto se perde (GDD v8: 4).")]
        [SerializeField] double offlineMaxHours = 6;
        [Tooltip("Offline depois do andar abaixo (GDD v8: 6 h a partir do andar 20). 0 = sem esse marco.")]
        [SerializeField] double offlineDeepHours;
        [Tooltip("O andar que, alcançado uma vez, sobe o offline para as horas acima (GDD v8: 20, D-253). 0 = nunca.")]
        [SerializeField] int offlineDeepFloor;

        [Header("Marcos de andar (M9c E3, D-253: valem para sempre a partir do recorde)")]
        [Tooltip("O andar que libera o avanço automático (GDD v8: 5). 0 = sem avanço automático.")]
        [SerializeField] int autoAdvanceFloor;
        [Tooltip("O andar que libera contratar o estagiário na LOJA (GDD v8: 5). 0 = desde o começo.")]
        [SerializeField] int internFloor;
        [Tooltip("O andar depois do qual o cristal raro nasce (GDD v8: 10). 0 = desde o começo.")]
        [SerializeField] int rareFloor;
        [Tooltip("GDD v8.4 (M9l, D-354): o estagiário só trabalha com o jogo fechado; aberto, não aparece nem bate, e as melhorias dele só valem no offline.")]
        [SerializeField] bool internOfflineOnly;
        [Tooltip("M9m E7 (D-385): a parede da descida, com a vida em cristais base do andar que se deixa (GDD v8.4: 2). 0 = sem parede.")]
        [SerializeField, Min(0f)] double floorWallLifeFactor;
        [Tooltip("M9p (GDD v8.4 §3.1, D-349): os cristais tier 2 e 3 (vida em cristais base, peso na barra e a chance por faixa de andar). Vazio = todo cristal é o base.")]
        [SerializeField] CrystalTierValues[] crystalTiers = new CrystalTierValues[0];

        [Header("Anão")]
        [Tooltip("Dano base por golpe, sem melhorias.")]
        [SerializeField] double damage = 1;
        [Tooltip("Segundos entre golpes, sem melhorias.")]
        [SerializeField] double hitInterval = 1;
        [Tooltip("Corrida, em unidades da trilha por segundo.")]
        [SerializeField] double walkSpeed = 4;
        [Tooltip("Distância do cristal em que o anão para e começa a bater.")]
        [SerializeField] double miningRange = 1;
        [Tooltip("Multiply: dano = base × Picareta.efeito^nível (até o GDD v5). LevelScaled (GDD v7 e v8, D-201): dano = base + " +
                 "Picareta.efeito × compras + taxa^compras.")]
        [SerializeField] PickaxeFormula pickaxeFormula = PickaxeFormula.Multiply;
        [Tooltip("A taxa da Picareta (configurável): o dano ganha taxa^compras (LevelScaled). GDD v7 e v8: 1,2.")]
        [SerializeField] double pickaxeCaveGrowth = 1.2;

        [Header("Melhorias (custo da próxima compra = inicial × crescimento^nível, ou inicial + passo × nível na fórmula " +
                "Linear; nível = compras feitas)")]
        [Tooltip("Efeito: o dano multiplica por este valor a cada nível (Multiply) ou soma no Dano Base (LevelScaled).")]
        [SerializeField] UpgradeLineValues pickaxe = new UpgradeLineValues(10, 4, 19, 2);
        [Tooltip("Efeito: segundos a menos no intervalo a cada nível.")]
        [SerializeField] UpgradeLineValues speed = new UpgradeLineValues(15, 3, 10, 0.05);
        [Tooltip("Efeito: fração a mais de lascas por cristal a cada nível (0,01 = 1%).")]
        [SerializeField] UpgradeLineValues mining = new UpgradeLineValues(10, 1.2, 100, 0.01);
        [Tooltip("Efeito: multiplicador do dano depois da compra (compra única).")]
        [SerializeField] UpgradeLineValues doublePickaxe = new UpgradeLineValues(500, 1, 1, 2);
        [Tooltip("Efeito: fração a mais de corrida a cada nível (0,1 = 10%). Limite 0 desliga a linha.")]
        [SerializeField] UpgradeLineValues boots = new UpgradeLineValues(10, 2, 10, 0.1);
        [Tooltip("Chance de Crítico (GDD v7, D-136). Efeito: chance a mais por nível, no golpe. Limite 0 desliga.")]
        [SerializeField] UpgradeLineValues critical = new UpgradeLineValues(50, 2, 0, 0.05);
        [Tooltip("Intervalo mínimo entre golpes, em segundos (o do anão e o do estagiário, D-165).")]
        [SerializeField] double minHitInterval = 0.5;

        [Header("Estagiário (M7, GDD v7 §4.1, §5.4; limite 0 desliga: sem estagiário, D-172)")]
        [Tooltip("Contratar o estagiário: compra única (GDD v7: 500). Sem compras dele, bate o efeito da Picareta dele no intervalo base (D-205).")]
        [SerializeField] UpgradeLineValues intern = new UpgradeLineValues(500, 1, 0, 1);
        [Tooltip("Picareta do estagiário. Efeito: o dano dele no nível 1, já contratado e sem compra (GDD v7: 5, D-205); cada compra multiplica pelo crescimento do dano.")]
        [SerializeField] UpgradeLineValues internPickaxe = new UpgradeLineValues(50, 4, 0, 5);
        [Tooltip("O \"2\" de 5 × 2^(nível−1): quanto o dano da Picareta do estagiário multiplica a cada compra.")]
        [SerializeField] double internPickaxeDamageGrowth = 2;
        [Tooltip("Velocidade do estagiário. Efeito: segundos a menos no intervalo dele por nível, a partir do intervalo base (GDD v7: 0,1).")]
        [SerializeField] UpgradeLineValues internSpeed = new UpgradeLineValues(50, 5, 0, 0.1);
        [Tooltip("Mineração do estagiário. Efeito: fração a mais das lascas offline por nível (GDD v7: 1 = +100%; só no offline, D-166).")]
        [SerializeField] UpgradeLineValues internMining = new UpgradeLineValues(50, 1.2, 0, 1);
        [Tooltip("Crítico do estagiário (GDD v8.4, M9l, D-368). Efeito: chance a mais por nível (0,01 = 1%); no offline entra como média, dano × (1 + chance × (Crit Multiplier − 1)). Máximo 0 = sem a linha.")]
        [SerializeField] UpgradeLineValues internCritical = new UpgradeLineValues(20, 2.5, 0, 0.01);

        [Header("Golpe (o toque e o combo saíram no M9g, D-311)")]
        [Tooltip("Chance base de crítico do golpe automático (0–1). GDD v7: 0 (D-136).")]
        [SerializeField] double critChance = 0.05;
        [Tooltip("Quanto o dano multiplica no crítico.")]
        [SerializeField] double critMultiplier = 2;
        [Tooltip("Quando sai o primeiro golpe num cristal (D-124). Wait: um intervalo depois da chegada (o jogo até 2026-11-01); " +
                 "Charge: o relógio do golpe enche também correndo; Immediate: golpe no instante da chegada.")]
        [SerializeField] ArrivalStrike arrivalStrike = ArrivalStrike.Immediate; // escolha do Bruno no teste (D-124)
        [Tooltip("A volta da picareta depois do golpe, em segundos (D-126): se a bomba quebra o cristal antes disso, o anão " +
                 "termina o golpe parado e só então corre. Nunca passa do intervalo. 0,72 = os 9 quadros de 80 ms da folha (D-75); 0 desliga.")]
        [SerializeField] double swingRecovery = 0.72;

        [Header("Cristal raro (M9b E4; D-97, D-184…D-186, D-190)")]
        [Tooltip("Chance de cada cristal que nasce ser raro (0–1). GDD v7: 0,15 (D-184).")]
        [SerializeField] double rareChance;
        [Tooltip("O ritmo lento do DBG → Cálculos (0–1), sem raro novo com janela aberta ou carta ativa. D-185: 0,02.")]
        [SerializeField] double rareSlowChance;
        [Tooltip("Segundos para escolher a carta; depois o jogo sorteia (D-186: 30). Só correm com o app aberto (D-222).")]
        [SerializeField] double rareChooseSeconds = 30;
        [Tooltip("As cartas da janela (D-190). Vazio = sem cristal raro (os balanços até o v5). GDD v7: Damage ×2, Speed ÷2, " +
                 "Shards ×2 e Critical +0,25, 60 s cada. GDD v8 (D-243): Damage ×2, Shards ×2, Critical +0,10 e CritDamage ×2, 30 s.")]
        [SerializeField] RareCardValues[] rareCards = new RareCardValues[0];
        [Tooltip("Segundos de run entre um raro e o próximo (GDD v8: 60, D-283); no zero, o próximo cristal que nasce é raro. " +
                 "0 = pela chance acima (o v7).")]
        [SerializeField] double rareInterval;
        [Tooltip("As cartas no tier 2 (GDD v8, D-243): Damage ×4, Shards ×4, Critical +0,20 e CritDamage ×4, 30 s. GDD v8.4 " +
                 "(D-357): Damage ×4, Shards ×4, CritDamage ×4, BombCharge 2 e FloorCount 2 (esta só no tier 2). Vazio = sem tier 2.")]
        [SerializeField] RareCardValues[] rareTier2Cards = new RareCardValues[0];

        [Header("Boost do AD (M9b E5; GDD v7 §7.2, D-187, D-188)")]
        [Tooltip("O intervalo do golpe do anão ÷ este valor, depois do piso (D-180). GDD v7: 2,5. 0 = sem AD.")]
        [SerializeField] double adSpeedDivisor;
        [Tooltip("Quanto o boost dura, em segundos de jogo. GDD v7: 30. O botão só volta quando ele acaba (D-188).")]
        [SerializeField] double adBoostSeconds;

        [Header("Anúncios do Boost (M9e E2; GDD v8.2 §3.5, D-244, D-250, D-251, D-254)")]
        [Tooltip("Curto, médio e grande. GDD v8: ×2 / +10% / 20 min / +1 h; ×3 / +15% / 40 min / +2 h; ×4 / +20% / 80 min / " +
                 "+4 h. Vazio = sem o menu do Boost (o v7).")]
        [SerializeField] AdOfferValues[] adOffers = new AdOfferValues[0];
        [Tooltip("Minutos do 4º anúncio, as cartas do raro no tier 2 (D-250: 60). 0 = sem ele.")]
        [SerializeField] double adRareTier2Minutes;
        [Tooltip("O teto do offline com as horas extras dos anúncios (D-244: 8 h). Vale também para os temas do v8.4.")]
        [SerializeField] double adOfflineCapHours;

        [Header("Anúncios em temas (M9o; GDD v8.4 §3.5, D-358, D-401)")]
        [Tooltip("Os 3 passos (Curto, Médio, Longo) de cada tema. GDD v8.4: Greed lascas ×2 / ×2 / ×4; Fury dano e dano do " +
                 "crítico ×2 / ×2 / ×4; Rest +1 / +2 / +4 h de offline; 20 / 40 / 80 min. Vazio = os anúncios do v8.2 acima.")]
        [SerializeField] AdThemeValues[] adThemes = new AdThemeValues[0];

        [Header("Bomba (M9g; GDD v8 §2.1, D-240, D-307, D-308, D-313)")]
        [Tooltip("A fração da vida máxima que cada bomba tira, na ordem da compra. GDD v8: Pequena 0,1, Pequena Vermelha 0,2, " +
                 "Normal 0,3, Normal Vermelha 0,4, Dinamite 0,5, Pacote 0,6, Caixa 0,7, Barril 1. GDD v8.4 (D-352): 1,1 … 1,7 e " +
                 "1,9 (até 2). Vazio = sem bomba (até o v7).")]
        [SerializeField] double[] bombFractions = new double[0];
        [Tooltip("Quanto a força da bomba perde por andar (GDD v8.4, D-352: 0,01; a Pequena no andar 11 tira 99%). 0 = a mesma em todo andar (v8.2).")]
        [SerializeField] double bombFloorDecay;
        [Tooltip("O piso da força depois da perda por andar (M9n: 0,01, só de guarda; com 100 andares a menor é a Pequena no 100, 10%).")]
        [SerializeField] double bombMinFraction;
        [Tooltip("Segundos de jogo para a bomba encher (GDD v8: 5). Para no descanso e na transição; a run começa cheia (D-313).")]
        [SerializeField] double bombChargeSeconds = 5;
        [Tooltip("Segundos da bomba no ar; o dano entra na chegada (D-308: 0,4).")]
        [SerializeField] double bombFlightSeconds = 0.4;
        [Tooltip("Até onde, à frente do anão, a bomba atinge os cristais, em un (D-307: os da tela; 2 un = 1 m). D-324: 7 un = " +
                 "3,5 m, o que a câmera de 60° mostra (3,0 m numa tela 9:16, 3,56 m a 9:20).")]
        [SerializeField] double bombReach = 7;

        [Header("Dia e melhorias permanentes (Marco 8b; custo em lascas vermelhas, D-158)")]
        [Tooltip("Nível a partir do qual o Descansar aparece e as lascas vermelhas começam (D-138, D-152). GDD v7: 10. 0 desliga.")]
        [SerializeField] int restLevel;
        [Tooltip("Os níveis múltiplos disto dão o marco de lascas vermelhas (GDD v7: 10).")]
        [SerializeField] int redShardMilestoneStep = 10;
        [Tooltip("Lascas vermelhas do marco (GDD v7: 5, nos níveis 10, 20, 30 e 40).")]
        [SerializeField] double redShardMilestone = 5;
        [Tooltip("A partir deste nível o marco vale o grande (GDD v7: 50).")]
        [SerializeField] int redShardBigMilestoneFrom = 50;
        [Tooltip("Lascas vermelhas do marco grande (GDD v7: 10, nos níveis 50 a 100).")]
        [SerializeField] double redShardBigMilestone = 10;
        [Tooltip("Lascas vermelhas dos outros níveis a partir do primeiro (GDD v7: 1).")]
        [SerializeField] double redShardPerLevel = 1;
        [Tooltip("Memória. Efeito: cristais a menos no requisito do andar por nível (GDD v8: 5, até o nível 100).")]
        [SerializeField] UpgradeLineValues memory = new UpgradeLineValues(10, 2, 0, 10, CostFormula.OffsetExponential);
        [Tooltip("Sangue da Montanha. Efeito: fração a mais de dano por nível, no dano final (GDD v7: 0,1).")]
        [SerializeField] UpgradeLineValues mountainBlood = new UpgradeLineValues(10, 2, 0, 0.1, CostFormula.OffsetExponential);
        [Tooltip("Coração Ardente. Efeito: fração a mais de lascas por nível (GDD v7: 0,5; 20 níveis = o teto de +1000%).")]
        [SerializeField] UpgradeLineValues burningHeart = new UpgradeLineValues(10, 2, 0, 0.5, CostFormula.OffsetExponential);
        [Tooltip("Dedos Nervosos. Efeito: chance de crítico a mais por nível, no golpe (GDD v7: 0,05).")]
        [SerializeField] UpgradeLineValues nervousFingers = new UpgradeLineValues(10, 2, 0, 0.05, CostFormula.OffsetExponential);
        [Tooltip("Alma dos Anões. Efeito: níveis de Picareta com que a run começa, por nível (GDD v7: 1).")]
        [SerializeField] UpgradeLineValues dwarfSoul = new UpgradeLineValues(10, 2, 0, 1, CostFormula.OffsetExponential);
        [Tooltip("Treinar Estagiário (M7). Efeito: fração a mais de dano do estagiário por nível (GDD v7: 0,1).")]
        [SerializeField] UpgradeLineValues internTraining = new UpgradeLineValues(10, 2, 0, 0.1, CostFormula.OffsetExponential);
        [Tooltip("Promoção do Estagiário (M7): compra única; a run já começa com ele. Só com o Treinar no limite (GDD v7: 50).")]
        [SerializeField] UpgradeLineValues internPromotion = new UpgradeLineValues(50, 1, 0, 1);
        [Tooltip("O nível do Treinar que a Promoção pede (GDD v8.2: 5). 0 = o Treinar no limite (GDD v7, D-169).")]
        [SerializeField] int internPromotionTrainingLevel;
        [Tooltip("Marco (GDD v8.4: 15): com o recorde neste andar, todo dia novo começa com o estagiário (no lugar da Promoção, D-367). 0 = sem o marco.")]
        [SerializeField] int internStartFloor;
        [Tooltip("Marco (GDD v8.4: 45): com o recorde neste andar, as lascas vermelhas do descanso dobram (D-370). 0 = sem o marco.")]
        [SerializeField] int redShardsDoubleFloor;
        [Tooltip("Marco (GDD v8.4: 60): com o recorde neste andar, todo andar pede menos cristais (o desconto abaixo). 0 = sem o marco.")]
        [SerializeField] int floorDiscountFloor;
        [Tooltip("Os cristais a menos no requisito de todo andar depois do marco acima (GDD v8.4: 100; soma com a Memória).")]
        [SerializeField] double floorDiscount;
        [Tooltip("Marco (GDD v8.4: 5): com o recorde neste andar, a bomba aparece, com a Pequena (M9n, D-351). 0 = desde o começo (v8.2).")]
        [SerializeField] int bombFloor;
        [Tooltip("Marco (GDD v8.4: 50): com o recorde neste andar, abre a compra das bombas do tier 2 (D-351). 0 = sem tranca.")]
        [SerializeField] int bombTier2Floor;
        [Tooltip("A primeira bomba do tier 2 (GDD v8.4: 4, a Dinamite): pede o andar acima e acerta todos os cristais no alcance; " +
                 "as de antes acertam 1 cristal (D-350, D-395). 0 = todas em área (v8.2).")]
        [SerializeField] int bombTier2Level;
        [Tooltip("Marco (GDD v8.4: 25): com o recorde neste andar, a bomba sai sozinha quando enche (M9q, D-353, D-424). 0 = sem o marco.")]
        [SerializeField] int autoBombFloor;
        [Tooltip("Marco (GDD v8.4: 30): com o recorde neste andar, o jogo compra as melhorias do anão (M9q, D-359). 0 = sem o marco.")]
        [SerializeField] int autoBuyFloor;
        [Tooltip("Marco (GDD v8.4: 40): com o recorde neste andar, o jogo compra as melhorias do estagiário (M9q, D-359). 0 = sem o marco.")]
        [SerializeField] int internAutoBuyFloor;
        [Tooltip("O começo do dia pula de uma vez os andares que pedem 0 cristais (GDD v8.4, M9q, D-362). Desligado: descem um a um.")]
        [SerializeField] bool skipFreeFloorsAtStart;
        [Tooltip("Dedo Fogoso (M9d). Efeito: soma no dano do crítico por nível (GDD v8.2: 0,5, até o nível 10). 0 níveis desliga.")]
        [SerializeField] UpgradeLineValues fieryFinger = new UpgradeLineValues(10, 2, 0, 0.5, CostFormula.OffsetExponential);
        [Tooltip("Atalho (M9d). Efeito: metros a menos entre cristais por nível (D-252: 0,5, até o nível 5; 1 m = 2 unidades). 0 níveis desliga.")]
        [SerializeField] UpgradeLineValues shortcut = new UpgradeLineValues(50, 2, 0, 0.5, CostFormula.OffsetExponential);
        [Tooltip("Raro Dourado (M9e, D-286): compra única; as cartas do raro no tier 2. GDD v8: 500, a partir do andar do raro. " +
                 "0 níveis desliga.")]
        [SerializeField] UpgradeLineValues goldenRare = new UpgradeLineValues(500, 1, 0, 1);
        [Tooltip("Bomba (M9g, D-255, D-314): cada compra passa para a próxima bomba, a 10 + 2^(n−1) lascas vermelhas (11, 12, " +
                 "14, 18, 26, 42, 74). GDD v8: 7 níveis. 0 níveis desliga (fica a Pequena).")]
        [SerializeField] UpgradeLineValues bomb = new UpgradeLineValues(10, 2, 0, 1, CostFormula.OffsetExponential);
        [Tooltip("Tempo Curto (GDD v8.4). Efeito: segundos a menos no intervalo do golpe por nível (0,1, até o 10; custo 10 + 2^n). 0 níveis desliga.")]
        [SerializeField] UpgradeLineValues shortTime = new UpgradeLineValues(10, 2, 0, 0.1, CostFormula.OffsetExponential);
        [Tooltip("Bombardeador (GDD v8.4). Efeito: segundos a menos na carga da bomba por nível (0,5, até o 4; custo 15 + 5n). 0 níveis desliga.")]
        [SerializeField] UpgradeLineValues bomber = new UpgradeLineValues(15, 5, 0, 0.5, CostFormula.Linear);
        [Tooltip("Olho Treinado (GDD v8.4). Efeito: fração a mais de lascas vermelhas por nível (1 = +100%, até o 10; custo 10 + 5n). 0 níveis desliga.")]
        [SerializeField] UpgradeLineValues trainedEye = new UpgradeLineValues(10, 5, 0, 1, CostFormula.Linear);

        /// <summary>A fórmula da Picareta deste balanço: a taxa e o incremento do DBG → Cálculos não valem no Multiply (v5).</summary>
        public PickaxeFormula PickaxeFormula => pickaxeFormula;

        /// <summary>A Picareta deste balanço tem taxa e incremento (a do GDD v7 e v8, pela compra).</summary>
        public bool PickaxeTunable => pickaxeFormula != PickaxeFormula.Multiply;

        /// <summary>A taxa da Picareta deste balanço (GDD v7: 1,2).</summary>
        public double PickaxeCaveGrowth => pickaxeCaveGrowth;

        /// <summary>O incremento da Picareta deste balanço: Dano Base a mais por compra (GDD v7: 0, D-202; era 1 na D-133).</summary>
        public double PickaxeStep => pickaxe.Effect;

        /// <param name="pickaxeCaveGrowth">A taxa trocada no DBG → Cálculos (E3b-3); <c>null</c> = a do asset.</param>
        /// <param name="crystalSpacing">A distância entre cristais trocada no DBG → Cálculos (M9d, D-277); <c>null</c> = a do asset.</param>
        public MiningRules ToRules(double? pickaxeCaveGrowth = null, double? crystalSpacing = null) => new MiningRules(
            initialCrystals, firstCrystalDistance, maxCrystals, spawnInterval,
            crystalSpacing ?? minCrystalSpacing, spawnDistance,
            crystalHealth, crystalReward,
            damage, hitInterval,
            walkSpeed, miningRange,
            minCrystals,
            caveCount, caveHealthGrowth, caveRewardGrowth, floorBreaks,
            arrivalStrike, swingRecovery,
            pickaxeFormula,
            PickaxeTunable ? pickaxeCaveGrowth ?? this.pickaxeCaveGrowth : this.pickaxeCaveGrowth,
            levelsPerBiome, offlineMaxHours * 3600, rewardFormula, offlineDeepHours * 3600, offlineDeepFloor,
            autoAdvanceFloor, internFloor, rareFloor, internOfflineOnly, floorWallLifeFactor, Tiers());

        /// <summary>Os tiers dos cristais (M9p); um tier inválido no Inspector é ignorado com aviso.</summary>
        CrystalTiers Tiers()
        {
            if (crystalTiers == null || crystalTiers.Length == 0) return CrystalTiers.None();
            var rules = new List<CrystalTierRule>();
            foreach (var values in crystalTiers)
            {
                if (values == null) continue;
                if (!values.IsValid || rules.Exists(r => r.Tier == values.Tier))
                {
                    Debug.LogWarning($"[Valores] O tier {values.Tier} dos cristais em {name} é inválido ou repetido: ignorado.", this);
                    continue;
                }
                rules.Add(values.ToRule());
            }
            return rules.Count == 0 ? CrystalTiers.None() : new CrystalTiers(rules);
        }

        /// <summary>O descanso, as lascas vermelhas e as permanentes deste balanço (Marco 8b). Sem descanso no asset, nada disso.</summary>
        public PermanentRules ToPermanents()
        {
            if (restLevel <= 0) return PermanentRules.None;
            var table = new RedShardTable(restLevel, redShardMilestoneStep, redShardMilestone, redShardBigMilestoneFrom,
                                          redShardBigMilestone, redShardPerLevel);
            // Na ordem do PermanentId.
            var milestones = new FloorMilestones(internStartFloor, redShardsDoubleFloor, floorDiscountFloor, floorDiscount,
                                                 bombFloor, bombTier2Floor, bombTier2Level,
                                                 autoBombFloor, autoBuyFloor, internAutoBuyFloor, skipFreeFloorsAtStart);
            return new PermanentRules(restLevel, table, internPromotionTrainingLevel, rareFloor, milestones,
                                      memory.ToDefinition(), mountainBlood.ToDefinition(),
                                      burningHeart.ToDefinition(), nervousFingers.ToDefinition(), dwarfSoul.ToDefinition(),
                                      internTraining.ToDefinition(), internPromotion.ToDefinition(), fieryFinger.ToDefinition(),
                                      shortcut.ToDefinition(), goldenRare.ToDefinition(), bomb.ToDefinition(),
                                      shortTime.ToDefinition(), bomber.ToDefinition(), trainedEye.ToDefinition());
        }

        /// <summary>A chance do raro no padrão e no ritmo lento (para o rótulo do DBG → Cálculos).</summary>
        public double RareChance => rareChance;
        public double RareSlowChance => rareSlowChance;

        /// <summary>O contador do raro (GDD v8: 60 s, D-283); 0 = pela chance (o v7). O DBG → Cálculos esconde o ritmo com ele.</summary>
        public double RareInterval => rareInterval;

        public StrikeRules ToStrike() =>
            new StrikeRules(critChance, critMultiplier, Rare(), Ad(), Ads(), Bombs(), Themes());

        /// <summary>Os temas do asset (M9o); um tema sem os 3 passos válidos fica de fora, com aviso.</summary>
        AdThemes Themes()
        {
            if (adThemes == null || adThemes.Length == 0) return AdThemes.None();
            var steps = new List<AdThemeStep>();
            foreach (var values in adThemes)
            {
                if (values == null) continue;
                if (!values.IsValid || steps.Exists(s => s.Theme == values.Theme && s.Step == values.Step))
                {
                    Debug.LogWarning($"[Valores] Passo {values.Step} do tema {values.Theme} inválido ou repetido em {name}: ignorado.", this);
                    continue;
                }
                steps.Add(values.ToStep());
            }
            foreach (AdTheme theme in Enum.GetValues(typeof(AdTheme)))
                if (steps.Exists(s => s.Theme == theme) && steps.FindAll(s => s.Theme == theme).Count != AdThemes.StepCount)
                {
                    Debug.LogWarning($"[Valores] O tema {theme} não tem os {AdThemes.StepCount} passos em {name}: ignorado.", this);
                    steps.RemoveAll(s => s.Theme == theme);
                }
            double cap = double.IsNaN(adOfflineCapHours) || adOfflineCapHours < 0 ? 0 : adOfflineCapHours * 3600;
            return steps.Count == 0 ? AdThemes.None() : new AdThemes(steps, cap);
        }

        /// <summary>A Bomba do asset; números inválidos desligam a bomba, com aviso.</summary>
        BombRules Bombs()
        {
            if (bombFractions == null || bombFractions.Length == 0) return BombRules.None();
            foreach (var f in bombFractions)
                if (double.IsNaN(f) || f <= 0 || f > BombRules.MaxFraction)
                {
                    Debug.LogWarning($"[Valores] Bomba com fração {f} fora de 0–2 em {name}: sem bomba.", this);
                    return BombRules.None();
                }
            if (double.IsNaN(bombChargeSeconds) || bombChargeSeconds <= 0 || double.IsNaN(bombFlightSeconds) || bombFlightSeconds < 0
                || double.IsNaN(bombReach) || bombReach < 0 || double.IsNaN(bombFloorDecay) || bombFloorDecay < 0
                || bombFloorDecay >= 1 || double.IsNaN(bombMinFraction) || bombMinFraction < 0
                || bombMinFraction > BombRules.MaxFraction)
            {
                Debug.LogWarning($"[Valores] Carga, voo, alcance ou perda por andar da bomba inválidos em {name}: sem bomba.", this);
                return BombRules.None();
            }
            return new BombRules(bombFractions, bombChargeSeconds, bombFlightSeconds, bombReach, bombFloorDecay, bombMinFraction);
        }

        /// <summary>Os anúncios do Boost do asset; os mal preenchidos ou repetidos ficam de fora, com aviso.</summary>
        AdOffers Ads()
        {
            var offers = new List<AdOffer>();
            if (adOffers != null)
                foreach (var values in adOffers)
                {
                    if (values == null) continue;
                    if (!values.IsValid || offers.Exists(o => o.Kind == values.Kind))
                    {
                        Debug.LogWarning($"[Valores] Anúncio {values.Kind} inválido ou repetido em {name}: ignorado.", this);
                        continue;
                    }
                    offers.Add(values.ToOffer());
                }
            double tier2 = double.IsNaN(adRareTier2Minutes) || adRareTier2Minutes < 0 ? 0 : adRareTier2Minutes * 60;
            double cap = double.IsNaN(adOfflineCapHours) || adOfflineCapHours < 0 ? 0 : adOfflineCapHours * 3600;
            if (offers.Count == 0 && tier2 == 0) return AdOffers.None();
            return new AdOffers(offers, tier2, cap);
        }

        /// <summary>O boost do AD do asset; números inválidos desligam o AD.</summary>
        AdRules Ad()
        {
            if (adSpeedDivisor == 0 && adBoostSeconds == 0) return AdRules.None();
            if (double.IsNaN(adSpeedDivisor) || adSpeedDivisor <= 1 || double.IsNaN(adBoostSeconds) || adBoostSeconds <= 0)
            {
                Debug.LogWarning($"[Valores] Boost do AD inválido em {name} (÷{adSpeedDivisor}, {adBoostSeconds} s): sem AD.", this);
                return AdRules.None();
            }
            return new AdRules(adSpeedDivisor, adBoostSeconds);
        }

        /// <summary>O cristal raro do asset; cartas mal preenchidas ou repetidas ficam de fora, e números inválidos desligam o raro.</summary>
        RareRules Rare()
        {
            var cards = Cards(rareCards, null);
            if (cards.Count == 0) return RareRules.None();
            bool valid = rareChance >= 0 && rareChance <= 1 && rareSlowChance >= 0 && rareSlowChance <= 1 && rareChooseSeconds > 0
                         && rareInterval >= 0 && !double.IsInfinity(rareInterval);
            if (!valid)
            {
                Debug.LogWarning($"[Valores] Chance, contador ou tempo de escolha do raro inválidos em {name}: sem cristal raro.", this);
                return RareRules.None();
            }
            return new RareRules(rareChance, rareSlowChance, rareChooseSeconds, cards, rareInterval, Cards(rareTier2Cards, cards));
        }

        /// <summary>
        /// As cartas de uma lista do asset; mal preenchidas ou repetidas ficam de fora. No tier 2, desde o v8.4 (D-357), uma
        /// carta pode ser só dele (os "Cristais ×2"); o parâmetro <paramref name="tier1"/> fica para o aviso.
        /// </summary>
        List<RareCardRule> Cards(RareCardValues[] values, List<RareCardRule> tier1)
        {
            var cards = new List<RareCardRule>();
            if (values == null) return cards;
            foreach (var item in values)
            {
                if (item == null) continue;
                if (!item.IsValid || cards.Exists(c => c.Card == item.Card))
                {
                    Debug.LogWarning($"[Valores] Carta do raro {item.Card} inválida ou repetida{(tier1 != null ? " no tier 2" : "")} em {name}: ignorada.", this);
                    continue;
                }
                cards.Add(item.ToRule());
            }
            return cards;
        }

        /// <param name="pickaxeStep">
        /// O incremento trocado no DBG → Cálculos (E3b-3); <c>null</c> = o do asset. Não vale no Multiply (v5). Na fórmula
        /// Linear (a "2 × Dano Base" da D-133), o passo do custo cresce na mesma proporção do incremento; na DamageScaled
        /// (D-202), o custo é o multiplicador × o dano da Picareta, então já acompanha o incremento.
        /// </param>
        /// <param name="pickaxeCaveGrowth">
        /// A taxa trocada no DBG → Cálculos; <c>null</c> = a do asset. Só entra no custo da DamageScaled (D-202).
        /// </param>
        public EconomyRules ToEconomy(double? pickaxeStep = null, double? pickaxeCaveGrowth = null) => new EconomyRules(
            PickaxeLine(pickaxeStep, pickaxeCaveGrowth), speed.ToDefinition(), mining.ToDefinition(),
            doublePickaxe.ToDefinition(), boots.ToDefinition(), minHitInterval, null, // o Letrado saiu no v8 (D-256)
            critical.ToDefinition(), intern.ToDefinition(), internPickaxe.ToDefinition(), internSpeed.ToDefinition(),
            internMining.ToDefinition(), internPickaxeDamageGrowth, internCritical.ToDefinition());

        UpgradeDefinition PickaxeLine(double? step, double? growth)
        {
            var line = pickaxe.ToDefinition();
            if (line.CostFormula == CostFormula.DamageScaled)
            {
                // O custo é o multiplicador × o dano da Picareta pela compra (D-202): o Dano Base, o incremento e a taxa
                // são os do dano, nunca uma cópia no asset. O crescimento salvo na linha não vale.
                bool tuned = PickaxeTunable;
                return new UpgradeDefinition(line.BaseCost,
                    tuned ? growth ?? pickaxeCaveGrowth : pickaxeCaveGrowth, line.MaxLevel,
                    tuned ? step ?? line.Effect : line.Effect, CostFormula.DamageScaled, damage);
            }
            if (!step.HasValue || !PickaxeTunable || step.Value == line.Effect) return line;

            double costGrowth = line.CostFormula == CostFormula.Linear && line.Effect != 0
                ? line.CostGrowth * step.Value / line.Effect
                : line.CostGrowth;
            return new UpgradeDefinition(line.BaseCost, costGrowth, line.MaxLevel, step.Value, line.CostFormula);
        }
    }

    /// <summary>Um anúncio do Boost no Inspector (vira um <see cref="AdOffer"/> do Núcleo).</summary>
    [Serializable]
    public sealed class AdOfferValues
    {
        [Tooltip("Short, Medium ou Big.")]
        [SerializeField] AdKind kind = AdKind.Short;
        [Tooltip("Dano, lascas e dano do crítico ×isto (GDD v8: 2, 3, 4).")]
        [SerializeField] double multiplier;
        [Tooltip("Pontos a mais na chance de crítico (GDD v8: 0,10, 0,15, 0,20).")]
        [SerializeField] double critChance;
        [Tooltip("Quanto dura, em minutos de jogo (GDD v8: 20, 40, 80).")]
        [SerializeField] double minutes;
        [Tooltip("Horas que soma ao teto do offline se ativo ao fechar o app (GDD v8: 1, 2, 4; D-254).")]
        [SerializeField] double offlineHours;

        /// <summary>Para o serializador do Unity.</summary>
        public AdOfferValues() { }

        public AdOfferValues(AdKind kind, double multiplier, double critChance, double minutes, double offlineHours)
        {
            this.kind = kind;
            this.multiplier = multiplier;
            this.critChance = critChance;
            this.minutes = minutes;
            this.offlineHours = offlineHours;
        }

        public AdKind Kind => kind;
        public bool IsValid => kind >= AdKind.Short && kind <= AdKind.Big && multiplier >= 1 && critChance >= 0 && minutes > 0
                               && offlineHours >= 0;
        public AdOffer ToOffer() => new AdOffer(kind, multiplier, critChance, minutes * 60, offlineHours * 3600);
    }

    /// <summary>Um tier de cristal no Inspector (M9p; vira um <see cref="CrystalTierRule"/> do Núcleo).</summary>
    [Serializable]
    public sealed class CrystalTierValues
    {
        [Tooltip("2 ou 3 (o 1 é o cristal base).")]
        [SerializeField] int tier = 2;
        [Tooltip("A vida em cristais base do andar (GDD v8.4: tier 2 = 2, tier 3 = 4). As lascas acompanham a vida.")]
        [SerializeField] double healthFactor = 2;
        [Tooltip("Quanto a quebra conta na barra do andar (GDD v8.4: tier 2 = 4, tier 3 = 10).")]
        [SerializeField] long barWeight = 4;
        [Tooltip("As faixas: a partir do andar, a chance (0 a 1). Vale a última faixa que começa até o andar.")]
        [SerializeField] CrystalTierBandValues[] bands = new CrystalTierBandValues[0];

        /// <summary>Para o serializador do Unity.</summary>
        public CrystalTierValues() { }

        public int Tier => tier;
        public bool IsValid
        {
            get
            {
                if (tier < 2 || healthFactor < 1 || double.IsNaN(healthFactor) || barWeight < 1 || bands == null) return false;
                foreach (var band in bands)
                    if (band == null || !band.IsValid) return false;
                return true;
            }
        }

        public CrystalTierRule ToRule()
        {
            var list = new List<CrystalTierBand>();
            foreach (var band in bands) list.Add(band.ToBand());
            return new CrystalTierRule(tier, healthFactor, barWeight, list);
        }
    }

    /// <summary>Uma faixa de andares de um tier no Inspector (M9p).</summary>
    [Serializable]
    public sealed class CrystalTierBandValues
    {
        [Tooltip("O primeiro andar da faixa.")]
        [SerializeField] int fromFloor = 1;
        [Tooltip("A chance de cada cristal que nasce, de 0 a 1 (1 = substitui o de baixo).")]
        [SerializeField] double chance;

        /// <summary>Para o serializador do Unity.</summary>
        public CrystalTierBandValues() { }

        public bool IsValid => fromFloor >= 1 && !double.IsNaN(chance) && chance >= 0 && chance <= 1;
        public CrystalTierBand ToBand() => new CrystalTierBand(fromFloor, chance);
    }

    /// <summary>Um passo de um tema dos anúncios do v8.4 no Inspector (vira um <see cref="AdThemeStep"/> do Núcleo).</summary>
    [Serializable]
    public sealed class AdThemeValues
    {
        [Tooltip("Greed (Ganância), Fury (Fúria) ou Rest (Descanso).")]
        [SerializeField] AdTheme theme = AdTheme.Greed;
        [Tooltip("1 = Curto, 2 = Médio, 3 = Longo.")]
        [SerializeField] int step = 1;
        [Tooltip("Greed: lascas ×isto; Fury: dano e dano do crítico ×isto (GDD v8.4: 2, 2, 4). Rest: 1.")]
        [SerializeField] double multiplier = 1;
        [Tooltip("Quanto dura, em minutos de jogo (GDD v8.4: 20, 40, 80).")]
        [SerializeField] double minutes;
        [Tooltip("Rest: horas a mais no teto do offline (GDD v8.4: 1, 2, 4). Os outros: 0.")]
        [SerializeField] double offlineHours;

        /// <summary>Para o serializador do Unity.</summary>
        public AdThemeValues() { }

        public AdThemeValues(AdTheme theme, int step, double multiplier, double minutes, double offlineHours)
        {
            this.theme = theme;
            this.step = step;
            this.multiplier = multiplier;
            this.minutes = minutes;
            this.offlineHours = offlineHours;
        }

        public AdTheme Theme => theme;
        public int Step => step;
        public bool IsValid => Enum.IsDefined(typeof(AdTheme), theme) && step >= 1 && step <= AdThemes.StepCount && multiplier >= 1
                               && minutes > 0 && offlineHours >= 0;
        public AdThemeStep ToStep() => new AdThemeStep(theme, step, multiplier, minutes * 60, offlineHours * 3600);
    }

    /// <summary>Uma carta do cristal raro no Inspector (vira uma <see cref="RareCardRule"/> do Núcleo).</summary>
    [Serializable]
    public sealed class RareCardValues
    {
        [Tooltip("Damage: dano ×valor. Speed: intervalo ÷valor. Shards: lascas ×valor. Critical: +valor na chance de crítico.")]
        [SerializeField] RareCard card;
        [Tooltip("O efeito: 2 = ×2 (ou ÷2 na Speed); 0,25 = +25 pontos no Critical.")]
        [SerializeField] double value;
        [Tooltip("Quanto dura, em segundos de jogo (D-97: 60).")]
        [SerializeField] double seconds;

        /// <summary>Para o serializador do Unity.</summary>
        public RareCardValues() { }

        public RareCardValues(RareCard card, double value, double seconds)
        {
            this.card = card;
            this.value = value;
            this.seconds = seconds;
        }

        public RareCard Card => card;
        public bool IsValid => Enum.IsDefined(typeof(RareCard), card) && value > 0 && !double.IsNaN(value) && seconds > 0;
        public RareCardRule ToRule() => new RareCardRule(card, value, seconds);
    }

    /// <summary>Uma linha de melhoria no Inspector (vira uma <see cref="UpgradeDefinition"/> do Núcleo).</summary>
    [Serializable]
    public sealed class UpgradeLineValues
    {
        [Tooltip("Exponential: inicial × crescimento^nível. Linear: inicial + passo × nível (o passo é o crescimento). " +
                 "OffsetExponential: inicial + crescimento^nível (as permanentes do GDD v7). DamageScaled (só a Picareta, D-202): " +
                 "inicial × o dano da Picareta (Dano Base + efeito × nível + taxa^nível); o crescimento salvo não vale.")]
        [SerializeField] CostFormula costFormula;
        [Tooltip("Custo da 1ª compra.")]
        [SerializeField] double baseCost;
        [Tooltip("Quanto o custo multiplica a cada compra (na Linear, quanto soma).")]
        [SerializeField] double costGrowth;
        [Tooltip("Número máximo de compras (0 desliga a linha).")]
        [SerializeField] int maxLevel;
        [SerializeField] double effect;

        /// <summary>Para o serializador do Unity.</summary>
        public UpgradeLineValues() { }

        public UpgradeLineValues(double baseCost, double costGrowth, int maxLevel, double effect,
                                 CostFormula costFormula = CostFormula.Exponential)
        {
            this.costFormula = costFormula;
            this.baseCost = baseCost;
            this.costGrowth = costGrowth;
            this.maxLevel = maxLevel;
            this.effect = effect;
        }

        public double Effect => effect;

        public UpgradeDefinition ToDefinition() => new UpgradeDefinition(baseCost, costGrowth, maxLevel, effect, costFormula);
    }
}
