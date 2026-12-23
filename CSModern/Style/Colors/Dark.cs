using UnityEngine;

namespace CSModernUX
{
    /// <summary>다크 값. 라이트 값은 Light.cs — 서로 읽지 않음.</summary>
    internal static class CSModernDark
    {
        static Color H(string hex) => Draw.Hex(hex);
        static Color Glow(float a) => new(1f, 1f, 1f, a);
        static Color Shine(float a) => new(236f / 255f, 238f / 255f, 242f / 255f, a);

        /// <summary>팔레트: 면 · 글 · 면 위 글 / 파스텔 채움 · 글 · 서브 글(서브 채움 = 채움 18%).</summary>
        static string[] Colors(CSModernPalette p) => p switch
        {
            CSModernPalette.F1Red => new[] { "#E10600", "#FF5A4E", "#FFFFFF", "#FFC9C4", "#5C0F0B", "#FFE0DD" },
            CSModernPalette.Sky => new[] { "#2E9BFF", "#6CB4FF", "#06121A", "#BFE0FF", "#0A2E55", "#DCEEFF" },
            CSModernPalette.Gold => new[] { "#2ED4BF", "#2ED4BF", "#06121A", "#FFE49A", "#4A3500", "#FFF0C2" },
            CSModernPalette.Violet => new[] { "#2ED4BF", "#2ED4BF", "#06121A", "#D4C8FF", "#2E1F66", "#E8E0FF" },
            _ => new[] { "#2ED4BF", "#2ED4BF", "#06121A", "#B8EFE6", "#0A3D37", "#D3F5EF" },
        };

        public static void Apply(CSModernPalette palette, bool separateOk)
        {
            var c = Colors(palette);
            Color fill = H(c[3]), ink = H(c[4]), subInk = H(c[5]), subFill = Draw.Alpha(fill, 0.18f);
            bool teal = palette == CSModernPalette.Teal;

            Pal.Win = H("#14171C"); Pal.Band = H("#0E1014"); Pal.Card = H("#1B1F26"); Pal.Inset = H("#262B33"); Pal.Hero = H("#20252D"); Pal.Dialog = H("#1B1F26");
            Pal.Well = H("#0E1014"); Pal.Plate = H("#1B1F26"); Pal.PlateLine = H("#2A2F38"); Pal.PlateSub = H("#9AA3AF");
            Pal.Line = H("#343A44"); Pal.Line2 = H("#4A515D");
            Pal.Selected = H("#3A404B"); Pal.OnSelected = Color.white; Pal.Strong = Color.white; Pal.Haze = Color.white;
            Pal.Txt = H("#F2F4F7"); Pal.Light = H("#C9CFD8"); Pal.Body = H("#DDE2E8"); Pal.Sub = H("#B4BCC7"); Pal.Dim = H("#959EAA");

            Pal.Primary = H(c[0]); Pal.PrimaryInk = H(c[1]); Pal.OnPrimary = H(c[2]); Pal.AccentInk = H("#06121A");
            Pal.Accent = H("#E10600"); Pal.RedAccent = H("#FF6B5E"); Pal.Pink = H("#FFB3AE");
            Pal.Teal = H("#2ED4BF"); Pal.Ok = H("#5CC8FF"); Pal.Warn = H("#FFA94D"); Pal.Red = H("#FF6B5E");
            Pal.Green = H("#22C55E"); Pal.Yellow = H("#F5C400");
            Pal.DoneDot = H("#1F4D33"); Pal.DoneInk = H("#4CC787"); Pal.TodoDot = H("#4D1F1C"); Pal.WarnDot = H("#3A2A14");
            Pal.SeriesWec = H("#12A594"); Pal.SeriesNascar = H("#FFD100");
            Pal.CatViolet = H("#C9A6FF");

            Pal.GroundDeep = H("#0E1014"); Pal.GroundPage = H("#14171C"); Pal.GroundCard = H("#191C22"); Pal.GroundRaised = H("#20242B");
            Pal.InkTxt = H("#ECEEF2"); Pal.InkSub = H("#9AA3AF"); Pal.InkDim = H("#848C98");
            Pal.Hairline = Shine(0.08f); Pal.DividerFlat = Shine(0.18f); Pal.SelectedTopLine = Shine(0.08f); Pal.FocusLine = Shine(0.32f); Pal.RefLine = Shine(0.48f);
            Pal.AccentF1 = H("#FFC9C4"); Pal.OnAccentF1 = H("#5C0F0B");
            Pal.AccentNascar = H("#FFE49A"); Pal.OnAccentNascar = H("#4A3500");
            Pal.AccentWec = H("#C6D8FF"); Pal.OnAccentWec = H("#14305C");
            Pal.SemGood = H("#4CC38A"); Pal.SemWarn = H("#E8B04A"); Pal.SemBad = H("#E5484D"); Pal.OnSemBad = H("#1C0A0B");
            Pal.Scrim = new Color(5f / 255f, 6f / 255f, 8f / 255f, 0.62f);
            Pal.ChartGray1 = H("#9AA3AF"); Pal.ChartGray2 = H("#848C98"); Pal.ChartGray3 = H("#6B7380"); Pal.ChartGray4 = H("#565D68");
            Pal.ChartBase = Shine(0.12f); Pal.ChartGrid = Shine(0.06f); Pal.ChartCursor = Shine(0.24f); Pal.ChartMuted = Shine(0.16f);
            Pal.ChartEventBand = Draw.Alpha(H("#E8B04A"), 0.08f);
            Pal.Rain1 = H("#4A6290"); Pal.Rain2 = H("#7090C8"); Pal.Rain3 = H("#9BB5E8"); Pal.Rain4 = H("#C6D8FF");
            Pal.MapPlate = H("#0B0D10"); Pal.MapPlateLine = H("#1F232A"); Pal.MapGrid = H("#161A20"); Pal.MapPitLine = H("#8A929E"); Pal.MapTrack = H("#262A32");
            Pal.MapCorner = H("#1B1E24"); Pal.MapCornerLine = H("#343A44"); Pal.MapCornerInk = H("#C9CFD8"); Pal.MapMissing = H("#4B525C"); Pal.MapAttrMid = H("#C1AAAE");
            Pal.MapChip = Draw.Alpha(H("#0B0D10"), 0.86f);

            Look.Field = H("#1E232B"); Look.FieldFocus = H("#14171C");
            Look.Tone0 = H("#2A3039"); Look.Tone1 = H("#343B45"); Look.Tone2 = H("#22262E");
            Look.Ink = H("#0B0D11"); Look.PanelLine = H("#4A515D"); Look.Divider = H("#343A44");
            Look.Off = Glow(0.03f); Look.OffInk = H("#4A515D"); Look.OffText = H("#6B7380"); Look.CountBg = Draw.Alpha(H("#FFA94D"), 0.22f);
            Look.ShadowAlpha = 0.045f;
            Look.RaisedLine = Color.clear; Look.RaisedTop = Glow(0.08f);

            Look.BarSurface = H("#1B1E24"); Look.BarLine = Glow(0.08f); Look.BarOff = H("#A7ADB8"); Look.BarInk = Color.white;
            Look.FabUndoFill = H("#BCD4FF"); Look.FabUndoInk = H("#0F2A5C"); Look.FabCancelFill = H("#FFC9C4"); Look.FabCancelInk = H("#5C0F0B"); Look.FabExitInk = H("#FF6B5E");

            Look.PastelFill = fill; Look.PastelInk = ink; Look.PastelSubFill = subFill; Look.PastelSubInk = subInk;
            Look.PastelRing = fill; Look.PastelNote = ink; Look.PastelStrong = fill;
            Look.PastelRowFill = Draw.Alpha(fill, 0.08f);
            Look.HeroFill = Draw.Alpha(fill, 0.08f); Look.HeroLine = Draw.Alpha(fill, 0.14f);

            Look.BtnOff = Glow(0.03f); Look.BtnOffInk = H("#5B6370"); Look.IconOffInk = H("#4A505B");

            Look.Scrim = new Color(5f / 255f, 6f / 255f, 8f / 255f, 0.55f); Look.Foot = H("#171A20"); Look.FootLine = H("#22262E");
            Look.Pill = H("#262B33"); Look.PillNeutral = H("#262B33");
            Look.PillSub = H("#7F8894"); Look.PillLine = H("#30363F");
            Look.SwatchLine = Glow(0.12f);
            
            Look.ProgressLow = H("#FFA94D"); Look.WarnFill = H("#FFD9A8"); Look.WarnInk = H("#5A3000");
            Look.WarnSubFill = Draw.Alpha(H("#FFD9A8"), 0.08f); Look.WarnSubLine = Draw.Alpha(H("#FFD9A8"), 0.25f);
            Look.OkFill = separateOk ? H("#B8EFE6") : fill; Look.OkInk = separateOk ? H("#0A3D37") : ink;
            Look.SeriesYellowHero = H("#22201A"); Look.SeriesYellowHeroLine = Draw.Alpha(H("#FFE49A"), 0.16f);
            Look.SeriesBlueHero = H("#1A1F2A"); Look.SeriesBlueHeroLine = Draw.Alpha(H("#C6D8FF"), 0.16f);
        }
    }
}
