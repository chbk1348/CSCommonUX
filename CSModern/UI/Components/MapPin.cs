using System;
using System.Collections.Generic;
using UnityEngine;

namespace CSModernUX
{
    /// <summary>
    /// CSModernUX.MapPin — 지도 위 건물 머리 위에 뜨는 흰 알약 표식(시안 '[CSModernUX 3.0] 정치 모드' 정부 건물 표식):
    /// 알약(높이 PinH · 끝 둥금 · Pal.MapTag) 안 왼쪽 원 아이콘(청록 · 주의면 주황) + 이름(굵게) · 상태 줄(점 + 글), 아래 기둥 + 발 점이 건물 자리(foot)를 가리킴.
    /// compact = 원 아이콘만(멀리서 · 많을 때). Card 로 칸을 먼저 재 막는 칸(InputBlocker) · 가림 판정에 쓰고, In 이 그리고 눌림을 돌려줌.
    /// </summary>
    public static class MapPin
    {
        /// <summary>발 점 가운데가 foot(논리 좌표)일 때 알약 칸. 글 폭에 맞춰 늘어남(말줄임 없음).</summary>
        public static Rect Card(Vector2 foot, string name, string state, bool compact)
        {
            float h = CSModernDesign.PinH, w = h;
            if (!compact)
            {
                float tw = Mathf.Max(Draw.TextWidth(name, CSModernDesign.PinNameFont, true), CSModernDesign.PinDot + CSModernDesign.PinDotGap + Draw.TextWidth(state, CSModernDesign.PinStateFont));
                w = CSModernDesign.PinPadL + CSModernDesign.PinIconD + CSModernDesign.PinGap + Mathf.Ceil(tw) + CSModernDesign.PinPadR;
            }
            float bottom = foot.y - CSModernDesign.PinFoot * 0.5f - CSModernDesign.PinStemH;
            return new Rect(Mathf.Round(foot.x - w * 0.5f), Mathf.Round(bottom - h), w, h);
        }

        /// <summary>표식 하나(card = Card 값). dot = 상태 점 색 · tip = 마우스를 올렸을 때(아이콘만일 때 이름 · 상태) · image = 아이콘 대신 원 안 그림(로고 등, 흰 원). 눌렀다 떼면 true.</summary>
        public static bool In(Rect card, Vector2 foot, string icon, string name, string state, bool warn, Color dot, bool compact, string tip = null, Texture image = null, Color? fill = null, Color? ink = null)
        {
            if (Draw.Repaint)
            {
                float rad = card.height * 0.5f;
                Draw.Fill(new Rect(Mathf.Round(foot.x - CSModernDesign.PinStemW * 0.5f), card.yMax, CSModernDesign.PinStemW, foot.y - card.yMax), Pal.MapPinStem);
                Draw.Dot(foot, CSModernDesign.PinFoot * 0.5f + CSModernDesign.PinFootRing, Pal.MapPinFootRing);
                Draw.Dot(foot, CSModernDesign.PinFoot * 0.5f, Pal.MapTag);
                if (!Draw.Shadow(card, rad, CSModernDesign.PinShadow)) Draw.Round(new Rect(card.x, card.y + CSModernDesign.PinShadowY, card.width, card.height), Pal.MapTagShadow, rad);
                Draw.Round(card, Pal.MapTag, rad);
                Draw.RoundOutline(card, Pal.MapPinLine, rad);
                float d = CSModernDesign.PinIconD, g = CSModernDesign.PinGlyph;
                var ic = new Rect(card.x + CSModernDesign.PinPadL, Mathf.Round(card.center.y - d * 0.5f), d, d);
                if (image != null)
                {
                    Draw.Round(ic, Pal.MapTag, d * 0.5f);
                    Draw.RoundOutline(ic, Pal.MapPinLine, d * 0.5f);
                    Draw.Image(new Rect(Mathf.Round(ic.center.x - g * 0.5f), Mathf.Round(ic.center.y - g * 0.5f), g, g), image);
                }
                else
                {
                    Draw.Round(ic, warn ? Pal.MapPinWarnFill : fill ?? Pal.MapPinOkFill, d * 0.5f);
                    Draw.Icon(icon, new Rect(Mathf.Round(ic.center.x - g * 0.5f), Mathf.Round(ic.center.y - g * 0.5f), g, g), warn ? Pal.MapPinWarnInk : ink ?? Pal.MapPinOkInk);
                }
                if (!compact)
                {
                    float x = ic.xMax + CSModernDesign.PinGap, right = card.xMax - CSModernDesign.PinPadR + Draw.FitSlack;
                    float top = Mathf.Round(card.center.y - (CSModernDesign.PinNameH + CSModernDesign.PinStateH) * 0.5f), sy = top + CSModernDesign.PinNameH;
                    Draw.Text(new Rect(x, top, right - x, CSModernDesign.PinNameH), name, CSModernDesign.PinNameFont, Pal.MapTagInk, true);
                    Draw.Dot(new Vector2(x + CSModernDesign.PinDot * 0.5f, sy + CSModernDesign.PinStateH * 0.5f), CSModernDesign.PinDot * 0.5f, dot);
                    float tx = x + CSModernDesign.PinDot + CSModernDesign.PinDotGap;
                    Draw.Text(new Rect(tx, sy, right - tx, CSModernDesign.PinStateH), state, CSModernDesign.PinStateFont, Pal.MapTagSub);
                }
                if (tip != null && Draw.Hover(card)) Tooltip.Draw(card, tip);
            }
            return Draw.Button(card);
        }
    }
}
