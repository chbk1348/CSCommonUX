using System;
using UnityEngine;
using D = CSModernUX.CSModernDesign;

namespace CSModernUX
{
    /// <summary>칩: 높이 32 · 좌우 12 · 모서리 8 · 글 14. 고르는 칩(At · Filter)과 표시만 하는 칩(Status · Plain).</summary>
    public static class Chip
    {
        /// <summary>폭. dot = 앞에 상태 점.</summary>
        public static float Width(string label, bool dot) =>
            D.ChipPadX * 2f + Mathf.Ceil(Draw.TextWidth(label ?? "", D.FontBody)) + (dot ? D.Dot + D.IconTextGap : 0f);

        /// <summary>icon = 뒤에 ▾ · ✕. 고름(on)은 폭을 바꾸지 않음.</summary>
        public static float Width(string label, bool on, bool icon) => Width(label, false) + (icon ? D.ChipIconGap + D.ChipIcon : 0f);

        /// <summary>고르는 칩(draw = false 면 재기만). dropdown = ▾, clear = 고른 칩의 ✕. 폭을 돌려줌.</summary>
        public static float At(float x, float cy, string label, bool on, Action click, bool draw = true, string tip = null, bool dropdown = false, Action clear = null)
        {
            bool canClear = on && clear != null;
            float w = Width(label, on, canClear || dropdown);
            if (!draw) return w;
            var r = Row(x, cy, w);
            float t = Face(r, label, on);
            if (Draw.Repaint)
            {
                Color ink = Color.Lerp(Pal.InkSub, Pal.InkTxt, t);
                Draw.Text(new Rect(r.x + D.ChipPadX, r.y, Width(label, false) - D.ChipPadX * 2f, r.height), label, D.FontBody, ink, false, TextAnchor.MiddleCenter);
                if (canClear || dropdown)
                    Draw.Icon(canClear ? Icons.Close : Icons.Chevron, new Rect(r.xMax - D.ChipPadX - D.ChipIcon, Mathf.Round(cy - D.ChipIcon * 0.5f), D.ChipIcon, D.ChipIcon), ink, D.IconBox, D.IconLine);
            }
            CSModernToolbar.Tip(r, tip);
            // ✕ 자리를 먼저(칩 오른쪽 끝 · 아이콘보다 넓게)
            float hitW = D.ChipPadX + D.ChipIcon + D.ChipIconGap;
            if (canClear && Draw.Button(new Rect(r.xMax - hitW, r.y, hitW, r.height))) clear();
            else if (Draw.Button(r)) click?.Invoke();
            return w;
        }

        /// <summary>점이 붙을 수 있는 고르는 칩. 안 고른 칩을 눌러 떼면 clicked. 폭을 돌려줌.</summary>
        public static float Filter(float x, float cy, string label, bool on, Color? dot, out bool clicked)
        {
            var r = Row(x, cy, Width(label, dot.HasValue));
            float t = Face(r, label, on);
            if (Draw.Repaint)
            {
                float tx = r.x + D.ChipPadX;
                if (dot.HasValue)
                {
                    StatusDot.Paint(new Vector2(tx + D.Dot * 0.5f, r.center.y), on ? dot.Value : Pal.InkDim);
                    tx += D.Dot + D.IconTextGap;
                }
                Draw.Text(new Rect(tx, r.y, r.xMax - D.ChipPadX - tx, r.height), label, D.FontBody, Color.Lerp(Pal.InkSub, Pal.InkTxt, t), false, TextAnchor.MiddleCenter);
            }
            clicked = Draw.Button(r) && !on;
            return r.width;
        }

        /// <summary>상태 칩: 점 + 글. live = 점이 깜빡임. face = 놓인 면보다 한 단 밝은 면. w &gt; 0 이면 폭 고정.</summary>
        public static float Status(float x, float cy, string label, Color dot, bool live, Color face, float w = 0f)
        {
            if (w <= 0f) w = Width(label, true);
            if (!Draw.Repaint) return w;
            var r = Row(x, cy, w);
            Draw.Round(r, face, D.RadiusCtrl);
            float dx = r.x + D.ChipPadX, tx = dx + D.Dot + D.IconTextGap;
            StatusDot.Paint(new Vector2(dx + D.Dot * 0.5f, r.center.y), dot, live);
            Draw.Text(new Rect(tx, r.y, r.xMax - D.ChipPadX - tx, r.height), label, D.FontBody, Pal.InkTxt, false, TextAnchor.MiddleCenter);
            return w;
        }

        /// <summary>글만 있는 칩. w &gt; 0 이면 폭 고정.</summary>
        public static float Plain(float x, float cy, string label, Color face, Color ink, float w = 0f)
        {
            if (w <= 0f) w = Width(label, false);
            if (!Draw.Repaint) return w;
            var r = Row(x, cy, w);
            Draw.Round(r, face, D.RadiusCtrl);
            Draw.Text(r, label, D.FontBody, ink, false, TextAnchor.MiddleCenter);
            return w;
        }

        static Rect Row(float x, float cy, float w) => new(x, Mathf.Round(cy - D.ChipH * 0.5f), w, D.ChipH);

        /// <summary>고르는 칩의 면. 고른 정도 0 ~ 1 을 돌려줌.</summary>
        static float Face(Rect r, string label, bool on)
        {
            float t = CSModernAnim.Toward(Look.Key(r, "chip", label), on ? 1f : 0f, 1f / D.DurFeedback);
            if (Draw.Repaint && t < 0.99f) Draw.RoundOutline(r, Draw.Alpha(Pal.Hairline, 1f - t), D.RadiusCtrl, 1f);
            Segmented.Selected(r, D.RadiusCtrl, t);
            return t;
        }
    }
}
