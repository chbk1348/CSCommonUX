using System;
using UnityEngine;
using D = CSModernUX.CSModernDesign;

namespace CSModernUX
{
    /// <summary>여럿 중 하나: 판 40(작게 32) · 모서리 8 · 선만. 고른 칸 = 한 단 밝은 면. 칸을 누르면 그 번호.</summary>
    public static class Segmented
    {
        /// <summary>칸 높이 · 판 안쪽 · 칸 사이 · 칸 좌우 · 글 · 작은 글이 있는 칸 높이.</summary>
        public const float H = D.SegH - D.SegPad * 2f, Pad = D.SegPad, Gap = D.SegCellGap, PadX = D.SegCellPadX, Font = D.FontBody, SubH = 50f;
        const float SubGap = 2f;

        static float CellW(string label, bool small) =>
            Mathf.Max(D.SegCellMinW, Mathf.Ceil(small ? Draw.NumWidth(label ?? "", D.FontCaption) : Draw.TextWidth(label ?? "", Font)) + (small ? D.SegSmallCellPadX : PadX) * 2f);

        /// <summary>내용 폭(판 안쪽 · 칸 사이 포함).</summary>
        public static float Width(string[] labels, bool small = false)
        {
            if (labels == null || labels.Length == 0) return 0f;
            float w = Pad * 2f + Gap * (labels.Length - 1);
            for (int i = 0; i < labels.Length; i++) w += CellW(labels[i], small);
            return w;
        }

        /// <summary>판 r 안 i 번째 칸(남거나 모자란 폭은 칸마다 같게 나눔).</summary>
        public static Rect Cell(Rect r, string[] labels, int i, bool small = false)
        {
            float extra = (r.width - Width(labels, small)) / labels.Length, x = r.x + Pad;
            for (int k = 0; k < i; k++) x += CellW(labels[k], small) + extra + Gap;
            return new Rect(x, r.y + Pad, Mathf.Max(0f, CellW(labels[i], small) + extra), r.height - Pad * 2f);
        }

        /// <summary>안 고른 칸을 눌러 떼면 picked = 그 번호(없으면 −1). off[i] = 잠긴 칸.</summary>
        public static void In(Rect r, string[] labels, int cur, out int picked, bool small = false, bool[] off = null, string[] tips = null)
        {
            picked = -1;
            if (labels == null || labels.Length == 0) return;
            Plate(r, small);
            for (int i = 0; i < labels.Length; i++)
                if (Item(Cell(r, labels, i, small), labels[i], i == cur, small, off != null && i < off.Length && off[i], Get(tips, i)) && i != cur) picked = i;
        }

        /// <summary>칸 폭을 똑같이 나눔. subs = 이름 아래 작은 글(칸 높이 SubH) · colors = 고른 칸 이름 색.</summary>
        public static void In(Rect r, string[] labels, int cur, Action<int> pick, string[] tips = null, string[] subs = null, Color?[] colors = null)
        {
            int n = labels.Length;
            if (n == 0) return;
            Plate(r, false);
            float w = (r.width - Pad * 2f - Gap * (n - 1)) / n;
            for (int i = 0; i < n; i++)
                if (Item(new Rect(r.x + Pad + i * (w + Gap), r.y + Pad, w, r.height - Pad * 2f), labels[i], i == cur, false, false, Get(tips, i), Get(subs, i), null, colors != null && i < colors.Length ? colors[i] : null) && i != cur)
                    pick?.Invoke(i);
        }

        /// <summary>줄 가운데 cy · 왼쪽 x 에 글에 맞춘 칸들(draw = false 면 재기만). dots[i] = 글 앞 색 점. 그린 폭을 돌려줌.</summary>
        public static float At(float x, float cy, string[] labels, int cur, string[] tips, Color?[] dots, bool draw, Action<int> pick)
        {
            float total = Width(labels);
            for (int i = 0; i < labels.Length; i++) total += DotW(dots, i);
            if (!draw || labels.Length == 0) return total;
            var frame = new Rect(x, Mathf.Round(cy - D.SegH * 0.5f), total, D.SegH);
            Plate(frame, false);
            float ix = frame.x + Pad;
            for (int i = 0; i < labels.Length; i++)
            {
                var c = new Rect(ix, frame.y + Pad, CellW(labels[i], false) + DotW(dots, i), H);
                if (Item(c, labels[i], i == cur, false, false, Get(tips, i), null, dots != null && i < dots.Length ? dots[i] : null)) pick?.Invoke(i);
                ix += c.width + Gap;
            }
            return total;
        }

        static string Get(string[] a, int i) => a != null && i < a.Length ? a[i] : null;
        static float DotW(Color?[] dots, int i) => dots != null && i < dots.Length && dots[i].HasValue ? D.Dot + D.IconTextGap : 0f;

        static void Plate(Rect r, bool small)
        {
            if (!Draw.Repaint) return;
            if (small) Draw.Round(r, Pal.GroundPage, D.RadiusCtrl);
            Draw.RoundOutline(r, Pal.Hairline, D.RadiusCtrl, 1f);
        }

        static bool Item(Rect c, string label, bool on, bool small, bool dead, string tip, string sub = null, Color? dot = null, Color? onInk = null)
        {
            float t = CSModernAnim.Toward(Look.Key(c, "seg", label), on ? 1f : 0f, 1f / D.DurFeedback);
            if (Draw.Repaint)
            {
                Selected(c, D.RadiusTag, t);
                Color ink = dead ? Pal.InkDim : Color.Lerp(Pal.InkSub, onInk ?? Pal.InkTxt, t);
                if (small) Draw.Num(c, label, D.FontCaption, ink, TextAnchor.MiddleCenter);
                else if (dot.HasValue)
                {
                    float tw = Mathf.Ceil(Draw.TextWidth(label, Font)), x = Mathf.Round(c.center.x - (D.Dot + D.IconTextGap + tw) * 0.5f);
                    Draw.Dot(new Vector2(x + D.Dot * 0.5f, c.center.y), D.Dot * 0.5f, dot.Value);
                    Draw.TextFit(new Rect(x + D.Dot + D.IconTextGap, c.y, tw + 2f, c.height), label, Font, ink);
                }
                else if (string.IsNullOrEmpty(sub)) Draw.TextFit(c, label, Font, ink, false, TextAnchor.MiddleCenter);
                else
                {
                    float top = Mathf.Round(c.center.y - (D.LineBody + SubGap + D.LineCaption) * 0.5f);
                    Draw.TextFit(new Rect(c.x, top, c.width, D.LineBody), label, Font, ink, false, TextAnchor.MiddleCenter);
                    Draw.TextFit(new Rect(c.x, top + D.LineBody + SubGap, c.width, D.LineCaption), sub, D.FontCaption, Pal.InkDim, false, TextAnchor.MiddleCenter);
                }
            }
            CSModernToolbar.Tip(c, tip);
            return !dead && Draw.Button(c);
        }

        /// <summary>고른 칸 면(칩 · 목록도 같이 씀): 한 단 밝은 면 + 위 1px 선. t = 나타남 0 ~ 1.</summary>
        public static void Selected(Rect c, float radius, float t = 1f)
        {
            if (!Draw.Repaint || t <= 0.01f) return;
            Draw.Round(c, Draw.Alpha(Pal.GroundRaised, t), radius);
            Draw.Fill(new Rect(c.x + radius, c.y, c.width - radius * 2f, 1f), Draw.Alpha(Pal.SelectedTopLine, t));
        }

        /// <summary>등급 칸: 폭 = weights 몫. 눌러 떼면 그 번호(지금 칸 포함), 없으면 −1.</summary>
        public static int Tiles(Rect r, string[] labels, float[] weights, int cur, string[] tips = null)
        {
            int hit = -1;
            if (labels == null) return hit;
            float sum = 0f;
            for (int i = 0; i < labels.Length; i++) sum += Weight(weights, i);
            float room = r.width - D.TileGap * (labels.Length - 1), x = r.x;
            for (int i = 0; i < labels.Length; i++)
            {
                var c = new Rect(x, r.y, sum > 0f ? room * Weight(weights, i) / sum : 0f, r.height);
                x += c.width + D.TileGap;
                if (Draw.Repaint)
                {
                    Draw.Round(c, Pal.GroundRaised, D.RadiusCtrl);
                    if (i == cur) Draw.RoundOutline(c, Pal.FocusLine, D.RadiusCtrl, 1f);
                    Draw.Text(c, labels[i], D.FontBody, i == cur ? Pal.InkTxt : Pal.InkDim, false, TextAnchor.MiddleCenter);
                }
                CSModernToolbar.Tip(c, Get(tips, i));
                if (Draw.Button(c)) hit = i;
            }
            return hit;
        }

        internal static float Weight(float[] w, int i) => w == null || i >= w.Length ? 1f : Mathf.Max(0f, w[i]);
    }
}
