using System.Numerics;

namespace GameServer;

public static class GhostPathManager {
    private static readonly List<Vector2> GhostPositions = new List<Vector2>() {
        new Vector2(-9, 15), new Vector2(-18, 13), new Vector2(-18, -3),
        new Vector2(-9, -8), new Vector2(-5, -3), new Vector2(-5, 2),
        new Vector2(-10, 2), new Vector2(-5, 2), new Vector2(1, -8),
        new Vector2(6, 0), new Vector2(6, 10), new Vector2(3, 14),
        new Vector2(0, 10), new Vector2(0, 0), new Vector2(6, -8),
        new Vector2(11, -3), new Vector2(11, 2), new Vector2(11, -3),
        new Vector2(16, -8), new Vector2(18, -3), new Vector2(18, 14),
        new Vector2(18, 7), new Vector2(11, 7), new Vector2(23, 7),
        new Vector2(18, 7), new Vector2(18, -3), new Vector2(21, -8),
        new Vector2(26, -3), new Vector2(26, 2), new Vector2(31, 3),
        new Vector2(26, 2), new Vector2(26, -3), new Vector2(31, -8),
        new Vector2(36, -8), new Vector2(46, 0), new Vector2(46, 11),
        new Vector2(43, 14), new Vector2(40, 11), new Vector2(40, -8),
        new Vector2(47, 0), new Vector2(49, 0), new Vector2(50, -8),
        new Vector2(52, -8), new Vector2(52, 15), new Vector2(-9, 15)
    };

    public static int GetGhostPositionSize() {
        return GhostPositions.Count;
    }

    public static Vector2 GetGhostPositionAtIndex(int index) {
        return GhostPositions[index];
    }
}