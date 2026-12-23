using UnityEngine;
using D = CSModernUX.CSModernDesign;

namespace CSModernUX
{
    /// <summary>끌기 막대: 홈 4 · 손잡이 16. 호버 중 ← → 키로 한 단계. 손을 떼면 released. 값 글은 부르는 쪽.</summary>
    public static class Slider
    {
        static bool sliding;
        static int slideKey;

        /// <summary>끄는 중(지도 도구가 클릭을 가져가지 않게).</summary>
        public static bool Sliding => sliding && Input.GetMouseButton(0);

        public static float In(Rect r, float value, float min, float max, float step, out bool released, bool enabled = true) =>
            In(r, value, min, max, step, Pal.InkSub, out released, enabled);

        public static float In(Rect r, float value, float min, float max, float step, Color fill, out bool released, bool enabled = true)
        {
            released = false;
            int key;
            unchecked { key = Mathf.RoundToInt(r.x) * 397 ^ Mathf.RoundToInt(r.y); }
            float Snap(float v)
            {
                v = Mathf.Clamp(v, Mathf.Min(min, max), Mathf.Max(min, max));
                return step > 0f ? Mathf.Clamp(min + Mathf.Round((v - min) / step) * step, Mathf.Min(min, max), Mathf.Max(min, max)) : v;
            }
            float At() => Snap(Mathf.Lerp(min, max, Mathf.Clamp01((Draw.Mouse.x - r.x) / r.width)));
            Event e = Event.current;
            var hit = new Rect(r.x - 8f, r.y - 8f, r.width + 16f, r.height + 16f);
            bool hover = enabled && Draw.Hover(hit);
            if (sliding && slideKey == key && !Input.GetMouseButton(0)) { sliding = false; released = true; }
            if (enabled)
            {
                switch (e.type)
                {
                    case EventType.MouseDown:
                        if (e.button == 0 && hover)
                        {
                            sliding = true;
                            slideKey = key;
                            value = At();
                            e.Use();
                        }
                        break;
                    case EventType.MouseDrag:
                        if (sliding && slideKey == key) { value = At(); e.Use(); }
                        break;
                    case EventType.MouseUp:
                        if (sliding && slideKey == key && e.button == 0) { sliding = false; released = true; e.Use(); }
                        break;
                    case EventType.KeyDown:
                        if (hover && (e.keyCode == KeyCode.LeftArrow || e.keyCode == KeyCode.RightArrow))
                        {
                            float d = step > 0f ? step : (max - min) / 100f;
                            value = Snap(value + (e.keyCode == KeyCode.RightArrow ? d : -d));
                            released = true;
                            e.Use();
                        }
                        break;
                }
            }
            if (!Draw.Repaint) return value;
            float t = max > min ? Mathf.Clamp01((value - min) / (max - min)) : 0f, h = D.SliderTrackH, k = D.SliderKnob * 0.5f;
            var track = new Rect(r.x, Mathf.Round(r.center.y - h * 0.5f), r.width, h);
            Draw.Round(track, Pal.GroundRaised, h * 0.5f);
            if (t > 0f) Draw.Round(new Rect(track.x, track.y, Mathf.Max(h, track.width * t), h), enabled ? fill : Pal.InkDim, h * 0.5f);
            Draw.Dot(new Vector2(Mathf.Clamp(track.x + track.width * t, r.x + k, r.xMax - k), track.center.y), k, enabled ? Pal.InkTxt : Pal.InkDim);
            return value;
        }
    }
}
