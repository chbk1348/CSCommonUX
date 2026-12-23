using UnityEngine;
using D = CSModernUX.CSModernDesign;

namespace CSModernUX
{
    /// <summary>켜고 끄기: 40 × 24. 누르면 true(값은 부르는 쪽이 뒤집음). 강조 색을 안 넘기면 모드 팔레트 색.</summary>
    public static class Switch
    {
        public static bool In(Rect r, bool on, bool enabled = true) => In(r, on, default, default, enabled);

        public static bool In(Rect r, bool on, Color accent, Color onAccent, bool enabled = true, string tip = null)
        {
            if (accent.a <= 0f) { accent = Look.PastelStrong; onAccent = Look.Knob; }
            float t = D.Ease(CSModernAnim.Toward(Look.Key(r, "switch"), on ? 1f : 0f, 1f / D.DurFeedback));
            if (Draw.Repaint)
            {
                var b = new Rect(Mathf.Round(r.center.x - D.SwitchW * 0.5f), Mathf.Round(r.center.y - D.SwitchH * 0.5f), D.SwitchW, D.SwitchH);
                float rad = D.SwitchH * 0.5f, k = D.SwitchKnob * 0.5f;
                Draw.Round(b, Color.Lerp(Pal.GroundRaised, enabled ? accent : Pal.InkDim, t), rad);
                if (t < 0.99f) Draw.RoundOutline(b, Draw.Alpha(Pal.Hairline, 1f - t), rad, 1f);
                float cx = Mathf.Lerp(b.x + D.SwitchInset + k, b.xMax - D.SwitchInset - k, t);
                Draw.Dot(new Vector2(cx, b.center.y), k, Color.Lerp(enabled ? Pal.InkDim : Pal.ChartGray4, enabled ? onAccent : Pal.GroundPage, t));
            }
            CSModernToolbar.Tip(r, tip);
            return enabled && Draw.Button(r);
        }

        /// <summary>줄 오른쪽 끝 · 세로 가운데 칸.</summary>
        public static Rect At(Rect row) => new(row.xMax - D.SwitchW, Mathf.Round(row.center.y - D.SwitchH * 0.5f), D.SwitchW, D.SwitchH);
    }
}
