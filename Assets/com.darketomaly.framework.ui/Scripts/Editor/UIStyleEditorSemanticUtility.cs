using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Framework.UI.Editor
{
    internal static class UIStyleEditorSemanticUtility
    {
        public static UISemantic GetDefaultSemanticAsset()
        {
            var sem = Resources.Load<UISemantic>("Semantics/Default");
            if (sem != null) return sem;

            sem = AssetDatabase.LoadAssetAtPath<UISemantic>("Packages/com.darketomaly.framework.ui/Resources/Semantics/Default.asset");
            if (sem != null) return sem;

            sem = AssetDatabase.LoadAssetAtPath<UISemantic>("Assets/com.darketomaly.framework.ui/Resources/Semantics/Default.asset");
            if (sem != null) return sem;

            string[] guids = AssetDatabase.FindAssets("Default t:UISemantic");
            foreach (var guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var loaded = AssetDatabase.LoadAssetAtPath<UISemantic>(path);
                if (loaded != null && (loaded.name == "Default" || loaded.Name == "Default"))
                {
                    return loaded;
                }
            }

            guids = AssetDatabase.FindAssets("t:UISemantic");
            foreach (var guid in guids)
            {
                var loaded = AssetDatabase.LoadAssetAtPath<UISemantic>(AssetDatabase.GUIDToAssetPath(guid));
                if (loaded != null) return loaded;
            }

            return null;
        }

        public static void EnsureDefaultSemantic(UIStyle style)
        {
            if (style == null) return;
            if (style.m_StyleSemantics == null)
            {
                style.m_StyleSemantics = new List<StyleSemanticEntry>();
            }

            var defaultSem = GetDefaultSemanticAsset();
            if (style.m_StyleSemantics.Count == 0)
            {
                var entry = new StyleSemanticEntry
                {
                    Semantic = defaultSem
                };
                EnsureEntryFieldsNotNull(entry);
                style.m_StyleSemantics.Add(entry);
                EditorUtility.SetDirty(style);
            }
            else
            {
                bool hasDefault = false;
                for (int i = 0; i < style.m_StyleSemantics.Count; i++)
                {
                    if (style.m_StyleSemantics[i] == null)
                    {
                        style.m_StyleSemantics[i] = new StyleSemanticEntry { Semantic = defaultSem };
                        EditorUtility.SetDirty(style);
                    }
                    EnsureEntryFieldsNotNull(style.m_StyleSemantics[i]);

                    if (style.m_StyleSemantics[i].Semantic == defaultSem)
                    {
                        hasDefault = true;
                        if (i != 0)
                        {
                            var entry = style.m_StyleSemantics[i];
                            style.m_StyleSemantics.RemoveAt(i);
                            style.m_StyleSemantics.Insert(0, entry);
                            EditorUtility.SetDirty(style);
                        }
                        break;
                    }
                }

                if (!hasDefault)
                {
                    if (style.m_StyleSemantics[0].Semantic == null)
                    {
                        style.m_StyleSemantics[0].Semantic = defaultSem;
                        EnsureEntryFieldsNotNull(style.m_StyleSemantics[0]);
                    }
                    else
                    {
                        var entry = new StyleSemanticEntry { Semantic = defaultSem };
                        EnsureEntryFieldsNotNull(entry);
                        style.m_StyleSemantics.Insert(0, entry);
                    }
                    EditorUtility.SetDirty(style);
                }
            }

            var so = new SerializedObject(style);
            var parentProp = so.FindProperty("m_ParentStyle");
            if (parentProp?.objectReferenceValue is UIStyle parent && parent != style)
            {
                EnsureDefaultSemantic(parent);
            }
        }

        public static void EnsureEntryFieldsNotNull(StyleSemanticEntry entry)
        {
            if (entry == null) return;
            var fields = typeof(StyleSemanticEntry).GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
            foreach (var field in fields)
            {
                if (field.Name == "Semantic") continue;
                var val = field.GetValue(entry);
                if (val == null)
                {
                    var instance = System.Activator.CreateInstance(field.FieldType);
                    field.SetValue(entry, instance);
                }
            }
        }

        public static List<UISemantic> FindAllSemanticAssets()
        {
            var list = new List<UISemantic>();
            var set = new HashSet<UISemantic>();

            var guids = AssetDatabase.FindAssets("t:UISemantic");
            foreach (var guid in guids)
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var sem = AssetDatabase.LoadAssetAtPath<UISemantic>(path);
                if (sem != null && set.Add(sem))
                {
                    list.Add(sem);
                }
            }

            return list;
        }

        public static StyleSemanticEntry CloneSemanticEntry(StyleSemanticEntry source, UISemantic newSemantic)
        {
            if (source == null) return new StyleSemanticEntry { Semantic = newSemantic };

            var copy = new StyleSemanticEntry { Semantic = newSemantic };
            var fields = typeof(StyleSemanticEntry).GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
            foreach (var field in fields)
            {
                if (field.Name == "Semantic") continue;

                var srcVal = field.GetValue(source);
                if (srcVal == null) continue;

                var overridableType = srcVal.GetType();
                var destOverridable = System.Activator.CreateInstance(overridableType);

                var isOverriddenField = overridableType.GetField("IsOverriden", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                    ?? overridableType.GetField("IsOverridden", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                var valField = overridableType.GetField("Value", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

                if (isOverriddenField != null)
                {
                    isOverriddenField.SetValue(destOverridable, false);
                }

                if (valField != null)
                {
                    valField.SetValue(destOverridable, valField.GetValue(srcVal));
                }

                field.SetValue(copy, destOverridable);
            }

            return copy;
        }
    }
}
