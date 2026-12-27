namespace CSModernUX
{
    /// <summary>모드 강조색. 이름 하나에 라이트 · 다크 값이 한 벌씩 있음(Light.cs · Dark.cs).</summary>
    internal enum CSModernPalette
    {
        Teal,
        F1Red,
        Violet,
        Gold,
        Sky,
    }

    /// <summary>라이트 · 다크 고르기. 모드가 켜질 때 Use 를 한 번 부름 — 테마를 가르는 곳은 여기 하나뿐이고 부품은 토큰만 읽음.</summary>
    internal static class CSModernTheme
    {
        /// <summary>라이트 · 다크 모두의 기본 강조색.</summary>
        public const CSModernPalette DefaultPalette = CSModernPalette.Teal;

        public static bool Light { get; private set; }
        public static CSModernPalette Palette { get; private set; }

        #pragma warning disable 0649 // 모드가 값을 넣는 확장점이라 정본 안에서는 대입이 없음
        /// <summary>'잘됨' 알약을 강조색과 상관없이 청록으로(올림픽). Use 앞에서 켬.</summary>
        public static bool SeparateOk;
        #pragma warning restore 0649

        public static void Use(bool light, CSModernPalette palette = DefaultPalette)
        {
            Light = light;
            Palette = palette;
            Pal.MapTheme(palette);
            if (light) CSModernLight.Apply(palette, SeparateOk);
            else CSModernDark.Apply(palette, SeparateOk);
        }
    }
}
