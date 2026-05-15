namespace GameServer;

public static class PacketHelper {

    public static PacketType GetPacketType(string type) {
        return type switch {
            "NEW" => PacketType.NewSession,
            "TLP" => PacketType.Teleport,
            "FLG" => PacketType.FlagRequest,
            "KIL" => PacketType.KillBoss,
            "???" => PacketType.Ghost,
            "SEC" => PacketType.Secret,
            _ => PacketType.Unknown
        };
    }
}