using System;

namespace CampoMinado.Gameplay
{
    public sealed class GameSession
    {
        public GameSession(Difficulty difficulty, Random random = null)
        {
            Difficulty = difficulty;
            Field = new Minefield(difficulty.Columns, difficulty.Rows, difficulty.Mines, random);
        }

        public Difficulty Difficulty { get; }

        public Minefield Field { get; }

        public double ElapsedSeconds { get; private set; }

        public bool IsFinished => Field.Outcome != Outcome.Playing;

        public void Tick(double seconds)
        {
            if (Field.HasStarted && !IsFinished)
                ElapsedSeconds += seconds;
        }
    }
}
