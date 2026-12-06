using System;
using System.Collections;
using MinersIdle.Core;
using MinersIdle.Game;
using MinersIdle.Presentation;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Profiling;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace MinersIdle.Tests
{
    /// <summary>
    /// Marco 5, E5 (pendência do M2 pela D-32): o loop de mineração não aloca memória a cada golpe, bomba ou crítico, com
    /// a cena inteira escutando (feedback, som, HUD). O toque e o combo saíram no M9g (D-311): a bomba entra no lugar. Conta as alocações (marcador "GC.Alloc" do Profiler) das chamadas
    /// que cada quadro faz, depois de aquecer os pools com quadros de verdade passando.
    ///
    /// Alocações que ficam, de propósito, e por evento (não por quadro): o objeto <see cref="Crystal"/> de cada cristal
    /// que nasce e o texto de LASCAS a cada quebra (o formatador único devolve string). E uma só do Editor: o
    /// <c>SetText</c> do TextMeshPro copia o texto para o Inspector (<c>#if UNITY_EDITOR</c>); no aparelho é zero.
    /// </summary>
    public class AllocationTests
    {
        const string GameScenePath = "Assets/_Project/Scenes/Game.unity";

        /// <summary>Só no Editor: cada <c>TMP_Text.SetText</c> monta a cópia do texto para o Inspector.</summary>
        const int EditorAllocsPerSetText = 2;

        /// <summary>
        /// Teto por quebra ou nascimento de cristal: a quebra formata LASCAS (a string e o buffer do <c>ToString</c>); o
        /// nascimento cria o <see cref="Crystal"/>. Medido em 2026-10-21: 4 alocações para 1 quebra e 1 nascimento.
        /// </summary>
        const int MaxAllocsPerEvent = 2;

        MiningRunner _runner;
        TapInput _tapInput;

        static int Allocations(Action action)
        {
            var recorder = Recorder.Get("GC.Alloc");
            recorder.FilterToCurrentThread();
            recorder.enabled = false;
            recorder.enabled = true;
            action();
            recorder.enabled = false;
            int count = recorder.sampleBlockCount;
            recorder.CollectFromAllThreads();
            return count;
        }

        /// <summary>Abre a cena e aquece tudo com quadros passando: pools crescem e devolvem, textos e sons já tocaram.</summary>
        IEnumerator LoadAndWarmUp(MiningRulesAsset rules = null)
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(
                GameScenePath, new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            yield return null;

            _runner = UnityEngine.Object.FindAnyObjectByType<MiningRunner>();
            _tapInput = UnityEngine.Object.FindAnyObjectByType<TapInput>();
            if (rules != null) _runner.UseRules(rules);

            _runner.Simulation.DebugAutoBomb = true; // as bombas voam e explodem pela primeira vez
            _runner.TimeScale = 20f;
            _runner.ForceCritical = true;
            yield return new WaitForSecondsRealtime(2f);
            _runner.ForceCritical = false;
            yield return new WaitForSecondsRealtime(1.5f);
            _runner.Simulation.DebugAutoBomb = false;
            _runner.TimeScale = 1f;

            // O pool de cristais na lotação máxima (e um pouco mais): um cristal a mais na tela do que no aquecimento
            // criaria uma view nova, que é crescimento do pool, não custo do loop.
            var simulation = _runner.Simulation;
            while (simulation.Crystals.Count < simulation.Rules.MaxCrystals + 3 && simulation.SpawnCrystalNow() != null) { }
            yield return null;
            for (int i = 0; i < 3; i++) simulation.BreakTarget();
            yield return Settle();
            _runner.Simulation.ClearBonuses();
            yield return null;
        }

        /// <summary>
        /// O alvo da medida não pode ser um cristal raro (a semente muda a cada run): a quebra dele abre a janela das cartas
        /// (D-223), que monta textos e aloca de propósito. Quebra os raros que estiverem na frente, fecha a janela com a
        /// primeira carta e tira o bônus dela (o fim dele redesenharia o HUD no meio das medidas).
        /// </summary>
        IEnumerator AvoidRareTarget()
        {
            var simulation = _runner.Simulation;
            for (int i = 0; i < 20 && simulation.Miner.Target != null && simulation.Miner.Target.IsRare; i++)
            {
                simulation.BreakTarget();
                if (simulation.RareWindow.IsChoosing) simulation.ChooseRareCard(0);
                if (simulation.RareWindow.IsOpen) simulation.CloseRareWindow();
                simulation.ClearBonuses();
                yield return Settle();
            }
        }

        /// <summary>
        /// Alocações de <paramref name="action"/> e quantas quebras e nascimentos aconteceram nela. Um golpe ou uma bomba
        /// pode quebrar o cristal; a quebra e o nascimento alocam de propósito
        /// (<see cref="MaxAllocsPerEvent"/>), então o teto de cada medida desconta esses eventos.
        /// </summary>
        int AllocationsAndEvents(Action action, out int events)
        {
            var simulation = _runner.Simulation;
            int count = 0;
            Action<Crystal> onEvent = _ => count++;
            simulation.CrystalBroken += onEvent;
            simulation.CrystalSpawned += onEvent;
            int allocations = Allocations(action);
            simulation.CrystalBroken -= onEvent;
            simulation.CrystalSpawned -= onEvent;
            events = count;
            return allocations;
        }

        /// <summary>Deixa faíscas, textos e lascas voltarem aos pools.</summary>
        static IEnumerator Settle() => new WaitForSecondsRealtime(1.5f);

        /// <summary>
        /// M9g (D-311): a bomba (o lançamento e a chegada, com a explosão, os números e o som), o crítico do golpe e o
        /// toque na tela (só a faísca do dedo, depois da checagem "caiu na interface?") não alocam.
        /// </summary>
        [UnityTest]
        public IEnumerator BombCriticalAndScreenTap_DoNotAllocate()
        {
            yield return LoadAndWarmUp();
            var simulation = _runner.Simulation;
            Assume.That(simulation.Miner.Target, Is.Not.Null);
            if (!simulation.HasBomb) Assert.Ignore("Sem bomba no balanço ativo (rode o setup do projeto).");
            _runner.TimeScale = 0f; // só os Tick do teste andam

            // Uma bomba de aquecimento na fila cheia do aquecimento: com o alcance de 3,5 m (D-324) ela cai em vários
            // cristais juntos, mais do que as bombas do começo, e os efeitos crescem até esse tamanho (pool, não custo).
            yield return AvoidRareTarget();
            simulation.FillBomb();
            int InReach()
            {
                int count = 0;
                foreach (var crystal in simulation.Crystals)
                    if (crystal.Distance - simulation.Miner.Distance <= simulation.Bombs.Reach + 1e-9) count++;
                return count;
            }
            int warmTargets = InReach();
            simulation.ThrowBomb();
            int warmLanded = AllocationsAndEvents(() => simulation.Tick(simulation.BombFlightLeft + 1e-6), out int warmEvents);
            yield return Settle();

            yield return AvoidRareTarget();
            int targets = InReach();
            int thrown = AllocationsAndEvents(() =>
            {
                simulation.FillBomb();
                simulation.ThrowBomb();
            }, out int thrownEvents);
            int landed = AllocationsAndEvents(() => simulation.Tick(simulation.BombFlightLeft + 1e-6), out int landedEvents);
            yield return Settle();

            yield return AvoidRareTarget();
            _runner.ForceCritical = true;
            int critical = AllocationsAndEvents(() => simulation.Tick(simulation.SecondsToNextHit + 1e-6), out int criticalEvents);
            _runner.ForceCritical = false;
            yield return Settle();

            // O primeiro toque cria o evento do ponteiro e as listas do raycast da interface: é crescimento, como o dos
            // pools no aquecimento, não custo do toque. O que se mede é o toque seguinte.
            _tapInput.TapAt(new Vector2(Screen.width * 0.5f, Screen.height * 0.5f));
            yield return Settle();
            int screenTap = AllocationsAndEvents(
                () => _tapInput.TapAt(new Vector2(Screen.width * 0.5f, Screen.height * 0.5f)), out int screenEvents);
            _runner.TimeScale = 1f;

            Debug.Log($"[Alloc] bomba de aquecimento em {warmTargets} cristal(is), chega {warmLanded} ({warmEvents} quebras); medida em {targets}");
            Debug.Log($"[Alloc] bomba sai {thrown} · chega {landed} · crítico {critical} · toque na tela {screenTap} " +
                      $"(quebras e nascimentos: {thrownEvents} · {landedEvents} · {criticalEvents} · {screenEvents})");
            Assert.That(thrown, Is.LessThanOrEqualTo(MaxAllocsPerEvent * thrownEvents), "a bomba sai (o voo começa)");
            Assert.That(landed, Is.LessThanOrEqualTo(MaxAllocsPerEvent * landedEvents), "a bomba chega (explosão, números, som)");
            Assert.That(critical, Is.LessThanOrEqualTo(MaxAllocsPerEvent * criticalEvents), "crítico (CRÍTICO!, tremor de tela, som)");
            Assert.That(screenTap, Is.LessThanOrEqualTo(MaxAllocsPerEvent * screenEvents), "toque na tela, com a checagem da interface");
        }

        /// <summary>
        /// M9c E1: a parede saiu (D-256). O que ficou no lugar dela é a transição de andar: o palco segura a fila do andar
        /// velho e a desenha até o escuro. Com essa fila na tela, a simulação contando a transição e o corredor desenhando,
        /// nada aloca por quadro.
        /// </summary>
        [UnityTest]
        public IEnumerator AdvancingTheFloor_HoldingTheOldQueue_DoesNotAllocate()
        {
            yield return LoadAndWarmUp();
            var simulation = _runner.Simulation;
            var stage = UnityEngine.Object.FindAnyObjectByType<DescentStage>();
            if (simulation.FloorTransitionSeconds <= 0)
                Assert.Ignore("Sem transição de andar no balanço ativo (rode o setup do projeto).");

            // Ensaio: uma passagem inteira, com a fila velha desenhada pela primeira vez e a transição até o fim.
            simulation.FillFloorBar();
            Assert.That(simulation.AdvanceFloor(), Is.True);
            for (int f = 0; f < 5; f++)
            {
                simulation.Tick(1.0 / 60);
                stage.Draw();
            }
            for (float t = 0; t < 10f && simulation.IsInFloorTransition; t += Time.unscaledDeltaTime) yield return null;
            Assume.That(simulation.IsInFloorTransition, Is.False, "a transição de ensaio acabou");
            yield return Settle();

            _runner.TimeScale = 0f; // só os Tick do teste andam
            simulation.FillFloorBar();
            Assert.That(simulation.AdvanceFloor(), Is.True);
            Assume.That(stage.IsHoldingOldQueue, Is.True, "o palco segura a fila do andar velho");
            int frames = Math.Max(1, Math.Min(30, (int)Math.Floor(simulation.FloorTransitionLeft * 60) - 2));
            int total = AllocationsAndEvents(() =>
            {
                for (int f = 0; f < frames; f++)
                {
                    simulation.Tick(1.0 / 60);
                    stage.Draw();
                }
            }, out int events);

            Debug.Log($"[Alloc] transição de andar: {frames} quadros · {total} alocações (quebras e nascimentos: {events})");
            Assert.That(simulation.IsInFloorTransition, Is.True, "a medida coube na transição");
            Assert.That(stage.IsHoldingOldQueue, Is.True, "a fila velha ficou na tela a medida inteira");
            Assert.That(total, Is.LessThanOrEqualTo(MaxAllocsPerEvent * events), "nada por quadro");
            _runner.TimeScale = 1f;
        }

        [UnityTest]
        public IEnumerator WalkingAndHitting_AllocateOnlyWhenACrystalBreaksOrIsBorn()
        {
            yield return LoadAndWarmUp();
            var simulation = _runner.Simulation;
            int breaks = 0, spawns = 0, hits = 0;
            Action<Crystal> onBreak = _ => breaks++;
            Action<Crystal> onSpawn = _ => spawns++;
            Action<MiningHit> onHit = _ => hits++;
            simulation.CrystalBroken += onBreak;
            simulation.CrystalSpawned += onSpawn;
            simulation.HitLanded += onHit;

            // 20 s de jogo em passos de quadro (60 fps), em blocos de 1 s. Entre os blocos, tempo real para as faíscas
            // (0,35 s) e as lascas voltarem aos pools; sem isso o pool cresce e a conta mede o teste, não o jogo.
            _runner.TimeScale = 0f; // só os Tick do teste andam
            int total = 0;
            for (int second = 0; second < 20; second++)
            {
                total += Allocations(() => { for (int f = 0; f < 60; f++) simulation.Tick(1.0 / 60); });
                yield return new WaitForSecondsRealtime(0.5f);
            }

            simulation.CrystalBroken -= onBreak;
            simulation.CrystalSpawned -= onSpawn;
            simulation.HitLanded -= onHit;

            Debug.Log($"[Alloc] 20 s de jogo:{hits} golpes · {breaks} quebras · {spawns} nascimentos · {total} alocações");
            Assert.That(hits, Is.GreaterThan(5), "o anão bateu");
            Assert.That(total, Is.LessThanOrEqualTo(MaxAllocsPerEvent * (breaks + spawns)),
                        "só nas quebras (texto de LASCAS) e nos nascimentos (o Crystal); nada por golpe nem por quadro");
        }
    }
}
