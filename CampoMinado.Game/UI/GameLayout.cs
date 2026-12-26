using System;
using Microsoft.Xna.Framework;

namespace CampoMinado.UI
{
    public sealed class GameLayout
    {
        const int PortraitWidth = 540;
        const int MinPortraitHeight = 960;
        const int MaxPortraitHeight = 1200;

        public static readonly GameLayout Landscape = new GameLayout(1080, 720)
        {
            BoardRegion = new Rectangle(40, 104, 1000, 596),
            Status = new Rectangle(344, 24, 514, 62),
            MenuButton = new Rectangle(40, 24, 130, 62),
            RestartButton = new Rectangle(182, 24, 150, 62),
            FlagButton = new Rectangle(870, 24, 170, 62),
        };

        public static readonly GameLayout Portrait = CreatePortrait(MinPortraitHeight);

        GameLayout(int width, int height)
        {
            Width = width;
            Height = height;
        }

        public int Width { get; }

        public int Height { get; }

        public bool IsPortrait => Height > Width;

        public Rectangle BoardRegion { get; private set; }

        public Rectangle Status { get; private set; }

        public Rectangle MenuButton { get; private set; }

        public Rectangle RestartButton { get; private set; }

        public Rectangle FlagButton { get; private set; }

        public static GameLayout For(int screenWidth, int screenHeight) =>
            screenWidth >= screenHeight
                ? Landscape
                : CreatePortrait(Math.Clamp(PortraitWidth * screenHeight / Math.Max(screenWidth, 1), MinPortraitHeight, MaxPortraitHeight));

        static GameLayout CreatePortrait(int height) => new GameLayout(PortraitWidth, height)
        {
            BoardRegion = new Rectangle(18, 112, 504, height - 210),
            Status = new Rectangle(134, 22, 272, 74),
            MenuButton = new Rectangle(18, 22, 104, 74),
            RestartButton = new Rectangle(418, 22, 104, 74),
            FlagButton = new Rectangle(18, height - 82, 504, 64),
        };
    }
}
