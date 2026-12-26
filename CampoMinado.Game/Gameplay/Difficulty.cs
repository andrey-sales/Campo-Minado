namespace CampoMinado.Gameplay
{
    public sealed class Difficulty
    {
        public static readonly Difficulty Easy = new Difficulty("Fácil", 10, 10, 10);
        public static readonly Difficulty Medium = new Difficulty("Médio", 16, 16, 40);
        public static readonly Difficulty Hard = new Difficulty("Difícil", 30, 16, 99);

        public static readonly Difficulty[] All = { Easy, Medium, Hard };

        Difficulty(string label, int columns, int rows, int mines)
        {
            Label = label;
            Columns = columns;
            Rows = rows;
            Mines = mines;
        }

        public string Label { get; }

        public int Columns { get; }

        public int Rows { get; }

        public int Mines { get; }
    }
}
