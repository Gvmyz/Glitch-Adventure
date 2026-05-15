namespace GameServer;

public enum PacketType {
    NewSession,     // NEW
    Teleport,       // TEL
    FlagRequest,    // FLG
    KillBoss,       // KIL
    Ghost,          // ???
    Secret,         // SEC
    Unknown
}