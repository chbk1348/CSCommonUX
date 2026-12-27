using System.Collections.Generic;
using ColossalFramework;
using ColossalFramework.Math;
using UnityEngine;

namespace CSModernUX
{
    /// <summary>
    /// 지도 선 그리기(게임 덧그림 — 땅 위에 비침): 도로를 따르는 곡선 · 곧은 선 · 점선 · 구역 외곽선 · 원.
    /// 공통 규칙: 직접 지정한 점과 점 사이에는 선만 보임. 도로를 따라 채운 중간 점에는 점 · 손잡이 · 이음 자국을 그리지 않음(곡선은 Outline 의 soft, 점선은 Dashes).
    /// 도구의 RenderOverlay 안에서만 부름. 모든 선 끝은 평평함(cut = 굵기 × 0.5, 게임 NetTool 과 같음) — 반투명한 둥근 끝이 이음매마다 겹쳐 점으로 보이지 않게.
    /// halo = 어느 땅에서도 또렷하게 밑에 까는 흰 테두리(Pal.MapEdge, 본선의 1.8배 — 점선이어도 테두리는 이어짐). 점 표시는 Marks.
    /// </summary>
    public static class MapStroke
    {
        /// <summary>선 위아래로 비칠 높이(m) · 이보다 크게 꺾이면 모서리(도).</summary>
        public const float Span = 20f, CornerAngle = 35f;

        /// <summary>Outline 의 soft 에 넣으면 모든 꼭짓점이 모서리.</summary>
        public static readonly bool[] AllCorners = new bool[0];

        static OverlayEffect Fx => Singleton<RenderManager>.instance.OverlayEffect;

        static void Called() => Singleton<ToolManager>.instance.m_drawCallData.m_overlayCalls++;

        public static Color Halo(Color c) => Draw.Alpha(Pal.MapEdge, c.a);

        public static float HaloWidth(float width) => width * 1.8f;

        /// <summary>다 그린 선 · 구역의 진하기와 굵기 배율(그리는 중 · 가리킴 · 고름은 1).</summary>
        public const float DoneAlpha = 0.75f, DoneWidth = 0.7f;

        /// <summary>카메라 거리에 맞춘 선 굵기(m): 멀리서도 가늘어지지 않게.</summary>
        public static float Width(float min, float max)
        {
            var cc = ToolsModifierControl.cameraController;
            return Mathf.Clamp((cc != null ? cc.m_currentSize : 500f) * 0.00175f, min, max);
        }

        /// <summary>곡선 하나.</summary>
        public static void Curve(RenderManager.CameraInfo cam, Bezier3 b, Color color, float width, float span = Span)
        {
            float cut = width * 0.5f;
            Fx.DrawBezier(cam, color, b, width, cut, cut, Mathf.Min(b.a.y, b.d.y) - span, Mathf.Max(b.a.y, b.d.y) + span, false, true);
            Called();
        }

        /// <summary>흰 테두리를 두른 곡선 하나. 조각을 이어 그리는 라인은 테두리를 모두 깐 다음 본선을 그려야 이음매가 안 보임(Curve 두 번).</summary>
        public static void Cased(RenderManager.CameraInfo cam, Bezier3 b, Color color, float width, float span = Span)
        {
            Curve(cam, b, Halo(color), HaloWidth(width), span);
            Curve(cam, b, color, width, span);
        }

        /// <summary>도로 가운데 곡선.</summary>
        public static Bezier3 Road(ushort seg)
        {
            var nm = Singleton<NetManager>.instance;
            ref NetSegment s = ref nm.m_segments.m_buffer[seg];
            var b = new Bezier3 { a = nm.m_nodes.m_buffer[s.m_startNode].m_position, d = nm.m_nodes.m_buffer[s.m_endNode].m_position };
            NetSegment.CalculateMiddlePoints(b.a, s.m_startDirection, b.d, s.m_endDirection, true, true, out b.b, out b.c);
            return b;
        }

        static readonly Vector3[] box = new Vector3[4];

        /// <summary>건물 바닥 네모(고름 · 가리킴 · 놓을 수 없음).</summary>
        public static void Building(RenderManager.CameraInfo cam, ushort id, Color color, float width, float span = Span, bool hatch = false)
        {
            ref Building b = ref Singleton<BuildingManager>.instance.m_buildings.m_buffer[id];
            Vector3 x = new Vector3(Mathf.Cos(b.m_angle), 0f, Mathf.Sin(b.m_angle)) * (b.Width * 4f), z = new Vector3(Mathf.Sin(b.m_angle), 0f, -Mathf.Cos(b.m_angle)) * (b.Length * 4f);
            box[0] = b.m_position - x - z;
            box[1] = b.m_position + x - z;
            box[2] = b.m_position + x + z;
            box[3] = b.m_position - x + z;
            if (hatch) Hatch(cam, box, 4, Draw.Alpha(color, color.a * HatchAlpha), width * 0.6f, width * 5f, span);
            Outline(cam, box, 4, true, color, width, true, AllCorners, span);
        }

        /// <summary>곧은 선 하나(dash &gt; 0 = 점선 한 칸 길이 m).</summary>
        public static void Segment(RenderManager.CameraInfo cam, Vector3 a, Vector3 b, Color color, float width, float dash = 0f, bool halo = false, float span = Span)
        {
            float minY = Mathf.Min(a.y, b.y) - span, maxY = Mathf.Max(a.y, b.y) + span;
            if (halo)
            {
                Fx.DrawSegment(cam, Halo(color), new Segment3(a, b), HaloWidth(width), 0f, minY, maxY, false, true);
                Called();
            }
            Fx.DrawSegment(cam, color, new Segment3(a, b), width, dash, minY, maxY, false, true);
            Called();
        }

        /// <summary>한 줄에 그리는 점선 칸 수 상한(긴 줄은 칸이 길어짐).</summary>
        const int MaxDashes = 160;

        /// <summary>꺾인 줄 점선: 칸이 중간 점과 상관없이 이어짐(변마다 Segment 점선을 새로 시작하면 짧은 변이 점으로 보임).</summary>
        public static void Dashes(RenderManager.CameraInfo cam, IList<Vector3> pts, int count, bool closed, Color color, float width, float dash, bool halo = false, float span = Span)
        {
            float total = Length(pts, count, closed);
            if (total < 0.01f) return;
            float step = Mathf.Max(dash, total / (MaxDashes * 2));
            if (halo) Pass(cam, pts, count, closed, Halo(color), HaloWidth(width), null, span);
            int edge = 0;
            float passed = 0f;
            for (float s = 0f; s < total; s += step * 2f)
            {
                Vector3 a = At(pts, count, closed, s, ref edge, ref passed), b = At(pts, count, closed, Mathf.Min(s + step, total), ref edge, ref passed), d = (b - a) / 3f;
                Curve(cam, new Bezier3(a, a + d, b - d, b), color, width, span);
            }
        }

        /// <summary>이어진 곡선들(도로 조각 · 교차로 이음) 점선: 칸이 조각 경계와 상관없이 이어짐.</summary>
        public static void Dashes(RenderManager.CameraInfo cam, IList<Bezier3> curves, Color color, float width, float dash, bool halo = false, float span = Span)
        {
            float total = 0f, passed = 0f;
            for (int i = 0; i < curves.Count; i++)
            {
                total += Length(curves[i]);
                if (halo) Curve(cam, curves[i], Halo(color), HaloWidth(width), span);
            }
            float step = Mathf.Max(dash, total / (MaxDashes * 2));
            if (step <= 0f) return;
            for (int i = 0; i < curves.Count; i++)
            {
                float len = Length(curves[i]);
                for (float d = -(passed % (step * 2f)); d < len; d += step * 2f)
                {
                    float a = Mathf.Max(0f, d), e = Mathf.Min(len, d + step);
                    if (e > a + 0.05f) Curve(cam, curves[i].Cut(a / len, e / len), color, width, span);
                }
                passed += len;
            }
        }

        static float Length(Bezier3 b)
        {
            float len = 0f;
            Vector3 p = b.a;
            for (int i = 1; i <= 8; i++)
            {
                Vector3 q = b.Position(i / 8f);
                len += Vector3.Distance(p, q);
                p = q;
            }
            return len;
        }

        /// <summary>빗금 진하기.</summary>
        public const float HatchAlpha = 0.45f;
        const int MaxHatch = 80;
        static readonly float[] cross = new float[64];

        /// <summary>구역 안 45° 빗금(그리는 구역에 깔릴 바닥을 미리 알림). gap = 줄 사이 m, 큰 구역은 80줄까지만 촘촘해짐.</summary>
        public static void Hatch(RenderManager.CameraInfo cam, IList<Vector3> pts, int count, Color color, float width, float gap, float span = Span)
        {
            if (count < 3) return;
            float lo = float.MaxValue, hi = float.MinValue, low = float.MaxValue, high = float.MinValue;
            for (int i = 0; i < count; i++)
            {
                float d = pts[i].x + pts[i].z;
                lo = Mathf.Min(lo, d);
                hi = Mathf.Max(hi, d);
                low = Mathf.Min(low, pts[i].y);
                high = Mathf.Max(high, pts[i].y);
            }
            // 비탈에 걸친 구역도 낮은 곳부터 높은 곳까지 비침
            float y = (low + high) * 0.5f;
            span += (high - low) * 0.5f;
            gap = Mathf.Max(gap, (hi - lo) / MaxHatch);
            if (gap <= 0f) return;
            // 땅에 붙은 간격이라 커서를 움직여도 줄이 흐르지 않음
            for (float d = (Mathf.Floor(lo / gap) + 1f) * gap; d < hi; d += gap)
            {
                int n = Crossings(pts, count, d);
                for (int k = 0; k + 1 < n; k += 2)
                    Segment(cam, new Vector3(cross[k], y, d - cross[k]), new Vector3(cross[k + 1], y, d - cross[k + 1]), color, width, span: span);
            }
        }

        /// <summary>x + z = d 줄이 다각형 변과 만나는 x 들(작은 것부터 cross 에). 개수를 돌려줌.</summary>
        static int Crossings(IList<Vector3> pts, int count, float d)
        {
            int n = 0;
            for (int i = 0; i < count && n < cross.Length; i++)
            {
                Vector3 a = pts[i], b = pts[(i + 1) % count];
                float da = a.x + a.z - d, db = b.x + b.z - d;
                if (da > 0f == db > 0f) continue;
                float x = Mathf.Lerp(a.x, b.x, da / (da - db));
                int k = n++;
                for (; k > 0 && cross[k - 1] > x; k--) cross[k] = cross[k - 1];
                cross[k] = x;
            }
            return n;
        }

        static float Length(IList<Vector3> pts, int count, bool closed)
        {
            float total = 0f;
            for (int i = closed ? 0 : 1; i < count; i++) total += Vector3.Distance(pts[(i + count - 1) % count], pts[i]);
            return total;
        }

        /// <summary>줄을 따라 s m 간 자리. edge · passed = 지금 변과 그 앞까지 길이(앞으로만 감).</summary>
        static Vector3 At(IList<Vector3> pts, int count, bool closed, float s, ref int edge, ref float passed)
        {
            int last = (closed ? count : count - 1) - 1;
            for (; ; )
            {
                Vector3 a = pts[edge], b = pts[(edge + 1) % count];
                float len = Vector3.Distance(a, b);
                if (s <= passed + len || edge >= last) return len > 0f ? Vector3.Lerp(a, b, (s - passed) / len) : b;
                passed += len;
                edge++;
            }
        }

        /// <summary>채운 원(size = 지름 m).</summary>
        public static void Circle(RenderManager.CameraInfo cam, Vector3 p, Color color, float size, bool halo = false, float span = Span)
        {
            if (halo)
            {
                Fx.DrawCircle(cam, Halo(color), p, HaloWidth(size), p.y - span, p.y + span, false, true);
                Called();
            }
            Fx.DrawCircle(cam, color, p, size, p.y - span, p.y + span, false, true);
            Called();
        }

        /// <summary>채운 사각.</summary>
        public static void Quad(RenderManager.CameraInfo cam, Quad3 q, Color color, float span = Span)
        {
            float minY = Mathf.Min(Mathf.Min(q.a.y, q.b.y), Mathf.Min(q.c.y, q.d.y)) - span, maxY = Mathf.Max(Mathf.Max(q.a.y, q.b.y), Mathf.Max(q.c.y, q.d.y)) + span;
            Fx.DrawQuad(cam, color, q, minY, maxY, false, true);
            Called();
        }

        /// <summary>속이 빈 원(반지름 m): 사분원 곡선 네 개.</summary>
        public static void Ring(RenderManager.CameraInfo cam, Vector3 p, float radius, Color color, float width, float span = Span, bool halo = false)
        {
            if (halo) Ring(cam, p, radius, Halo(color), HaloWidth(width), span);
            const float k = 0.5523f;
            for (int q = 0; q < 4; q++)
            {
                Vector3 u = Quarter(q) * radius, v = Quarter(q + 1) * radius;
                Curve(cam, new Bezier3(p + u, p + u + v * k, p + v + u * k, p + v), color, width, span);
            }
        }

        static Vector3 Quarter(int q) => (q & 3) switch { 0 => Vector3.right, 1 => Vector3.forward, 2 => Vector3.left, _ => Vector3.back };

        /// <summary>
        /// 꺾인 줄 · 구역 외곽선(closed = 닫힌 구역). 곡선 점은 앞뒤 변이 같은 방향으로 이어져 한 줄로 보임.
        /// soft: null = 35° 안으로 꺾인 점을 곡선으로 봄(모서리는 비워 둠), 있으면 참인 점만 곡선이고 나머지 모서리는 원으로 메움.
        /// </summary>
        public static void Outline(RenderManager.CameraInfo cam, IList<Vector3> pts, int count, bool closed, Color color, float width, bool halo = false, IList<bool> soft = null, float span = Span)
        {
            // 테두리를 모두 깐 다음 본선: 다음 변의 테두리가 앞 변 끝을 덮지 않게
            if (halo) Pass(cam, pts, count, closed, Halo(color), HaloWidth(width), soft, span);
            Pass(cam, pts, count, closed, color, width, soft, span);
        }

        static void Pass(RenderManager.CameraInfo cam, IList<Vector3> pts, int count, bool closed, Color color, float width, IList<bool> soft, float span)
        {
            int edges = closed ? count : count - 1;
            for (int i = 0; i < edges; i++)
            {
                int j = (i + 1) % count;
                Vector3 a = pts[i], b = pts[j], edge = b - a;
                if (edge.sqrMagnitude < 0.01f) continue;
                float k = edge.magnitude / 3f;
                Curve(cam, new Bezier3(a, a + Joint(pts, count, closed, i, edge, soft) * k, b - Joint(pts, count, closed, j, edge, soft) * k, b), color, width, span);
            }
            if (soft == null) return;
            for (int i = closed ? 0 : 1; i < edges; i++)
                if (Corner(pts, count, i, soft)) Circle(cam, pts[i], color, width, false, span);
        }

        /// <summary>손잡이를 보일 점: 35° 보다 크게 꺾인 모서리 · 열린 줄의 끝(곡선을 이루는 중간 점은 아님).</summary>
        public static bool Handle(IList<Vector3> pts, int count, bool closed, int i) => !closed && (i == 0 || i == count - 1) || Corner(pts, count, i, null);

        static bool Corner(IList<Vector3> pts, int count, int i, IList<bool> soft)
        {
            if (soft != null) return i >= soft.Count || !soft[i];
            Vector3 p = pts[i];
            return Vector3.Angle(p - pts[(i + count - 1) % count], pts[(i + 1) % count] - p) > CornerAngle;
        }

        /// <summary>꼭짓점 i 의 이음 방향: 곡선 점이면 앞뒤 점 차이, 끝 · 모서리면 이 변 방향.</summary>
        static Vector3 Joint(IList<Vector3> pts, int count, bool closed, int i, Vector3 edge, IList<bool> soft)
        {
            if (!closed && (i == 0 || i == count - 1) || Corner(pts, count, i, soft)) return edge.normalized;
            return (pts[(i + 1) % count] - pts[(i + count - 1) % count]).normalized;
        }

        /// <summary>이음 규칙 자가 점검. 틀리면 설명, 맞으면 null.</summary>
        public static string Check()
        {
            var bend = new[] { Vector3.zero, new Vector3(10f, 0f, 0f), new Vector3(20f, 0f, 3f), new Vector3(20f, 0f, 20f) };
            Vector3 e = bend[2] - bend[1];
            if (Vector3.Distance(Joint(bend, 4, false, 1, e, null), (bend[2] - bend[0]).normalized) > 0.001f) return "지도 선: 완만한 꺾임이 곡선이 아님";
            if (Vector3.Distance(Joint(bend, 4, false, 2, e, null), e.normalized) > 0.001f) return "지도 선: 큰 꺾임이 모서리가 아님";
            if (Vector3.Distance(Joint(bend, 4, false, 1, e, AllCorners), e.normalized) > 0.001f) return "지도 선: 모두 모서리";
            if (Corner(bend, 4, 2, new[] { false, false, true, false })) return "지도 선: 곡선으로 정한 점";
            if (Vector3.Distance(Joint(bend, 4, false, 0, bend[1], null), Vector3.right) > 0.001f) return "지도 선: 끝 점 방향";
            if (Handle(bend, 4, false, 1) || !Handle(bend, 4, false, 2) || !Handle(bend, 4, false, 0)) return "지도 선: 손잡이 자리";
            var box = new[] { Vector3.zero, new Vector3(10f, 0f, 0f), new Vector3(10f, 0f, 10f), new Vector3(0f, 0f, 10f) };
            if (Crossings(box, 4, 6f) != 2 || Mathf.Abs(cross[0]) > 0.001f || Mathf.Abs(cross[1] - 6f) > 0.001f || Crossings(box, 4, 30f) != 0) return "지도 선: 빗금";
            var row = new[] { Vector3.zero, new Vector3(1f, 0f, 0f), new Vector3(2f, 0f, 0f), new Vector3(2f, 0f, 0f), new Vector3(10f, 0f, 0f) };
            int edge = 0;
            float passed = 0f;
            if (Mathf.Abs(Length(row, 5, false) - 10f) > 0.001f || Mathf.Abs(Length(row, 5, true) - 20f) > 0.001f) return "지도 선: 길이";
            if (Vector3.Distance(At(row, 5, false, 1.5f, ref edge, ref passed), new Vector3(1.5f, 0f, 0f)) > 0.001f) return "지도 선: 점선 자리";
            if (Vector3.Distance(At(row, 5, false, 6f, ref edge, ref passed), new Vector3(6f, 0f, 0f)) > 0.001f) return "지도 선: 겹친 점을 지난 점선 자리";
            if (Vector3.Distance(At(row, 5, false, 10f, ref edge, ref passed), row[4]) > 0.001f) return "지도 선: 점선 끝";
            return null;
        }
    }
}
