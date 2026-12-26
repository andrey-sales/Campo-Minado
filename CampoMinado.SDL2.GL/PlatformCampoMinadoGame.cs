using CampoMinado.UI;

namespace CampoMinado
{
    public class PlatformCampoMinadoGame : CampoMinadoGame
    {
        public PlatformCampoMinadoGame()
        {
            graphics.PreferredBackBufferWidth = GameLayout.Landscape.Width;
            graphics.PreferredBackBufferHeight = GameLayout.Landscape.Height;
            Window.AllowUserResizing = true;
            Window.Title = "Campo Minado";
        }
    }
}
