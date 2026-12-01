using MinersIdle.Game;
using MinersIdle.UI;
using UnityEditor;
using UnityEngine;

namespace MinersIdle.EditorTools
{
    /// <summary>
    /// M9m E7 (D-385): no DBG → Andar, "Parede na descida: sim/não" e "Quebrar parede" (<see cref="FloorWallDebug"/>),
    /// antes do Fechar. A folha da parede nas cores do bioma vai para o <c>DescentStage</c> pelo
    /// <see cref="CrystalSheetSetup.EnsureGroundInScene"/>. Idempotente.
    /// </summary>
    static class FloorWallSetup
    {
        const string ToggleName = "FloorWall";
        const string ToggleLabel = "Parede na descida: sim";
        const string BreakName = "BreakFloorWall";
        const string BreakLabel = "Quebrar parede";

        public static bool EnsureInScene()
        {
            var debugPanel = Object.FindAnyObjectByType<DebugPanel>(FindObjectsInactive.Include);
            var menu = debugPanel != null ? debugPanel.transform.Find("CaveMenu") : null;
            var grid = menu != null ? menu.Find("Content/Buttons") : null;
            var runner = Object.FindAnyObjectByType<MiningRunner>(FindObjectsInactive.Include);
            if (grid == null || runner == null || grid.Find(ToggleName) != null) return false;

            var toggle = DebugPanelSetup.CreateButton(grid, ToggleName, ToggleLabel);
            var breakWall = DebugPanelSetup.CreateButton(grid, BreakName, BreakLabel);
            grid.Find("Close")?.SetAsLastSibling();

            var debug = menu.gameObject.AddComponent<FloorWallDebug>();
            GrayboxSetup.SetReferences(debug, ("runner", runner), ("wallToggle", toggle), ("breakWall", breakWall));
            Debug.Log("[Setup] Painel de debug: \"Parede na descida\" e \"Quebrar parede\" no menu Andar (M9m E7, D-385).");
            return true;
        }
    }
}
