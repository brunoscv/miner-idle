using MinersIdle.Core;
using MinersIdle.Game;
using MinersIdle.Presentation;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MinersIdle.UI
{
    /// <summary>
    /// Painel de debug do Marco 2 (E5): tempo ×1/×5/×20, gerar cristal, quebrar o alvo, +100 lascas, reiniciar com a
    /// mesma semente ou com uma nova e estatísticas. Desde o M3 (E3, D-37): comprar cada melhoria e ver
    /// nível e próximo custo. Desde o M4 (E3): salvar agora e apagar o save; "Reiniciar" mantém o progresso. Desde o M5
    /// (E2): toques automáticos e crítico sempre (desde 2026-11-01, o diagnóstico do toque nas estatísticas, D-118); tremor on/off (E3), som on/off (E4) e a medição de desempenho
    /// (<see cref="FrameStats"/>, E5), que só conta com o painel fechado. Desde o M6 (E3): "Câmera" abre os controles da
    /// câmera da descida (<see cref="DescentCameraPanel"/>) no lugar do "Mostrar ordem" do mapa. Os atalhos chamam os mesmos comandos das regras.
    /// Desde 2026-11-05 (D-147) os atalhos ficam em menus que abrem em cima, como a câmera: Loja (lascas, cristais, compras,
    /// níveis), Efeitos (toques, crítico, tremor, som) e Andar (desde o M9c: encher a barra, próximo andar, +10, andar 100,
    /// ir ao andar…; quebrar, salvar, reiniciar, apagar, medição); no
    /// DBG ficam o tempo, as estatísticas e os botões dos menus. Um menu aberto fecha os outros e a câmera. Desde a E3b-3 do
    /// M8 (D-143), o menu Cálculos (<see cref="CalculationsPanel"/>).
    /// Só existe no Editor e em Development Build: no release o objeto se destrói ao acordar.
    /// Os textos (rótulos e o modelo das estatísticas) ficam na cena.
    /// </summary>
    public sealed class DebugPanel : MonoBehaviour
    {
        public const double ShardsToAdd = 100;
        const float StatsRefreshSeconds = 0.5f;

        [SerializeField] MiningRunner runner;
        [SerializeField] ScreenShake screenShake;
        [Tooltip("Os AJUSTES (M9, E4): com eles, o \"Tremor on/off\" troca o ajuste (fica gravado), não só a câmera.")]
        [SerializeField] GameSettings settings;
        [SerializeField] SoundBoard soundBoard;
        [SerializeField] FrameStats frameStats;

        [SerializeField] Button toggleButton;
        [SerializeField] GameObject content;
        [SerializeField] TMP_Text stats;
        [Tooltip("{0} semente · {1} escala do tempo · {2} minutos de jogo · {3} golpes · {4} quebras · {5} lascas/min · " +
                 "{6} cristais na fila · {7} máximo · {8} alvo (id) · {9} distância descida (un). Os toques e os dedos " +
                 "(D-118, D-119, D-123) saíram com o toque no M9g (D-311).")]
        [SerializeField, TextArea(3, 8)] string statsFormat;
        [SerializeField] TMP_Text upgrades;
        [Tooltip("Pares nível/próximo custo, na ordem de UpgradeId: {0}/{1} Picareta · {2}/{3} Velocidade · {4}/{5} Mineração · " +
                 "{6}/{7} Picareta Dupla · {8}/{9} Botas · {10}/{11} Mapa · {12}/{13} Crítico")]
        [SerializeField, TextArea(2, 6)] string upgradesFormat;
        [Tooltip("Mostrado no lugar do próximo custo quando a linha está no limite.")]
        [SerializeField] string maxedLabel;

        [SerializeField] Button speed1;
        [SerializeField] Button speed5;
        [SerializeField] Button speed20;
        [SerializeField] Button spawnCrystal;
        [SerializeField] Button breakTarget;
        [SerializeField] Button addShards;
        [SerializeField] Button restartSameSeed;
        [SerializeField] Button restartNewSeed;
        [SerializeField] Button cameraButton;
        [SerializeField] Button buyPickaxe;
        [SerializeField] Button buySpeed;
        [SerializeField] Button buyMining;
        [Tooltip("E3b do M8: no lugar do antigo Comprar Botas (linha desligada desde o GDD v5).")]
        [SerializeField] Button buyCritical;
        [SerializeField] Button saveNow;
        [SerializeField] Button deleteSave;
        [SerializeField] Button forceCritical;
        [SerializeField] Button shake;
        [SerializeField] Button sound;
        [SerializeField] Button resetStats;
        [Tooltip("M9c E1: a barra do Próximo Andar cheia (os cristais do andar contados, sem quebrar).")]
        [SerializeField] Button fillCaveBreaks;
        [Tooltip("M9c E1: o próximo andar agora, sem encher a barra.")]
        [SerializeField] Button nextCave;
        [Tooltip("M9c E1: o andar 100 com a barra cheia: o Próximo Andar leva ao coração da montanha (para testar o fim).")]
        [SerializeField] Button lastCave;
        [Tooltip("Dez andares abaixo de uma vez (para ver a troca de bioma).")]
        [SerializeField] Button tenLevels;
        [Tooltip("M9c E1: vai ao próximo destes andares depois do atual: 1, 5, 10, 20, 50, 100 (do último volta ao 1).")]
        [SerializeField] Button goToFloor;
        [Tooltip("O rótulo do \"Ir ao andar\". {0} = o andar para onde vai.")]
        [SerializeField] string goToFloorFormat;
        [SerializeField] DescentCameraPanel cameraPanel;

        [Header("Menus (D-147)")]
        [SerializeField] Button shopButton;
        [SerializeField] DebugMenu shopMenu;
        [SerializeField] Button effectsButton;
        [SerializeField] DebugMenu effectsMenu;
        [SerializeField] Button caveButton;
        [SerializeField] DebugMenu caveMenu;
        [Tooltip("DBG → Cálculos (M8 E3b-3, D-143): balanço, taxa e incremento da Picareta, Reiniciar run.")]
        [SerializeField] Button calcButton;
        [SerializeField] DebugMenu calcMenu;
        [Tooltip("DBG → Dia (Marco 8b, D-159): lascas vermelhas, Descansar agora, permanentes.")]
        [SerializeField] Button dayButton;
        [SerializeField] DebugMenu dayMenu;
        [Tooltip("DBG → Estagiário (M7): contratar, demitir, níveis dele, Treinar e Promoção.")]
        [SerializeField] Button internButton;
        [SerializeField] DebugMenu internMenu;
        [Tooltip("DBG → Offline (M9, E1): simular o jogo fechado e voltar o relógio.")]
        [SerializeField] Button offlineButton;
        [SerializeField] DebugMenu offlineMenu;
        [Tooltip("DBG → Bônus (M9b, E1): os bônus de um combo ×10…×100 sem tocar, Limpar e os ativos com o tempo.")]
        [SerializeField] Button bonusButton;
        [SerializeField] DebugMenu bonusMenu;
        [Tooltip("DBG → Bomba (M9g): Encher, Lançar, Próxima bomba, Automática e o Estilo da faixa (A+C ou C).")]
        [SerializeField] Button bombButton;
        [SerializeField] DebugMenu bombMenu;
        [Tooltip("DBG → Som (M10a E1): ouvir cada som e trocar a opção durante o Play.")]
        [SerializeField] Button soundsButton;
        [SerializeField] DebugMenu soundsMenu;

        readonly object[] _statsArgs = new object[10];

        /// <summary>Nível e próximo custo de cada linha, na ordem de <see cref="UpgradeId"/> (o Letrado entrou no M8).</summary>
        readonly object[] _upgradeArgs = new object[2 * System.Enum.GetValues(typeof(UpgradeId)).Length];

        float _refresh;

        public bool IsOpen => content.activeSelf;

        void Awake()
        {
            if (!Debug.isDebugBuild)
            {
                gameObject.SetActive(false); // evita o OnEnable antes da destruição
                Destroy(gameObject);
                return;
            }

            content.SetActive(false);
        }

        void OnEnable()
        {
            toggleButton.onClick.AddListener(Toggle);
            speed1.onClick.AddListener(SetSpeed1);
            speed5.onClick.AddListener(SetSpeed5);
            speed20.onClick.AddListener(SetSpeed20);
            spawnCrystal.onClick.AddListener(SpawnCrystal);
            breakTarget.onClick.AddListener(BreakTarget);
            addShards.onClick.AddListener(AddShards);
            restartSameSeed.onClick.AddListener(RestartSameSeed);
            restartNewSeed.onClick.AddListener(RestartNewSeed);
            cameraButton.onClick.AddListener(ToggleCamera);
            buyPickaxe.onClick.AddListener(BuyPickaxe);
            buySpeed.onClick.AddListener(BuySpeed);
            buyMining.onClick.AddListener(BuyMining);
            buyCritical.onClick.AddListener(BuyCritical);
            saveNow.onClick.AddListener(SaveNow);
            deleteSave.onClick.AddListener(DeleteSave);
            forceCritical.onClick.AddListener(ToggleForceCritical);
            shake.onClick.AddListener(ToggleShake);
            sound.onClick.AddListener(ToggleSound);
            resetStats.onClick.AddListener(ResetStats);
            if (fillCaveBreaks != null) fillCaveBreaks.onClick.AddListener(FillCaveBreaks);
            if (nextCave != null) nextCave.onClick.AddListener(NextCave);
            if (lastCave != null) lastCave.onClick.AddListener(GoToLastCave);
            if (tenLevels != null) tenLevels.onClick.AddListener(SkipTenLevels);
            if (goToFloor != null) goToFloor.onClick.AddListener(GoToFloor);
            if (shopButton != null) shopButton.onClick.AddListener(ToggleShop);
            if (effectsButton != null) effectsButton.onClick.AddListener(ToggleEffects);
            if (caveButton != null) caveButton.onClick.AddListener(ToggleCave);
            if (calcButton != null) calcButton.onClick.AddListener(ToggleCalc);
            if (dayButton != null) dayButton.onClick.AddListener(ToggleDay);
            if (internButton != null) internButton.onClick.AddListener(ToggleIntern);
            if (offlineButton != null) offlineButton.onClick.AddListener(ToggleOffline);
            if (bonusButton != null) bonusButton.onClick.AddListener(ToggleBonus);
            if (bombButton != null) bombButton.onClick.AddListener(ToggleBomb);
            if (soundsButton != null) soundsButton.onClick.AddListener(ToggleSounds);
        }

        void OnDisable()
        {
            toggleButton.onClick.RemoveListener(Toggle);
            speed1.onClick.RemoveListener(SetSpeed1);
            speed5.onClick.RemoveListener(SetSpeed5);
            speed20.onClick.RemoveListener(SetSpeed20);
            spawnCrystal.onClick.RemoveListener(SpawnCrystal);
            breakTarget.onClick.RemoveListener(BreakTarget);
            addShards.onClick.RemoveListener(AddShards);
            restartSameSeed.onClick.RemoveListener(RestartSameSeed);
            restartNewSeed.onClick.RemoveListener(RestartNewSeed);
            cameraButton.onClick.RemoveListener(ToggleCamera);
            buyPickaxe.onClick.RemoveListener(BuyPickaxe);
            buySpeed.onClick.RemoveListener(BuySpeed);
            buyMining.onClick.RemoveListener(BuyMining);
            buyCritical.onClick.RemoveListener(BuyCritical);
            saveNow.onClick.RemoveListener(SaveNow);
            deleteSave.onClick.RemoveListener(DeleteSave);
            forceCritical.onClick.RemoveListener(ToggleForceCritical);
            shake.onClick.RemoveListener(ToggleShake);
            sound.onClick.RemoveListener(ToggleSound);
            resetStats.onClick.RemoveListener(ResetStats);
            if (fillCaveBreaks != null) fillCaveBreaks.onClick.RemoveListener(FillCaveBreaks);
            if (nextCave != null) nextCave.onClick.RemoveListener(NextCave);
            if (lastCave != null) lastCave.onClick.RemoveListener(GoToLastCave);
            if (tenLevels != null) tenLevels.onClick.RemoveListener(SkipTenLevels);
            if (goToFloor != null) goToFloor.onClick.RemoveListener(GoToFloor);
            if (shopButton != null) shopButton.onClick.RemoveListener(ToggleShop);
            if (effectsButton != null) effectsButton.onClick.RemoveListener(ToggleEffects);
            if (caveButton != null) caveButton.onClick.RemoveListener(ToggleCave);
            if (calcButton != null) calcButton.onClick.RemoveListener(ToggleCalc);
            if (dayButton != null) dayButton.onClick.RemoveListener(ToggleDay);
            if (internButton != null) internButton.onClick.RemoveListener(ToggleIntern);
            if (offlineButton != null) offlineButton.onClick.RemoveListener(ToggleOffline);
            if (bonusButton != null) bonusButton.onClick.RemoveListener(ToggleBonus);
            if (bombButton != null) bombButton.onClick.RemoveListener(ToggleBomb);
            if (soundsButton != null) soundsButton.onClick.RemoveListener(ToggleSounds);
        }

        void Update()
        {
            if (IsMenuOpen(caveMenu)) RefreshGoToFloorLabel();

            // A Loja mostra nível e custo das melhorias, e fica aberta com o DBG fechado.
            if (!content.activeSelf && !IsMenuOpen(shopMenu)) return;

            _refresh -= Time.unscaledDeltaTime;
            if (_refresh > 0f) return;
            _refresh = StatsRefreshSeconds;
            RefreshStats();
        }

        void Toggle()
        {
            content.SetActive(!content.activeSelf);
            _refresh = 0f;
            if (frameStats != null) frameStats.Measuring = !content.activeSelf; // o painel aberto não conta como jogo
        }

        /// <summary>A Loja, os Efeitos, a Caverna (D-147) ou os Cálculos (E3b-3): abre fechando os outros menus e a câmera; aberto, fecha.</summary>
        void ToggleMenu(DebugMenu menu)
        {
            if (menu == null) return;
            bool open = !menu.IsOpen;
            CloseMenus();
            if (cameraPanel != null && cameraPanel.IsOpen) cameraPanel.Toggle();
            if (open) menu.Show();
            _refresh = 0f;
        }

        void CloseMenus()
        {
            if (shopMenu != null) shopMenu.Hide();
            if (effectsMenu != null) effectsMenu.Hide();
            if (caveMenu != null) caveMenu.Hide();
            if (calcMenu != null) calcMenu.Hide();
            if (dayMenu != null) dayMenu.Hide();
            if (internMenu != null) internMenu.Hide();
            if (offlineMenu != null) offlineMenu.Hide();
            if (bonusMenu != null) bonusMenu.Hide();
            if (bombMenu != null) bombMenu.Hide();
            if (soundsMenu != null) soundsMenu.Hide();
        }

        static bool IsMenuOpen(DebugMenu menu) => menu != null && menu.IsOpen;

        void ToggleShop() => ToggleMenu(shopMenu);
        void ToggleEffects() => ToggleMenu(effectsMenu);
        void ToggleCave() => ToggleMenu(caveMenu);
        void ToggleCalc() => ToggleMenu(calcMenu);
        void ToggleDay() => ToggleMenu(dayMenu);
        void ToggleIntern() => ToggleMenu(internMenu);
        void ToggleOffline() => ToggleMenu(offlineMenu);
        void ToggleBonus() => ToggleMenu(bonusMenu);
        void ToggleBomb() => ToggleMenu(bombMenu);
        void ToggleSounds() => ToggleMenu(soundsMenu);

        void SetSpeed1() => runner.TimeScale = 1f;
        void SetSpeed5() => runner.TimeScale = 5f;
        void SetSpeed20() => runner.TimeScale = 20f;
        void SpawnCrystal() => runner.Simulation?.SpawnCrystalNow();
        void BreakTarget() => runner.Simulation?.BreakTarget();
        void AddShards() => runner.Simulation?.AddShards(ShardsToAdd);
        void FillCaveBreaks() => runner.Simulation?.FillFloorBar();
        void NextCave() => runner.Simulation?.SkipToNextCave();
        void SkipTenLevels() => runner.Simulation?.SkipToCave(runner.Simulation.State.Cave + 10);

        /// <summary>O último andar com a barra cheia: falta só o Próximo Andar, que leva ao coração da montanha.</summary>
        void GoToLastCave()
        {
            var simulation = runner.Simulation;
            if (simulation == null) return;

            simulation.GoToFloor(simulation.Rules.CaveCount);
            simulation.FillFloorBar();
        }

        /// <summary>Os andares do "Ir ao andar…", na ordem: os marcos do GDD v8.4 (M9j E1, §4.3) e o fim.</summary>
        static readonly int[] FloorMarks = { 1, 3, 5, 10, 15, 20, 25, 30, 40, 45, 50, 60, 100 };

        /// <summary>O próximo andar da lista depois do atual (do último, volta ao primeiro), dentro dos andares do balanço.</summary>
        public static int NextFloorMark(int floor, int floorCount)
        {
            foreach (int mark in FloorMarks)
                if (mark > floor && mark <= floorCount) return mark;
            return 1;
        }

        void GoToFloor()
        {
            var simulation = runner.Simulation;
            if (simulation == null) return;
            simulation.GoToFloor(NextFloorMark(simulation.State.Cave, simulation.Rules.CaveCount));
            RefreshGoToFloorLabel();
        }

        TMP_Text _goToFloorLabel;

        /// <summary>O rótulo diz para onde o botão leva ("Ir ao andar 20").</summary>
        void RefreshGoToFloorLabel()
        {
            var simulation = runner.Simulation;
            if (goToFloor == null || simulation == null || string.IsNullOrEmpty(goToFloorFormat)) return;
            if (_goToFloorLabel == null) _goToFloorLabel = goToFloor.GetComponentInChildren<TMP_Text>();
            if (_goToFloorLabel != null)
                _goToFloorLabel.text = string.Format(goToFloorFormat, NextFloorMark(simulation.State.Cave, simulation.Rules.CaveCount));
        }
        void RestartSameSeed() => runner.StartNew(runner.Seed);
        void RestartNewSeed() => runner.StartNew(MiningRunner.NewSeed());

        void SaveNow() => runner.SaveNow();
        void DeleteSave() => runner.ResetProgress();
        void ToggleForceCritical() => runner.ForceCritical = !runner.ForceCritical;
        void ToggleShake()
        {
            if (settings != null) settings.ScreenShake = !settings.ScreenShake;
            else screenShake.ShakeEnabled = !screenShake.ShakeEnabled;
        }
        void ToggleSound() => soundBoard.SoundEnabled = !soundBoard.SoundEnabled;
        void ResetStats() => frameStats.ResetCounts();

        void BuyPickaxe() => Buy(UpgradeId.Pickaxe);
        void BuySpeed() => Buy(UpgradeId.Speed);
        void BuyMining() => Buy(UpgradeId.Mining);
        void BuyCritical() => Buy(UpgradeId.Critical);

        /// <summary>
        /// M9j E3: os botões de compra do DBG dão <see cref="FreeLevels"/> níveis de graça (os preços do v8.4 crescem a
        /// <c>3^n</c>: o "+100 lascas" não chega ao fim das linhas). A compra com lascas é a da LOJA.
        /// </summary>
        void Buy(UpgradeId id)
        {
            runner.Simulation?.GrantUpgradeLevels(id, FreeLevels);
            _refresh = 0f; // mostra o nível e o custo novos já no próximo quadro
        }

        /// <summary>Os níveis de graça de cada toque nos botões de compra do DBG (M9j E3).</summary>
        public const int FreeLevels = 10;

        /// <summary>
        /// M6 (E3): os controles da câmera da descida (D-61), num painel que fica aberto com o DBG fechado. Abrir fecha os
        /// menus (D-147), que ocupam o mesmo lugar.
        /// </summary>
        void ToggleCamera()
        {
            if (!cameraPanel.IsOpen) CloseMenus();
            cameraPanel.Toggle();
        }

        void RefreshStats()
        {
            var simulation = runner.Simulation;
            if (simulation == null) return;

            var state = simulation.State;
            double minutes = simulation.Elapsed / 60;
            var target = simulation.Miner.Target;
            _statsArgs[0] = runner.Seed;
            _statsArgs[1] = NumberFormatter.Format(runner.TimeScale);
            _statsArgs[2] = NumberFormatter.Format(minutes);
            _statsArgs[3] = NumberFormatter.Format(state.Hits);
            _statsArgs[4] = NumberFormatter.Format(state.Breaks);
            _statsArgs[5] = NumberFormatter.Format(minutes > 0 ? state.Shards / minutes : 0);
            _statsArgs[6] = simulation.Crystals.Count;
            _statsArgs[7] = simulation.Rules.MaxCrystals;
            _statsArgs[8] = target != null ? target.Id.ToString() : "-";
            _statsArgs[9] = NumberFormatter.Format(simulation.Miner.Distance);
            stats.text = string.Format(statsFormat, _statsArgs);

            var economy = simulation.Economy;
            int i = 0;
            foreach (UpgradeId id in System.Enum.GetValues(typeof(UpgradeId)))
            {
                double? cost = Purchases.NextCost(state, economy, id);
                _upgradeArgs[i++] = state.LevelOf(id);
                _upgradeArgs[i++] = cost.HasValue ? NumberFormatter.Format(cost.Value) : maxedLabel;
            }
            upgrades.text = string.Format(upgradesFormat, _upgradeArgs);
        }
    }
}
