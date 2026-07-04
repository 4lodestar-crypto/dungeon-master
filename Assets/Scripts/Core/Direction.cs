namespace DungeonMaster.Core
{
    /// <summary>
    /// Champion-facing direction on the grid.
    /// </summary>
    public enum Direction
    {
        North = 0,
        East  = 1,
        South = 2,
        West  = 3
    }

    public static class DirectionExtensions
    {
        /// <summary>Rotate 90° counter-clockwise.</summary>
        public static Direction RotateLeft(this Direction d) => (Direction)(((int)d + 3) % 4);

        /// <summary>Rotate 90° clockwise.</summary>
        public static Direction RotateRight(this Direction d) => (Direction)(((int)d + 1) % 4);

        /// <summary>
        /// Returns a delta (dx, dy) for a single-step move in this direction.
        /// North = +Y, South = -Y, East = +X, West = -X
        /// </summary>
        public static (int dx, int dy) ToDelta(this Direction d) => d switch
        {
            Direction.North => (0, 1),
            Direction.East  => (1, 0),
            Direction.South => (0, -1),
            Direction.West  => (-1, 0),
            _ => (0, 0)
        };

        /// <summary>Unit vector for this direction.</summary>
        public static (float x, float z) ToForwardVector(this Direction d) => d switch
        {
            Direction.North => (0f, 1f),
            Direction.East  => (1f, 0f),
            Direction.South => (0f, -1f),
            Direction.West  => (-1f, 0f),
            _ => (0f, 0f)
        };
    }
}
