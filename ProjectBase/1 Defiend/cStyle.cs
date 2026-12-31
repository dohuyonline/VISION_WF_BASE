using System;
using System.Collections.Generic;
using System.Drawing;
using Drv.Control;

namespace VisionBase
{
    public enum eStyleTheme
    {
        CharcoalTeal = 0, // 차콜·틸
        NavyBlue = 1,     // 네이비·블루
        SilverBlue = 2    // 실버·블루
    }

    internal static class cStyle
    {
        private static readonly Dictionary<eStyleTheme, cControlPalette> Palettes =
            new Dictionary<eStyleTheme, cControlPalette>
            {
                { eStyleTheme.CharcoalTeal, CreatePalette(eStyleTheme.CharcoalTeal) },
                { eStyleTheme.NavyBlue, CreatePalette(eStyleTheme.NavyBlue) },
                { eStyleTheme.SilverBlue, CreatePalette(eStyleTheme.SilverBlue) }
            };

        private static eStyleTheme mTheme = eStyleTheme.NavyBlue;
        private static cControlPalette mPalette = Palettes[mTheme];

        // UI 이벤트에서 Theme 또는 SetTheme()으로 변경할 수 있다.
        public static eStyleTheme Theme
        {
            get { return mTheme; }
            set { SetTheme(value); }
        }

        public static Color Menu => mPalette.Menu;
        public static Color BackGround => mPalette.BackGround;
        public static Color Accent => mPalette.Accent;
        public static Color Text => mPalette.Text;
        public static Color Border => mPalette.Border;
        public static Color PopupBorder => mPalette.PopupBorder;
        public static Color InputBackGround => mPalette.InputBackGround;
        public static Color InputText => mPalette.InputText;
        public static Color Button => mPalette.Button;
        public static Color ButtonHover => mPalette.ButtonHover;
        public static Color HoverText => mPalette.HoverText;
        public static Color SelectedBackGround => mPalette.SelectedBackGround;
        public static Color SelectedText => mPalette.SelectedText;
        public static Color DisabledText => mPalette.DisabledText;
        public static Color Success => mPalette.Success;
        public static Color Warning => mPalette.Warning;
        public static Color Error => mPalette.Error;

        public static void Initialize()
        {
            cControlTheme.Initialize(mPalette);
        }

        public static void Initialize(eStyleTheme theme)
        {
            SetTheme(theme);
        }

        public static void SetTheme(eStyleTheme theme)
        {
            if (!Palettes.TryGetValue(theme, out var palette))
                throw new ArgumentOutOfRangeException(nameof(theme));
            if (mTheme == theme && cControlTheme.Enabled && ReferenceEquals(cControlTheme.Current, palette)) return;
            mTheme = theme;
            mPalette = palette;
            cControlTheme.Initialize(palette);
        }

        private static Color Rgb(int value)
        {
            return Color.FromArgb(255, (value >> 16) & 255, (value >> 8) & 255, value & 255);
        }

        private static cControlPalette CreatePalette(eStyleTheme theme)
        {
            switch (theme)
            {
                case eStyleTheme.NavyBlue:
                    return new cControlPalette
                    {
                        Menu = Rgb(0x0B1420), BackGround = Rgb(0x142235),
                        Accent = Rgb(0x3B82F6), Text = Rgb(0xE8F0FA), Border = Rgb(0x30465E),
                        PopupBorder = Rgb(0x7189A3),
                        InputBackGround = Rgb(0x0B1624), InputText = Rgb(0xE8F0FA),
                        Button = Rgb(0x22364D), ButtonHover = Rgb(0x2E4965),
                        HoverText = Rgb(0xFCD34D),
                        SelectedBackGround = Rgb(0x1D4ED8), SelectedText = Rgb(0xFFFFFF),
                        DisabledText = Rgb(0x91A4BA), Success = Rgb(0x4ADE80),
                        Warning = Rgb(0xFBBF24), Error = Rgb(0xF87171)
                    };
                case eStyleTheme.SilverBlue:
                    return new cControlPalette
                    {
                        Menu = Rgb(0xE9EEF4), BackGround = Rgb(0xFFFFFF),
                        Accent = Rgb(0x2563EB), Text = Rgb(0x172B40), Border = Rgb(0xC9D4E0),
                        PopupBorder = Rgb(0x7C91A6),
                        InputBackGround = Rgb(0xF7F9FC), InputText = Rgb(0x172B40),
                        Button = Rgb(0xE2E9F2), ButtonHover = Rgb(0xD3E1F2),
                        HoverText = Rgb(0x854D0E),
                        SelectedBackGround = Rgb(0x2563EB), SelectedText = Rgb(0xFFFFFF),
                        DisabledText = Rgb(0x66788A), Success = Rgb(0x15803D),
                        Warning = Rgb(0x92400E), Error = Rgb(0xB91C1C)
                    };
                case eStyleTheme.CharcoalTeal:
                    return new cControlPalette
                    {
                        Menu = Rgb(0x171B1E), BackGround = Rgb(0x242B30),
                        Accent = Rgb(0x2DD4BF), Text = Rgb(0xF1F5F6), Border = Rgb(0x48545C),
                        PopupBorder = Rgb(0x8597A3),
                        InputBackGround = Rgb(0x12171B), InputText = Rgb(0xF1F5F6),
                        Button = Rgb(0x313D44), ButtonHover = Rgb(0x41555C),
                        HoverText = Rgb(0xFCD34D),
                        SelectedBackGround = Rgb(0x2DD4BF), SelectedText = Rgb(0x0C221F),
                        DisabledText = Rgb(0x8997A0), Success = Rgb(0x4ADE80),
                        Warning = Rgb(0xFBBF24), Error = Rgb(0xF87171)
                    };
                default:
                    throw new ArgumentOutOfRangeException(nameof(theme));
            }
        }
    }
}
