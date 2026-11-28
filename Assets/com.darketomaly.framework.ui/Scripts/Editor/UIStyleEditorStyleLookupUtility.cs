using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Framework.UI.Editor
{
    internal static class UIStyleEditorStyleLookupUtility
    {
        public static List<UIStyle> FindAllStyleAssets()
        {
            var list = new List<UIStyle>();
            var set = new HashSet<UIStyle>();

            var guids = AssetDatabase.FindAssets("t:UIStyle");
            foreach (var guid in guids)
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var style = AssetDatabase.LoadAssetAtPath<UIStyle>(path);
                if (style != null && set.Add(style))
                {
                    list.Add(style);
                }
            }

            if (list.Count == 0)
            {
                var resStyles = Resources.LoadAll<UIStyle>("");
                if (resStyles != null)
                {
                    foreach (var s in resStyles)
                    {
                        if (s != null && set.Add(s)) list.Add(s);
                    }
                }
            }

            list.Sort((a, b) => string.Compare(a.name, b.name, StringComparison.OrdinalIgnoreCase));
            return list;
        }

        public static string GetStyleDisplayName(UIStyle style, List<UIStyle> allStyles)
        {
            if (style == null) return "None";
            bool duplicate = false;
            for (int i = 0; i < allStyles.Count; i++)
            {
                if (allStyles[i] != style && allStyles[i].name == style.name)
                {
                    duplicate = true;
                    break;
                }
            }

            if (!duplicate) return style.name;

            string path = AssetDatabase.GetAssetPath(style);
            return $"{style.name} ({path})";
        }

        public static bool WouldCauseCircularInheritance(UIStyle candidate, UIStyle target)
        {
            if (candidate == null || target == null) return false;
            if (candidate == target) return true;

            var visited = new HashSet<UIStyle> { candidate };
            var current = candidate;

            while (current != null)
            {
                var so = new SerializedObject(current);
                var parent = so.FindProperty("m_ParentStyle")?.objectReferenceValue as UIStyle;
                if (parent == target) return true;
                if (parent == null || !visited.Add(parent)) break;
                current = parent;
            }

            return false;
        }
    }
}
