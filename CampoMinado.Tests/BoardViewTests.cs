using CampoMinado.Gameplay;
using CampoMinado.UI;
using Microsoft.Xna.Framework;

namespace CampoMinado.Tests;

public class BoardViewTests
{
    public static TheoryData<bool, int> Telas()
    {
        var data = new TheoryData<bool, int>();
        for (int i = 0; i < Difficulty.All.Length; i++)
        {
            data.Add(false, i);
            data.Add(true, i);
        }
        return data;
    }

    static BoardView Create(bool portrait, int difficulty, out Rectangle region)
    {
        region = (portrait ? GameLayout.Portrait : GameLayout.Landscape).BoardRegion;
        return new BoardView(region, Difficulty.All[difficulty].Columns, Difficulty.All[difficulty].Rows);
    }

    [Theory]
    [MemberData(nameof(Telas))]
    public void TabuleiroCabeNaTela(bool portrait, int difficulty)
    {
        BoardView view = Create(portrait, difficulty, out Rectangle region);
        Assert.True(region.Contains(view.Area));
        Assert.True(view.CellSize >= 25);
    }

    [Theory]
    [MemberData(nameof(Telas))]
    public void CadaPontoLevaDeVoltaAMesmaCasa(bool portrait, int difficulty)
    {
        BoardView view = Create(portrait, difficulty, out _);
        for (int cell = 0; cell < view.Columns * view.Rows; cell++)
        {
            Assert.True(view.TryGetCell(view.AreaOf(cell).Center.ToVector2(), out int found));
            Assert.Equal(cell, found);
        }
    }

    [Theory]
    [MemberData(nameof(Telas))]
    public void CursorAndaNaDirecaoVistaNaTela(bool portrait, int difficulty)
    {
        BoardView view = Create(portrait, difficulty, out _);
        int start = view.CellAt(3, 3);
        Rectangle area = view.AreaOf(start);

        Assert.Equal(area.X + view.CellSize, view.AreaOf(view.Move(start, 1, 0)).X);
        Assert.Equal(area.Y + view.CellSize, view.AreaOf(view.Move(start, 0, 1)).Y);
        Assert.Equal(view.CellAt(0, 3), view.Move(start, -99, 0));
        Assert.Equal(view.CellAt(3, view.Rows - 1), view.Move(start, 0, 99));
    }

    [Theory]
    [InlineData(375, 812)]
    [InlineData(412, 915)]
    [InlineData(320, 480)]
    [InlineData(300, 1600)]
    [InlineData(1920, 1080)]
    [InlineData(1, 1)]
    public void LayoutSeAjustaATela(int width, int height)
    {
        GameLayout layout = GameLayout.For(width, height);
        var screen = new Rectangle(0, 0, layout.Width, layout.Height);

        Assert.Equal(height > width, layout.IsPortrait);
        Assert.True(screen.Contains(layout.BoardRegion));
        Assert.True(screen.Contains(layout.FlagButton));
        Assert.False(layout.BoardRegion.Intersects(layout.FlagButton));
        Assert.False(layout.BoardRegion.Intersects(layout.Status));
    }

    [Fact]
    public void PontoForaDoTabuleiroNaoEscolheCasa()
    {
        BoardView view = Create(false, 0, out _);
        Assert.False(view.TryGetCell(new Vector2(view.Area.Left - 1, view.Area.Top), out _));
        Assert.False(view.TryGetCell(new Vector2(view.Area.Right, view.Area.Top), out _));
    }
}
