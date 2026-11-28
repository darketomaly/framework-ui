using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Framework.UI
{
    public static class UIMenuITems
    {
        [MenuItem("GameObject/UI (Canvas)/Framework/Button", false, 2101)]
        private static void CreateFrameworkButton(MenuCommand menuCommand)
        {
            var parent = menuCommand.context as GameObject;

            var buttonGo = new GameObject("Button (Framework TMP)", typeof(RectTransform), typeof(Image), typeof(Button));
            GameObjectUtility.SetParentAndAlign(buttonGo, parent);
            Undo.RegisterCreatedObjectUndo(buttonGo, "Create Framework Button");
            buttonGo.SetActive(false);

            var buttonRect = buttonGo.GetComponent<RectTransform>();
            buttonRect.sizeDelta = new Vector2(180f, 40f);
            buttonRect.anchoredPosition = Vector2.zero;
            buttonRect.localScale = Vector3.one;

            var buttonImage = buttonGo.GetComponent<Image>();
            buttonImage.raycastTarget = true;
            buttonImage.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
            buttonImage.type = Image.Type.Sliced;

            var button = buttonGo.GetComponent<Button>();
            button.transition = Selectable.Transition.None;

            var textGo = new GameObject("Text (TMP)", typeof(RectTransform), typeof(TextMeshProUGUI));
            GameObjectUtility.SetParentAndAlign(textGo, buttonGo);

            var textRect = textGo.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = new Vector2(10f, 6f);
            textRect.offsetMax = new Vector2(-10f, -6f);
            textRect.localScale = Vector3.one;

            var text = textGo.GetComponent<TextMeshProUGUI>();
            text.text = "Button";
            text.alignment = TextAlignmentOptions.Center;
            text.raycastTarget = false;

            buttonGo.AddComponent<SelectableEvents>();
            var selectableComponent = buttonGo.AddComponent<UIComponentSelectable>();
            var so = new SerializedObject(selectableComponent);
            var targetsProp = so.FindProperty("m_TargetGraphics");
            if (targetsProp != null)
            {
                targetsProp.arraySize = 2;

                var bgEntry = targetsProp.GetArrayElementAtIndex(0);
                bgEntry.FindPropertyRelative("Graphic").objectReferenceValue = buttonImage;
                bgEntry.FindPropertyRelative("Type").intValue = (int)UIType.ButtonBackground;

                var textEntry = targetsProp.GetArrayElementAtIndex(1);
                textEntry.FindPropertyRelative("Graphic").objectReferenceValue = text;
                textEntry.FindPropertyRelative("Type").intValue = (int)UIType.ButtonText;

                so.ApplyModifiedPropertiesWithoutUndo();
            }
            buttonGo.SetActive(true);

            Selection.activeGameObject = buttonGo;
            EditorUtility.SetDirty(buttonGo);
            EditorUtility.SetDirty(textGo);
        }
    }
}