using System;

namespace DungeonMaster.Core
{
    /// <summary>Immutable 2D integer grid position.</summary>
    public readonly struct GridPosition : IEquatable<GridPosition>
    {
        public int X { get; }
        public int Y { get; }

        public GridPosition(int x, int y)
        {
            X = x;
            Y = y;
        }

        /// <summary>Apply a direction delta and return a new position.</summary>
        public GridPosition Step(Direction dir)
        {
            var (dx, dy) = dir.ToDelta();
            return new GridPosition(X + dx, Y + dy);
        }

        // --- Equality ---

        public bool Equals(GridPosition other) => X == other.X && Y == other.Y;
        public override bool Equals(object obj) => obj is GridPosition other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(X, Y);
        public static bool operator ==(GridPosition a, GridPosition b) => a.Equals(b);
        public static bool operator !=(GridPosition a, GridPosition b) => !a.Equals(b);
        public override string ToString() => $"({X}, {Y})";
    }
}
