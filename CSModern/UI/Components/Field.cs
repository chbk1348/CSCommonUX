using UnityEngine;
using D = CSModernUX.CSModernDesign;

namespace CSModernUX
{
    /// <summary>
    /// 3.5 폼 칸(일정 모달 · 커리어 리저브): 폼 줄 56 · 라벨 96 14 InkSub → 12 → 칸.
    /// 값 칸(Value) 40 · r8 · 놓인 면 한 단 · 좌우 12 · 글 14 숫자 InkTxt → 끝 아이콘 16 InkDim · 초점(그 값을 고르는 중) 안쪽 1px FocusLine. 누르면 true(무엇을 열지는 부르는 쪽).
    /// 입력 칸(Input) 32 · r8 · GroundPage + Hairline · 좌우 12 · 글 14 · 자리 글 InkDim · 초점 FocusLine.
    /// </summary>
    public static class Field
    {
        /// <summary>폼 줄 r(높이 56)에 라벨을 그리고 칸 자리(높이 h, 세로 가운데)를 돌려줌.</summary>
        public static Rect Row(Rect r, string label, float h = D.FieldH)
        {
            if (Draw.Repaint) Draw.Text(new Rect(r.x, r.y, D.FormLabelW, r.height), label, D.FontBody, Pal.InkSub);
            float x = r.x + D.FormLabelW + D.FormLabelGap;
            return new Rect(x, Mathf.Round(r.center.y - h * 0.5f), Mathf.Max(0f, r.xMax - x), h);
        }

        public static bool Value(Rect r, string text, string icon = null, bool focus = false, bool enabled = true, Surface.Kind on = Surface.Kind.Modal, string tip = null)
        {
            if (Draw.Repaint)
            {
                Draw.Round(r, Surface.Raise(on), D.RadiusCtrl);
                if (focus) Draw.RoundOutline(r, Pal.FocusLine, D.RadiusCtrl, 1f);
                float right = r.xMax - D.FieldPadX;
                if (!string.IsNullOrEmpty(icon))
                {
                    right -= D.IconS;
                    Draw.Icon(icon, new Rect(right, Mathf.Round(r.center.y - D.IconS * 0.5f), D.IconS, D.IconS), Pal.InkDim, D.IconBox, D.IconLine);
                    right -= D.IconTextGap;
                }
                Draw.Num(new Rect(r.x + D.FieldPadX, r.y, Mathf.Max(0f, right - r.x - D.FieldPadX), r.height), text, D.FontBody, enabled ? Pal.InkTxt : Pal.InkDim, TextAnchor.MiddleLeft);
            }
            CSModernToolbar.Tip(r, tip);
            return enabled && Draw.Button(r);
        }

        static readonly System.Collections.Generic.Dictionary<int, string> names = new();

        /// <summary>초점 이름(칸 열쇠마다 한 번 만들어 둠 — 매 틀 글 결합 없음).</summary>
        internal static string NameOf(int key)
        {
            if (!names.TryGetValue(key, out var n))
            {
                if (names.Count > 256) names.Clear();
                n = "csf35_" + key;
                names[key] = n;
            }
            return n;
        }

        /// <summary>글 입력 칸(name = 초점 이름, 없으면 칸 자리로). 바뀐 글을 돌려줌.</summary>
        public static string Input(Rect r, string value, int maxLength, string placeholder = null, string name = null, bool enabled = true)
        {
            name ??= NameOf(Look.Key(r, "ux.field"));
            value ??= "";
            bool focus = GUI.GetNameOfFocusedControl() == name;
            float t = CSModernAnim.Toward(Look.Key(r, "field35f"), enabled && focus ? 1f : 0f, 1f / D.DurFeedback);
            if (Draw.Repaint)
            {
                Draw.Box(r, Pal.GroundPage, Pal.Hairline, D.RadiusCtrl);
                if (t > 0.01f) Draw.RoundOutline(r, Draw.Alpha(Pal.FocusLine, t), D.RadiusCtrl, 1f);
            }
            var tr = new Rect(r.x + D.FieldPadX, r.y, Mathf.Max(0f, r.width - D.FieldPadX * 2f), r.height);
            if (!enabled)
            {
                if (Draw.Repaint) Draw.Text(tr, value, D.FontBody, Pal.InkDim);
                return value;
            }
            if (value.Length == 0 && !(focus && Draw.Composing) && !string.IsNullOrEmpty(placeholder) && Draw.Repaint)
                Draw.Text(tr, placeholder, D.FontBody, Pal.InkDim);
            // Draw.Field 는 안쪽 10 을 띄워 씀 — 글 시작을 좌우 12 에 맞춤
            const float inset = 10f;
            GUI.SetNextControlName(name);
            string v = Draw.Field(new Rect(tr.x - inset, r.y, tr.width + inset * 2f, r.height), value, D.FontBody, maxLength);
            // 칸 밖을 누르면 초점을 풂(3.0 Textfield 와 같은 까닭 — 단추가 MouseDown 을 먼저 쓰면 IMGUI 가 못 풂)
            var ev = Event.current;
            if (focus && ev.rawType == EventType.MouseDown && ev.button == 0 && !r.Contains(Draw.Mouse) && GUI.GetNameOfFocusedControl() == name)
            {
                GUI.FocusControl(null);
                GUIUtility.keyboardControl = 0;
            }
            return v;
        }
    }
}
