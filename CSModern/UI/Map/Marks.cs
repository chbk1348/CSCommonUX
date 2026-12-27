using ColossalFramework.Math;
using UnityEngine;

namespace CSModernUX
{
    /// <summary>
    /// 지도 마커 그리기(선 · 구역 도구 공통): 크기는 화면 px 로 고정(S · M · L, 줌과 상관없음),
    /// 색 점은 흰 테두리, 흰 손잡이는 모드 색 테두리(Pal.MapArea). 역할마다 모양 — 색 원 = 마지막 점 · 커서(M) · 가리킨 자리(L) · 시설, 흰 원 = 시작점,
    /// Spot = 다음 자리, 사각 = 꼭짓점(Close = 모드 색으로 채운, 눌러서 닫기), 마름모 = 곡선 조절점, 링 = 아래가 보여야 하는 자리. 그리기는 MapStroke.
    /// </summary>
    public static class Marks
    {
        public enum Tier { S, M, L }

        static float Size(Tier t) => t switch { Tier.S => CSModernDesign.MarkS, Tier.M => CSModernDesign.MarkM, _ => CSModernDesign.MarkL };

        /// <summary>화면 px 를 그 자리의 세계 m 로(카메라에서 그 점까지 거리 · 세로 시야각 기준).</summary>
        public static float Px(RenderManager.CameraInfo cam, Vector3 p, float px)
        {
            var c = Camera.main;
            float fov = c != null ? c.fieldOfView : 45f;
            float d = Vector3.Distance(cam.m_position, p);
            return 2f * d * Mathf.Tan(fov * 0.5f * Mathf.Deg2Rad) / Mathf.Max(1, Screen.height) * px;
        }

        /// <summary>흰 면에는 모드 색 테두리, 색 면에는 흰 테두리.</summary>
        static Color Edge(Color c) => Draw.Alpha(c.r > 0.99f && c.g > 0.99f && c.b > 0.99f ? Pal.MapArea : Pal.MapEdge, c.a);

        /// <summary>다음 자리 · 고를 수 있는 자리: 작은 흰 점(옅은 테두리).</summary>
        public static void Spot(RenderManager.CameraInfo cam, Vector3 p)
        {
            float d = Px(cam, p, CSModernDesign.MarkS);
            MapStroke.Circle(cam, p, Pal.MapSpotEdge, d + Px(cam, p, CSModernDesign.MarkHalo));
            MapStroke.Circle(cam, p, Pal.MapEdge, d);
        }

        /// <summary>채운 원(노드 · 시설).</summary>
        public static void Disc(RenderManager.CameraInfo cam, Color color, Vector3 p, Tier t)
        {
            float d = Px(cam, p, Size(t)), h = Px(cam, p, CSModernDesign.MarkHalo * 2f);
            MapStroke.Circle(cam, p, Edge(color), d + h);
            MapStroke.Circle(cam, p, color, d);
        }

        /// <summary>속이 빈 링(선택 · 커서 · 추천 자리) — 아래에 있는 것이 보임.</summary>
        public static void Ring(RenderManager.CameraInfo cam, Color color, Vector3 p, Tier t, float scale = 1f)
        {
            float r = Px(cam, p, Size(t) * scale) * 0.5f, th = Px(cam, p, CSModernDesign.MarkRing);
            MapStroke.Ring(cam, p, r, Edge(color), th * 2f);
            MapStroke.Ring(cam, p, r, color, th);
        }

        /// <summary>찍은 꼭짓점: 흰 사각(bad = 지우는 구역).</summary>
        public static void Vertex(RenderManager.CameraInfo cam, Vector3 p, bool bad = false) => Quad(cam, Pal.MapHandle, p, CSModernDesign.MarkS, 0f, bad ? Pal.MapBad : Pal.MapArea);

        /// <summary>사각(꼭짓점 손잡이).</summary>
        public static void Square(RenderManager.CameraInfo cam, Color color, Vector3 p, Tier t) => Quad(cam, color, p, Size(t), 0f, Edge(color));

        /// <summary>누르면 구역이 닫히는 첫 꼭짓점.</summary>
        public static void Close(RenderManager.CameraInfo cam, Vector3 p, bool bad = false) => Quad(cam, bad ? Pal.MapBad : Pal.MapArea, p, CSModernDesign.MarkClose, 0f, Pal.MapEdge);

        /// <summary>마름모(곡선 조절점).</summary>
        public static void Diamond(RenderManager.CameraInfo cam, Color color, Vector3 p, Tier t) => Quad(cam, color, p, Size(t), 45f, Edge(color));

        static void Quad(RenderManager.CameraInfo cam, Color color, Vector3 p, float px, float deg, Color edge)
        {
            for (int pass = 0; pass < 2; pass++)
            {
                float half = Px(cam, p, px * 0.5f + (pass == 0 ? CSModernDesign.MarkHalo : 0f));
                var rot = Quaternion.Euler(0f, deg, 0f);
                var q = new Quad3(p + rot * new Vector3(-half, 0f, -half), p + rot * new Vector3(-half, 0f, half),
                    p + rot * new Vector3(half, 0f, half), p + rot * new Vector3(half, 0f, -half));
                MapStroke.Quad(cam, q, pass == 0 ? edge : color);
            }
        }
    }
}
