using UnityEngine;
using D = CSModernUX.CSModernDesign;

namespace CSModernUX
{
    /// <summary>말풍선: 글 12 · 모서리 8. 가리키는 칸 아래(화면 밖이면 위), 긴 글은 폭 300 에서 줄바꿈.</summary>
    public static class Tooltip
    {
        const float MaxW = 300f, PadY = 8f;
        static string floatTip;
        static float floatSince, floatSeen;

        public static void Draw(Rect anchor, string text)
        {
            if (!CSModernUX.Draw.Repaint || string.IsNullOrEmpty(text)) return;
            float tw = Mathf.Min(MaxW - D.TipPadX * 2f, Mathf.Ceil(CSModernUX.Draw.TextWidth(text, D.FontCaption)) + 2f);
            float w = tw + D.TipPadX * 2f, h = Mathf.Max(D.TipH, Mathf.Ceil(CSModernUX.Draw.TextHeight(text, D.FontCaption, tw)) + PadY * 2f);
            float x = Mathf.Clamp(Mathf.Round(anchor.center.x - w * 0.5f), D.Step8, CSModernUX.Draw.Width - w - D.Step8);
            bool above = anchor.yMax + D.TipGap + h > CSModernUX.Draw.Height - D.Step8;
            var r = new Rect(x, above ? anchor.y - D.TipGap - h : anchor.yMax + D.TipGap, w, h);
            CSModernUX.Draw.Box(r, Pal.GroundRaised, Pal.Hairline, D.RadiusCtrl);
            CSModernUX.Draw.Text(new Rect(r.x + D.TipPadX, r.y, tw, h), text, D.FontCaption, Pal.InkTxt, false, TextAnchor.MiddleLeft, true);
        }

        /// <summary>창 밖(게임 화면 위 런처 등) 말풍선: anchor 위에 0.4초 머물면 바로 그림. OnGUI 맨 끝에서 부름.</summary>
        public static void Float(Rect anchor, string text, bool show = true)
        {
            if (!show || string.IsNullOrEmpty(text) || !CSModernUX.Draw.Hover(anchor) || CSModernUX.Draw.Holding) return;
            float now = Time.unscaledTime;
            if (text != floatTip || now - floatSeen > 0.1f) { floatTip = text; floatSince = now; }
            floatSeen = now;
            if (now - floatSince >= D.TipDelay) Draw(anchor, text);
        }
    }
}
