using CampoMinado.Gameplay;

namespace CampoMinado.Tests;

public class MinefieldTests
{
    public static TheoryData<int> Sementes()
    {
        var data = new TheoryData<int>();
        for (int seed = 0; seed < 25; seed++)
            data.Add(seed);
        return data;
    }

    static Minefield Create(Difficulty difficulty, int seed) =>
        new Minefield(difficulty.Columns, difficulty.Rows, difficulty.Mines, new Random(seed));

    static IEnumerable<int> Neighbors(Minefield field, int cell) =>
        Enumerable.Range(0, field.Count).Where(other => other != cell
            && Math.Abs(other % field.Columns - cell % field.Columns) <= 1
            && Math.Abs(other / field.Columns - cell / field.Columns) <= 1);

    static int Find(Minefield field, Func<int, bool> match) => Enumerable.Range(0, field.Count).First(match);

    static void OpenAllSafe(Minefield field)
    {
        for (int cell = 0; cell < field.Count; cell++)
            if (!field.IsMine(cell) && field.StateOf(cell) == CellState.Hidden)
                field.Open(cell);
    }

    [Theory]
    [MemberData(nameof(Sementes))]
    public void DistribuiMinasENumerosCorretos(int seed)
    {
        foreach (Difficulty difficulty in Difficulty.All)
        {
            Minefield field = Create(difficulty, seed);
            field.Open(seed);

            Assert.Equal(difficulty.Mines, Enumerable.Range(0, field.Count).Count(field.IsMine));
            for (int cell = 0; cell < field.Count; cell++)
                Assert.Equal(Neighbors(field, cell).Count(field.IsMine), field.AdjacentMines(cell));
        }
    }

    [Theory]
    [MemberData(nameof(Sementes))]
    public void PrimeiraJogadaNuncaTemMinaPorPerto(int seed)
    {
        Minefield field = Create(Difficulty.Hard, seed);
        int first = seed * 19;
        field.Open(first);

        Assert.False(field.IsMine(first));
        Assert.Equal(0, field.AdjacentMines(first));
        Assert.All(Neighbors(field, first), cell => Assert.Equal(CellState.Revealed, field.StateOf(cell)));
    }

    [Theory]
    [MemberData(nameof(Sementes))]
    public void AbrirCasaVaziaPropagaAteOsNumeros(int seed)
    {
        Minefield field = Create(Difficulty.Medium, seed);
        field.Open(0);

        for (int cell = 0; cell < field.Count; cell++)
        {
            if (field.StateOf(cell) != CellState.Revealed)
                continue;
            Assert.False(field.IsMine(cell));
            if (field.AdjacentMines(cell) == 0)
                Assert.All(Neighbors(field, cell), near => Assert.Equal(CellState.Revealed, field.StateOf(near)));
        }
    }

    [Theory]
    [MemberData(nameof(Sementes))]
    public void AbrirTodasAsCasasSegurasVence(int seed)
    {
        Minefield field = Create(Difficulty.Easy, seed);
        field.Open(55);
        OpenAllSafe(field);

        Assert.Equal(Outcome.Won, field.Outcome);
        Assert.Equal(field.MineCount, field.FlagCount);
        Assert.All(Enumerable.Range(0, field.Count).Where(field.IsMine),
            cell => Assert.Equal(CellState.Flagged, field.StateOf(cell)));
    }

    [Fact]
    public void AbrirMinaPerdeEEncerraOJogo()
    {
        Minefield field = Create(Difficulty.Easy, 1);
        field.Open(0);
        int mine = Find(field, field.IsMine);
        field.Open(mine);

        Assert.Equal(Outcome.Lost, field.Outcome);
        Assert.Equal(mine, field.ExplodedCell);

        int hidden = Find(field, cell => field.StateOf(cell) == CellState.Hidden);
        field.Open(hidden);
        field.ToggleFlag(hidden);
        Assert.Equal(CellState.Hidden, field.StateOf(hidden));
    }

    [Fact]
    public void BandeiraProtegeACasa()
    {
        Minefield field = Create(Difficulty.Easy, 1);
        field.Open(0);
        int mine = Find(field, field.IsMine);

        field.ToggleFlag(mine);
        field.Open(mine);
        Assert.Equal(Outcome.Playing, field.Outcome);
        Assert.Equal(1, field.FlagCount);

        field.ToggleFlag(mine);
        Assert.Equal(CellState.Hidden, field.StateOf(mine));
        Assert.Equal(0, field.FlagCount);
    }

    [Fact]
    public void CasaAbertaNaoRecebeBandeira()
    {
        Minefield field = Create(Difficulty.Easy, 1);
        field.Open(0);
        field.ToggleFlag(0);

        Assert.Equal(CellState.Revealed, field.StateOf(0));
        Assert.Equal(0, field.FlagCount);
    }

    [Theory]
    [MemberData(nameof(Sementes))]
    public void NumeroComBandeirasCertasAbreVizinhas(int seed)
    {
        Minefield field = Create(Difficulty.Medium, seed);
        field.Open(0);
        int number = Find(field, cell => field.StateOf(cell) == CellState.Revealed && field.AdjacentMines(cell) > 0);

        int[] before = Neighbors(field, number).Where(cell => field.StateOf(cell) == CellState.Hidden).ToArray();
        field.Open(number);
        Assert.All(before, cell => Assert.Equal(CellState.Hidden, field.StateOf(cell)));

        foreach (int mine in before.Where(field.IsMine))
            field.ToggleFlag(mine);
        field.Open(number);

        Assert.Equal(Outcome.Playing, field.Outcome);
        Assert.All(before.Where(cell => !field.IsMine(cell)), cell => Assert.Equal(CellState.Revealed, field.StateOf(cell)));
    }

    [Fact]
    public void NumeroComBandeiraErradaExplode()
    {
        for (int seed = 0; seed < 50; seed++)
        {
            Minefield field = Create(Difficulty.Medium, seed);
            field.Open(0);
            for (int cell = 0; cell < field.Count; cell++)
            {
                if (field.StateOf(cell) != CellState.Revealed || field.AdjacentMines(cell) != 1)
                    continue;
                int safe = Neighbors(field, cell).Where(near => field.StateOf(near) == CellState.Hidden && !field.IsMine(near))
                    .DefaultIfEmpty(-1).First();
                if (safe < 0)
                    continue;

                field.ToggleFlag(safe);
                field.Open(cell);
                Assert.Equal(Outcome.Lost, field.Outcome);
                Assert.True(field.IsMine(field.ExplodedCell));
                return;
            }
        }
        Assert.Fail("Nenhum campo serviu para o teste");
    }

    [Fact]
    public void CampoLotadoAindaProtegeAPrimeiraCasa()
    {
        var field = new Minefield(3, 3, 8, new Random(1));
        field.Open(4);

        Assert.Equal(8, field.AdjacentMines(4));
        Assert.Equal(Outcome.Won, field.Outcome);
    }

    [Theory]
    [InlineData(0, 5, 1)]
    [InlineData(5, 0, 1)]
    [InlineData(5, 5, 0)]
    [InlineData(5, 5, 25)]
    public void RecusaCampoInvalido(int columns, int rows, int mines) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new Minefield(columns, rows, mines));

    [Fact]
    public void CronometroSoContaDuranteAPartida()
    {
        var session = new GameSession(Difficulty.Easy, new Random(1));
        session.Tick(1);
        Assert.Equal(0, session.ElapsedSeconds);

        session.Field.Open(0);
        session.Tick(1);
        Assert.Equal(1, session.ElapsedSeconds);

        session.Field.Open(Find(session.Field, session.Field.IsMine));
        session.Tick(1);
        Assert.Equal(1, session.ElapsedSeconds);
    }
}
