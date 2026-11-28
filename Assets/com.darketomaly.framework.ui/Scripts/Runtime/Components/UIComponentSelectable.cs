using System;
using Framework.Events;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Framework.UI
{
    [System.Serializable]
    public class TargetGraphic
    {
        public Graphic Graphic;
        public UIType Type;
        
        // Cache
        [NonSerialized]
        public TextMeshProUGUI Text;
    }
    
    [RequireComponent(typeof(SelectableEvents))]
    public class UIComponentSelectable : MonoBehaviour
    {
        public UISemantic m_Semantic;
        
        public TargetGraphic[] m_TargetGraphics;

        private SelectableEvents m_SelectableEvents;
        private Selectable m_selectable;
        
        private void Awake()
        {
            m_SelectableEvents = GetComponent<SelectableEvents>();
            
            m_selectable = GetComponent<Selectable>();
            m_selectable.targetGraphic = null;
        }

        private void OnEnable()
        {
            m_SelectableEvents.OnNormal += RefreshAnimated;
            m_SelectableEvents.OnHighlighted += RefreshAnimated;
            m_SelectableEvents.OnPressed += RefreshAnimated;
            m_SelectableEvents.OnSelected += RefreshAnimated;
            m_SelectableEvents.OnDisabled += RefreshAnimated;
            
            FrameworkEventsFactory.Subscribe(UIEvents.StyleManagerInitialized, OnManagerInitialized);
            FrameworkEventsFactory.Subscribe(UIEvents.OnThemeChanged, OnThemeChanged);
        }

        private void OnDisable()
        {
            m_SelectableEvents.OnNormal -= RefreshAnimated;
            m_SelectableEvents.OnHighlighted -= RefreshAnimated;
            m_SelectableEvents.OnPressed -= RefreshAnimated;
            m_SelectableEvents.OnSelected -= RefreshAnimated;
            m_SelectableEvents.OnDisabled -= RefreshAnimated;
            
            FrameworkEventsFactory.Unsubscribe(UIEvents.StyleManagerInitialized, OnManagerInitialized);
            FrameworkEventsFactory.Unsubscribe(UIEvents.OnThemeChanged, OnThemeChanged);
        }
        
        private void OnThemeChanged()
        {
            RefreshColor(false);
            UpdateFontSize();
        }
        
        private void OnManagerInitialized()
        {
            RefreshColor(true);
            UpdateFontSize();
        }
        
        private void RefreshAnimated()
        {
            RefreshColor(false);
            ApplyScaleAnimation();
        }

        private void RefreshColor(bool instant)
        {
            switch (m_SelectableEvents.CurrentState)
            {
                case SelectableState.Normal:
                    ApplyStateColor(block => block.normalColor, instant);
                    break;
                case SelectableState.Highlighted:
                    ApplyStateColor(block => block.highlightedColor, instant);
                    break;
                case SelectableState.Pressed:
                    ApplyStateColor(block => block.pressedColor, instant);
                    break;
                case SelectableState.Selected:
                    ApplyStateColor(block => block.selectedColor, instant);
                    break;
                case SelectableState.Disabled:
                    ApplyStateColor(block => block.disabledColor, instant);
                    break;
            }
        }

        private void ApplyScaleAnimation()
        {
            var state = m_SelectableEvents.CurrentState;
            var rt = m_selectable.transform as RectTransform;
                    
            UIStyleManager.UpdateScale(rt, state, m_Semantic);
        }
        
        private void ApplyStateColor(System.Func<ColorBlock, Color> colorSelector, bool instant)
        {
            if (m_TargetGraphics == null)
            {
                return;
            }
            
            foreach (var targetGraphic in m_TargetGraphics)
            {
                var graphic = targetGraphic.Graphic;
                var type = targetGraphic.Type;
        
                if (type.IsColorBlock())
                {
                    var colorBlock = UIStyleManager.GetColorBlock(type, m_Semantic);
                    var color = colorSelector(colorBlock);
                    UIStyleManager.UpdateGraphicColor(graphic, color, instant, m_Semantic);
                }
            }
        }

        private void UpdateFontSize()
        {
            foreach (var targetGraphic in m_TargetGraphics)
            {
                var graphic = targetGraphic.Graphic;
                var type = targetGraphic.Type;

                if (targetGraphic.Text == null)
                {
                    targetGraphic.Text = graphic.GetComponent<TextMeshProUGUI>();
                }

                if (targetGraphic.Text && type.IsText())
                {
                    UIStyleManager.UpdateTextSize(targetGraphic.Text, type, m_Semantic);
                }
            }
        }
        
        #if UNITY_EDITOR

        private void OnValidate()
        {
            if (!Application.isPlaying && !UnityEditor.EditorApplication.isPlayingOrWillChangePlaymode)
            {
                ApplyStateColor(block => block.normalColor, true);
                UpdateFontSize();
            }
        }
        
        #endif
    }
}