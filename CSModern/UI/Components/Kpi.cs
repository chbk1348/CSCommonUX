using UnityEngine;
using D = CSModernUX.CSModernDesign;

namespace CSModernUX
{
    /// <summary>
    /// 지표 칸: 라벨 12 → 숫자 28 굵게 → 보조 12. 숫자 강조색은 화면에서 하나만.
    /// </summary>
    public static class Kpi
    {
        /// <summary>칸 높이(내용으로 정해짐) = 16 + 16 + 4 + 36 + 4 + 16 + 16.</summary>
        public const float H = D.KpiPadY * 2f + D.LineCaption * 2f + D.KpiGap * 2f + D.LineNumber;

        /// <summary>한 줄(row)을 cols 열(기본 4) · 사이 16 으로 나눈 i 번째 칸(높이는 row 그대로).</summary>
        public static Rect Col(Rect row, int i, int cols = D.KpiCols)
        {
            cols = Mathf.Max(1, cols);
            float w = (row.width - D.KpiColGap * (cols - 1)) / cols;
            return new Rect(row.x + (w + D.KpiColGap) * i, row.y, w, row.height);
        }

        /// <summary>KPI 칸(숫자 InkTxt). tip = 툴팁 한 줄(없으면 null).</summary>
        public static void Cell(Rect r, string label, string value, string sub = null, string tip = null) => Cell(r, label, value, sub, Pal.InkTxt, tip);

        /// <summary>KPI 칸 — 숫자 색을 줌(강조할 칸 하나만 시리즈 강조색).</summary>
        public static void Cell(Rect r, string label, string value, string sub, Color valueInk, string tip = null)
        {
            if (Draw.Repaint)
            {
                Surface.Frame(r, Surface.Kind.Card);
                float x = r.x + D.KpiPadX, w = r.width - D.KpiPadX * 2f, y = r.y + D.KpiPadY;
                Draw.Text(new Rect(x, y, w, D.LineCaption), label, D.FontCaption, Pal.InkDim);
                y += D.LineCaption + D.KpiGap;
                Draw.Num(new Rect(x, y, w, D.LineNumber), value, D.FontNumber, valueInk, TextAnchor.MiddleLeft);
                y += D.LineNumber + D.KpiGap;
                Draw.Num(new Rect(x, y, w, D.LineCaption), sub, D.FontCaption, Pal.InkDim, TextAnchor.MiddleLeft);
            }
            if (tip != null) CSModernToolbar.Tip(r, tip);
        }
    }
}
