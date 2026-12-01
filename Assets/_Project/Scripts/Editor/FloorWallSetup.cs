using MinersIdle.Game;
using MinersIdle.Presentation;
using MinersIdle.UI;
using UnityEditor;
using UnityEngine;

namespace MinersIdle.EditorTools
{
    /// <summary>
    /// M9m E7 (D-385): no DBG → Andar, "Parede na descida: sim/não" e "Quebrar parede" (<see cref="FloorWallDebug"/>),
    /// antes do Fechar. A folha da parede nas cores do bioma vai para o <c>DescentStage</c> pelo
    /// <see cref="CrystalSheetSetup.EnsureGroundInScene"/>. M9m A4 (D-393): "Parede de cristal: com terra" no mesmo menu.
    /// Idempotente.
    /// </summary>
    static class FloorWallSetup
    {
        const string ToggleName = "FloorWall";
        const string ToggleLabel = "Parede na descida: sim";
        const string BreakName = "BreakFloorWall";
        const string BreakLabel = "Quebrar parede";
        const string GroundName = "FloorWallGround";
        const string GroundLabel = "Parede de cristal: com terra";

        public static bool EnsureInScene()
        {
            var debugPanel = Object.FindAnyObjectByType<DebugPanel>(FindObjectsInactive.Include);
            var menu = debugPanel != null ? debugPanel.transform.Find("CaveMenu") : null;
            var grid = menu != null ? menu.Find("Content/Buttons") : null;
            var runner = Object.FindAnyObjectByType<MiningRunner>(FindObjectsInactive.Include);
            if (grid == null || runner == null) return false;
            if (grid.Find(ToggleName) != null) return EnsureGroundButton(grid, menu);

            var toggle = DebugPanelSetup.CreateButton(grid, ToggleName, ToggleLabel);
            var breakWall = DebugPanelSetup.CreateButton(grid, BreakName, BreakLabel);
            grid.Find("Close")?.SetAsLastSibling();

            var debug = menu.gameObject.AddComponent<FloorWallDebug>();
            GrayboxSetup.SetReferences(debug, ("runner", runner), ("wallToggle", toggle), ("breakWall", breakWall));
            Debug.Log("[Setup] Painel de debug: \"Parede na descida\" e \"Quebrar parede\" no menu Andar (M9m E7, D-385).");
            EnsureGroundButton(grid, menu);
            return true;
        }

        /// <summary>M9m A4 (D-393): "Parede de cristal: com terra/sem", depois do Quebrar parede.</summary>
        static bool EnsureGroundButton(Transform grid, Transform menu)
        {
            var debug = menu.GetComponent<FloorWallDebug>();
            var stage = Object.FindAnyObjectByType<DescentStage>(FindObjectsInactive.Include);
            if (debug == null || stage == null || grid.Find(GroundName) != null) return false;

            var ground = DebugPanelSetup.CreateButton(grid, GroundName, GroundLabel);
            var breakWall = grid.Find(BreakName);
            if (breakWall != null) ground.transform.SetSiblingIndex(breakWall.GetSiblingIndex() + 1);
            grid.Find("Close")?.SetAsLastSibling();
            GrayboxSetup.SetReferences(debug, ("groundToggle", ground), ("stage", stage));
            Debug.Log("[Setup] Painel de debug: \"Parede de cristal: com terra\" no menu Andar (M9m A4, D-393).");
            return true;
        }
    }
}
