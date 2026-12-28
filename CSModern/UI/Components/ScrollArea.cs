using System;
using System.Collections.Generic;
using UnityEngine;

namespace CSModernUX
{
    /// <summary>
    /// CSModernUX.ScrollArea — 판 안 따로 스크롤하는 칸(시안 표 · 인스펙터 overflow-y): 휠 30 · 오른쪽 막대 = CSModernUX.ScrollBar(잡고 끌기 · 길 누르기).
    /// 창 몸통이 휠을 먼저 써도(Event.Use) rawType 으로 받음 — 창 몸통이 스크롤하지 않게 부르는 쪽이 내용을 창 높이에 맞출 것.
    /// 스크롤 자리는 id 마다 남음.
    /// 3.1 부드러운 스크롤: 휠 · 길 누르기는 목표 자리를 바꾸고 내용 · 막대는 그 자리로 다가감(SmoothRate, 끝에서 느려짐). 막대를 끄는 동안은 바로 따라옴.
    /// </summary>
    public static class ScrollArea
    {
        public const float Step = 30f, BarW = CSModernDesign.ScrollBarW, BarInset = CSModernDesign.ScrollBarInset, BarMinH = CSModernDesign.ScrollBarMinH;
        /// <summary>부드러운 스크롤 빠르기(CSModernAnim.Smooth 비율, 16 ≈ 0.2초에 거의 다 옴 — 설정 패널 스크롤과 같음).</summary>
        public const float SmoothRate = 16f;

        /// <summary>id → 목표 자리(휠 · 막대가 바꿈).</summary>
        static readonly Dictionary<string, float> offsets = new();

        static int AnimKey(string id) => CSModernAnim.Key("scrollarea", id);

        /// <summary>처음(맨 위)으로 — 다가가지 않고 바로(탭을 바꾸면 새 화면이 위에서 시작).</summary>
        public static void Reset(string id)
        {
            offsets.Remove(id);
            CSModernAnim.Set(AnimKey(id), 0f);
        }

        /// <summary>r 안을 잘라 그림: paint 는 안쪽 좌표(위 0)에서 지금 보이는 칸을 받음. wheel = 휠 · 막대를 받을지(위에 모달이 떠 있으면 false).</summary>
        public static void In(Rect r, string id, float contentH, bool wheel, Action<Rect> paint)
        {
            var e = Event.current;
            float max = Mathf.Max(0f, contentH - r.height);
            offsets.TryGetValue(id, out float s);
            if (wheel && max > 0f && e.type == EventType.ScrollWheel && Draw.Hover(r) && !OverPin)
            {
                float to = Mathf.Clamp(s + e.delta.y * Step, 0f, max);
                if (to != s) { s = to; e.Use(); } // 끝에 닿으면 휠을 창으로 넘김
            }
            int key = AnimKey(id);
            // 내용보다 먼저: 막대 띠 밑 칸 단추가 누름을 가져가지 않게. 끄는 동안은 다가가지 않고 바로
            if (ScrollBar.Handle(r, contentH, ref s, wheel) && ScrollBar.Dragging) CSModernAnim.Set(key, Mathf.Clamp(s, 0f, max));
            s = Mathf.Clamp(s, 0f, max);
            offsets[id] = s;
            // 내용이 줄어 목표가 당겨지면 보이는 자리도 범위 안으로
            float shown = Mathf.Clamp(CSModernAnim.Smooth(key, s, SmoothRate), 0f, max);
            Draw.BeginClip(r, new Vector2(0f, Mathf.Round(shown)));
            paint(new Rect(0f, Mathf.Round(shown), r.width, r.height));
            Draw.EndClip();
            ScrollBar.Paint(r, contentH, shown);
        }

        // ---- 고정 칸(사이드 패널)

        static readonly Dictionary<string, KeyValuePair<int, Rect>> pins = new();

        /// <summary>
        /// 마우스가 따로 스크롤하는 고정 칸 위인가 — 몸통은 이때 휠을 받지 않음(고정 칸은 몸통보다 나중에 그려져 휠을 늦게 봄).
        /// 몸통 휠을 ScrollArea.In 없이 직접 다루는 창도 같이 볼 것.
        /// </summary>
        public static bool OverPin
        {
            get
            {
                if (pins.Count == 0) return false;
                var m = Draw.ToRoot(new Rect(Draw.Mouse, Vector2.zero)).position;
                foreach (var p in pins.Values)
                    if (p.Key >= Time.frameCount - 1 && p.Value.Contains(m)) return true;
                return false;
            }
        }

        /// <summary>고정 칸을 원래 자리에서 내릴 거리(순수): 보이는 위 끝 + pad 를 따라가고, 원래 자리보다 위로 · 묶음 끝(end) 아래로는 안 감.</summary>
        internal static float PinShift(float homeY, float contentH, float seeY, float pad, float end) =>
            Mathf.Max(0f, Mathf.Min(seeY + pad - homeY, end - contentH - homeY));

        /// <summary>
        /// 스크롤하는 몸통 안 사이드 패널: 몸통을 굴려도 제자리에 남음. 화면보다 길면 그 칸만 따로 스크롤(휠 · 막대).
        /// home = 스크롤 안 했을 때 자리(내용 좌표, 높이는 안 봄) · contentH = 내용 높이 · see = 지금 보이는 내용 칸 · pad = 붙었을 때 위 여백 · safe = 아래 툴바가 가리는 높이 ·
        /// bar = 막대가 설 오른쪽 덧폭 · end = 이 아래로 내려가지 않음(묶음 끝). paint 는 내용 좌표 그대로 home 자리에 그림(옮기기 · 자르기는 여기서).
        /// 부르는 쪽은 몸통 높이에 긴 패널 높이를 넣지 않음(넣으면 빈 곳까지 굴러감).
        /// </summary>
        public static void Pin(string id, Rect home, float contentH, Rect see, float pad, float safe, bool wheel, Action paint, float bar = 0f, float end = float.MaxValue)
        {
            float top = Mathf.Max(home.y, see.y + pad);
            if (contentH + safe <= see.yMax - top)
            {
                float d = PinShift(home.y, contentH, see.y, pad, end);
                offsets.Remove(id);
                Draw.Shift(new Vector2(0f, d));
                paint();
                Draw.Shift(new Vector2(0f, -d));
                return;
            }
            // 위 여백도 스크롤 안쪽: 굴린 내용이 몸통과 같은 줄에서 잘리게
            float lead = Mathf.Min(pad, top - see.y), y = top - lead, full = lead + contentH + safe;
            var r = new Rect(home.x, y, home.width + bar, Mathf.Max(1f, Mathf.Min(see.yMax, end) - y));
            pins[id] = new KeyValuePair<int, Rect>(Time.frameCount, Draw.ToRoot(r));
            var e = Event.current;
            float max = Mathf.Max(0f, full - r.height);
            offsets.TryGetValue(id, out float s);
            if (e.type == EventType.ScrollWheel && Draw.Hover(r))
            {
                if (wheel) s = Mathf.Clamp(s + e.delta.y * Step, 0f, max);
                e.Use();
            }
            int key = AnimKey(id);
            if (ScrollBar.Handle(r, full, ref s, wheel) && ScrollBar.Dragging) CSModernAnim.Set(key, Mathf.Clamp(s, 0f, max));
            offsets[id] = s = Mathf.Clamp(s, 0f, max);
            float shown = Mathf.Round(Mathf.Clamp(CSModernAnim.Smooth(key, s, SmoothRate), 0f, max));
            Draw.BeginClip(r, new Vector2(home.x, home.y - lead + shown), home.position);
            paint();
            Draw.EndClip();
            ScrollBar.Paint(r, full, shown);
        }

        /// <summary>자가 검사: 고정 칸은 안 굴리면 제자리 · 굴리면 위 여백에 붙음 · 묶음 끝에서 멈춤 · 묶음보다 길면 안 움직임.</summary>
        public static void SelfCheck(Action<bool, string> check)
        {
            check(PinShift(0f, 300f, -20f, 20f, float.MaxValue) == 0f, "pin at rest");
            check(PinShift(0f, 300f, 500f, 20f, float.MaxValue) == 520f, "pin follows");
            check(PinShift(100f, 300f, 50f, 20f, float.MaxValue) == 0f, "pin below header");
            check(PinShift(0f, 300f, 900f, 20f, 1000f) == 700f, "pin stops at end");
            check(PinShift(0f, 300f, 900f, 20f, 200f) == 0f, "pin longer than group");
        }
    }
}
