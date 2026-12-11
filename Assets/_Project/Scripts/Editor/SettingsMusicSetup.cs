using MinersIdle.Game;
using MinersIdle.UI;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace MinersIdle.EditorTools
{
    /// <summary>
    /// M10a E3 (D-428): a linha "Música" nos AJUSTES, logo abaixo da dos efeitos, com o mesmo deslizador de 5% em 5%. O
    /// texto vai para os <see cref="FeedbackTexts"/>. Idempotente.
    /// </summary>
    static partial class SettingsSetup
    {
        static bool EnsureMusicRow()
        {
            bool changed = false;
            var texts = AssetDatabase.LoadAssetAtPath<FeedbackTexts>(TextsPath);
            if (texts != null && string.IsNullOrEmpty(texts.SettingsMusicLabel))
            {
                var so = new SerializedObject(texts);
                so.FindProperty("settingsMusicLabel").stringValue = "Música";
                so.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(texts);
                AssetDatabase.SaveAssets();
                changed = true;
            }

            var view = Object.FindAnyObjectByType<SettingsScreen>(FindObjectsInactive.Include);
            if (view == null) return changed;
            var serialized = new SerializedObject(view);
            if (serialized.FindProperty("musicSlider").objectReferenceValue != null) return changed;
            var volume = serialized.FindProperty("volumeSlider").objectReferenceValue as Slider;
            var volumeRow = volume != null ? volume.transform.parent : null;
            var inset = volumeRow != null ? volumeRow.parent : null;
            if (inset == null) return changed;
            _font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(UiSkinSetup.GameFontPath);
            _numbers = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(UiSkinSetup.NumbersFontPath);

            var row = Block(inset, "Music", RowHeight);
            row.SetSiblingIndex(volumeRow.GetSiblingIndex() + 1);
            Icon(row, Load(Wood("icons/icon_sound_on")));
            var label = Label(row, 24f);
            var slider = VolumeSlider(row);
            var value = Text(row, "Value", RowNumber, AmberText, TextAlignmentOptions.MidlineRight, _numbers);
            value.margin = new Vector4(0f, 1f, RowPad, 0f);
            Stretch(value.rectTransform);

            GrayboxSetup.SetReferences(view, ("musicLabel", label), ("musicSlider", slider), ("musicValue", value));
            Debug.Log("[Setup] AJUSTES: a linha \"Música\" abaixo dos efeitos (M10a E3, D-428).");
            return true;
        }
    }
}
