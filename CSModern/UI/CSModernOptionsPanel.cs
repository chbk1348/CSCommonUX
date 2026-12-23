using System;
using System.Collections.Generic;
using ColossalFramework.UI;
using UnityEngine;
using D = CSModernUX.CSModernDesign;

namespace CSModernUX
{
    /// <summary>
    /// 게임 설정 화면 안 모드 패널. 게임 UI 패널은 자리만 잡고(투명 · 클릭 받기), 내용은 그 자리에 IMGUI 부품으로 그림 — 모드 창과 같은 모양.
    /// 이어받는 쪽은 Build 에서 AddPage · page.Section · section.Toggle/Steps/Slider/Button/Info/Note 로 짓고, 값은 그릴 때마다 읽음.
    /// </summary>
    public abstract class CSModernOptionsPanel : UIPanel
    {
        const float Pad = D.PanelPad, HeadH = D.PanelHeadH, TabBarH = Tabs.H + Tabs.Pad * 2f, Gap = D.PanelGap;

        readonly List<CSModernPage> pages = new();
        int cur;
        Action rebuild;

        /// <summary>머리 왼쪽 로고(없으면 LogoIcon, 둘 다 없으면 비움).</summary>
        protected virtual Texture Logo => null;

        /// <summary>Logo 가 없을 때 머리 왼쪽에 그릴 아이콘(SVG path, viewBox 24). 둘 다 없으면 자리를 비움.</summary>
        protected virtual string LogoIcon => null;

        protected virtual string Title => CSModernModBase.Instance?.BaseName ?? "";

        /// <summary>강조 색과 그 위 글 색(안 정하면 모드 팔레트).</summary>
        protected virtual void Accents(out Color accent, out Color onAccent) => accent = onAccent = default;

        protected abstract void Build();

        internal void Setup(float width, float height, Action rebuildPanel)
        {
            rebuild = rebuildPanel;
            size = new Vector2(width, height);
            autoLayout = false;
            isInteractive = true;
            try
            {
                Build();
            }
            catch (Exception e)
            {
                CSModernLog.Exception(e, "설정 패널 내용 짓기");
            }
        }

        /// <summary>탭 하나(스크롤되는 카드 묶음).</summary>
        protected CSModernPage AddPage(string name)
        {
            var page = new CSModernPage(name);
            pages.Add(page);
            return page;
        }

        /// <summary>패널을 새로 지음(값이 바뀌어 줄 모양이 달라질 때). KeepPlaceOnRebuild 면 닫지 않고 제자리에서.</summary>
        protected void RebuildPanel()
        {
            if (KeepPlaceOnRebuild) RebuildInPlace();
            else rebuild?.Invoke();
        }

        /// <summary>RebuildPanel 을 닫지 않고 내용만 다시 짓기(탭 · 스크롤 유지 — 앰비언트 사운드팩 바꿈 뒤). 기본 끔 = 패널을 닫고 새로 지음.</summary>
        protected virtual bool KeepPlaceOnRebuild => false;

        /// <summary>패널을 닫지 않고 내용만 다시 지음(탭 · 스크롤 유지).</summary>
        internal void RebuildInPlace()
        {
            var old = new Dictionary<string, CSModernPage>();
            foreach (var p in pages) old[p.Name] = p;
            pages.Clear();
            try
            {
                Build();
            }
            catch (Exception e)
            {
                CSModernLog.Exception(e, "설정 패널 내용 다시 짓기");
            }
            cur = Mathf.Clamp(cur, 0, Mathf.Max(0, pages.Count - 1));
            foreach (var p in pages)
                if (old.TryGetValue(p.Name, out var was)) p.KeepPlace(was);
        }

        /// <summary>게임 UI 자리 → IMGUI 논리 좌표(화면 높이 1080 기준).</summary>
        Rect ScreenRect()
        {
            var cam = GetUIView()?.uiCamera;
            if (cam == null) return default;
            // 네 귀퉁이 차례가 게임마다 달라(3 = 왼쪽 아래였음 → 폭 0) 넷 다 보고 가장 바깥을 씀
            float x0 = float.MaxValue, x1 = float.MinValue, sy0 = float.MaxValue, sy1 = float.MinValue;
            foreach (var corner in GetCorners())
            {
                Vector3 p = cam.WorldToScreenPoint(corner);
                x0 = Mathf.Min(x0, p.x); x1 = Mathf.Max(x1, p.x);
                sy0 = Mathf.Min(sy0, p.y); sy1 = Mathf.Max(sy1, p.y);
            }
            float y0 = Screen.height - sy1, y1 = Screen.height - sy0;
            return new Rect(x0 / Draw.S, y0 / Draw.S, (x1 - x0) / Draw.S, (y1 - y0) / Draw.S);
        }

        /// <summary>맨 위 모달이 설정 화면(이 패널의 조상)일 때만 — 알림 창 · 확인 창이 뜨면 가리지 않게 쉼.</summary>
        bool OnTop()
        {
            var modal = UIView.GetModalComponent();
            if (modal == null) return true;
            for (UIComponent p = this; p != null; p = p.parent)
                if (p == modal) return true;
            return false;
        }

        void OnGUI()
        {
            bool top = OnTop();
            if (!isVisible || pages.Count == 0 || (!top && !CSModernDialog.IsOpen)) return;
            if (!top && Event.current != null && Event.current.type != EventType.Repaint && Event.current.type != EventType.Layout) return;
            try
            {
                Draw.Begin();
                var r = ScreenRect();
                if (r.width < 100f || r.height < 100f) return;
                CSModernToolbar.ClearTip();
                DrawPanel(r);
                Select.Flush();
                CSModernToolbar.DrawTip();
                Draw.EndInput();
            }
            catch (Exception e)
            {
                CSModernLog.Exception(e, "설정 패널 그리기");
            }
        }

        void DrawPanel(Rect r)
        {
            if (Draw.Repaint) Draw.Round(r, Pal.Win, D.RadiusWindow);
            DrawHead(new Rect(r.x, r.y, r.width, HeadH));

            float ty = r.y + HeadH + 12f;
            var labels = new string[pages.Count];
            for (int i = 0; i < pages.Count; i++) labels[i] = pages[i].Name;
            Tabs.At(r.x + Pad, ty + TabBarH * 0.5f, null, labels, cur, null, null, null, true, i =>
            {
                cur = i;
                Select.Close();
            }, r.width - Pad * 2f);

            float top = ty + TabBarH + 12f;
            var view = new Rect(r.x + Pad, top, r.width - Pad * 2f, r.yMax - Pad - top);
            Accents(out CSModernSection.Accent, out CSModernSection.OnAccent);
            pages[cur].Draw(view);
        }

        void DrawHead(Rect h)
        {
            var mod = CSModernModBase.Instance;
            float cy = h.center.y, x = h.x + 20f;
            if (Draw.Repaint)
            {
                var logo = Logo;
                if (logo != null)
                {
                    float lh = logo.width > 0 ? Mathf.Min(24f, 80f * logo.height / logo.width) : 20f;
                    Draw.Image(new Rect(x, cy - lh * 0.5f, 80f, lh), logo);
                }
                else if (!string.IsNullOrEmpty(LogoIcon))
                {
                    var tile = new Rect(x, cy - D.PanelMarkSize * 0.5f, D.PanelMarkSize, D.PanelMarkSize);
                    Draw.Round(tile, Draw.Alpha(Pal.Primary, 0.14f), D.PanelMarkRadius);
                    float ip = (D.PanelMarkSize - D.PanelMarkIcon) * 0.5f;
                    Draw.Icon(LogoIcon, new Rect(tile.x + ip, tile.y + ip, D.PanelMarkIcon, D.PanelMarkIcon), Pal.Primary, 24f, 2f);
                }
                Draw.Fill(new Rect(h.x + Pad, h.yMax, h.width - Pad * 2f, 1f), Pal.DividerFlat);
            }
            // 로고 없는 모드는 자리를 비우지 않음(예전엔 모든 모드에 'F1' 글이 찍혔음)
            if (Logo != null) x += 80f + 12f;
            else if (!string.IsNullOrEmpty(LogoIcon)) x += D.PanelMarkSize + 12f;
            float tw = Mathf.Ceil(Draw.TextWidth(Title, 17f, true));
            if (Draw.Repaint) Draw.Text(new Rect(x, h.y, tw + 2f, h.height), Title, 17f, Pal.Txt, true);
            x += tw + 12f;
            if (mod != null)
            {
                float bw = Button.Width(Icons.Info, "업데이트 내역", true), limit = h.xMax - 16f - bw - 12f;
                string version = mod.Channel == "안정" ? mod.VersionText : mod.VersionText + " · " + mod.Channel;
                float vw = Mathf.Ceil(Draw.TextWidth(version, D.FontMin, false));
                if (Draw.Repaint && x + vw <= limit) Draw.Text(new Rect(x, h.y, vw + 2f, h.height), version, D.FontMin, Pal.Sub);
                x += vw + 12f;
                if (!mod.Patched && x + Badge.At(x, cy, "Harmony 없음", Pal.Warn, null, false) <= limit) Badge.At(x, cy, "Harmony 없음", Pal.Warn);
                Button.In(new Rect(h.xMax - 16f - bw, cy - D.ActionHeightSmall * 0.5f, bw, D.ActionHeightSmall),
                    Icons.Info, "업데이트 내역", null, Tone.Neutral, null, mod.Releases != null, CSModernChangelog.ShowAll);
            }
        }
    }

    /// <summary>탭 하나: 안내 글과 묶음을 위에서 아래로 쌓고 스크롤.</summary>
    public sealed class CSModernPage
    {
        public readonly string Name;
        readonly List<object> items = new();
        float scroll, contentH;
        const float ScrollGutter = 12f; // 오른쪽 스크롤 막대 자리

        internal CSModernPage(string name) => Name = name;

        /// <summary>다시 지은 탭이 옛 자리를 이어받음. 내용 높이도 함께: 0 이면 첫 그리기에서 스크롤이 맨 위로 잘림.</summary>
        internal void KeepPlace(CSModernPage was)
        {
            scroll = was.scroll;
            contentH = was.contentH;
        }

        /// <summary>묶음 하나. desc 는 제목 오른쪽 짧은 글(자리가 모자라면 안 보임).</summary>
        public CSModernSection Section(string title, string desc = null)
        {
            var s = new CSModernSection(title, desc);
            items.Add(s);
            return s;
        }

        /// <summary>묶음 밖 안내 글.</summary>
        public void Note(string text) => items.Add(text);

        internal void Draw(Rect view)
        {
            const float gap = D.GroupGap;
            float w = view.width - ScrollGutter;
            var e = Event.current;
            if (e.type == EventType.ScrollWheel && CSModernUX.Draw.Hover(view))
            {
                scroll += e.delta.y * 20f;
                Select.Close();
                e.Use();
            }
            var bar = view;
            if (ScrollBar.Handle(bar, contentH, ref scroll)) Select.Close();
            scroll = Mathf.Clamp(scroll, 0f, Mathf.Max(0f, contentH - view.height));

            // 부드러운 스크롤: 휠은 목표(scroll)를 바꾸고 그림 · 입력은 다가가는 값(shown)으로
            float shown = CSModernAnim.Smooth(CSModernAnim.Key("options.page", Name), scroll, 16f);
            CSModernUX.Draw.BeginClip(view, new Vector2(0f, shown));
            float y = 0f;
            foreach (var it in items)
            {
                if (it is string note)
                {
                    float nh = CSModernUX.Draw.TextHeight(note, 12f, w - D.CardPad * 2f);
                    if (CSModernUX.Draw.Repaint)
                        CSModernUX.Draw.Text(new Rect(D.CardPad, y, w - D.CardPad * 2f, nh), note, 12f, Pal.Sub, false, TextAnchor.UpperLeft, true);
                    y += nh + gap;
                }
                else if (it is CSModernSection s)
                {
                    float sh = s.Measure(w);
                    // 보이는 칸만 그림(재기는 늘)
                    if (y + sh >= shown - 40f && y <= shown + view.height + 40f) s.Draw(new Rect(0f, y, w, sh));
                    y += sh + gap;
                }
            }
            contentH = Mathf.Max(0f, y - gap);
            CSModernUX.Draw.EndClip();

            ScrollBar.Paint(bar, contentH, scroll);
        }
    }

    /// <summary>묶음 하나: 제목과 줄. 줄은 왼쪽에 이름(14) · 설명(12), 오른쪽에 부품.</summary>
    public sealed class CSModernSection
    {
        /// <summary>강조 색(패널이 그리기 직전에 정함).</summary>
        internal static Color Accent, OnAccent;

        const float Pad = D.CardPad, RowPad = D.Step8, RowMin = D.RowSettingDesc;

        enum Kind { Toggle, Steps, Slider, Button, Info, Note, Progress }

        sealed class Row
        {
            public Kind Kind;
            public string Label, Desc;
            public Func<bool> GetBool;
            public Action<bool> SetBool;
            public string[] Steps;
            public Func<int> GetStep;
            public Action<int> SetStep;
            public float Min, Max, Step;
            public Func<float> GetFloat;
            public Action<float> SetFloat;
            public Func<float, string> Format;
            public string Text;
            public Action Act;
            public CSModernButtonKind ButtonKind;
            public Func<bool> Enabled;
            public Func<string> GetText;
            public Func<bool> Busy;
            public string Badge;
            public Color BadgeColor, NoteColor;
        }

        readonly string title, desc;
        readonly List<Row> rows = new();

        internal CSModernSection(string title, string desc)
        {
            this.title = title;
            this.desc = desc;
        }

        public void Toggle(string label, string desc, Func<bool> get, Action<bool> set) =>
            rows.Add(new Row { Kind = Kind.Toggle, Label = label, Desc = desc, GetBool = get, SetBool = set });

        /// <summary>정해진 단계 중 하나(CSModernUX.Select).</summary>
        public void Steps(string label, string desc, string[] steps, Func<int> get, Action<int> set) =>
            rows.Add(new Row { Kind = Kind.Steps, Label = label, Desc = desc, Steps = steps, GetStep = get, SetStep = set });

        /// <summary>끌기 막대(오른쪽 막대 · 굵은 값).</summary>
        // steps 를 주면 막대 오른쪽에 선택 상자(앰비언트 — 소리마다 사운드팩 음원)
        public void Slider(string label, string desc, float min, float max, float step, Func<float> get, Func<float, string> format, Action<float> set,
            string[] steps = null, Func<int> getStep = null, Action<int> setStep = null) =>
            rows.Add(new Row { Kind = Kind.Slider, Label = label, Desc = desc, Min = min, Max = max, Step = step, GetFloat = get, Format = format, SetFloat = set,
                Steps = steps, GetStep = getStep, SetStep = setStep });

        public void Button(string label, string desc, string text, Action act, CSModernButtonKind kind = CSModernButtonKind.Outline, Func<bool> enabled = null) =>
            rows.Add(new Row { Kind = Kind.Button, Label = label, Desc = desc, Text = text, Act = act, ButtonKind = kind, Enabled = enabled });

        /// <summary>단추 줄 + 단추 왼쪽에 지금 값 글(12 · 흐림 · 그릴 때마다 읽음). value 가 null 이거나 빈 글이면 위 단추 줄과 같은 모양이에요.</summary>
        public void Button(string label, string desc, string text, Func<string> value, Action act, CSModernButtonKind kind = CSModernButtonKind.Outline, Func<bool> enabled = null) =>
            rows.Add(new Row { Kind = Kind.Button, Label = label, Desc = desc, Text = text, GetText = value, Act = act, ButtonKind = kind, Enabled = enabled });

        /// <summary>이름 · 오른쪽 값(· 색 배지).</summary>
        public void Info(string label, string value, string badge = null, Color? badgeColor = null) =>
            rows.Add(new Row { Kind = Kind.Info, Label = label, Text = value, Badge = badge, BadgeColor = badgeColor ?? Pal.Sub });

        /// <summary>진행 막대(CSModernUX.Progress) + 오른쪽 글. get = 0~1, busy 가 true 인 동안 앞에 스피너. 값은 그릴 때마다 읽음(스레드가 올린 값).</summary>
        public void Progress(string label, string desc, Func<float> get, Func<string> text, Func<bool> busy = null) =>
            rows.Add(new Row { Kind = Kind.Progress, Label = label, Desc = desc, GetFloat = get, GetText = text, Busy = busy });

        public void Note(string text, Color? color = null) =>
            rows.Add(new Row { Kind = Kind.Note, Desc = text, NoteColor = color ?? Pal.Sub });

        /// <summary>이름 칸이 RowLabelMinW 넘게 남으면 고르기 칸을 펼침, 아니면 선택 상자.</summary>
        static bool Segments(Row r, float inner) => inner - Segmented.Width(r.Steps) - 16f >= D.RowLabelMinW;

        static float RightWidth(Row r, float inner) => r.Kind switch
        {
            Kind.Toggle => D.SwitchW,
            Kind.Steps => Segments(r, inner) ? Segmented.Width(r.Steps) : 220f,
            Kind.Slider => r.Steps != null && r.Steps.Length > 0 ? 430f : 300f,
            Kind.Button => CSModernUX.Button.Width(null, r.Text, true) + ButtonValueWidth(r),
            Kind.Info => 220f + InfoBadgeWidth(r),
            Kind.Progress => 300f,
            _ => 0f,
        };

        // 값 왼쪽에 붙는 배지 몫(배지 + 8) — 이름 글 폭에서 빼야 값이 이름 위로 겹치지 않음
        static float InfoBadgeWidth(Row r) => string.IsNullOrEmpty(r.Badge) ? 0f : Badge.At(0f, 0f, r.Badge, r.BadgeColor, null, false) + 8f;

        // 단추 왼쪽 값 글 몫(글 폭 + 12, 막대 · 값 알약 사이와 같음) — 값이 없으면 0 이라 예전 단추 줄과 같아요
        const float ButtonValueGap = 12f, ButtonValueFont = 12f;
        static string ButtonValue(Row r) => r.Kind == Kind.Button && r.GetText != null ? r.GetText() : null;
        static float ButtonValueWidth(Row r)
        {
            string v = ButtonValue(r);
            return string.IsNullOrEmpty(v) ? 0f : Mathf.Ceil(CSModernUX.Draw.TextWidth(v, ButtonValueFont, false)) + ButtonValueGap;
        }

        static float ControlHeight(Row r) => r.Kind switch
        {
            Kind.Toggle => 26f,
            Kind.Info => 24f,
            Kind.Progress => 24f,
            Kind.Note => 0f,
            _ => D.ActionHeight,
        };

        // inner = 행 폭(알약) — 글 · 부품은 그 안 좌우 RowIn 안쪽
        float TextWidth(Row r, float inner)
        {
            float rw = RightWidth(r, inner), w = inner;
            return rw > 0f ? w - rw - 16f : w;
        }

        float TextHeight(Row r, float inner)
        {
            float lw = TextWidth(r, inner), h = 0f;
            if (r.Kind == Kind.Note) return CSModernUX.Draw.TextHeight(r.Desc, 12f, lw);
            if (!string.IsNullOrEmpty(r.Label)) h = CSModernUX.Draw.TextHeight(r.Label, 14f, lw);
            if (!string.IsNullOrEmpty(r.Desc)) h += 2f + CSModernUX.Draw.TextHeight(r.Desc, 12f, lw);
            return h;
        }

        float RowHeight(Row r, float inner) => Mathf.Max(RowMin, Mathf.Max(TextHeight(r, inner), ControlHeight(r)) + RowPad * 2f);

        bool HasTitle => !string.IsNullOrEmpty(title);

        internal float Measure(float width)
        {
            float body = 0f;
            foreach (var r in rows) body += RowHeight(r, width - Pad * 2f);
            return Surface.Height(Surface.Kind.Card, body, HasTitle);
        }

        internal void Draw(Rect card)
        {
            float inner = card.width - Pad * 2f, y = card.y + Pad;
            var c = Surface.Frame(card, Surface.Kind.Card);
            if (HasTitle) y = Surface.Head(c, Surface.Kind.Card, title, CSModernUX.Section.SubFits(inner, title, desc) ? desc : null);
            foreach (var r in rows)
            {
                float rh = RowHeight(r, inner);
                DrawRow(r, new Rect(card.x + Pad, y, inner, rh), inner);
                y += rh;
            }
        }

        void DrawRow(Row r, Rect row, float inner)
        {
            float top = row.y + RowPad, body = row.height - RowPad * 2f, cy = top + body * 0.5f;
            float lw = TextWidth(r, inner);

            if (CSModernUX.Draw.Repaint)
            {
                if (r.Kind == Kind.Note)
                    CSModernUX.Draw.Text(new Rect(row.x, top, lw, body), r.Desc, 12f, r.NoteColor, false, TextAnchor.UpperLeft, true);
                else
                {
                    float th = TextHeight(r, inner), ty = cy - th * 0.5f;
                    if (!string.IsNullOrEmpty(r.Label))
                    {
                        float lh = CSModernUX.Draw.TextHeight(r.Label, 14f, lw);
                        CSModernUX.Draw.Text(new Rect(row.x, ty, lw, lh), r.Label, 14f, Pal.InkTxt, false, TextAnchor.UpperLeft, true);
                        ty += lh + 2f;
                    }
                    if (!string.IsNullOrEmpty(r.Desc))
                        CSModernUX.Draw.Text(new Rect(row.x, ty, lw, CSModernUX.Draw.TextHeight(r.Desc, 12f, lw)), r.Desc, 12f, Pal.InkDim, false, TextAnchor.UpperLeft, true);
                }
            }

            float rw = RightWidth(r, inner), rx = row.xMax - rw;
            switch (r.Kind)
            {
                case Kind.Toggle:
                {
                    bool on = r.GetBool();
                    if (Switch.In(Switch.At(row), on, Accent, OnAccent)) Safe(() => r.SetBool(!on), r.Label);
                    break;
                }
                case Kind.Steps:
                {
                    int cur = Mathf.Clamp(r.GetStep(), 0, r.Steps.Length - 1);
                    if (Segments(r, inner))
                    {
                        Segmented.In(new Rect(rx, Mathf.Round(cy - D.SegH * 0.5f), rw, D.SegH), r.Steps, cur, out int picked);
                        if (picked >= 0) Safe(() => r.SetStep(picked), r.Label);
                        break;
                    }
                    Select.In(new Rect(rx, Mathf.Round(cy - 20f), rw, 40f), r.Steps[cur], null, r.Steps, null, cur,
                        i => Safe(() => r.SetStep(i), r.Label));
                    break;
                }
                case Kind.Slider:
                {
                    // 막대 + 오른쪽 값
                    const float valueW = 64f, valueH = 28f;
                    // steps 가 있으면 선택 상자(폭 178)를 오른쪽 끝에, 막대 · 값 알약은 그 왼쪽(사이 12)
                    bool hasSteps = r.Steps != null && r.Steps.Length > 0;
                    const float dropW = 178f, dropGap = 12f;
                    float boxR = hasSteps ? row.xMax - dropW - dropGap : row.xMax;
                    float v = r.GetFloat();
                    var track = new Rect(rx, Mathf.Round(cy - 9f), boxR - rx - valueW - 12f, 18f);
                    float nv = CSModernUX.Slider.In(track, v, r.Min, r.Max, r.Step, out _);
                    if (!Mathf.Approximately(nv, v)) Safe(() => r.SetFloat(nv), r.Label);
                    if (hasSteps)
                    {
                        int cur = Mathf.Clamp(r.GetStep(), 0, r.Steps.Length - 1);
                        Select.In(new Rect(row.xMax - dropW, Mathf.Round(cy - 20f), dropW, 40f), r.Steps[cur], null, r.Steps, null, cur,
                            i => Safe(() => r.SetStep(i), r.Label));
                    }
                    if (CSModernUX.Draw.Repaint)
                    {
                        var vr = new Rect(boxR - valueW, Mathf.Round(cy - valueH * 0.5f), valueW, valueH);
                        CSModernUX.Draw.TextFit(vr, r.Format(r.GetFloat()), D.FontBody, Pal.InkTxt, false, TextAnchor.MiddleRight);
                    }
                    break;
                }
                case Kind.Button:
                {
                    bool enabled = r.Act != null && (r.Enabled == null || r.Enabled());
                    var tone = r.ButtonKind == CSModernButtonKind.Danger ? Tone.Danger : r.ButtonKind == CSModernButtonKind.Primary ? Tone.Primary : Tone.Neutral;
                    float vw = ButtonValueWidth(r);
                    if (vw > 0f && CSModernUX.Draw.Repaint)
                        CSModernUX.Draw.TextFit(new Rect(rx, cy - 12f, vw - ButtonValueGap, 24f), ButtonValue(r), ButtonValueFont, Pal.Sub, false, TextAnchor.MiddleRight);
                    var br = new Rect(rx + vw, Mathf.Round(cy - D.BtnSmallH * 0.5f), rw - vw, D.BtnSmallH);
                    if (CSModernUX.Button.Paint(br, r.Text, tone, Accent, OnAccent, null, enabled)) Safe(r.Act, r.Text);
                    break;
                }
                case Kind.Progress:
                {
                    bool busy = r.Busy != null && r.Busy();
                    const float textW = 84f, spinW = 28f;
                    float bx = rx + (busy ? spinW : 0f);
                    if (busy) CSModernUX.Draw.Spinner(new Vector2(rx + 10f, cy), 9f, 2f, Pal.Sub);
                    CSModernUX.Progress.In(new Rect(bx, cy - 8f, row.xMax - textW - 8f - bx, 16f), r.GetFloat());
                    if (CSModernUX.Draw.Repaint)
                        CSModernUX.Draw.TextFit(new Rect(row.xMax - textW, cy - 12f, textW, 24f), r.GetText(), 13f, Pal.Txt, true, TextAnchor.MiddleRight);
                    break;
                }
                case Kind.Info:
                {
                    float right = row.xMax;
                    if (!string.IsNullOrEmpty(r.Badge))
                    {
                        float bw = Badge.At(0f, cy, r.Badge, r.BadgeColor, null, false);
                        right -= bw;
                        Badge.At(right, cy, r.Badge, r.BadgeColor);
                        right -= 8f;
                    }
                    if (!string.IsNullOrEmpty(r.Text) && CSModernUX.Draw.Repaint)
                        CSModernUX.Draw.TextFit(new Rect(right - 200f, cy - 12f, 200f, 24f), r.Text, 14f, Pal.Txt, true, TextAnchor.MiddleRight);
                    break;
                }
            }
        }

        static void Safe(Action act, string what)
        {
            try
            {
                act?.Invoke();
            }
            catch (Exception e)
            {
                CSModernLog.Exception(e, what);
            }
        }
    }
}
