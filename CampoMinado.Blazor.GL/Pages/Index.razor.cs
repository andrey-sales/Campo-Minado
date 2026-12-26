using Microsoft.JSInterop;
using Microsoft.Xna.Framework;

namespace CampoMinado.Pages
{
    public partial class Index
    {
        Game _game;

        protected override void OnAfterRender(bool firstRender)
        {
            base.OnAfterRender(firstRender);

            if (firstRender)
            {
                JsRuntime.InvokeAsync<object>("initRenderJS", DotNetObjectReference.Create(this));
            }
        }

        [JSInvokable]
        public void TickDotNet(int width, int height)
        {
            if (_game == null)
            {
                _game = new PlatformCampoMinadoGame();
                _game.Run();
            }

            if (_game is CampoMinadoGame sized)
                sized.ResizeBackBuffer(width, height);

            _game.Tick();
        }

        [JSInvokable]
        public void PointerPressedDotNet(float x, float y, bool secondary)
        {
            if (_game is CampoMinadoGame game)
                game.QueuePointerPress(x, y, secondary);
        }

        [JSInvokable]
        public void PointerMovedDotNet(float x, float y)
        {
            if (_game is CampoMinadoGame game)
                game.MovePointer(x, y);
        }
    }
}
