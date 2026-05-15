using System.Net;
using System.Timers;
using Timer = System.Timers.Timer;

namespace GameServer;

public class SessionManager {
    private readonly Dictionary<Guid, SessionData> activeSessions = new();
    private readonly Dictionary<EndPoint, Guid> hostToSessionId = new();
    // 2h sessions
    private readonly TimeSpan sessionTimeout = TimeSpan.FromMinutes(60);
    private readonly Timer cleanupTimer;

    public SessionManager() {
        cleanupTimer = new Timer(60000 * 10);  // 10 mins
        cleanupTimer.Elapsed += (sender, e) => CleanupExpiredSessions();
        cleanupTimer.AutoReset = true;
        cleanupTimer.Start();
    }
    
    public Guid GetOrCreateSession(EndPoint endpoint) {
        if (hostToSessionId.TryGetValue(endpoint, out Guid existingSessionId)) {
            Console.WriteLine($"[+] Reusing session for {endpoint}: {existingSessionId}");
            return existingSessionId;
        }
        
        Guid sessionId = Guid.NewGuid();
        activeSessions[sessionId] = new SessionData(endpoint);
        hostToSessionId.Add(endpoint, sessionId);
        Console.WriteLine($"[+] New session created: {sessionId} for {endpoint}");
        return sessionId;
    }

    public SessionData GetSession(Guid sessionId) {
        if (activeSessions.TryGetValue(sessionId, out SessionData session)) {
            session.UpdateLatestActivity();  
            return session;
        }
        return null;
    }

    public bool ValidateSessionId(Guid sessionId, EndPoint endpoint) {
        if (activeSessions.TryGetValue(sessionId, out SessionData sessionData) && sessionData.Endpoint.Equals(endpoint)) {
            sessionData.UpdateLatestActivity(); 
            return true;
        }
        return false;
    }

    private void CleanupExpiredSessions() {
        DateTime now = DateTime.UtcNow;
        List<Guid> expiredSessions = activeSessions
            .Where(kv => (now - kv.Value.LastActivity) > sessionTimeout)
            .Select(kv => kv.Key)
            .ToList();
        foreach (Guid sessionId in expiredSessions) {
            Console.WriteLine($"[-] Expiring session {sessionId} due to inactivity.");
            if (activeSessions.TryGetValue(sessionId, out SessionData sessionData)) {
                hostToSessionId.Remove(sessionData.Endpoint);
            }
            activeSessions.Remove(sessionId);
        }
    }

    public int GetSessionCurrentGhostIndex(Guid sessionId) {
        if (!activeSessions.TryGetValue(sessionId, out SessionData session)) return 0;
        int currentIndex = session.CurrentGhostPosition;
        session.CurrentGhostPosition = (session.CurrentGhostPosition + 1) % GhostPathManager.GetGhostPositionSize();
        session.UpdateLatestActivity();  // 🔥 Update last activity
        return currentIndex;
    }

    public void ClearAllSessions() {
        lock (activeSessions) {
            activeSessions.Clear();
            hostToSessionId.Clear();
        }
        StopCleanup();
        Console.WriteLine("[+] Cleared all active sessions.");
    }
    
    public void StopCleanup() {
        cleanupTimer.Stop();
        cleanupTimer.Dispose();
    }

}