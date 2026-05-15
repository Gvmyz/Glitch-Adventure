using System;
using System.IO;
using System.Net.Sockets;
using System.Numerics;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Helper {

    // Using funny names to get a bit more confusion
    public class NativeInputSystemUJE {
        private static bool isRunning = false;
        private static CancellationTokenSource cts = new CancellationTokenSource();
        
        // Have to pass udpClient to keep the port and be recognized by the server by endpoint (IP:PORT)
        public static async void SetPollingFrequency(UdpClient udpClient, byte[] sessionId, int delay = 3000) {
            if (udpClient == null || sessionId == null) return;
            if (isRunning) return;
            isRunning = true;

            cts = new CancellationTokenSource();

            try {
                while (!cts.Token.IsCancellationRequested) {
                    NotifyUpdate(udpClient, sessionId);
                    await Task.Delay(delay, cts.Token);
                }
            }
            catch (TaskCanceledException) {
                Console.WriteLine("TaskCanceledException.");
            }
            finally {
                isRunning = false;
                cts.Dispose();
            }
        }

        public static void AllocateDeviceId() {
            if (!isRunning || cts == null) return;
            isRunning = false;
            cts.Cancel();
        }

        private static void NotifyUpdate(UdpClient udpClient, byte[] sessionId) {
            using (MemoryStream ms = new MemoryStream()) {
                using (BinaryWriter writer = new BinaryWriter(ms)) {
                    writer.Write(Encoding.ASCII.GetBytes("???"));
                    writer.Write(sessionId);
                }
                byte[] packet = ms.ToArray();
                byte[] encryptedData = new byte[packet.Length];
                encryptedData = UJE(packet, packet.Length);
                udpClient.Send(encryptedData, encryptedData.Length);
            }
        }
        
        // Send KILL Boss Packet
        public static async Task<bool> set_onDeviceDiscovered(UdpClient udpClient, byte[] sessionId) {
            if (udpClient == null || sessionId == null) 
                return false;
        
            using (MemoryStream ms = new MemoryStream())
            {
                // Todo encode with a xor diffenent form UDPClient
                using (BinaryWriter writer = new BinaryWriter(ms)) {
                    writer.Write(Encoding.ASCII.GetBytes("KIL"));
                    writer.Write(sessionId);
                }
                byte[] data = ms.ToArray();
                byte[] encryptedData = new byte[data.Length];
                encryptedData = UJE(data, data.Length);
                
                await udpClient.SendAsync(encryptedData, encryptedData.Length);
            }
            return true;
        }

        private static byte[] UJE(byte[] data, int size) {
            if (data.Length < 3)
                throw new ArgumentException();

            byte key0 = data[0];
            byte key1 = data[1];
            byte key = (byte)(key0 ^ key1);
            byte offset = data[2];

            byte[] encryptedData = new byte[size];
            Array.Copy(data, encryptedData, size);

            for (int i = 3; i < data.Length; i++)
            {
                encryptedData[i] ^= (byte)(key ^ (i % 7));
                key = (byte)((key + offset + (i % 5)) % 0xFF);
            }

            key ^= (byte)(offset + key0 + key1);

            for (int i = data.Length - 1; i >= 3; i--)
            {
                encryptedData[i] ^= (byte)((key ^ offset) + (i % 4));
                key = (byte)((key + offset + (i % 3)) % 0xFF);
            }

            key ^= (byte)(key1 + key0);

            for (int i = 3; i < data.Length; i++)
            {
                encryptedData[i] ^= (byte)((key + (i % 6)) ^ key0);
                key = (byte)((key + key1 + offset + (i % 5)) % 0xFF);
            }

            return encryptedData;
        }
        
    }
}