using UnityEngine;
using D = CSModernUX.CSModernDesign;

namespace CSModernUX
{
    /// <summary>
    /// 3.5 빈 · 오류 · 잠김 상태(FIA 캔버스 R5PartStates, 사용자 결정 2026-11-27): 칸 가운데에 원 40(GroundRaised) 안 아이콘 18(잠김 16, InkDim) →
    /// 12 → 제목 14 InkTxt → 4 → 설명 14 InkSub → 16 → 보조 버튼(부르는 쪽). 문구 예 '아직 메시지가 없어요' · '서킷을 확정하면 열려요'.
    /// </summary>
    public static class EmptyState
    {
        /// <summary>내용 높이: 원 40 + 12 + 제목 20 (+ 4 + 설명 20) (+ 16 + 버튼 40, smallButton 이면 작은 버튼 32).</summary>
        public static float Height(bool desc, bool button, bool smallButton = false) =>
            D.EmptyCircle + D.EmptyIconGap + D.LineBody + (desc ? D.EmptyDescGap + D.LineBody : 0f) + (button ? D.EmptyBtnGap + (smallButton ? D.BtnSmallH : D.BtnH) : 0f);

        /// <summary>
        /// r 가운데에 그림. button = 버튼 자리를 둠 — 그 줄 칸(폭 r, 높이 40)을 돌려주니 버튼은 그 가운데에. button 이 아니면 높이 0 칸.
        /// icon 은 Icons 경로(Lock · Warn · Chat …). smallButton(3.7) = 버튼 줄 높이 32(작은 보조 버튼 — 카드 안 빈 상태).
        /// </summary>
        public static Rect Paint(Rect r, string icon, string title, string desc = null, bool button = false, bool locked = false, bool smallButton = false)
        {
            bool hasDesc = !string.IsNullOrEmpty(desc);
            float y = Mathf.Round(r.center.y - Height(hasDesc, button, smallButton) * 0.5f);
            if (Draw.Repaint)
            {
                float cx = r.center.x, rad = D.EmptyCircle * 0.5f, s = locked ? D.IconS : D.IconM;
                Draw.Dot(new Vector2(cx, y + rad), rad, Pal.GroundRaised);
                Draw.Icon(icon, new Rect(cx - s * 0.5f, y + rad - s * 0.5f, s, s), Pal.InkDim, D.IconBox, D.IconLine);
                float ty = y + D.EmptyCircle + D.EmptyIconGap;
                Draw.Text(new Rect(r.x, ty, r.width, D.LineBody), title, D.FontBody, Pal.InkTxt, false, TextAnchor.MiddleCenter);
                if (hasDesc) Draw.Text(new Rect(r.x, ty + D.LineBody + D.EmptyDescGap, r.width, D.LineBody), desc, D.FontBody, Pal.InkSub, false, TextAnchor.MiddleCenter);
            }
            if (!button) return new Rect(r.x, y + Height(hasDesc, false), r.width, 0f);
            return new Rect(r.x, y + Height(hasDesc, false) + D.EmptyBtnGap, r.width, smallButton ? D.BtnSmallH : D.BtnH);
        }

        /// <summary>
        /// 가로형(뉴스 · 채팅 · 기사 없음): r 가운데 한 줄 · 사이 16 — 원 40(아이콘 18 InkDim) · 글 14 InkTxt · [작은 보조 버튼 32, 폭 buttonW].
        /// 버튼 자리를 돌려줌(buttonW ≤ 0 이면 폭 0) — 버튼은 부르는 쪽이 Button 로 그 칸에.
        /// </summary>
        public static Rect Row(Rect r, string icon, string text, float buttonW = 0f)
        {
            float tw = Mathf.Ceil(Draw.TextWidth(text ?? "", D.FontBody));
            float total = D.EmptyCircle + D.GroupGap + tw + (buttonW > 0f ? D.GroupGap + buttonW : 0f);
            float x = Mathf.Round(r.center.x - total * 0.5f), cy = r.center.y, rad = D.EmptyCircle * 0.5f;
            if (Draw.Repaint)
            {
                Draw.Dot(new Vector2(x + rad, cy), rad, Pal.GroundRaised);
                Draw.Icon(icon, new Rect(x + rad - D.IconM * 0.5f, cy - D.IconM * 0.5f, D.IconM, D.IconM), Pal.InkDim, D.IconBox, D.IconLine);
                Draw.Text(new Rect(x + D.EmptyCircle + D.GroupGap, Mathf.Round(cy - D.LineBody * 0.5f), tw + 2f, D.LineBody), text, D.FontBody, Pal.InkTxt);
            }
            float bx = x + D.EmptyCircle + D.GroupGap + tw + D.GroupGap;
            return buttonW > 0f ? new Rect(bx, Mathf.Round(cy - D.BtnSmallH * 0.5f), buttonW, D.BtnSmallH) : new Rect(bx, cy, 0f, 0f);
        }
    }
}
