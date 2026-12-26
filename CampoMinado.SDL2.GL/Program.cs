using System;
using Microsoft.Xna.Framework;

namespace CampoMinado
{
    public static class Program
    {
        [STAThread]
        static void Main()
        {
            using (Game game = new PlatformCampoMinadoGame())
                game.Run();
        }
    }
}
