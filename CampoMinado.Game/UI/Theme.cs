using Microsoft.Xna.Framework;

namespace CampoMinado.UI
{
    public sealed class Theme
    {
        public static readonly Theme Light = new Theme
        {
            Background = new Color(233, 243, 236),
            Surface = Color.White,
            SurfaceHover = new Color(217, 236, 224),
            Text = new Color(29, 51, 39),
            MutedText = new Color(84, 107, 94),
            Accent = new Color(31, 122, 69),
            AccentHover = new Color(24, 99, 56),
            OnAccent = Color.White,
            Danger = new Color(200, 38, 38),
            Hidden = new Color(98, 176, 126),
            HiddenHover = new Color(122, 197, 148),
            Revealed = new Color(250, 253, 251),
            Mine = new Color(214, 228, 219),
            Exploded = new Color(239, 91, 91),
            WrongFlag = new Color(248, 190, 120),
            Cursor = new Color(234, 140, 20),
            Numbers = new[]
            {
                new Color(29, 95, 214),
                new Color(24, 122, 62),
                new Color(210, 43, 43),
                new Color(84, 44, 160),
                new Color(150, 60, 20),
                new Color(9, 121, 130),
                new Color(40, 40, 40),
                new Color(105, 105, 105),
            },
        };

        public static readonly Theme Dark = new Theme
        {
            Background = new Color(15, 28, 21),
            Surface = new Color(30, 50, 39),
            SurfaceHover = new Color(44, 70, 55),
            Text = new Color(236, 246, 240),
            MutedText = new Color(160, 186, 171),
            Accent = new Color(37, 135, 78),
            AccentHover = new Color(46, 158, 93),
            OnAccent = Color.White,
            Danger = new Color(252, 129, 129),
            Hidden = new Color(52, 112, 76),
            HiddenHover = new Color(68, 138, 96),
            Revealed = new Color(25, 40, 32),
            Mine = new Color(124, 152, 136),
            Exploded = new Color(190, 50, 50),
            WrongFlag = new Color(150, 95, 30),
            Cursor = new Color(255, 184, 77),
            Numbers = new[]
            {
                new Color(125, 180, 255),
                new Color(96, 220, 140),
                new Color(255, 125, 125),
                new Color(196, 160, 255),
                new Color(255, 170, 110),
                new Color(94, 220, 228),
                new Color(235, 235, 235),
                new Color(175, 175, 175),
            },
        };

        public Color Background { get; private set; }
        public Color Surface { get; private set; }
        public Color SurfaceHover { get; private set; }
        public Color Text { get; private set; }
        public Color MutedText { get; private set; }
        public Color Accent { get; private set; }
        public Color AccentHover { get; private set; }
        public Color OnAccent { get; private set; }
        public Color Danger { get; private set; }
        public Color Hidden { get; private set; }
        public Color HiddenHover { get; private set; }
        public Color Revealed { get; private set; }
        public Color Mine { get; private set; }
        public Color Exploded { get; private set; }
        public Color WrongFlag { get; private set; }
        public Color Cursor { get; private set; }
        public Color[] Numbers { get; private set; }
    }
}
