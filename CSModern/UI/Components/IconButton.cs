using System;
using UnityEngine;
using D = CSModernUX.CSModernDesign;

namespace CSModernUX
{
    /// <summary>아이콘만 단추: 40 정사각 · 모서리 8. 평소 면 없음, 켜짐 = 고른 칸 면. tip = 툴팁이자 이름.</summary>
    public static class IconButton
    {
        public const float Size = D.BtnH;

        public static float At(float x, float cy, string icon, bool on, string tip, bool draw, Action click, Color? color = null, bool enabled = true)
        {
            if (!draw) return Size;
            var r = new Rect(x, Mathf.Round(cy - Size * 0.5f), Size, Size);
            if (Paint(r, icon, tip, on ? Tone.Neutral : Tone.Text, D.IconM, enabled, Surface.Kind.Card, on ? Pal.InkTxt : color)) click?.Invoke();
            return Size;
        }

        public static bool Paint(Rect r, string icon, string tip, Tone tone = Tone.Text, float iconSize = D.IconM, bool enabled = true,
            Surface.Kind on = Surface.Kind.Card, Color? iconInk = null, Color accent = default, Color onAccent = default) =>
            Button.Paint(r, null, tone, accent, onAccent, icon, enabled, false, tip, on, iconSize, iconInk);
    }
}
