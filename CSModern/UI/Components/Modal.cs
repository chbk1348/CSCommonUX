using System;
using UnityEngine;
using D = CSModernUX.CSModernDesign;

namespace CSModernUX
{
    /// <summary>
    /// 모달: 덮개 + 가운데 판(모서리 20) · 머리 56(제목 20 · 설명 12 · 닫기) · 몸 · 바닥 64(오른쪽부터 단추).
    /// 화면 위 모달은 Place · Frame · FootButton, 창 안 모달은 Show · Cover · Begin ~ End 와 함께 씀.
    /// </summary>
    public static class Modal
    {
        public const float HeadH = D.ModalHeadH, FootH = D.ModalFootH, Width = D.ModalW, WideWidth = D.ModalWideW, Radius = D.RadiusWindow;
        /// <summary>몸 좌우 · 위 · 아래 · 요소 사이 · 화면 가장자리 여백 · 단추 사이.</summary>
        public const float PadX = D.ModalPad, BodyTop = 4f, BodyBottom = 16f, Gap = 12f, Margin = 24f, BtnGap = D.BtnGap;
        /// <summary>몸 부품: 탭 칸 · 탭 판 안쪽 · 글 칸 · 타일 높이 · 타일 사이 · 열 수.</summary>
        public const float TabH = Segmented.H, TabPad = Segmented.Pad, FieldH = 40f, TileH = 72f, TileGap = 8f;
        public const int TileCols = 4;
        public const float Rise = 10f, OpenSeconds = 0.18f, CloseSeconds = 0.14f;

        static Rect Screen => new(-Draw.Width, -Draw.Height, Draw.Width * 3f, Draw.Height * 3f);

        // ---------------- 자리

        /// <summary>화면 가운데 판 자리(화면보다 크면 줄임).</summary>
        public static Rect Place(float height, float width = Width)
        {
            float w = Mathf.Min(width, Draw.Width - Margin * 2f), h = Mathf.Min(height, Draw.Height - Margin * 2f);
            return Place(new Rect(0f, 0f, Draw.Width, Draw.Height), h, w);
        }

        /// <summary>창 window 가운데 판 자리.</summary>
        public static Rect Place(Rect window, float h, float w = Width) =>
            new(Mathf.Round(window.center.x - w * 0.5f), Mathf.Round(window.center.y - h * 0.5f), w, h);

        /// <summary>판 높이 = 머리 + 몸 + 바닥.</summary>
        public static float Height(float body) => HeadH + body + FootH;

        // ---------------- 덮개 · 움직임

        /// <summary>덮개(k = 나타난 정도, radius = 창 모서리).</summary>
        public static void Scrim(Rect area, float k = 1f, float radius = 0f)
        {
            // 덮개 위 모달이 맨 위 — 툴바 칸이 모달 단추를 막지 않게(모든 이벤트에서)
            Draw.ClearBlocks();
            if (!Draw.Repaint) return;
            var c = Draw.Alpha(Pal.Scrim, k);
            if (radius > 0f) Draw.Round(area, c, radius);
            else Draw.Fill(area, c);
        }

        /// <summary>창 안 모달의 덮개(t = Show 값).</summary>
        public static void Cover(Rect window, float t = 1f) => Scrim(window, D.Ease(t), D.RadiusWindow);

        /// <summary>창 안 모달이 보일 정도 0 ~ 1 — 0 이면 그리지 말 것. key = 모달마다 고정 값.</summary>
        public static float Show(int key, bool open) => CSModernAnim.Toward(key, open ? 1f : 0f, 1f / D.DurEnter, 0f);

        static float opacity, shift;

        /// <summary>그리기 시작(투명도 · 아래에서 올라옴). End 와 짝.</summary>
        public static void Begin(float t)
        {
            float k = D.Ease(t);
            opacity = Draw.Opacity;
            shift = Mathf.Round((1f - k) * D.EnterRise);
            Draw.Opacity *= k;
            Draw.Shift(new Vector2(0f, shift));
        }

        public static void End()
        {
            Draw.Shift(new Vector2(0f, -shift));
            Draw.Opacity = opacity;
        }

        // ---------------- 판

        public static void Panel(Rect r) => Surface.Frame(r, Surface.Kind.Modal);

        /// <summary>화면 모달: 덮개 · 판 · 머리를 그리고 몸 칸을 돌려줌. footer = 바닥 줄 있음(단추는 FootButton).</summary>
        public static Rect Frame(Rect r, string title, string sub, out bool closed, bool footer = false, bool scrim = true)
        {
            if (scrim) Scrim(Screen);
            Panel(r);
            closed = Head(r, title, sub, "닫기(Esc)");
            return new Rect(r.x + PadX, r.y + HeadH + BodyTop, r.width - PadX * 2f, r.height - HeadH - BodyTop - BodyBottom - (footer ? FootH : 0f));
        }

        /// <summary>창 안 모달: 판 · 머리를 그리고 몸 칸(머리 아래 ~ 바닥 위)을 돌려줌. 바닥 단추 줄은 Foot.</summary>
        public static Rect Frame(Rect r, string title, string sub, string closeTip, out bool closed)
        {
            Panel(r);
            closed = Head(r, title, sub, closeTip);
            return new Rect(r.x + PadX, r.y + HeadH, r.width - PadX * 2f, Mathf.Max(0f, r.height - HeadH - FootH));
        }

        static bool Head(Rect r, string title, string sub, string closeTip)
        {
            var close = new Rect(r.xMax - D.ModalCloseRight - D.BtnH, Mathf.Round(r.y + (HeadH - D.BtnH) * 0.5f), D.BtnH, D.BtnH);
            if (Draw.Repaint)
            {
                float x = r.x + PadX, cy = r.y + HeadH * 0.5f;
                float tw = Mathf.Min(Mathf.Ceil(Draw.TextWidth(title ?? "", D.FontHeading)), Mathf.Max(0f, close.x - Gap - x));
                Draw.TextFit(new Rect(x, Mathf.Round(cy - D.LineHeading * 0.5f), tw + 2f, D.LineHeading), title, D.FontHeading, Pal.InkTxt);
                float sx = x + tw + Gap;
                if (!string.IsNullOrEmpty(sub) && close.x - Gap > sx)
                    Draw.TextFit(new Rect(sx, Mathf.Round(cy - D.LineCaption * 0.5f), close.x - Gap - sx, D.LineCaption), sub, D.FontCaption, Pal.InkDim);
            }
            return IconButton.Paint(close, Icons.Close, closeTip, Tone.Text, D.IconM, true, Surface.Kind.Modal);
        }

        // ---------------- 바닥 단추

        /// <summary>바닥 단추 줄(높이 40 · 좌우 24).</summary>
        public static Rect Foot(Rect r) => new(r.x + PadX, r.yMax - FootH + (FootH - D.BtnH) * 0.5f, r.width - PadX * 2f, D.BtnH);

        public static float ButtonWidth(string icon, string label, bool primary) => CSModernUX.Button.Width(icon, label);

        public static bool Button(Rect b, string icon, string label, bool primary, bool enabled = true, string tip = null) =>
            CSModernUX.Button.Paint(b, label, primary ? Tone.Primary : Tone.Neutral, default, default, icon, enabled, false, tip, Surface.Kind.Modal);

        /// <summary>바닥 단추를 오른쪽부터 놓음(주 단추 먼저). right = 다음 단추 오른쪽 끝(처음엔 0).</summary>
        public static bool FootButton(Rect frame, ref float right, string icon, string label, bool primary = false, bool enabled = true, string tip = null)
        {
            var row = Foot(frame);
            if (right <= 0f) right = row.xMax;
            float w = ButtonWidth(icon, label, primary);
            var b = new Rect(right - w, row.y, w, row.height);
            right = b.x - BtnGap;
            return Button(b, icon, label, primary, enabled, tip);
        }

        /// <summary>몸 탭: 왼쪽 위 (x, y) 에 내용 폭, maxW 를 넘으면 칸을 줄임. 그린 폭을 돌려줌(높이 = TabH + TabPad × 2).</summary>
        public static float Tabs(float x, float y, float maxW, string[] labels, int cur, Action<int> pick)
        {
            float w = Mathf.Min(maxW, Segmented.Width(labels));
            Segmented.In(new Rect(x, y, w, TabH + TabPad * 2f), labels, cur, out int picked);
            if (picked >= 0) pick?.Invoke(picked);
            return w;
        }

        // ---------------- 곡선

        public static float Ease(float x) => Ease(x, 0.2f, 0.8f, 0.2f, 1f);

        /// <summary>cubic-bezier(x1, y1, x2, y2): 진행 x(0 ~ 1)에 맞는 값(뉴턴법으로 곡선 t 를 찾음, y 가 1 을 넘으면 살짝 넘침).</summary>
        public static float Ease(float x, float x1, float y1, float x2, float y2)
        {
            x = Mathf.Clamp01(x);
            if (x <= 0f || x >= 1f) return x;
            float t = x;
            for (int i = 0; i < 8; i++)
            {
                float u = 1f - t;
                float bx = 3f * u * u * t * x1 + 3f * u * t * t * x2 + t * t * t - x;
                float dx = 3f * u * u * x1 + 6f * u * t * (x2 - x1) + 3f * t * t * (1f - x2);
                if (Mathf.Abs(bx) < 1e-5f || Mathf.Abs(dx) < 1e-6f) break;
                t = Mathf.Clamp01(t - bx / dx);
            }
            float w = 1f - t;
            return 3f * w * w * t * y1 + 3f * w * t * t * y2 + t * t * t;
        }
    }
}
