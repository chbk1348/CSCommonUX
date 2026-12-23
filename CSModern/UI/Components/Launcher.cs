using System;
using UnityEngine;
using D = CSModernUX.CSModernDesign;

namespace CSModernUX
{
    /// <summary>3.5 확인 줄(일정 모달 · 이적 안내): 44 · r8 · 놓인 면 한 단 · 좌우 16 · 점 8 → 8 → 글 14 InkTxt(한 줄 — 넘치면 문구를 줄임). 점 = SemGood · SemWarn.</summary>
    public static class Notice
    {
        public static void Paint(Rect r, Color dot, string text, Surface.Kind on = Surface.Kind.Modal)
        {
            if (!Draw.Repaint) return;
            Draw.Round(r, Surface.Raise(on), D.RadiusCtrl);
            float x = r.x + D.NoticePadX;
            StatusDot.Paint(new Vector2(x + D.Dot * 0.5f, r.center.y), dot);
            x += D.Dot + D.IconTextGap;
            Draw.Text(new Rect(x, r.y, Mathf.Max(0f, r.xMax - D.NoticePadX - x), r.height), text, D.FontBody, Pal.InkTxt);
        }
    }

    /// <summary>
    /// 3.5 런처 원(관제 런처 'F1' · 서킷 툴킷 런처 아이콘): 원 40 · 그림자 없음 · 면 0.15초 · 누르면 0.97배.
    /// 꺼짐 = GroundCard + Hairline · InkSub, 호버(hover 켬 — 툴킷만) = GroundRaised + Hairline · InkTxt, 켜짐 = GroundRaised + 위 SelectedTopLine + Hairline · 강조.
    /// 점: 진행 중 8 SemBad(위 0 · 오른쪽 0, 멈춤) · 툴킷 켜짐 6 강조(위 1 · 오른쪽 1). 둘레 2 = ring(게임 화면 위 둘레 색은 캔버스 없음 — 모드가 넘김).
    /// </summary>
    public static class Launcher
    {
        /// <summary>label('F1' 14 · 600) 또는 icon(18) 중 하나. dot = 점 색(없으면 null), smallDot = 켜짐 점 6. 눌러 떼면 true. tip = 툴팁 · 이름.</summary>
        public static bool Paint(Rect r, string label, string icon, bool on, bool hover, Color accent, string tip, Color? dot = null, bool smallDot = false, Color ring = default)
        {
            int key = Look.Key(r, "ux.launch", label ?? icon);
            float t = CSModernAnim.Toward(key, on ? 1f : 0f, 1f / D.DurFeedback);
            float hv = CSModernAnim.Toward(key ^ 0x3c6ef372, hover && !on && Draw.Hover(r) ? 1f : 0f, 1f / D.DurFeedback);
            float pr = Look.Press(key ^ 0x6a09e667, r);
            if (Draw.Repaint)
            {
                float rad = r.width * 0.5f;
                Color face = Color.Lerp(Pal.GroundCard, Pal.GroundRaised, Mathf.Max(t, hv));
                Color ink = Color.Lerp(Color.Lerp(Pal.InkSub, Pal.InkTxt, hv), accent, t);
                Draw.BeginScale(r.center, Look.PressScale(pr, D.PressScale));
                Draw.Round(r, face, rad);
                Draw.RoundOutline(r, Pal.Hairline, rad, 1f);
                // 위 1px 밝은 선: 원 안쪽 1px 깊이의 현(弦) 길이만큼
                float chord = 2f * Mathf.Sqrt(Mathf.Max(0f, 2f * rad - 1f));
                if (t > 0.01f) Draw.Fill(new Rect(r.center.x - chord * 0.5f, r.y + 1f, chord, 1f), Draw.Alpha(Pal.SelectedTopLine, t));
                if (!string.IsNullOrEmpty(label)) Draw.Num(r, label, D.FontBody, ink, TextAnchor.MiddleCenter);
                Draw.EndScale();
                if (!string.IsNullOrEmpty(icon)) Draw.Icon(icon, new Rect(r.center.x - D.IconM * 0.5f, r.center.y - D.IconM * 0.5f, D.IconM, D.IconM), ink, D.IconBox, D.IconLine);
                if (dot.HasValue)
                {
                    float d = smallDot ? D.LauncherDotOn : D.Dot, inset = smallDot ? D.LauncherDotInset : 0f;
                    var p = new Vector2(r.xMax - inset - d * 0.5f, r.y + inset + d * 0.5f);
                    Draw.Dot(p, d * 0.5f + D.DotRing, ring);
                    Draw.Dot(p, d * 0.5f, dot.Value);
                }
            }
            CSModernToolbar.Tip(r, tip);
            return Draw.Button(r);
        }
    }
}
