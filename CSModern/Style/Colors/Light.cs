using UnityEngine;

namespace CSModernUX
{
    /// <summary>라이트 값. 다크 값은 Dark.cs — 서로 읽지 않음.</summary>
    internal static class CSModernLight
    {
        static Color H(string hex) => Draw.Hex(hex);
        static Color Shade(float a) => new(20f / 255f, 24f / 255f, 31f / 255f, a);

        /// <summary>팔레트: 면 · 글 · 면 위 글 / 파스텔 채움 · 글 · 서브 채움 · 서브 글.</summary>
        static string[] Colors(CSModernPalette p) => p switch
        {
            CSModernPalette.F1Red => new[] { "#D10A00", "#B80900", "#FFFFFF", "#FFDEDB", "#7A1410", "#FFECEB", "#8F1A15" },
            CSModernPalette.Sky => new[] { "#0B57D0", "#0B57D0", "#FFFFFF", "#D7ECFF", "#0B3A6B", "#E8F4FF", "#0F4C85" },
            CSModernPalette.Gold => new[] { "#00695C", "#00574D", "#FFFFFF", "#FFF0C2", "#5C4300", "#FFF7DE", "#6B4F00" },
            CSModernPalette.Violet => new[] { "#00695C", "#00574D", "#FFFFFF", "#E8E0FF", "#3B2A7A", "#F1ECFF", "#4A3A8A" },
            _ => new[] { "#00695C", "#00574D", "#FFFFFF", "#D6F3EE", "#0B4F47", "#E6F7F4", "#0F5E55" },
        };

        public static void Apply(CSModernPalette palette, bool separateOk)
        {
            var c = Colors(palette);
            Color fill = H(c[3]), ink = H(c[4]), subFill = H(c[5]), subInk = H(c[6]);
            bool teal = palette == CSModernPalette.Teal;

            Pal.Win = H("#FFFFFF"); Pal.Band = H("#E4E7EB"); Pal.Card = H("#F8F9FA"); Pal.Inset = H("#F4F5F7"); Pal.Hero = H("#F1F3F5"); Pal.Dialog = H("#FEFEFE");
            Pal.Well = H("#EEF0F2"); Pal.Plate = H("#FEFEFE"); Pal.PlateLine = H("#E4E6EA"); Pal.PlateSub = H("#5F6368");
            Pal.Line = H("#D3D7DC"); Pal.Line2 = H("#B9BFC7");
            Pal.Selected = H("#FFFFFF"); Pal.OnSelected = H("#14171A"); Pal.Strong = H("#0B0D10"); Pal.Haze = Color.black;
            Pal.Txt = H("#14171A"); Pal.Light = H("#2E3338"); Pal.Body = H("#2E3338"); Pal.Sub = H("#4A5058"); Pal.Dim = H("#5C636B");

            Pal.Primary = H(c[0]); Pal.PrimaryInk = H(c[1]); Pal.OnPrimary = H(c[2]); Pal.AccentInk = Color.white;
            Pal.Accent = H("#1A73E8"); Pal.RedAccent = H("#B3261E"); Pal.Pink = H("#FFB3AE");
            Pal.Teal = H("#00695C"); Pal.Ok = H("#0B57D0"); Pal.Warn = H("#9A5200"); Pal.Red = H("#B3261E");
            Pal.Green = H("#146C2E"); Pal.Yellow = H("#B08800");
            Pal.DoneDot = H("#E6F4EA"); Pal.DoneInk = H("#146C2E"); Pal.TodoDot = H("#FCE8E6"); Pal.WarnDot = H("#FEF0DB");
            Pal.SeriesWec = H("#00695C"); Pal.SeriesNascar = H("#7A5C00");
            Pal.CatViolet = H("#7B4FD1");

            Pal.GroundDeep = H("#F4F5F7"); Pal.GroundPage = H("#FFFFFF"); Pal.GroundCard = H("#FFFFFF"); Pal.GroundRaised = H("#E9ECEF");
            Pal.InkTxt = H("#14171A"); Pal.InkSub = H("#4A5058"); Pal.InkDim = H("#5C636B");
            Pal.Hairline = Shade(0.12f); Pal.DividerFlat = Shade(0.22f); Pal.SelectedTopLine = Shade(0.12f); Pal.FocusLine = Shade(0.45f); Pal.RefLine = Shade(0.56f);
            Pal.AccentF1 = H("#FFDEDB"); Pal.OnAccentF1 = H("#7A1410");
            Pal.AccentNascar = H("#FFF0C2"); Pal.OnAccentNascar = H("#5C4300");
            Pal.AccentWec = H("#DCE7FF"); Pal.OnAccentWec = H("#1A3D75");
            Pal.SemGood = H("#146C2E"); Pal.SemWarn = H("#9A5200"); Pal.SemBad = H("#B3261E"); Pal.OnSemBad = Color.white;
            Pal.Scrim = new Color(5f / 255f, 6f / 255f, 8f / 255f, 0.35f);
            Pal.ChartGray1 = H("#5C636B"); Pal.ChartGray2 = H("#7A8089"); Pal.ChartGray3 = H("#9AA1A9"); Pal.ChartGray4 = H("#B9BFC7");
            Pal.ChartBase = Shade(0.18f); Pal.ChartGrid = Shade(0.08f); Pal.ChartCursor = Shade(0.32f); Pal.ChartMuted = Shade(0.2f);
            Pal.ChartEventBand = Draw.Alpha(H("#9A5200"), 0.1f);
            Pal.Rain1 = H("#C6D8FF"); Pal.Rain2 = H("#8FB0E8"); Pal.Rain3 = H("#4F7FD0"); Pal.Rain4 = H("#1A3D75");
            Pal.MapPlate = H("#F4F5F7"); Pal.MapPlateLine = H("#D3D7DC"); Pal.MapGrid = H("#E9ECEF"); Pal.MapPitLine = H("#7A8089"); Pal.MapTrack = H("#C4CAD2");
            Pal.MapCorner = H("#FFFFFF"); Pal.MapCornerLine = H("#B9BFC7"); Pal.MapCornerInk = H("#2E3338"); Pal.MapMissing = H("#9AA1A9"); Pal.MapAttrMid = H("#8A6A70");
            Pal.MapChip = Draw.Alpha(H("#FFFFFF"), 0.86f);

            Look.Field = H("#F1F3F5"); Look.FieldFocus = H("#FFFFFF");
            Look.Tone0 = H("#E9ECEF"); Look.Tone1 = H("#DEE2E6"); Look.Tone2 = H("#D3D7DC");
            Look.Ink = H("#14171A"); Look.PanelLine = H("#B9BFC7"); Look.Divider = H("#D3D7DC");
            Look.Off = new Color(0f, 0f, 0f, 0.04f); Look.OffInk = H("#9AA1A9"); Look.OffText = H("#80868E"); Look.CountBg = Draw.Alpha(H("#FFA94D"), 0.22f);
            Look.ShadowAlpha = 0.05f;
            Look.RaisedLine = H("#B9BFC7"); Look.RaisedTop = Color.clear;

            Look.BarSurface = Color.white; Look.BarLine = Shade(0.14f); Look.BarOff = H("#4A5260"); Look.BarInk = H("#14181F");
            Look.FabUndoFill = H("#DBE8FF"); Look.FabUndoInk = H("#14306B"); Look.FabCancelFill = H("#FFDEDB"); Look.FabCancelInk = H("#7A1410"); Look.FabExitInk = H("#C5221F");

            Look.PastelFill = fill; Look.PastelInk = ink; Look.PastelSubFill = subFill; Look.PastelSubInk = subInk;
            Look.PastelRing = ink; Look.PastelNote = subInk;
            Look.PastelStrong = teal ? H("#4FBCAE") : Color.Lerp(fill, ink, 0.4f);
            Look.PastelRowFill = subFill;
            Look.HeroFill = Color.Lerp(Color.white, subFill, 0.6f); Look.HeroLine = Draw.Alpha(ink, 0.14f);

            Look.BtnOff = Shade(0.04f); Look.BtnOffInk = H("#9AA0A6"); Look.IconOffInk = H("#BDC1C6");

            Look.Scrim = new Color(5f / 255f, 6f / 255f, 8f / 255f, 0.35f); Look.Foot = H("#F6F7F9"); Look.FootLine = H("#ECEDF1");
            Look.Pill = H("#F1F3F4"); Look.PillNeutral = H("#E8EAED");
            Look.PillSub = H("#6E747B"); Look.PillLine = H("#DFE1E5");
            Look.SwatchLine = Shade(0.12f);
            
            Look.ProgressLow = H("#F0A24A"); Look.WarnFill = H("#FFE8CC"); Look.WarnInk = H("#8A4A00");
            Look.WarnSubFill = Draw.Alpha(H("#F0A24A"), 0.1f); Look.WarnSubLine = Draw.Alpha(H("#8A4A00"), 0.18f);
            Look.OkFill = separateOk ? H("#D6F3EE") : fill; Look.OkInk = separateOk ? H("#0B4F47") : ink;
            Look.SeriesYellowHero = H("#FFFAEB"); Look.SeriesYellowHeroLine = Draw.Alpha(H("#5C4300"), 0.16f);
            Look.SeriesBlueHero = H("#F4F8FF"); Look.SeriesBlueHeroLine = Draw.Alpha(H("#1A3D75"), 0.16f);
        }
    }
}
