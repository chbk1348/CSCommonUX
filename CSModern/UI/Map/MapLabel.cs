using UnityEngine;

namespace CSModernUX
{
    /// <summary>
    /// 지도 이름표(모든 모드 공통): 흰 판 + 굵은 이름 + 보조 글(넓이 · 길이), 색에 뜻이 있을 때만 앞에 색 점. 설명 문장은 넣지 않음.
    /// At 으로 자리를 잡고(가리킴 판정에도 씀) Paint 로 그림. 가리킴 · 고름은 모드 색 판(Hot), 놓을 수 없음은 문제 색 판(Bad).
    /// </summary>
    public static class MapLabel
    {
        public enum State { Plain, Hot, Bad }

        public const float H = 28f;
        const float Pad = 11f, Gap = 8f, Dot = 8f, Font = 13f, Lift = 10f, R = 8f;

        static bool Has(string s) => !string.IsNullOrEmpty(s);

        /// <summary>화면 자리 p 위 가운데에 놓일 칸.</summary>
        public static Rect At(Vector2 p, string name, string sub = null, bool dot = false)
        {
            float w = Pad * 2f + Draw.TextWidth(name, Font, true) + (dot ? Dot + Gap : 0f) + (Has(sub) ? Gap + Draw.TextWidth(sub, Font, false) : 0f);
            return new Rect(Mathf.Round(p.x - w * 0.5f), Mathf.Round(p.y - H - Lift), Mathf.Ceil(w), H);
        }

        /// <summary>땅 위 자리 world 에 붙은 이름표(카메라 뒤 · 화면 밖이면 안 그림). 그린 칸을 돌려줌.</summary>
        public static Rect Put(Camera cam, Vector3 world, string name, string sub = null, State state = State.Plain, Color dot = default, float alpha = 1f)
        {
            if (cam == null) return default;
            Vector3 s = cam.WorldToScreenPoint(world);
            if (s.z <= 0f) return default;
            var r = At(new Vector2(s.x, Screen.height - s.y) / Draw.S, name, sub, dot.a > 0f);
            if (r.xMax < 0f || r.x > Draw.Width || r.yMax < 0f || r.y > Draw.Height) return default;
            Paint(r, name, sub, state, dot, alpha);
            return r;
        }

        /// <summary>dot = 뜻이 있는 색(깃발 · 켜짐).</summary>
        public static void Paint(Rect r, string name, string sub = null, State state = State.Plain, Color dot = default, float alpha = 1f)
        {
            if (!Draw.Repaint) return;
            Color A(Color c) => Draw.Alpha(c, c.a * alpha);
            Color face = state switch { State.Hot => Pal.MapArea, State.Bad => Pal.MapBad, _ => Pal.MapTag };
            Color ink = state switch { State.Hot => Pal.MapOnArea, State.Bad => Pal.MapOnBad, _ => Pal.MapTagInk };
            Draw.Round(new Rect(r.x, r.y + 1f, r.width, r.height), A(Pal.MapTagShadow), R);
            Draw.Round(r, A(face), R);
            float x = r.x + Pad;
            if (dot.a > 0f)
            {
                Draw.Dot(new Vector2(x + Dot * 0.5f, r.center.y), Dot * 0.5f, A(dot));
                x += Dot + Gap;
            }
            float w = Draw.TextWidth(name, Font, true);
            Draw.Text(new Rect(x, r.y, w + 2f, r.height), name, Font, A(ink), true, TextAnchor.MiddleLeft);
            if (Has(sub)) Draw.Text(new Rect(x + w + Gap, r.y, r.xMax - x - w - Gap, r.height), sub, Font, A(state == State.Plain ? Pal.MapTagSub : ink), false, TextAnchor.MiddleLeft);
        }
    }
}
