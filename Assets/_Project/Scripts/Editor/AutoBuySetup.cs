using MinersIdle.Game;
using MinersIdle.UI;
using UnityEditor;
using UnityEngine;

namespace MinersIdle.EditorTools
{
    /// <summary>
    /// M9q E1 (D-417…D-421): no DBG → Loja, "Auto: liberar" e o botão da vez da compra automática
    /// (<see cref="AutoBuyDebug"/>), antes do Fechar. A grade da Loja tem 4 fileiras de 3: cabem. Idempotente.
    /// </summary>
    static class AutoBuySetup
    {
        const string UnlockName = "AutoUnlock", UnlockLabel = "Auto: liberar";
        const string BuyNowName = "AutoBuyNow", BuyNowLabel = "Auto: nada";

        public static bool EnsureInScene()
        {
            var debugPanel = Object.FindAnyObjectByType<DebugPanel>(FindObjectsInactive.Include);
            var menu = debugPanel != null ? debugPanel.transform.Find("ShopMenu") : null;
            var grid = menu != null ? menu.Find("Content/Buttons") : null;
            var runner = Object.FindAnyObjectByType<MiningRunner>(FindObjectsInactive.Include);
            if (grid == null || runner == null || grid.Find(UnlockName) != null) return false;

            var unlock = DebugPanelSetup.CreateButton(grid, UnlockName, UnlockLabel);
            var buyNow = DebugPanelSetup.CreateButton(grid, BuyNowName, BuyNowLabel);
            grid.Find("Close")?.SetAsLastSibling();

            var debug = menu.gameObject.AddComponent<AutoBuyDebug>();
            GrayboxSetup.SetReferences(debug, ("runner", runner), ("unlockButton", unlock), ("buyNowButton", buyNow));
            Debug.Log("[Setup] Painel de debug: \"Auto: liberar\" e a vez da compra automática no menu Loja (M9q E1).");
            return true;
        }
    }
}
