using System;
using UnityEngine;
using D = CSModernUX.CSModernDesign;

namespace CSModernUX
{
    /// <summary>값 올리고 내리기: 보통 단추 32 둘 + 값 글. 끝값이면 그쪽 단추 꺼짐.</summary>
    public static class Stepper
    {
        public const float Pad = 4f, Gap = 4f, ValueMinW = 76f;

        /// <summary>칸 r 안에 [−] 값 [+]. minus · plus 가 null 이면 그쪽 꺼짐, enabled = false 면 둘 다 꺼짐.</summary>
        public static void In(Rect r, string value, Action minus, Action plus, string minusTip = null, string plusTip = null, bool enabled = true, bool canMinus = true, bool canPlus = true)
        {
            float s = r.height - Pad * 2f, y = r.y + Pad;
            if (IconButton.Paint(new Rect(r.x + Pad, y, s, s), Icons.Minus, minusTip, Tone.Neutral, D.IconS, enabled && canMinus && minus != null)) minus();
            if (Draw.Repaint)
                Draw.TextFit(new Rect(r.x + Pad + s + Gap, r.y, Mathf.Max(0f, r.width - (Pad + s + Gap) * 2f), r.height), value, D.FontBody, enabled ? Pal.InkTxt : Pal.InkDim, false, TextAnchor.MiddleCenter);
            if (IconButton.Paint(new Rect(r.xMax - Pad - s, y, s, s), Icons.Plus, plusTip, Tone.Neutral, D.IconS, enabled && canPlus && plus != null)) plus();
        }

        public static float Width => D.StepperValueW + D.StepperGap + D.StepperBtn * 2f + D.StepperGap;

        /// <summary>오른쪽 끝 right 에 값 [−][+] 을 놓고 −1 · 0 · +1 을 돌려줌.</summary>
        public static int Paint(float right, float cy, string value, bool canMinus = true, bool canPlus = true, string minusTip = null, string plusTip = null, Surface.Kind on = Surface.Kind.Card)
        {
            float b = D.StepperBtn, y = Mathf.Round(cy - b * 0.5f);
            int d = 0;
            if (IconButton.Paint(new Rect(right - b, y, b, b), Icons.Plus, plusTip, Tone.Neutral, D.IconS, canPlus, on)) d = 1;
            if (IconButton.Paint(new Rect(right - b * 2f - D.StepperGap, y, b, b), Icons.Minus, minusTip, Tone.Neutral, D.IconS, canMinus, on)) d = -1;
            if (Draw.Repaint)
            {
                float vr = right - b * 2f - D.StepperGap * 2f;
                Draw.Num(new Rect(vr - D.StepperValueW, Mathf.Round(cy - D.LineBody * 0.5f), D.StepperValueW, D.LineBody), value, D.FontBody, Pal.InkTxt, TextAnchor.MiddleRight);
            }
            return d;
        }
    }
}
