using System;
using System.Collections.Generic;
using UnityEngine;
using D = CSModernUX.CSModernDesign;

namespace CSModernUX
{
    public enum ToastKind { Success, Info, Error, Warn }

    /// <summary>
    /// 작업 알림: 높이 52 · 모서리 16, 화면 아래 가운데. 한 번에 하나 — Show 가 바꿔 끼우고 Flush 를 OnGUI 끝에서 부름.
    /// 글 하나로 부르면 첫 ' — ' 앞이 제목, 뒤가 설명.
    /// </summary>
    public static class Toast
    {
        const float MaxW = 560f;
        static string sTitle, sDesc, sAction, sIcon;
        static ToastKind sKind;
        static Action sClick;
        static Color sAccent, sOnAccent;
        static float sAt = -100f, sLife;
        static readonly List<Rect> avoid = new();

        /// <summary>지금 그린 자리(그 위 클릭은 지도로 보내지 않음). 없으면 빈 칸.</summary>
        public static Rect Bounds { get; private set; }

        static void Split(string text, out string title, out string desc)
        {
            text ??= "";
            int cut = text.IndexOf(" — ", StringComparison.Ordinal);
            title = cut > 0 ? text.Substring(0, cut) : text;
            desc = cut > 0 ? text.Substring(cut + 3) : null;
        }

        /// <summary>life 0 = 기본(단추가 있으면 더 길게).</summary>
        public static void Show(string text, ToastKind kind = ToastKind.Info, string action = null, string actionIcon = null, Action click = null, float life = 0f)
        {
            Split(text, out string title, out string desc);
            Show(title, desc, kind, action, click, default, default, life);
            sIcon = actionIcon;
        }

        /// <summary>accent · onAccent = 단추 색(안 넘기면 모드 팔레트 색).</summary>
        public static void Show(string title, string desc, ToastKind kind, string action = null, Action click = null, Color accent = default, Color onAccent = default, float life = 0f)
        {
            sTitle = title ?? "";
            sDesc = desc;
            sKind = kind;
            sAction = action;
            sIcon = null;
            sClick = click;
            sAccent = accent;
            sOnAccent = onAccent;
            sAt = Time.realtimeSinceStartup;
            sLife = life > 0f ? life : !string.IsNullOrEmpty(action) ? D.ToastLifeAction : D.ToastLife;
        }

        public static void Hide() => sAt = -100f;

        /// <summary>이번 프레임에 비켜 갈 칸(독 · 안내 줄). Flush 전에 부름.</summary>
        public static void Avoid(Rect r)
        {
            if (r.width > 0f && r.height > 0f) avoid.Add(r);
        }

        public static float Width(string text, string action = null, string actionIcon = null)
        {
            Split(text, out string title, out string desc);
            return Width(title, desc, action, actionIcon);
        }

        static float Width(string title, string desc, string action, string icon)
        {
            float tw = Mathf.Max(Mathf.Ceil(Draw.TextWidth(title ?? "", D.FontBody)), string.IsNullOrEmpty(desc) ? 0f : Mathf.Ceil(Draw.NumWidth(desc, D.FontCaption)));
            float w = D.ToastPadL + D.ToastIconBox + D.ToastGap + tw;
            return Mathf.Min(MaxW, string.IsNullOrEmpty(action) ? w + D.ToastPadR : w + D.ToastGap + Button.Width(icon, action, true) + D.ToastPadRAction);
        }

        public static void Flush(Rect avoidA, Rect avoidB)
        {
            Avoid(avoidA);
            Avoid(avoidB);
            Flush();
        }

        /// <summary>겹치는 칸(Avoid)이 있으면 그 위 8 로 올려 그림.</summary>
        public static void Flush()
        {
            Bounds = default;
            float age = Time.realtimeSinceStartup - sAt;
            if (string.IsNullOrEmpty(sTitle) || age >= sLife) { avoid.Clear(); return; }
            float w = Width(sTitle, sDesc, sAction, sIcon), x = Mathf.Round((Draw.Width - w) * 0.5f);
            var r = new Rect(x, AvoidY(x, Mathf.Round(Draw.Height - D.ToastSafeGap - D.ToastH), w, D.ToastH, avoid), w, D.ToastH);
            avoid.Clear();
            Bounds = r;
            // 앞 판으로 막음 — 먼저 그린 창 단추가 알림 밑 클릭을 받지 않게
            Draw.Block(r);
            Draw.BeginOverlay();
            bool hit = Paint(r, sTitle, sDesc, sKind, sAction, sIcon, sAccent, sOnAccent, age, sLife);
            Draw.EndOverlay();
            if (!hit) return;
            Hide();
            sClick?.Invoke();
        }

        /// <summary>(x, y, w, h) 가 칸들과 겹치지 않는 가장 가까운 위 자리.</summary>
        public static float AvoidY(float x, float y, float w, float h, List<Rect> blocks)
        {
            for (int pass = 0; pass <= blocks.Count; pass++)
            {
                bool moved = false;
                foreach (var a in blocks)
                    if (a.xMax > x && a.x < x + w && a.yMax > y && a.y < y + h) { y = a.y - D.ToastAvoidGap - h; moved = true; }
                if (!moved) break;
            }
            return Mathf.Round(y);
        }

        /// <summary>주어진 칸에 바로 그림. age = 뜬 뒤 초 · life = 보일 초(안 넘기면 움직임 없음).</summary>
        public static void In(Rect r, string text, ToastKind kind, string action = null, string actionIcon = null, Action click = null, float age = float.MaxValue, float life = float.MaxValue)
        {
            Split(text, out string title, out string desc);
            if (Paint(r, title, desc, kind, action, actionIcon, default, default, age, life)) click?.Invoke();
        }

        static bool Paint(Rect r, string title, string desc, ToastKind kind, string action, string actionIcon, Color accent, Color onAccent, float age, float life)
        {
            float show = D.Ease(age / D.DurEnter);
            float fade = life < float.MaxValue ? Mathf.Min(show, Mathf.Clamp01((life - age) / D.DurFeedback)) : show;
            if (fade <= 0f) return false;
            float op = Draw.Opacity;
            var sh = new Vector2(0f, Mathf.Round((1f - show) * D.EnterRise));
            Draw.Opacity *= fade;
            Draw.Shift(sh);
            bool hasBtn = !string.IsNullOrEmpty(action);
            float bw = hasBtn ? Button.Width(actionIcon, action, true) : 0f;
            if (Draw.Repaint)
            {
                Draw.Box(r, Pal.GroundCard, Pal.Hairline, D.RadiusCard);
                var box = new Rect(r.x + D.ToastPadL, Mathf.Round(r.center.y - D.ToastIconBox * 0.5f), D.ToastIconBox, D.ToastIconBox);
                Draw.Round(box, Pal.GroundRaised, D.RadiusCtrl);
                Color ink = kind switch { ToastKind.Success => Pal.SemGood, ToastKind.Warn => Pal.SemWarn, ToastKind.Error => Pal.SemBad, _ => Pal.InkSub };
                string icon = kind switch { ToastKind.Success => Icons.Done, ToastKind.Warn => Icons.Warn, ToastKind.Error => Icons.Alert, _ => Icons.Info };
                Draw.Icon(icon, new Rect(box.center.x - D.IconM * 0.5f, box.center.y - D.IconM * 0.5f, D.IconM, D.IconM), ink, D.IconBox, D.IconLine);
                float tx = box.xMax + D.ToastGap, tw = r.xMax - (hasBtn ? D.ToastPadRAction + bw + D.ToastGap : D.ToastPadR) - tx;
                if (string.IsNullOrEmpty(desc)) Draw.TextFit(new Rect(tx, r.y, tw, r.height), title, D.FontBody, Pal.InkTxt);
                else
                {
                    float top = Mathf.Round(r.center.y - (D.LineBody + D.LineCaption) * 0.5f);
                    Draw.TextFit(new Rect(tx, top, tw, D.LineBody), title, D.FontBody, Pal.InkTxt);
                    Draw.TextFit(new Rect(tx, top + D.LineBody, tw, D.LineCaption), desc, D.FontCaption, Pal.InkSub);
                }
            }
            bool hit = hasBtn && Button.Paint(new Rect(r.xMax - D.ToastPadRAction - bw, Mathf.Round(r.center.y - D.BtnSmallH * 0.5f), bw, D.BtnSmallH),
                action, Tone.Primary, accent, onAccent, actionIcon);
            Draw.Shift(-sh);
            Draw.Opacity = op;
            return hit;
        }
    }
}
