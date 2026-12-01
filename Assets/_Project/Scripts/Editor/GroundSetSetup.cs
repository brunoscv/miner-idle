using System.IO;
using MinersIdle.Presentation;
using MinersIdle.UI;
using UnityEditor;
using UnityEngine;

namespace MinersIdle.EditorTools
{
    /// <summary>
    /// M9m E4 (D-382): o chão e a parede do <c>ground_01_set</c> do Apellon nos andares 1–10, e o escurecimento.
    /// <list type="bullet">
    /// <item>O set importado como pixel art e legível (a faixa e a parede são montadas no jogo, pela linha do andar).</item>
    /// <item>O bioma 1 ganha o set: a linha clara nos andares 1–3, a do meio nos 4–7, a escura nos 8–10, e −3% de luz por
    /// andar (o 10 com 73%).</item>
    /// <item>Os biomas seguintes ficam como estão, mas com a luz do andar 10 (73%): sem isso o 11 ficava mais claro que o
    /// 10 ("se o 11 ficar mais claro que o 10, ganha o mesmo fator").</item>
    /// <item>DBG → Câmera → "Chão: novo/antigo" (<see cref="GroundSetButton"/>).</item>
    /// </list>
    /// Só preenche o que falta: um bioma com set ou luz postos à mão fica. Idempotente.
    /// </summary>
    static class GroundSetSetup
    {
        internal const string SetPath = "Assets/_Project/Art/Tile/Ground/ground_01_set.png";
        const int GroundBiome = 0;
        const int LevelsPerBiome = 10;
        const float LightStep = 0.03f;
        const string ButtonName = "GroundSet";
        const string ButtonLabel = "Chão: novo";

        /// <summary>A luz do último andar do bioma 1, que os biomas seguintes herdam (D-382).</summary>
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
                if (cave == GroundBiome)
                {
                    var field = so.FindProperty("groundSet");
                    if (set == null || field.objectReferenceValue != null) continue;
                    field.objectReferenceValue = set;
                    so.FindProperty("lightStepPerLevel").floatValue = LightStep;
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
                Debug.Log($"[Setup] Chão do ground_01_set nos andares 1–10 e a luz dos biomas seguintes: {changed} bioma(s) (M9m E4, D-382).");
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
