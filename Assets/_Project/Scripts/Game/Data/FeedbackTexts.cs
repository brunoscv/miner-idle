using System;
using System.Collections.Generic;
using MinersIdle.Core;
using UnityEngine;

namespace MinersIdle.Game
{
    /// <summary>
    /// Textos do feedback de mineração (M5, E3), da descida (M8: a faixa da caverna, a tela do coração da montanha) e do
    /// descanso (Marco 8b, E3: o botão, o modal e o resumo do dia, D-151…D-154), do "Bem-vindo de volta" e dos AJUSTES com
    /// os Créditos (M9), em pt-BR e em dados. Asset do jogo: <c>Data/FeedbackTexts</c>.
    /// </summary>
    [CreateAssetMenu(menuName = "Miners Idle/Textos do feedback", fileName = "FeedbackTexts")]
    public sealed class FeedbackTexts : ScriptableObject
    {
        [SerializeField] string criticalLabel;
        [Tooltip("O cartão do andar novo (M8, D-111; M9c E2, D-269). {0} = número do andar; {1} = nome do bioma.")]
        [SerializeField] string caveBannerFormat;

        [Header("Próximo Andar (M9c E2, D-269)")]
        [Tooltip("Enchendo: o nome no botão.")]
        [SerializeField] string nextFloorTitle;
        [Tooltip("Enchendo: {0} = cristais quebrados no andar; {1} = o requisito. Formato do TextMeshPro (sem casas decimais).")]
        [SerializeField] string nextFloorCountFormat;
        [Tooltip("Cheio: a palavra grande, ao lado da seta.")]
        [SerializeField] string nextFloorReady;
        [Tooltip("Cheio: {0} = o andar para onde vai. Formato do TextMeshPro.")]
        [SerializeField] string nextFloorTargetFormat;
        [Tooltip("Cheio, no último andar: no lugar do \"ANDAR n\", aonde ele leva.")]
        [SerializeField] string nextFloorHeart;
        [Tooltip("O selo do avanço automático no canto do botão (M9c E3, P6).")]
        [SerializeField] string nextFloorAuto;
        [Tooltip("M9p (D-414): o pulo da barra na quebra de um cristal tier 2 ou 3, ao lado do botão. {0} = quanto contou (\"+{0}\": +4, +10).")]
        [SerializeField] string nextFloorTierGainFormat;

        [Header("Coração da montanha (M8, E3, D-112)")]
        [SerializeField] string heartTitle;
        [Tooltip("{0} = tempo de jogo; {1} = lascas coletadas.")]
        [TextArea, SerializeField] string heartBodyFormat;
        [SerializeField] string heartContinue;

        [Header("Descansar (Marco 8b, E3, D-151…D-154)")]
        [Tooltip("O botão da barra de baixo, o do modal e o da tela do coração.")]
        [SerializeField] string restLabel;
        [Tooltip("M9i E1 (#15): embaixo do nome, no botão apagado. {0} = o andar do descanso.")]
        [SerializeField] string restLockedFormat;
        [Tooltip("M9i E1 (#15): o aviso ao tocar no botão apagado. {0} = o andar do descanso.")]
        [SerializeField] string restLockedNotice;
        [SerializeField] string restTitle;
        [Tooltip("{0} = o dia de agora.")]
        [SerializeField] string dayFormat;
        [SerializeField] string restLevelLabel;
        [SerializeField] string restTimeLabel;
        [SerializeField] string restShardsLabel;
        [SerializeField] string restTakeLabel;
        [Tooltip("{0} = lascas vermelhas que o próximo nível somaria.")]
        [SerializeField] string restNextFormat;
        [Tooltip("No último nível, quando não há próximo.")]
        [SerializeField] string restNoNext;
        [TextArea, SerializeField] string restNote;
        [SerializeField] string restContinue;

        [Header("Resumo do dia (Marco 8b, E3, D-154)")]
        [Tooltip("{0} = o dia que terminou.")]
        [SerializeField] string summaryTitleFormat;
        [SerializeField] string summaryLevelLabel;
        [SerializeField] string summaryTimeLabel;
        [SerializeField] string summaryGainedLabel;
        [Tooltip("{0} = lascas vermelhas ganhas no descanso.")]
        [SerializeField] string summaryGainedFormat;
        [Tooltip("M9o (D-360): as vermelhas do dia com o ×2 do anúncio. {0} = as lascas (já em dobro).")]
        [SerializeField] string summaryGainedDoubleFormat;
        [Tooltip("M9o (D-408): a fileira do ×2 no modal do Descansar. {0} = as vermelhas em dobro.")]
        [SerializeField] string restDoubleFormat;
        [Tooltip("A recompensa no anúncio do Descansar ×2. {0} = as vermelhas em dobro.")]
        [SerializeField] string restDoubleRewardFormat;
        [SerializeField] string summaryBankLabel;
        [SerializeField] string summaryStart;
        [Tooltip("O botão que abre a loja na aba das permanentes (E4, D-154).")]
        [SerializeField] string summaryPermanents;

        [Header("Tela do descanso (M9d E2, D-265)")]
        [Tooltip("A linha acima das permanentes.")]
        [SerializeField] string restShopNote;
        [Tooltip("O botão que começa a run nova.")]
        [SerializeField] string restShopStart;

        [Header("Bem-vindo de volta (M9, E2, D-197)")]
        [SerializeField] string offlineTitle;
        [SerializeField] string offlineAwayLabel;
        [SerializeField] string offlineCountedLabel;
        [Tooltip("{0} = o tempo que contou (o teto, 6 h).")]
        [SerializeField] string offlineCountedFormat;
        [SerializeField] string offlineCrystalsLabel;
        [SerializeField] string offlineBroughtLabel;
        [Tooltip("{0} = as lascas que ele trouxe.")]
        [SerializeField] string offlineShardsFormat;
        [Tooltip("{0} = o nível em que ele minerou.")]
        [TextArea, SerializeField] string offlineNoteFormat;
        [Tooltip("{0} = o teto (6 h).")]
        [TextArea, SerializeField] string offlineCappedNoteFormat;
        [SerializeField] string offlineCollect;
        [Tooltip("M9l E3 (D-378): o botão que coleta em dobro depois do anúncio.")]
        [SerializeField] string offlineCollectDouble;
        [Tooltip("A recompensa no anúncio do ×2: {0} = as lascas em dobro.")]
        [SerializeField] string offlineDoubleRewardFormat;
        [Tooltip("M9c E4: a linha dos andares que ele desceu sozinho (só aparece com descida).")]
        [SerializeField] string offlineFloorsLabel;
        [Tooltip("{0} = o andar em que o jogador saiu; {1} = o andar da volta.")]
        [SerializeField] string offlineFloorsFormat;
        [Tooltip("A nota com descida (sem o teto): {0} = o andar em que saiu; {1} = o da volta.")]
        [TextArea, SerializeField] string offlineDescentNoteFormat;
        [Tooltip("M9e E3: a linha das horas extras dos anúncios ativos ao fechar (só aparece com elas).")]
        [SerializeField] string offlineAdsLabel;
        [Tooltip("{0} = as horas extras (\"3 h\").")]
        [SerializeField] string offlineAdsFormat;
        [Tooltip("M9e E3: a linha dos raros que ele quebrou fora (só aparece com eles, D-284).")]
        [SerializeField] string offlineRaresLabel;

        [Header("AJUSTES (M9, E4, D-198)")]
        [SerializeField] string settingsTitle;
        [SerializeField] string settingsVolumeLabel;
        [Tooltip("{0} = o volume dos efeitos, de 0 a 100.")]
        [SerializeField] string settingsVolumeFormat;
        [Tooltip("M10a E3 (D-428): o rótulo do deslizador da música nos AJUSTES.")]
        [SerializeField] string settingsMusicLabel;
        [Tooltip("D-440: as abas dos AJUSTES e a aba EFEITOS (temporária, para acertar a mistura).")]
        [SerializeField] string settingsTabGeneral;
        [SerializeField] string settingsTabEffects;
        [SerializeField] string settingsEffectsNote;
        [SerializeField] string settingsEffectsReset;
        [SerializeField] string settingsShakeLabel;
        [SerializeField] string settingsVibrationLabel;
        [Tooltip("A linha do avanço automático (M9c E3, P6).")]
        [SerializeField] string settingsAutoAdvanceLabel;
        [Tooltip("No lugar do botão, antes do marco: {0} = o andar que libera.")]
        [SerializeField] string settingsAutoAdvanceLockedFormat;
        [SerializeField] string settingsCredits;
        [SerializeField] string settingsDeleteSave;
        [SerializeField] string deleteTitle;
        [TextArea, SerializeField] string deleteBody;
        [SerializeField] string deleteWarning;
        [SerializeField] string deleteCancel;
        [SerializeField] string deleteConfirm;
        [SerializeField] string creditsTitle;
        [SerializeField] string creditsBack;
        [Header("M9i E4: o aviso de versão nova (D-337)")]
        [SerializeField] string versionTitle;
        [TextArea, SerializeField] string versionBody;
        [Tooltip("{0} = a versão do save, {1} = a do app.")]
        [SerializeField] string versionNumbersFormat;
        [Tooltip("No lugar da versão de um save de antes da E4, que não guardava a versão.")]
        [SerializeField] string versionUnknown;
        [SerializeField] string versionRestart;
        [SerializeField] string versionContinue;
        [Header("M9i E5: o Voltar do Android e a bomba por toque")]
        [SerializeField] string backAgainNotice;
        [SerializeField] string exitTitle;
        [Tooltip("{0} = o tempo de offline que o estagiário minera (\"6 h\").")]
        [TextArea, SerializeField] string exitInternFormat;
        [TextArea, SerializeField] string exitNoIntern;
        [SerializeField] string exitSaved;
        [SerializeField] string exitStay;
        [SerializeField] string exitLeave;
        [SerializeField] string settingsBombLabel;
        [SerializeField] string settingsBombSwipe;
        [SerializeField] string settingsBombTap;
        [Tooltip("M9i #23 (D-344): a linha dos AJUSTES que deixa a tela acesa com o jogo aberto.")]
        [SerializeField] string settingsKeepScreenLabel;
        [Header("Automação e marcos (M9q, D-417…D-424)")]
        [SerializeField] string settingsAutoBombLabel;
        [SerializeField] string settingsAutoBuyLabel;
        [SerializeField] string settingsInternAutoBuyLabel;
        [Tooltip("O botão de 3 opções, na ordem do AutoBuyMode: Sempre, Só offline, Nunca.")]
        [SerializeField] string[] settingsAutoBuyModes = new string[0];
        [Tooltip("{0} = quantos níveis o COLETAR comprou sozinho (2 ou mais).")]
        [SerializeField] string autoBuyBatchFormat;
        [Tooltip("O mesmo, com 1 nível.")]
        [SerializeField] string autoBuyBatchOne;
        [Tooltip("A placa da transição com uma linha a mais: {0} = andar, {1} = bioma, {2} = a linha (\"+N andares\", \"Liberou: …\").")]
        [SerializeField] string caveBannerDetailFormat;
        [Tooltip("{0} = quantos andares o começo do dia pulou.")]
        [SerializeField] string caveBannerSkippedFormat;
        [Tooltip("{0} = o nome do marco (ou dos marcos, separados por vírgula).")]
        [SerializeField] string caveBannerUnlockedFormat;
        [SerializeField] string milestonesTitle;
        [Tooltip("Ao lado do próximo marco.")]
        [SerializeField] string milestonesNext;
        [Tooltip("O nome de cada marco, na ordem do MilestoneKind.")]
        [SerializeField] string[] milestoneNames = new string[0];
        [Tooltip("Uma frase do que cada marco faz, na ordem do MilestoneKind.")]
        [SerializeField] string[] milestoneDescriptions = new string[0];
        [Tooltip("A lista dos Créditos, do CREDITS.md: um título de grupo e as linhas dele, na ordem.")]
        [SerializeField] CreditLine[] credits = new CreditLine[0];

        public string CriticalLabel => criticalLabel;
        public string CaveBannerFormat => caveBannerFormat;
        public string NextFloorTitle => nextFloorTitle;
        public string NextFloorCountFormat => nextFloorCountFormat;
        public string NextFloorReady => nextFloorReady;
        public string NextFloorTargetFormat => nextFloorTargetFormat;
        public string NextFloorHeart => nextFloorHeart;
        public string NextFloorAuto => nextFloorAuto;
        public string NextFloorTierGainFormat => nextFloorTierGainFormat;
        public string HeartTitle => heartTitle;
        public string HeartBodyFormat => heartBodyFormat;
        public string HeartContinue => heartContinue;

        public string RestLabel => restLabel;
        public string RestLockedFormat => restLockedFormat;
        public string RestLockedNotice => restLockedNotice;
        public string RestTitle => restTitle;
        public string DayFormat => dayFormat;
        public string RestLevelLabel => restLevelLabel;
        public string RestTimeLabel => restTimeLabel;
        public string RestShardsLabel => restShardsLabel;
        public string RestTakeLabel => restTakeLabel;
        public string RestNextFormat => restNextFormat;
        public string RestNoNext => restNoNext;
        public string RestNote => restNote;
        public string RestContinue => restContinue;

        public string SummaryTitleFormat => summaryTitleFormat;
        public string SummaryLevelLabel => summaryLevelLabel;
        public string SummaryTimeLabel => summaryTimeLabel;
        public string SummaryGainedLabel => summaryGainedLabel;
        public string SummaryGainedFormat => summaryGainedFormat;
        public string SummaryGainedDoubleFormat => summaryGainedDoubleFormat;
        public string RestDoubleFormat => restDoubleFormat;
        public string RestDoubleRewardFormat => restDoubleRewardFormat;
        public string SummaryBankLabel => summaryBankLabel;
        public string SummaryStart => summaryStart;
        public string SummaryPermanents => summaryPermanents;
        public string RestShopNote => restShopNote;
        public string RestShopStart => restShopStart;

        public string OfflineTitle => offlineTitle;
        public string OfflineAwayLabel => offlineAwayLabel;
        public string OfflineCountedLabel => offlineCountedLabel;
        public string OfflineCountedFormat => offlineCountedFormat;
        public string OfflineCrystalsLabel => offlineCrystalsLabel;
        public string OfflineBroughtLabel => offlineBroughtLabel;
        public string OfflineShardsFormat => offlineShardsFormat;
        public string OfflineNoteFormat => offlineNoteFormat;
        public string OfflineCappedNoteFormat => offlineCappedNoteFormat;
        public string OfflineCollect => offlineCollect;
        public string OfflineCollectDouble => offlineCollectDouble;
        public string OfflineDoubleRewardFormat => offlineDoubleRewardFormat;
        public string OfflineFloorsLabel => offlineFloorsLabel;
        public string OfflineFloorsFormat => offlineFloorsFormat;
        public string OfflineDescentNoteFormat => offlineDescentNoteFormat;
        public string OfflineAdsLabel => offlineAdsLabel;
        public string OfflineAdsFormat => offlineAdsFormat;
        public string OfflineRaresLabel => offlineRaresLabel;

        public string SettingsTitle => settingsTitle;
        public string SettingsVolumeLabel => settingsVolumeLabel;
        public string SettingsVolumeFormat => settingsVolumeFormat;
        public string SettingsMusicLabel => settingsMusicLabel;
        public string SettingsTabGeneral => settingsTabGeneral;
        public string SettingsTabEffects => settingsTabEffects;
        public string SettingsEffectsNote => settingsEffectsNote;
        public string SettingsEffectsReset => settingsEffectsReset;
        public string SettingsShakeLabel => settingsShakeLabel;
        public string SettingsVibrationLabel => settingsVibrationLabel;
        public string SettingsAutoAdvanceLabel => settingsAutoAdvanceLabel;
        public string SettingsAutoAdvanceLockedFormat => settingsAutoAdvanceLockedFormat;
        public string SettingsCredits => settingsCredits;
        public string SettingsDeleteSave => settingsDeleteSave;
        public string DeleteTitle => deleteTitle;
        public string DeleteBody => deleteBody;
        public string DeleteWarning => deleteWarning;
        public string DeleteCancel => deleteCancel;
        public string DeleteConfirm => deleteConfirm;
        public string CreditsTitle => creditsTitle;
        public string CreditsBack => creditsBack;
        public string VersionTitle => versionTitle;
        public string VersionBody => versionBody;
        public string VersionNumbersFormat => versionNumbersFormat;
        public string VersionUnknown => versionUnknown;
        public string VersionRestart => versionRestart;
        public string VersionContinue => versionContinue;
        public string BackAgainNotice => backAgainNotice;
        public string ExitTitle => exitTitle;
        public string ExitInternFormat => exitInternFormat;
        public string ExitNoIntern => exitNoIntern;
        public string ExitSaved => exitSaved;
        public string ExitStay => exitStay;
        public string ExitLeave => exitLeave;
        public string SettingsBombLabel => settingsBombLabel;
        public string SettingsBombSwipe => settingsBombSwipe;
        public string SettingsBombTap => settingsBombTap;
        public string SettingsKeepScreenLabel => settingsKeepScreenLabel;
        public IReadOnlyList<CreditLine> Credits => credits;
        public string SettingsAutoBombLabel => settingsAutoBombLabel;
        public string SettingsAutoBuyLabel => settingsAutoBuyLabel;
        public string SettingsInternAutoBuyLabel => settingsInternAutoBuyLabel;
        public string AutoBuyBatchFormat => autoBuyBatchFormat;
        public string AutoBuyBatchOne => autoBuyBatchOne;
        public string CaveBannerDetailFormat => caveBannerDetailFormat;
        public string CaveBannerSkippedFormat => caveBannerSkippedFormat;
        public string CaveBannerUnlockedFormat => caveBannerUnlockedFormat;
        public string MilestonesTitle => milestonesTitle;
        public string MilestonesNext => milestonesNext;

        /// <summary>O nome do botão de 3 opções (M9q): SEMPRE, SÓ OFFLINE, NUNCA; o nome do enum se faltar.</summary>
        public string AutoBuyModeName(AutoBuyMode mode) => Pick(settingsAutoBuyModes, (int)mode) ?? mode.ToString();

        /// <summary>O nome do marco (M9q, D-423); o nome do enum se faltar.</summary>
        public string MilestoneName(MilestoneKind kind) => Pick(milestoneNames, (int)kind) ?? kind.ToString();

        /// <summary>A frase do que o marco faz; vazio se faltar.</summary>
        public string MilestoneDescription(MilestoneKind kind) => Pick(milestoneDescriptions, (int)kind) ?? "";

        static string Pick(string[] list, int index) =>
            list != null && index >= 0 && index < list.Length && !string.IsNullOrEmpty(list[index]) ? list[index] : null;
    }

    /// <summary>Uma linha dos Créditos (M9, E4): o título de um grupo ("Fontes") ou um item dele.</summary>
    [Serializable]
    public struct CreditLine
    {
        [SerializeField] bool header;
        [SerializeField] string text;

        public CreditLine(bool header, string text)
        {
            this.header = header;
            this.text = text;
        }

        public bool Header => header;
        public string Text => text;
    }
}
