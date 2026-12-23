using UnityEngine;
using D = CSModernUX.CSModernDesign;

namespace CSModernUX
{
    /// <summary>여럿 고르기 칸: 18 · 모서리 4. 누르는 칸은 r 전체 — 부르는 쪽이 줄보다 먼저 부를 것.</summary>
    public static class Check
    {
        public const float Size = D.CheckBox;

        public static bool In(Rect r, bool on, bool enabled = true) => In(r, on, Surface.Kind.Card, enabled);

        /// <summary>kind = 놓인 면.</summary>
        public static bool In(Rect r, bool on, Surface.Kind kind, bool enabled = true, string tip = null)
        {
            if (Draw.Repaint)
            {
                var box = At(r.center.x - Size * 0.5f, r.center.y);
                if (on)
                {
                    Draw.Round(box, enabled ? Pal.InkTxt : Pal.InkDim, D.RadiusTag);
                    Draw.Icon(Icons.Done, new Rect(box.center.x - D.IconS * 0.5f, box.center.y - D.IconS * 0.5f, D.IconS, D.IconS), Pal.GroundDeep, D.IconBox, D.IconLine);
                }
                else Draw.Box(box, Surface.Raise(kind), Pal.Hairline, D.RadiusTag);
            }
            CSModernToolbar.Tip(r, tip);
            return enabled && Draw.Button(r);
        }

        /// <summary>왼쪽 x · 세로 가운데 cy 의 상자 칸.</summary>
        public static Rect At(float x, float cy) => new(Mathf.Round(x), Mathf.Round(cy - Size * 0.5f), Size, Size);
    }
}
