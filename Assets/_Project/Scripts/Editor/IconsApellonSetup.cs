using System.Collections.Generic;
using System.IO;
using MinersIdle.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace MinersIdle.EditorTools
{
    /// <summary>
    /// M9m E1 (plano aprovado em 2026-12-01, D-379): os ícones das lascas do Apellon de 23/11 no lugar dos antigos, em
    /// todo lugar onde eles aparecem: o <c>icon_crystal_2</c> (lascas) no lugar do <c>icon_crystal</c> e o
    /// <c>icon_crystal_red_2</c> (lascas vermelhas) no lugar do <c>icon_crystal_red</c>. Troca toda referência ao sprite
    /// antigo na cena aberta, nos prefabs de <c>Prefabs/</c> e nos dados de <c>Data/</c> (o catálogo dos bônus usa o
    /// cristal na carta LASCAS). Os setups de antes continuam criando com os antigos; este roda por último e troca. O
    /// <c>icon_crystal</c> continua no projeto: o <see cref="CrystalArtSetup"/> ainda tira dele os cristais antigos da fila.
    /// Também põe o botão "Ícones: novos/antigos" no DBG → Câmera (<see cref="IconSwapButton"/>). Idempotente.
    /// </summary>
    static class IconsApellonSetup
    {
        internal const string CrystalOldPath = "Assets/_Project/Art/Crystals/icon_crystal.png";
        internal const string CrystalNewPath = "Assets/_Project/Art/Crystals/icon_crystal_2.png";
        internal const string RedOldPath = "Assets/_Project/Art/UI/icon_crystal_red.png";
        internal const string RedNewPath = "Assets/_Project/Art/UI/icon_crystal_red_2.png";
        const string PrefabFolder = "Assets/_Project/Prefabs";
        const string DataFolder = "Assets/_Project/Data";
        const string ButtonName = "IconSwap";
        const string ButtonLabel = "Ícones: novos";

        public static bool EnsureInScene()
        {
            if (!File.Exists(CrystalNewPath) || !File.Exists(RedNewPath)) return false;
            UiSkinSetup.ConfigureSprite(CrystalNewPath, Vector4.zero);
            UiSkinSetup.ConfigureSprite(RedNewPath, Vector4.zero);
            var pairs = Pairs();
            if (pairs.Count == 0) return false;

            int assets = ReplaceInAssets(pairs);
            int scene = ReplaceInScene(pairs);
            if (assets + scene > 0)
                Debug.Log($"[Setup] Ícones das lascas do Apellon: {scene} na cena, {assets} em prefabs e dados (M9m E1).");
            return EnsureButton(pairs) | scene > 0;
        }

        static Dictionary<Object, Object> Pairs()
        {
            var pairs = new Dictionary<Object, Object>();
            Add(pairs, CrystalOldPath, CrystalNewPath);
            Add(pairs, RedOldPath, RedNewPath);
            return pairs;
        }

        static void Add(Dictionary<Object, Object> pairs, string oldPath, string newPath)
        {
            var from = AssetDatabase.LoadAssetAtPath<Sprite>(oldPath);
            var to = AssetDatabase.LoadAssetAtPath<Sprite>(newPath);
            if (from != null && to != null) pairs[from] = to;
        }

        /// <summary>Troca, num objeto, toda referência a um sprite antigo pelo novo. Devolve quantas trocou.</summary>
        static int Replace(Object target, Dictionary<Object, Object> pairs)
        {
            if (target == null) return 0;
            var so = new SerializedObject(target);
            var it = so.GetIterator();
            int count = 0;
            while (it.Next(true))
            {
                if (it.propertyType != SerializedPropertyType.ObjectReference || it.objectReferenceValue == null) continue;
                if (!pairs.TryGetValue(it.objectReferenceValue, out var to)) continue;
                it.objectReferenceValue = to;
                count++;
            }
            if (count > 0)
            {
                so.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(target);
            }
            return count;
        }

        static int ReplaceInScene(Dictionary<Object, Object> pairs)
        {
            int count = 0;
            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            foreach (var root in scene.GetRootGameObjects())
                foreach (var component in root.GetComponentsInChildren<Component>(true))
                    if (!(component is IconSwapButton)) count += Replace(component, pairs); // o botão guarda os dois de propósito
            return count;
        }

        /// <summary>Prefabs e dados que citam um dos sprites antigos (pelo guid no arquivo, para não abrir todos).</summary>
        static int ReplaceInAssets(Dictionary<Object, Object> pairs)
        {
            var guids = new List<string>();
            foreach (var from in pairs.Keys) guids.Add(AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(from)));

            int count = 0;
            foreach (var guid in AssetDatabase.FindAssets("t:Prefab", new[] { PrefabFolder }))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                if (!Mentions(path, guids)) continue;
                var root = PrefabUtility.LoadPrefabContents(path);
                try
                {
                    int changed = 0;
                    foreach (var component in root.GetComponentsInChildren<Component>(true)) changed += Replace(component, pairs);
                    if (changed > 0) PrefabUtility.SaveAsPrefabAsset(root, path);
                    count += changed;
                }
                finally
                {
                    PrefabUtility.UnloadPrefabContents(root);
                }
            }
            foreach (var guid in AssetDatabase.FindAssets("t:ScriptableObject", new[] { DataFolder }))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                if (!Mentions(path, guids)) continue;
                foreach (var asset in AssetDatabase.LoadAllAssetsAtPath(path)) count += Replace(asset, pairs);
            }
            if (count > 0) AssetDatabase.SaveAssets();
            return count;
        }

        static bool Mentions(string path, List<string> guids)
        {
            string text;
            try { text = File.ReadAllText(path); }
            catch (IOException) { return false; }
            foreach (var guid in guids)
                if (text.Contains(guid)) return true;
            return false;
        }

        /// <summary>DBG → Câmera → "Ícones: novos/antigos".</summary>
        static bool EnsureButton(Dictionary<Object, Object> pairs)
        {
            var panel = Object.FindAnyObjectByType<DescentCameraPanel>(FindObjectsInactive.Include);
            var buttons = panel != null ? panel.transform.Find("Content/Buttons") : null;
            if (buttons == null || buttons.Find(ButtonName) != null) return false;

            var button = DebugPanelSetup.CreateButton(buttons, ButtonName, ButtonLabel);
            var swap = button.gameObject.AddComponent<IconSwapButton>();
            var so = new SerializedObject(swap);
            so.FindProperty("button").objectReferenceValue = button;
            so.FindProperty("label").objectReferenceValue = button.GetComponentInChildren<TMPro.TMP_Text>(true);
            var list = so.FindProperty("pairs");
            list.arraySize = pairs.Count;
            int i = 0;
            foreach (var pair in pairs)
            {
                var element = list.GetArrayElementAtIndex(i++);
                element.FindPropertyRelative("oldSprite").objectReferenceValue = pair.Key;
                element.FindPropertyRelative("newSprite").objectReferenceValue = pair.Value;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
            Debug.Log("[Setup] Botão \"Ícones: novos/antigos\" no DBG → Câmera (M9m E1).");
            return true;
        }
    }
}
