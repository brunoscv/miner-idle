using MinersIdle.Game;
using MinersIdle.UI;
using UnityEditor;
using UnityEngine;

namespace MinersIdle.EditorTools
{
    /// <summary>
    /// M9p E1 (D-349): no DBG → Andar, "Tier 2 · %", "Tier 3 · %" e "Tiers: sim/não" (<see cref="CrystalTierDebug"/>), antes
    /// do Fechar. A altura do menu acompanha (<c>DebugPanelSetup.FloorMenuHeight</c>). Idempotente.
    /// </summary>
    static class CrystalTierSetup
    {
        const string Tier2Name = "NextTier2", Tier2Label = "Tier 2";
        const string Tier3Name = "NextTier3", Tier3Label = "Tier 3";
        const string ToggleName = "CrystalTiers", ToggleLabel = "Tiers: sim";

        public static bool EnsureInScene()
        {
            var debugPanel = Object.FindAnyObjectByType<DebugPanel>(FindObjectsInactive.Include);
            var menu = debugPanel != null ? debugPanel.transform.Find("CaveMenu") : null;
            var grid = menu != null ? menu.Find("Content/Buttons") : null;
            var runner = Object.FindAnyObjectByType<MiningRunner>(FindObjectsInactive.Include);
            if (grid == null || runner == null || grid.Find(Tier2Name) != null) return false;

            var tier2 = DebugPanelSetup.CreateButton(grid, Tier2Name, Tier2Label);
            var tier3 = DebugPanelSetup.CreateButton(grid, Tier3Name, Tier3Label);
            var toggle = DebugPanelSetup.CreateButton(grid, ToggleName, ToggleLabel);
            grid.Find("Close")?.SetAsLastSibling();

            var debug = menu.gameObject.AddComponent<CrystalTierDebug>();
            GrayboxSetup.SetReferences(debug, ("runner", runner), ("tier2Button", tier2), ("tier3Button", tier3),
                                       ("tiersToggle", toggle));
            Debug.Log("[Setup] Painel de debug: \"Tier 2\", \"Tier 3\" e \"Tiers: sim\" no menu Andar (M9p E1, D-349).");
            return true;
        }
    }
}
