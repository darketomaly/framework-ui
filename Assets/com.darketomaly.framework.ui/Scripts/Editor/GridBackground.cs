using UnityEngine;
using UnityEngine.UIElements;

namespace Framework.UI.Editor
{
    internal class GridBackground : VisualElement
    {
        private Color m_MinorGridColor;
        private Color m_MajorGridColor;
        private bool m_ShowGrid = true;

        public bool ShowGrid
        {
            get => m_ShowGrid;
            set
            {
                if (m_ShowGrid != value)
                {
                    m_ShowGrid = value;
                    MarkDirtyRepaint();
                }
            }
        }

        public GridBackground()
        {
            generateVisualContent += OnGenerateVisualContent;
        }

        public void SetColors(Color baseColor, Color minorGrid, Color majorGrid)
        {
            style.backgroundColor = baseColor;
            m_MinorGridColor = minorGrid;
            m_MajorGridColor = majorGrid;
            MarkDirtyRepaint();
        }

        private void OnGenerateVisualContent(MeshGenerationContext mgc)
        {
            if (!m_ShowGrid) return;

            var rect = contentRect;
            if (rect.width <= 0 || rect.height <= 0) return;

            var painter = mgc.painter2D;
            float width = rect.width;
            float height = rect.height;

            const float spacing = 20f;
            const int majorStep = 5;
            const float majorSpacing = spacing * majorStep;

            float centerX = Mathf.Round(width * 0.5f);
            float centerY = Mathf.Round(height * 0.5f);

            painter.strokeColor = m_MinorGridColor;
            painter.lineWidth = 1f;
            painter.BeginPath();

            for (float x = centerX + spacing; x <= width; x += spacing)
            {
                if (Mathf.Abs(x - centerX) % majorSpacing < 0.1f) continue;
                painter.MoveTo(new Vector2(x, 0));
                painter.LineTo(new Vector2(x, height));
            }
            for (float x = centerX - spacing; x >= 0; x -= spacing)
            {
                if (Mathf.Abs(x - centerX) % majorSpacing < 0.1f) continue;
                painter.MoveTo(new Vector2(x, 0));
                painter.LineTo(new Vector2(x, height));
            }
            for (float y = centerY + spacing; y <= height; y += spacing)
            {
                if (Mathf.Abs(y - centerY) % majorSpacing < 0.1f) continue;
                painter.MoveTo(new Vector2(0, y));
                painter.LineTo(new Vector2(width, y));
            }
            for (float y = centerY - spacing; y >= 0; y -= spacing)
            {
                if (Mathf.Abs(y - centerY) % majorSpacing < 0.1f) continue;
                painter.MoveTo(new Vector2(0, y));
                painter.LineTo(new Vector2(width, y));
            }
            painter.Stroke();

            painter.strokeColor = m_MajorGridColor;
            painter.lineWidth = 1f;
            painter.BeginPath();

            for (float x = centerX; x <= width; x += majorSpacing)
            {
                painter.MoveTo(new Vector2(x, 0));
                painter.LineTo(new Vector2(x, height));
            }
            for (float x = centerX - majorSpacing; x >= 0; x -= majorSpacing)
            {
                painter.MoveTo(new Vector2(x, 0));
                painter.LineTo(new Vector2(x, height));
            }
            for (float y = centerY; y <= height; y += majorSpacing)
            {
                painter.MoveTo(new Vector2(0, y));
                painter.LineTo(new Vector2(width, y));
            }
            for (float y = centerY - majorSpacing; y >= 0; y -= majorSpacing)
            {
                painter.MoveTo(new Vector2(0, y));
                painter.LineTo(new Vector2(width, y));
            }
            painter.Stroke();
        }
    }
}
