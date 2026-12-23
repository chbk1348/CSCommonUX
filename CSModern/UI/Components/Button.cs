using System;
using UnityEngine;
using D = CSModernUX.CSModernDesign;

namespace CSModernUX
{
    /// <summary>단추 톤: 주(강조 면, 한 묶음에 하나) · 보통(놓인 면 한 단 + 선) · 지움(빨강 면) · 글(면 없음, 호버에만 옅은 면).</summary>
    public enum Tone { Primary, Neutral, Danger, Text }

    /// <summary>단추: 높이 40(작게 32) · 모서리 8 · 글 14 · 아이콘 18. 강조 색을 안 넘기면 모드 팔레트 색.</summary>
    public static class Button
    {
        /// <summary>HCompact = 줄 · 타일 안 단추 높이.</summary>
        public const float H = D.BtnH, HSmall = D.BtnSmallH, HCompact = 36f, PadX = D.BtnPadX, Gap = D.IconTextGap, Font = D.FontBody;
        const float EdgePad = 6f;

        /// <summary>글에 맞춘 너비. 글이 없으면 정사각.</summary>
        public static float Width(string icon, string label, bool small = false)
        {
            if (string.IsNullOrEmpty(label)) return small ? HSmall : H;
            return (small ? D.BtnSmallPadX : PadX) * 2f + Mathf.Ceil(Draw.TextWidth(label, Font)) + (string.IsNullOrEmpty(icon) ? 0f : D.IconM + Gap);
        }

        /// <summary>줄 가운데 cy · 왼쪽 x 에 글에 맞춘 단추(draw = false 면 재기만). 너비를 돌려줌.</summary>
        public static float At(float x, float cy, string icon, string label, string tip, Tone tone, Color? iconColor = null, bool enabled = true, Action click = null, bool draw = true, bool small = false, bool loading = false)
        {
            float w = Width(icon, label, small), h = small ? HSmall : H;
            if (draw) In(new Rect(x, Mathf.Round(cy - h * 0.5f), w, h), icon, label, tip, tone, iconColor, enabled, click, loading);
            return w;
        }

        /// <summary>주어진 칸에 단추. loading = 글 대신 스피너, 누름 안 받음.</summary>
        public static void In(Rect r, string icon, string label, string tip, Tone tone, Color? iconColor = null, bool enabled = true, Action click = null, bool loading = false)
        {
            if (Paint(r, label, tone, default, default, icon, enabled, false, tip, Surface.Kind.Card, D.IconM, iconColor, loading)) click?.Invoke();
        }

        /// <summary>아이콘만 단추. 누르면 true.</summary>
        public static bool Square(Rect r, string icon, string tip = null, Tone tone = Tone.Neutral, bool enabled = true, Color? iconColor = null) =>
            Paint(r, null, tone, default, default, icon, enabled, false, tip, Surface.Kind.Card, D.IconM, iconColor);

        /// <summary>면 · 글 색. on = 놓인 면. accent 가 투명(안 넘김)이면 모드 팔레트 색.</summary>
        public static void Colors(Tone tone, bool enabled, Color accent, Color onAccent, Surface.Kind on, out Color face, out Color ink, out bool line)
        {
            line = false;
            if (!enabled) { face = tone == Tone.Text ? Color.clear : Surface.Raise(on); ink = Pal.InkDim; return; }
            switch (tone)
            {
                case Tone.Primary:
                    bool own = accent.a > 0f;
                    face = own ? accent : Look.PastelFill;
                    ink = own ? onAccent : Look.PastelInk;
                    break;
                case Tone.Danger: face = Pal.SemBad; ink = Pal.OnSemBad; break;
                case Tone.Text: face = Color.clear; ink = Pal.InkSub; break;
                default: face = Surface.Raise(on); ink = Pal.InkTxt; line = true; break;
            }
        }

        /// <summary>단추를 그리고 눌러 떼면 true. label 이 비면 아이콘만(크기 iconSize). focus = 초점 링.</summary>
        public static bool Paint(Rect r, string label, Tone tone, Color accent, Color onAccent, string icon = null, bool enabled = true,
            bool focus = false, string tip = null, Surface.Kind on = Surface.Kind.Card, float iconSize = D.IconM, Color? iconInk = null, bool loading = false)
        {
            bool live = enabled && !loading;
            int key = Look.Key(r, "btn", label ?? icon);
            float pr = Look.Press(key, r, live);
            float hover = tone == Tone.Text ? CSModernAnim.Toward(key ^ 0x3c6ef372, live && Draw.Hover(r) ? 1f : 0f, 1f / D.DurFeedback) : 0f;
            if (Draw.Repaint)
            {
                Colors(tone, enabled, accent, onAccent, on, out Color face, out Color ink, out bool line);
                if (hover > 0.01f) face = Color.Lerp(face, Surface.Raise(on), hover);
                if (focus && enabled)
                {
                    float g = D.FocusRingGap + D.FocusRingW;
                    Draw.RoundOutline(new Rect(r.x - g, r.y - g, r.width + g * 2f, r.height + g * 2f), accent, D.RadiusCtrl + g, D.FocusRingW);
                }
                Draw.BeginScale(r.center, Look.PressScale(pr, D.PressScale));
                if (face.a > 0f) Draw.Round(r, face, D.RadiusCtrl);
                if (line) Draw.RoundOutline(r, Pal.Hairline, D.RadiusCtrl, 1f);
                bool hasLabel = !string.IsNullOrEmpty(label) && !loading, hasIcon = !string.IsNullOrEmpty(icon) && !loading;
                float iw = hasIcon ? (hasLabel ? D.IconM : iconSize) : 0f, gap = hasIcon && hasLabel ? Gap : 0f;
                float tw = hasLabel ? Mathf.Min(Mathf.Ceil(Draw.TextWidth(label, Font)), Mathf.Max(0f, r.width - EdgePad * 2f - iw - gap)) : 0f;
                float x = Mathf.Round(r.center.x - (iw + gap + tw) * 0.5f);
                if (hasLabel) Draw.TextFit(new Rect(x + iw + gap, r.y, tw + 2f, r.height), label, Font, ink);
                if (loading) Draw.Spinner(r.center, D.IconM * 0.5f - 1f, 2f, ink);
                Draw.EndScale();
                // 아이콘은 누름 배율 밖(크기 그대로)
                Color ic = iconInk.HasValue && enabled ? iconInk.Value : !hasLabel && tone == Tone.Neutral && enabled ? Pal.InkSub : ink;
                if (hasIcon) Draw.Icon(icon, new Rect(x, Mathf.Round(r.center.y - iw * 0.5f), iw, iw), ic, D.IconBox, D.IconLine);
            }
            CSModernToolbar.Tip(r, tip);
            return live && Draw.Button(r);
        }

        /// <summary>오른쪽 끝 right 에서 왼쪽으로 놓고 right 를 단추 왼쪽 − 8 로 옮김(꼬리 · 머리 단추 줄).</summary>
        public static bool AtRight(ref float right, float cy, string label, Tone tone, Color accent, Color onAccent, string icon = null, bool small = false,
            bool enabled = true, string tip = null, Surface.Kind on = Surface.Kind.Card)
        {
            float h = small ? HSmall : H, w = Width(icon, label, small);
            var r = new Rect(right - w, Mathf.Round(cy - h * 0.5f), w, h);
            right = r.x - D.BtnGap;
            return Paint(r, label, tone, accent, onAccent, icon, enabled, false, tip, on);
        }
    }

    /// <summary>글 링크: 글 14 → 오른쪽 화살표 16.</summary>
    public static class TextLink
    {
        public static float Width(string label) => Mathf.Ceil(Draw.TextWidth(label ?? "", D.FontBody)) + D.LinkGap + D.IconS;

        public static bool Paint(float x, float cy, string label, string tip = null)
        {
            var r = new Rect(x, Mathf.Round(cy - D.LineBody * 0.5f), Width(label), D.LineBody);
            float hover = CSModernAnim.Toward(Look.Key(r, "link", label), Draw.Hover(r) ? 1f : 0f, 1f / D.DurFeedback);
            if (Draw.Repaint)
            {
                Color ink = Color.Lerp(Pal.InkSub, Pal.InkTxt, hover);
                float tw = r.width - D.LinkGap - D.IconS;
                Draw.Text(new Rect(r.x, r.y, tw + 2f, r.height), label, D.FontBody, ink);
                Draw.Icon(Icons.Right, new Rect(r.x + tw + D.LinkGap, Mathf.Round(r.center.y - D.IconS * 0.5f), D.IconS, D.IconS), ink, D.IconBox, D.IconLine);
            }
            CSModernToolbar.Tip(r, tip);
            return Draw.Button(r);
        }
    }
}
