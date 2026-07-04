using System;
using System.Collections.Generic;

namespace DungeonMaster.Core
{
    /// <summary>
    /// Pure C# grid manager. Tracks walkable cells and obstacles.
    /// No MonoBehaviour dependencies.
    /// </summary>
    public class GridManager
    {
        private readonly HashSet<GridPosition> _blocked = new();

        /// <summary>Total width of the grid in tiles.</summary>
        public int Width { get; }

        /// <summary>Total height of the grid in tiles.</summary>
        public int Height { get; }

        /// <summary>Fired when a cell is set or cleared.</summary>
        public event Action<GridPosition, bool> OnCellChanged;

        public GridManager(int width, int height)
        {
            if (width <= 0) throw new ArgumentOutOfRangeException(nameof(width));
            if (height <= 0) throw new ArgumentOutOfRangeException(nameof(height));

            Width = width;
            Height = height;
        }

        /// <summary>Is the position inside the grid bounds?</summary>
        public bool IsInBounds(GridPosition pos) =>
            pos.X >= 0 && pos.X < Width && pos.Y >= 0 && pos.Y < Height;

        /// <summary>Is the position walkable (in bounds AND not blocked)?</summary>
        public bool IsWalkable(GridPosition pos) =>
            IsInBounds(pos) && !_blocked.Contains(pos);

        /// <summary>Block a cell so it cannot be walked on.</summary>
        public void SetBlocked(GridPosition pos, bool blocked)
        {
            if (!IsInBounds(pos)) return;

            if (blocked)
                _blocked.Add(pos);
            else
                _blocked.Remove(pos);

            OnCellChanged?.Invoke(pos, blocked);
        }

        /// <summary>Is the cell currently blocked?</summary>
        public bool IsBlocked(GridPosition pos) => _blocked.Contains(pos);

        /// <summary>Clear all obstacles.</summary>
        public void ClearAll() => _blocked.Clear();

        /// <summary>
        /// Attempt to move from <paramref name="from"/> in <paramref name="direction"/>.
        /// Returns the new position if valid, or null if blocked/out-of-bounds.
        /// </summary>
        public GridPosition? TryMove(GridPosition from, Direction direction)
        {
            var next = from.Step(direction);
            return IsWalkable(next) ? next : null;
        }
    }
}
