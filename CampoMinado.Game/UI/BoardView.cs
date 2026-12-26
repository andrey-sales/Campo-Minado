using System;
using Microsoft.Xna.Framework;

namespace CampoMinado.UI
{
    public sealed class BoardView
    {
        const int MaxCellSize = 60;

        readonly int _fieldColumns;
        readonly bool _isTransposed;

        public BoardView(Rectangle region, int fieldColumns, int fieldRows)
        {
            _fieldColumns = fieldColumns;
            _isTransposed = region.Width > region.Height ? fieldColumns < fieldRows : fieldColumns > fieldRows;
            Columns = _isTransposed ? fieldRows : fieldColumns;
            Rows = _isTransposed ? fieldColumns : fieldRows;
            CellSize = Math.Min(MaxCellSize, Math.Min(region.Width / Columns, region.Height / Rows));

            int width = CellSize * Columns;
            int height = CellSize * Rows;
            Area = new Rectangle(region.X + (region.Width - width) / 2, region.Y + (region.Height - height) / 2, width, height);
        }

        public int Columns { get; }

        public int Rows { get; }

        public int CellSize { get; }

        public Rectangle Area { get; }

        public int CellAt(int column, int row) =>
            _isTransposed ? column * _fieldColumns + row : row * _fieldColumns + column;

        public Rectangle AreaOf(int cell)
        {
            int x = cell % _fieldColumns;
            int y = cell / _fieldColumns;
            return _isTransposed ? AreaAt(y, x) : AreaAt(x, y);
        }

        public bool TryGetCell(Vector2 point, out int cell)
        {
            if (!Area.Contains(point))
            {
                cell = -1;
                return false;
            }

            int column = Math.Min((int)(point.X - Area.X) / CellSize, Columns - 1);
            int row = Math.Min((int)(point.Y - Area.Y) / CellSize, Rows - 1);
            cell = CellAt(column, row);
            return true;
        }

        public int Move(int cell, int columns, int rows)
        {
            int x = cell % _fieldColumns;
            int y = cell / _fieldColumns;
            int column = Math.Clamp((_isTransposed ? y : x) + columns, 0, Columns - 1);
            int row = Math.Clamp((_isTransposed ? x : y) + rows, 0, Rows - 1);
            return CellAt(column, row);
        }

        Rectangle AreaAt(int column, int row) =>
            new Rectangle(Area.X + column * CellSize, Area.Y + row * CellSize, CellSize, CellSize);
    }
}
