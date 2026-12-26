using CampoMinado.Input;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace CampoMinado.Tests;

public class InputStateTests
{
    readonly InputState _input = new InputState();

    void Frame(bool left = false, bool right = false, params Keys[] keys) =>
        _input.Update(new KeyboardState(keys),
            new MouseState(10, 20, 0, State(left), ButtonState.Released, State(right), ButtonState.Released, ButtonState.Released),
            point => point);

    static ButtonState State(bool down) => down ? ButtonState.Pressed : ButtonState.Released;

    [Fact]
    public void BotaoSeguradoContaUmaVez()
    {
        Frame(left: true);
        Assert.Equal(PointerAction.Primary, _input.Press);
        Frame(left: true);
        Assert.Equal(PointerAction.None, _input.Press);
    }

    [Fact]
    public void BotaoDireitoEAcaoSecundaria()
    {
        Frame(right: true);
        Assert.Equal(PointerAction.Secondary, _input.Press);
        Assert.Equal(new Vector2(10, 20), _input.Pointer);
    }

    [Fact]
    public void ToquesNaFilaSaemUmPorQuadro()
    {
        _input.UsesExternalPointer = true;
        _input.QueuePointerPress(new Vector2(1, 2), PointerAction.Primary);
        _input.QueuePointerPress(new Vector2(3, 4), PointerAction.Secondary);

        Frame();
        Assert.Equal((new Vector2(1, 2), PointerAction.Primary), (_input.Pointer, _input.Press));
        Frame();
        Assert.Equal((new Vector2(3, 4), PointerAction.Secondary), (_input.Pointer, _input.Press));
        Frame();
        Assert.Equal(PointerAction.None, _input.Press);
    }

    [Fact]
    public void TeclaRapidaEntreQuadrosNaoSePerde()
    {
        _input.QueueKeyPress(Keys.F);
        Frame();
        Assert.True(_input.WasPressed(Keys.F));
        Frame();
        Assert.False(_input.WasPressed(Keys.F));
    }

    [Fact]
    public void TeclaSeguradaContaUmaVez()
    {
        Frame(keys: Keys.Space);
        Assert.True(_input.WasPressed(Keys.Space, Keys.Enter));
        Frame(keys: Keys.Space);
        Assert.False(_input.WasPressed(Keys.Space, Keys.Enter));
    }
}
