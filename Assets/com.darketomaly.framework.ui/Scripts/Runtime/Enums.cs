using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Framework.UI
{
    public enum UIType
    {
        // Colors (100–199)
        [Color, Text] Label1 = 100,
        [Color, Text] Label2,
        [Color, Text] Label3,
        [Color, Text] Header1, 
        [Color, Text] Header2,
        [Color, Text] Header3,
        [Color] Panel,
        [Color] PanelBorder,
        [Color] PanelSeparator,

        // ColorBlocks (200–299)
        [ColorBlock] ButtonBackground = 200,
        [ColorBlock] ButtonBorder,
        [ColorBlock, Text] ButtonText,
        [ColorBlock] ButtonIcon,
        
        [ColorBlock] ToggleBackground,
        [ColorBlock] ToggleBorder,
        [ColorBlock] ToggleText,
        [ColorBlock] ToggleIcon,
        
        [ColorBlock] ScrollbarBackground,
        [ColorBlock] ScrollbarHandle,

        // Sprites (300–399)
        [Sprite] Logo = 300
    }

    public static class UITypeExtensions
    {
        public static readonly IReadOnlyDictionary<UIType, Func<StyleSemanticEntry, Overridable<float>>> s_TextSizeSelectors
            = new Dictionary<UIType, Func<StyleSemanticEntry, Overridable<float>>>
            {
                [UIType.Label1]   = e => e.m_Label1FontSize,
                [UIType.Label2]   = e => e.m_Label2FontSize,
                [UIType.Label3]   = e => e.m_Label3FontSize,
                
                [UIType.Header1] = e => e.m_Header1FontSize,
                [UIType.Header2] = e => e.m_Header2FontSize,
                [UIType.Header3] = e => e.m_Header3FontSize,
                
                [UIType.ButtonText] = e => e.m_ButtonFontSize,
            };
        
        public static readonly IReadOnlyDictionary<UIType, Func<StyleSemanticEntry, Overridable<Sprite>>> s_SpriteSelectors
            = new Dictionary<UIType, Func<StyleSemanticEntry, Overridable<Sprite>>>
            {
                [UIType.Logo]   = e => e.m_Logo,
            };
        
        public static readonly IReadOnlyDictionary<UIType, Func<StyleSemanticEntry, Overridable<Color>>> s_ColorSelectors
            = new Dictionary<UIType, Func<StyleSemanticEntry, Overridable<Color>>>
            {
                [UIType.Label1]   = e => e.m_Label1Color,
                [UIType.Label2]   = e => e.m_Label2Color,
                [UIType.Label3]   = e => e.m_Label3Color,
                
                [UIType.Header1]   = e => e.m_Header1Color,
                [UIType.Header2]   = e => e.m_Header2Color,
                [UIType.Header3]   = e => e.m_Header3Color,
                
                [UIType.Panel]   = e => e.m_PanelColor,
                [UIType.PanelBorder]   = e => e.m_PanelBorderColor,
                [UIType.PanelSeparator]   = e => e.m_PanelSeparatorColor,
            };
        
        public static readonly IReadOnlyDictionary<UIType, Func<StyleSemanticEntry, Overridable<ColorBlock>>> s_ColorBlockSelectors
            = new Dictionary<UIType, Func<StyleSemanticEntry, Overridable<ColorBlock>>>
            {
                [UIType.ButtonBackground]   = e => e.m_ButtonColorBlock,
                [UIType.ButtonBorder]   = e => e.m_ButtonBorderColorBlock,
                [UIType.ButtonText]   = e => e.m_ButtonTextColorBlock,
                [UIType.ButtonIcon]   = e => e.m_ButtonIconColorBlock,
                
                [UIType.ToggleBackground]   = e => e.m_ToggleColorBlock,
                [UIType.ToggleBorder]   = e => e.m_ToggleBorderColorBlock,
                [UIType.ToggleText]   = e => e.m_ToggleTextColorBlock,
                [UIType.ToggleIcon]   = e => e.m_ToggleIconColorBlock,
                
                [UIType.ScrollbarBackground]   = e => e.m_ScrollbarBackgroundColorBlock,
                [UIType.ScrollbarHandle]   = e => e.m_ScrollbarHandleColorBlock,
            };
        
        public static bool IsColor(this UIType type) => type.HasAttribute<ColorAttribute>();

        public static bool IsColorBlock(this UIType type) => type.HasAttribute<ColorBlockAttribute>();
        
        public static bool IsSprite(this UIType type) =>  type.HasAttribute<SpriteAttribute>();

        public static bool IsText(this UIType type) =>  type.HasAttribute<TextAttribute>();
        
        private static bool HasAttribute<T>(this UIType type) where T : Attribute
                {
                    // Get the field info for the specific enum value
                    var field = typeof(UIType).GetField(type.ToString());
                
                    if (field == null)
                    {
                        return false;
                    }
        
                    // Check if the attribute is defined on that field
                    return Attribute.IsDefined(field, typeof(T));
                }
    }
    
    public enum UIEvents
    {
        StyleManagerInitialized,
        OnThemeChanged
    }
    
    [AttributeUsage(AttributeTargets.Field)]
    public class ColorAttribute : PropertyAttribute { }
    
    [AttributeUsage(AttributeTargets.Field)]
    public class ColorBlockAttribute : PropertyAttribute { }
    
    [AttributeUsage(AttributeTargets.Field)]
    public class SpriteAttribute : PropertyAttribute { }
    
    [AttributeUsage(AttributeTargets.Field)]
    public class TextAttribute : PropertyAttribute { }
}