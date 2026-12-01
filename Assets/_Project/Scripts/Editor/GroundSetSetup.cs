using System.IO;
using MinersIdle.Presentation;
using MinersIdle.UI;
using UnityEditor;
using UnityEngine;

namespace MinersIdle.EditorTools
{
    /// <summary>
    /// M9m E4 (D-382) e A1 (D-390): o chão e a parede do <c>ground_01_set</c> do Apellon nos andares 1–30, um tom por bioma.
    /// <list type="bullet">
    /// <item>O set importado como pixel art e legível (a faixa e a parede são montadas no jogo, pela linha do bioma).</item>
    /// <item>Os biomas 1, 2 e 3 ganham o set: a linha clara nos andares 1–10, a do meio nos 11–20 e a escura nos 21–30,
    /// sem escurecer andar a andar (D-390: "só muda a cada 10 andares"; o E4 trocava nos andares 4 e 8, com −3% por andar).
    /// Esses valores são garantidos a cada setup.</item>
    /// <item>Os biomas seguintes ficam como estão, com a luz de 73% do E4 (D-382).</item>
    /// <item>DBG → Câmera → "Chão: novo/antigo" (<see cref="GroundSetButton"/>).</item>
    /// </list>
    /// Idempotente.
    /// </summary>
    static class GroundSetSetup
    {
        internal const string SetPath = "Assets/_Project/Art/Tile/Ground/ground_01_set.png";
        /// <summary>M9m A1 (D-390): os biomas com o set, um tom cada (o claro nos andares 1–10, o médio nos 11–20, o escuro nos 21–30).</summary>
        const int GroundBiomes = 3;
        const int LevelsPerBiome = 10;
        /// <summary>O −3% por andar do E4 (D-382), que ficou só na luz dos biomas depois do set.</summary>
        const float LightStep = 0.03f;
        const string ButtonName = "GroundSet";
        const string ButtonLabel = "Chão: novo";

        /// <summary>A luz dos biomas depois do set (D-382: a do andar 10 do E4, 73%; continua do andar 31 em diante, D-390).</summary>
        internal static float LaterBiomesLight => 1f - LightStep * (LevelsPerBiome - 1);

        public static void EnsureAssets()
        {
            if (!File.Exists(SetPath)) return;
            int configured = CorridorArtSetup.Configure(SetPath, TextureWrapMode.Clamp);
            if (AssetImporter.GetAtPath(SetPath) is TextureImporter importer && !importer.isReadable)
            {
                importer.isReadable = true;
                importer.SaveAndReimport();
                configured = 1;
            }
            if (configured > 0) Debug.Log("[Setup] ground_01_set configurado (pixel art, legível) (M9m E4).");

            var set = AssetDatabase.LoadAssetAtPath<Texture2D>(SetPath);
            int changed = 0;
            for (int cave = 0; cave < BiomeArtSetup.CaveCount; cave++)
            {
                var biome = AssetDatabase.LoadAssetAtPath<BiomeDefinition>(BiomeArtSetup.BiomePath(cave));
                if (biome == null) continue;
                var so = new SerializedObject(biome);
                if (cave < GroundBiomes)
                {
                    // D-390: o set com a linha do bioma, sem o −3% por andar e com a luz inteira. Garante os valores (o E4 punha
                    // o set só no bioma 1, com a troca nos andares 4 e 8 e o −3%; os biomas 2 e 3 ficavam com 73%).
                    if (set == null) continue;
                    bool dirty = false;
                    var field = so.FindProperty("groundSet");
                    if (field.objectReferenceValue != set) { field.objectReferenceValue = set; dirty = true; }
                    var row = so.FindProperty("groundSetRow");
                    if (row.intValue != cave) { row.intValue = cave; dirty = true; }
                    var step = so.FindProperty("lightStepPerLevel");
                    if (!Mathf.Approximately(step.floatValue, 0f)) { step.floatValue = 0f; dirty = true; }
                    var full = so.FindProperty("light");
                    if (!Mathf.Approximately(full.floatValue, 1f)) { full.floatValue = 1f; dirty = true; }
                    if (!dirty) continue;
                }
                else
                {
                    var light = so.FindProperty("light");
                    if (!Mathf.Approximately(light.floatValue, 1f)) continue;
                    light.floatValue = LaterBiomesLight;
                }
                so.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(biome);
                changed++;
            }
            if (changed > 0)
            {
                AssetDatabase.SaveAssets();
                Debug.Log($"[Setup] Chão do ground_01_set nos andares 1–30, um tom por bioma, e a luz dos biomas seguintes: {changed} bioma(s) (M9m A1, D-390).");
            }
        }

        /// <summary>DBG → Câmera → "Chão: novo/antigo".</summary>
        public static bool EnsureInScene()
        {
            var stage = Object.FindAnyObjectByType<DescentStage>(FindObjectsInactive.Include);
            var panel = Object.FindAnyObjectByType<DescentCameraPanel>(FindObjectsInactive.Include);
            var buttons = panel != null ? panel.transform.Find("Content/Buttons") : null;
            if (stage == null || buttons == null || buttons.Find(ButtonName) != null) return false;

            var button = DebugPanelSetup.CreateButton(buttons, ButtonName, ButtonLabel);
            var toggle = button.gameObject.AddComponent<GroundSetButton>();
            GrayboxSetup.SetReferences(toggle, ("stage", stage), ("button", button),
                ("label", button.GetComponentInChildren<TMPro.TMP_Text>(true)));
            Debug.Log("[Setup] Botão \"Chão: novo/antigo\" no DBG → Câmera (M9m E4).");
            return true;
        }
    }
}
