using System;

namespace CampoMinado.Gameplay
{
    public enum CellState : byte
    {
        Hidden,
        Revealed,
        Flagged,
    }

    public enum Outcome : byte
    {
        Playing,
        Won,
        Lost,
    }

    public sealed class Minefield
    {
        const int MaxNeighbors = 8;

        readonly Random _random;
        readonly bool[] _mines;
        readonly byte[] _adjacent;
        readonly CellState[] _states;
        readonly int[] _pending;

        int _hiddenSafe;

        public Minefield(int columns, int rows, int mineCount, Random random = null)
        {
            if (columns < 1)
                throw new ArgumentOutOfRangeException(nameof(columns));
            if (rows < 1)
                throw new ArgumentOutOfRangeException(nameof(rows));

            int count = columns * rows;
            if (mineCount < 1 || mineCount >= count)
                throw new ArgumentOutOfRangeException(nameof(mineCount));

            Columns = columns;
            Rows = rows;
            MineCount = mineCount;
            _random = random ?? new Random();
            _mines = new bool[count];
            _adjacent = new byte[count];
            _states = new CellState[count];
            _pending = new int[count];
            _hiddenSafe = count - mineCount;
        }

        public int Columns { get; }

        public int Rows { get; }

        public int Count => _states.Length;

        public int MineCount { get; }

        public int FlagCount { get; private set; }

        public bool HasStarted { get; private set; }

        public Outcome Outcome { get; private set; }

        public int ExplodedCell { get; private set; } = -1;

        public CellState StateOf(int cell) => _states[cell];

        public bool IsMine(int cell) => _mines[cell];

        public int AdjacentMines(int cell) => _adjacent[cell];

        public void Open(int cell)
        {
            if (Outcome != Outcome.Playing)
                return;

            if (_states[cell] == CellState.Hidden)
            {
                if (!HasStarted)
                    PlaceMines(cell);
                Reveal(cell);
            }
            else if (_states[cell] == CellState.Revealed)
            {
                OpenNeighbors(cell);
            }

            if (Outcome == Outcome.Playing && _hiddenSafe == 0)
                Win();
        }

        public void ToggleFlag(int cell)
        {
            if (Outcome != Outcome.Playing || _states[cell] == CellState.Revealed)
                return;

            bool flagged = _states[cell] == CellState.Flagged;
            _states[cell] = flagged ? CellState.Hidden : CellState.Flagged;
            FlagCount += flagged ? -1 : 1;
        }

        void OpenNeighbors(int cell)
        {
            if (_adjacent[cell] == 0)
                return;

            Span<int> neighbors = stackalloc int[MaxNeighbors];
            neighbors = neighbors.Slice(0, CollectNeighbors(cell, neighbors));

            int flags = 0;
            foreach (int neighbor in neighbors)
                if (_states[neighbor] == CellState.Flagged)
                    flags++;
            if (flags != _adjacent[cell])
                return;

            foreach (int neighbor in neighbors)
                if (_states[neighbor] == CellState.Hidden)
                    Reveal(neighbor);
        }

        void Reveal(int start)
        {
            _states[start] = CellState.Revealed;
            if (_mines[start])
            {
                if (ExplodedCell < 0)
                    ExplodedCell = start;
                Outcome = Outcome.Lost;
                return;
            }

            Span<int> neighbors = stackalloc int[MaxNeighbors];
            int pending = 0;
            _hiddenSafe--;
            _pending[pending++] = start;

            while (pending > 0)
            {
                int cell = _pending[--pending];
                if (_adjacent[cell] != 0)
                    continue;

                int count = CollectNeighbors(cell, neighbors);
                for (int i = 0; i < count; i++)
                {
                    int neighbor = neighbors[i];
                    if (_states[neighbor] != CellState.Hidden)
                        continue;
                    _states[neighbor] = CellState.Revealed;
                    _hiddenSafe--;
                    _pending[pending++] = neighbor;
                }
            }
        }

        void PlaceMines(int firstCell)
        {
            HasStarted = true;

            Span<int> neighbors = stackalloc int[MaxNeighbors];
            Span<int> safe = stackalloc int[MaxNeighbors];
            safe = safe.Slice(0, CollectNeighbors(firstCell, safe));
            bool keepNeighborsFree = Count - 1 - safe.Length >= MineCount;

            int candidates = 0;
            for (int cell = 0; cell < Count; cell++)
                if (cell != firstCell && !(keepNeighborsFree && safe.IndexOf(cell) >= 0))
                    _pending[candidates++] = cell;

            for (int i = 0; i < MineCount; i++)
            {
                int pick = _random.Next(i, candidates);
                int mine = _pending[pick];
                _pending[pick] = _pending[i];
                _mines[mine] = true;

                int count = CollectNeighbors(mine, neighbors);
                for (int n = 0; n < count; n++)
                    _adjacent[neighbors[n]]++;
            }
        }

        void Win()
        {
            Outcome = Outcome.Won;
            for (int cell = 0; cell < Count; cell++)
                if (_mines[cell])
                    _states[cell] = CellState.Flagged;
            FlagCount = MineCount;
        }

        int CollectNeighbors(int cell, Span<int> neighbors)
        {
            int column = cell % Columns;
            int row = cell / Columns;
            int left = Math.Max(column - 1, 0);
            int right = Math.Min(column + 1, Columns - 1);
            int bottom = Math.Min(row + 1, Rows - 1);

            int count = 0;
            for (int y = Math.Max(row - 1, 0); y <= bottom; y++)
            {
                for (int x = left; x <= right; x++)
                {
                    int neighbor = y * Columns + x;
                    if (neighbor != cell)
                        neighbors[count++] = neighbor;
                }
            }
            return count;
        }
    }
}
