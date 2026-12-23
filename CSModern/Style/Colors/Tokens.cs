using UnityEngine;

namespace CSModernUX
{
    // 테마를 따라가는 색의 이름만 모은 곳. 값은 Light.cs · Dark.cs 에만 적음(두 파일 모두 채워야 함 — Tests/theme-check.ps1 이 확인).
    // 테마와 상관없는 색은 Fixed.cs(readonly).
    internal static partial class Pal
    {
        // 바탕
        public static Color Win, Band, Card, Inset, Hero, Dialog;
        public static Color Well, Plate, PlateLine, PlateSub;
        public static Color Line, Line2;
        /// <summary>고른 칸 면 · 그 위 글. Strong = 가장 진한 글, Haze = 살짝 덮는 색(알파는 쓰는 곳에서).</summary>
        public static Color Selected, OnSelected, Strong, Haze;

        // 글
        public static Color Txt, Light, Body, Sub, Dim;

        // 모드 색(팔레트). PrimaryInk = 바탕 위 글, OnPrimary = 채운 면 위 글
        public static Color Primary, PrimaryInk, OnPrimary, AccentInk;
        /// <summary>F1 창의 종목 테마가 그리는 동안 바꿔 끼우는 강조색.</summary>
        public static Color Accent, RedAccent, Pink;

        // 뜻 색
        public static Color Teal, Ok, Warn, Red, Green, Yellow;
        public static Color DoneDot, DoneInk, TodoDot, WarnDot;
        public static Color SeriesWec, SeriesNascar;
        public static Color CatViolet;

        // 역할 색: 바탕 4단계(창 몸 → 창 머리 → 모달 → 안쪽 칸) · 글 3단계 · 선
        public static Color GroundDeep, GroundPage, GroundCard, GroundRaised;
        public static Color InkTxt, InkSub, InkDim;
        public static Color Hairline, DividerFlat, SelectedTopLine, FocusLine, RefLine;
        public static Color AccentF1, OnAccentF1, AccentNascar, OnAccentNascar, AccentWec, OnAccentWec;
        public static Color SemGood, SemWarn, SemBad, OnSemBad;
        public static Color Scrim;

        // 차트: 회색은 강조 계열에 가까운 차례
        public static Color ChartGray1, ChartGray2, ChartGray3, ChartGray4;
        public static Color ChartBase, ChartGrid, ChartCursor, ChartEventBand, ChartMuted;
        /// <summary>비 세기(약 → 강).</summary>
        public static Color Rain1, Rain2, Rain3, Rain4;

        // 서킷 그림
        public static Color MapPlate, MapPlateLine, MapGrid, MapPitLine, MapTrack;
        public static Color MapCorner, MapCornerLine, MapCornerInk, MapMissing, MapAttrMid, MapChip;
    }

    public static partial class Look
    {
        // 입력 칸 · 면 · 그림자
        public static Color Field, FieldFocus;
        public static Color Tone0, Tone1, Tone2, Ink, PanelLine, Divider;
        public static Color Off, OffInk, OffText, CountBg;
        public static float ShadowAlpha;
        /// <summary>떠오른 칸의 둘레 선 · 위쪽 선(테마마다 하나만 보임).</summary>
        public static Color RaisedLine, RaisedTop;

        // 하단 툴바 · 서브 툴바 · 원 버튼
        public static Color BarSurface, BarLine, BarOff, BarInk;
        public static Color FabUndoFill, FabUndoInk, FabCancelFill, FabCancelInk, FabExitInk;

        // 모드 파스텔(팔레트)
        public static Color PastelFill, PastelInk, PastelSubFill, PastelSubInk;
        public static Color PastelRing, PastelNote, PastelStrong;
        public static Color PastelRowFill;
        public static Color HeroFill, HeroLine;

        // 단추 상태
        public static Color BtnOff, BtnOffInk, IconOffInk;

        // 모달 · 알약 · 목록 · 손잡이
        public static Color Scrim, Foot, FootLine;
        public static Color Pill, PillNeutral, PillSub, PillLine;
        public static Color SwatchLine;

        // 상태 · 분류 파스텔
        public static Color ProgressLow, WarnFill, WarnInk, WarnSubFill, WarnSubLine;
        public static Color OkFill, OkInk;
        public static Color SeriesYellowHero, SeriesYellowHeroLine;
        public static Color SeriesBlueHero, SeriesBlueHeroLine;
    }
}
