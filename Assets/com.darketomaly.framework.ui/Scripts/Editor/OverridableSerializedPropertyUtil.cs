using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Framework.UI.Editor
{
    internal static class OverridableSerializedPropertyUtil
    {
        public static SerializedProperty Find(
            SerializedProperty entryProp,
            SerializedObject serializedObject,
            string propertyPath)
        {
            return entryProp?.FindPropertyRelative(propertyPath) ?? serializedObject?.FindProperty(propertyPath);
        }

        public static SerializedProperty GetOverrideFlagProperty(SerializedProperty prop)
        {
            return prop?.FindPropertyRelative("IsOverriden") ?? prop?.FindPropertyRelative("IsOverridden");
        }

        public static SerializedProperty GetValueProperty(SerializedProperty prop)
        {
            return prop?.FindPropertyRelative("Value") ?? prop;
        }

        public static void SetOverrideFlag(SerializedProperty prop, bool isOverridden)
        {
            var overrideProp = GetOverrideFlagProperty(prop);
            if (overrideProp != null)
            {
                overrideProp.boolValue = isOverridden;
            }
        }

        public static ColorBlock ReadColorBlockOrDefault(SerializedProperty prop)
        {
            var valueProp = GetValueProperty(prop);
            if (valueProp == null) return default;

            var cb = new ColorBlock();
            var n = valueProp.FindPropertyRelative("m_NormalColor"); if (n != null) cb.normalColor = n.colorValue;
            var h = valueProp.FindPropertyRelative("m_HighlightedColor"); if (h != null) cb.highlightedColor = h.colorValue;
            var p = valueProp.FindPropertyRelative("m_PressedColor"); if (p != null) cb.pressedColor = p.colorValue;
            var s = valueProp.FindPropertyRelative("m_SelectedColor"); if (s != null) cb.selectedColor = s.colorValue;
            var d = valueProp.FindPropertyRelative("m_DisabledColor"); if (d != null) cb.disabledColor = d.colorValue;
            cb.colorMultiplier = 1f;
            cb.fadeDuration = 0.2f;
            return cb;
        }

        public static void WriteColorBlock(
            SerializedProperty prop,
            Color normal,
            Color highlighted,
            Color pressed,
            Color selected,
            Color disabled)
        {
            var valueProp = GetValueProperty(prop);
            if (valueProp == null) return;

            var n = valueProp.FindPropertyRelative("m_NormalColor"); if (n != null) n.colorValue = normal;
            var h = valueProp.FindPropertyRelative("m_HighlightedColor"); if (h != null) h.colorValue = highlighted;
            var p = valueProp.FindPropertyRelative("m_PressedColor"); if (p != null) p.colorValue = pressed;
            var s = valueProp.FindPropertyRelative("m_SelectedColor"); if (s != null) s.colorValue = selected;
            var d = valueProp.FindPropertyRelative("m_DisabledColor"); if (d != null) d.colorValue = disabled;
            var m = valueProp.FindPropertyRelative("m_ColorMultiplier"); if (m != null) m.floatValue = 1f;
            var f = valueProp.FindPropertyRelative("m_FadeDuration"); if (f != null) f.floatValue = 0.2f;
        }
    }
}
