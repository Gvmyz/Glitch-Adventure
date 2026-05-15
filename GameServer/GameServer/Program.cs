
using NetCoreServer;
using System;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Numerics;
using System.Text;
using System.Threading;

namespace GameServer {
    // Todo: Set env variables and manage what is needed with it and constants.
    class GameServer : UdpServer {
        private SessionManager sessionManager = new SessionManager();        
        // Todo: Put in a file or env variable to read it.

        public GameServer(IPAddress address, int port) : base(address, port) { }
        
        protected override void OnStarted() {
            ReceiveAsync();
        }
        
        protected override void OnReceived(EndPoint endpoint, byte[] buffer, long offset, long size) {
            try {
                if (buffer.Length < 3) {
                    Console.WriteLine("[-] Received malformed packet (too short).");
                    return;
                }

                (string type, byte[] decryptedData) = PacketCrypto.Crypt(buffer, size);
                Console.WriteLine($"Received packet of type: {type}");

                using MemoryStream memoryStream = new MemoryStream(decryptedData);
                using BinaryReader reader = new BinaryReader(memoryStream);

                PacketType packetType = PacketHelper.GetPacketType(type);
                switch (packetType) {
                    case PacketType.NewSession:
                        HandleNewSession(endpoint);
                        break;
                    case PacketType.Teleport:
                        HandleTeleport(endpoint, reader);
                        break;
                    case PacketType.KillBoss:
                        HandleKillBossRequest(endpoint, reader);
                        break;
                    case PacketType.FlagRequest:
                        HandleFlagRequest(endpoint, reader);
                        break;
                    case PacketType.Ghost:
                        HandleGhostRequest(endpoint, reader);
                        break;
                    case PacketType.Secret:
                        HandleSecretPasswordRequest(endpoint, reader);
                        break;
                    default:
                        Console.WriteLine($"Received unknown packet: {type}");
                        break;
                }
            }
            catch (Exception e) {
                Console.WriteLine($"[!] Exception in OnReceived: {e.Message}");
            }
            
            ReceiveAsync();
        }

        private void HandleGhostRequest(EndPoint endpoint, BinaryReader reader) {
            if (!ValidateSessionId(reader, endpoint, out Guid sessionId)) return;
            using MemoryStream memoryStream = new();
            using BinaryWriter writer = new(memoryStream);
            // Todo: Get from player current position count of ghost => (set in struct and increment each call)
            int currentGhostIndex = sessionManager.GetSessionCurrentGhostIndex(sessionId);
            Vector2 ghostPosition = GhostPathManager.GetGhostPositionAtIndex(currentGhostIndex);
            writer.Write(Encoding.ASCII.GetBytes(Constants.PREFIX_GHOST));
            writer.Write(BitConverter.GetBytes(ghostPosition.X));
            writer.Write(BitConverter.GetBytes(ghostPosition.Y));
            byte[] packet = memoryStream.ToArray();
            packet = PacketCrypto.NormalCrypt(packet);
            Console.WriteLine($"Sending ghost packet... position: {ghostPosition}");
            
            SendAsync(endpoint, packet, 0, packet.Length); // Constants.PREFIX_GHOST.Length + 8
        }

        private void HandleSecretPasswordRequest(EndPoint endpoint, BinaryReader reader) {
            Console.WriteLine($"At the start...");
            if (!ValidateSessionId(reader, endpoint, out Guid sessionId)) return;
            Console.WriteLine($"Before read string");
            byte[] passwordBytes = reader.ReadBytes((int)(reader.BaseStream.Length - reader.BaseStream.Position));
            string password = Encoding.ASCII.GetString(passwordBytes);
            
            Console.WriteLine($"Verifying secret password: {password}");
            sessionManager.GetSession(sessionId).FoundSecretPassword = VerifySecretPassword(password);
            
            Console.WriteLine($"Secret password state is now {sessionManager.GetSession(sessionId).FoundSecretPassword}");
        }

        private void HandleNewSession(EndPoint endpoint) {
            Guid sessionId = sessionManager.GetOrCreateSession(endpoint);
            using MemoryStream memoryStream = new();
            using BinaryWriter writer = new(memoryStream);
            writer.Write(Encoding.ASCII.GetBytes(Constants.PREFIX_SES));
            writer.Write(sessionId.ToByteArray());
            byte[] packet = memoryStream.ToArray();
            packet = PacketCrypto.NormalCrypt(packet);
            
            SendAsync(endpoint, packet, 0, sessionId.ToByteArray().Length + Constants.PREFIX_SES.Length);
        }

        private void HandleTeleport(EndPoint endpoint, BinaryReader reader) {
            if (!ValidateSessionId(reader, endpoint, out Guid sessionId)) return;
            Console.WriteLine($"Teleporting session {sessionId}");
            
            float posX = reader.ReadSingle();
            float posY = reader.ReadSingle();
            
            sessionManager.GetSession(sessionId).Position = new Vector2(posX, posY);
            
            Console.WriteLine($"[+] {sessionId} Teleported to ({posX}, {posY})");
        }

        private void HandleFlagRequest(EndPoint endpoint, BinaryReader reader) {
            if (!ValidateSessionId(reader, endpoint, out Guid sessionId)) return;
            
            int flagNumber = reader.ReadInt32();
            string flagText = GetFlagText(sessionId, flagNumber);
            
            using MemoryStream ms = new();
            using BinaryWriter writer = new(ms);

            writer.Write(Encoding.ASCII.GetBytes(Constants.PREFIX_FLG)); 
            writer.Write(Encoding.UTF8.GetBytes(flagText)); 

            byte[] packet = ms.ToArray();
            packet = PacketCrypto.NormalCrypt(packet);
            SendAsync(endpoint, packet, 0, packet.Length);
        }

        private void HandleKillBossRequest(EndPoint endpoint, BinaryReader reader) {
            if (!ValidateSessionId(reader, endpoint, out Guid sessionId)) return;
            sessionManager.GetSession(sessionId).IsBossDead = true;
            Console.WriteLine($"[+] {sessionId} Killed boss");
        }
        

        private bool ValidateSessionId(BinaryReader reader, EndPoint endpoint, out Guid sessionId) {
            try {
                // Read prefix
                reader.ReadBytes(3);
                sessionId = new Guid(reader.ReadBytes(16));
                if (!sessionManager.ValidateSessionId(sessionId, endpoint)) {
                    Console.WriteLine($"[-] Invalid session ID used from {endpoint}");
                    return false;
                }

                return true;
            }
            catch (Exception e) {
                Console.WriteLine($"[-] Session validation failed: {e.Message}");
                sessionId = Guid.Empty;
                return false;
            }
        }

        private string GetFlagText(Guid sessionId, int flagNumber) {
            return flagNumber switch {
                1 => ReadFlag1(sessionId),
                2 => ReadFlag2(sessionId),
                3 => ReadFlag3(sessionId),
                _ => "Invalid flag number"
            };
        }

        private string ReadFlag1(Guid sessionId) { ;
            if (sessionManager.GetSession(sessionId).IsBossDead) { 
                try {
                    return File.ReadAllText("flags/flag1.txt").Trim();
                } catch (Exception ex) {
                    Console.WriteLine($"Error reading flag2.txt: {ex.Message}");
                    return "Error: Unable to read the flag, might want to tell an admin.";
                }
            }
            return "You aren't ready to read the flag yet...";
        }

        private string ReadFlag2(Guid sessionId) {
            Vector2 playerPosition = sessionManager.GetSession(sessionId).Position;
            Console.WriteLine("Comparing: " + Constants.Flag2Position + " and " + playerPosition);
            if (Vector2.Distance(Constants.Flag2Position, playerPosition) < 6f) {
                try {
                    return File.ReadAllText("flags/flag2.txt").Trim();
                } catch (Exception ex) {
                    Console.WriteLine($"Error reading flag2.txt: {ex.Message}");
                    return "Error: Unable to read the flag, might want to tell an admin.";
                }
            }
            return "You should try getting closer...";
        }

        private string ReadFlag3(Guid sessionId) {
            bool foundSecretPassword = sessionManager.GetSession(sessionId).FoundSecretPassword;
            Console.WriteLine($"[+] {sessionId} Found secrets password: {foundSecretPassword}");
            if (foundSecretPassword) {
                try {
                    return File.ReadAllText("flags/flag3.txt").Trim();
                } catch (Exception ex) {
                    Console.WriteLine($"Error reading flag2.txt: {ex.Message}");
                    return "Error: Unable to read the flag, might want to tell an admin.";
                }
            }
            return "You are not allowed yet...";
        }
        
        protected override void OnError(SocketError error) {
            Console.WriteLine($"Server caught an error with code {error}");
        }
        
        public void Dispose() {
            Console.WriteLine("Shutting down server...");
            Stop();
            sessionManager.ClearAllSessions();
        }

        private bool VerifySecretPassword(string password) {
            return (password == Constants.SECRET_PASSWORD);
        }
    }

    class Program {
        private static readonly ManualResetEventSlim shutdownEvent = new ManualResetEventSlim(false);
        static void Main(string[] args) {
            var server = new GameServer(IPAddress.Any, 8080);
            var sessionManager = new SessionManager();
            
            Console.WriteLine("Server Starting...");
            server.Start();
            Console.WriteLine("Server is running. Press Ctrl+C to stop...");

            Console.CancelKeyPress += (sender, e) => {
                e.Cancel = true;
                server.Dispose();
                shutdownEvent.Set();
            };

            shutdownEvent.Wait();

            Console.WriteLine("Shutting down gracefully...");
            server.Stop();
        }
    }
}