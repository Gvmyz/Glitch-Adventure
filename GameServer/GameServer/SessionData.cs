using System.Net;
using System.Numerics;

namespace GameServer;

public class SessionData {
    public EndPoint Endpoint { get; set; }
    public Vector2 Position { get; set; }
    public bool IsBossDead { get; set; }
    public int CurrentGhostPosition { get; set; }
    public bool FoundSecretPassword { get; set; }
    public DateTime LastActivity { get; set; }

    public SessionData(EndPoint endpoint) {
        Endpoint = endpoint;
        Position = Vector2.Zero;
        IsBossDead = false;
        CurrentGhostPosition = 0;
        FoundSecretPassword = false;
        LastActivity = DateTime.UtcNow;
    }

    public void UpdateLatestActivity() {
        LastActivity = DateTime.UtcNow;
    }
}