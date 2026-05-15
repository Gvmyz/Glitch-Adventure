using System.Numerics;

namespace GameServer;

public static class Constants {
    public static string PREFIX_SES = "SES";
    public static string PREFIX_FLG = "FLG";
    public static string PREFIX_NEW_SESSION = "NEW";
    public static string PREFIX_GHOST = "???";
    public static readonly List<string> SaferPackets = ["KIL", "???"]; // new() { "KIL" }
    public static Vector2 Flag2Position = new Vector2(-25, -16);
    public static string SECRET_PASSWORD = "Glitch";
}