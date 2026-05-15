using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Numerics;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.EventSystems;
using Helper;
using Unity.Burst.CompilerServices;
using UnityEngine.SceneManagement;
using Vector2 = UnityEngine.Vector2;

public class UDPClientSender : MonoBehaviour
{
    public static UDPClientSender Instance { get; private set; }    

    [SerializeField] private readonly string serverIp = "127.0.0.1";
    [SerializeField] private readonly int port = 8080;
    private UdpClient udpClient;
    private SynchronizationContext mainThreadContext;
    private byte[] sessionId;
    
    public event Action<string> ReceivedFlagText;

    private void Awake() {
        if (Instance != null && Instance != this) {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start() {
        Console.WriteLine("Starting UdpClientSender");
        mainThreadContext = SynchronizationContext.Current;
        udpClient = new UdpClient(0);
        udpClient.Connect(serverIp, port);
        BeginReceive();

        RequestSessionId();
        
        SceneManager.sceneLoaded += SceneManagerOnsceneLoaded;
        SceneManager.sceneUnloaded += SceneManagerOnsceneUnloaded;
    }

    private void OnDestroy() {
        SceneManager.sceneLoaded -= SceneManagerOnsceneLoaded;
        SceneManager.sceneUnloaded -= SceneManagerOnsceneUnloaded;
    }

    private void SceneManagerOnsceneLoaded(Scene scene, LoadSceneMode arg1) {
        if (scene.name == Constants.CHALL3_SCENE && sessionId != null) {
            Debug.Log("[+] Entered chall3_Scene...");
            NativeInputSystemUJE.SetPollingFrequency(udpClient, sessionId, Constants.GHOST_DELAY_MS);
        }
    }
    
    private void SceneManagerOnsceneUnloaded(Scene scene) {
        if (scene.name == Constants.CHALL3_SCENE) {
            Debug.Log("[-] Leaving chall3_Scene...");
            NativeInputSystemUJE.AllocateDeviceId();
        }
    }

    private void BeginReceive() {
        udpClient.BeginReceive(ReceiveCallback, null);
    }
    
    private void ReceiveCallback(IAsyncResult ar) {
        try {
            if (udpClient == null) {
                Debug.LogError("[-] Receive failed: UdpClient is null or disposed");
                return;
            }
            
            IPEndPoint remoteEP = null;
            byte[] receivedBytes = udpClient.EndReceive(ar, ref remoteEP);
            int prefixLength = 3;
            int guidLength = 16;

            mainThreadContext.Post(_ => {
                if (receivedBytes.Length < prefixLength) return;
                receivedBytes = PacketCryptor.Crypt(receivedBytes);
                
                string header = Encoding.ASCII.GetString(receivedBytes, 0, prefixLength);
                print($"Received header: {header}");

                if (header == "SES" && sessionId == null) {
                    if (receivedBytes.Length < prefixLength + guidLength) {
                        Debug.Log("[-] Received packet too short for session ID." + receivedBytes.Length);
                        return;
                    }
                    
                    sessionId = new byte[guidLength];
                    Array.Copy(receivedBytes, prefixLength, sessionId, 0, guidLength);

                    Guid sessionGuid = new Guid();
                    Debug.Log($"[+] Session ID received: {sessionGuid}");
                    if (SceneManager.GetActiveScene().name == Constants.CHALL3_SCENE) {
                        NativeInputSystemUJE.SetPollingFrequency(udpClient, sessionId);
                    }
                } else if (header == "FLG") {
                    string flagText = Encoding.UTF8.GetString(receivedBytes, prefixLength, receivedBytes.Length - prefixLength);
                    Debug.Log($"[+] Flag Received: {flagText}");
                    ReceivedFlagText?.Invoke(flagText);
                } else if (header == "???") {
                    Debug.Log($"[+] Received ???");
                    if (receivedBytes.Length < prefixLength + 8) {
                        Debug.Log("[-] Received packet too short for data.");
                        return;
                    }
                    float posX = BitConverter.ToSingle(receivedBytes, prefixLength);
                    float posY = BitConverter.ToSingle(receivedBytes, prefixLength + 4);
                    Vector2 pos = new Vector2(posX, posY);
                    Debug.Log($"[+] Received Vector2: {pos}");
                    Ghost.Instance.SetIt(pos);
                } else {
                    Debug.Log("[-] Received unknown packet type.");
                }
            }, null);
        }
        catch (Exception ex) {
            Debug.LogError($"Receive error: {ex}");
        }
        finally {
            BeginReceive(); // Continue listening for incoming packets.
        }
    }

    private void RequestSessionId() {
        byte[] newSessionIdMessage = Encoding.UTF8.GetBytes("NEW");
        udpClient.Send(newSessionIdMessage, newSessionIdMessage.Length);
    }
    
    public async Task KillBossPacket() {
        if (!ValidSessionId()) return;

        _ = NativeInputSystemUJE.set_onDeviceDiscovered(udpClient, sessionId);
        using (MemoryStream ms = new MemoryStream())
        {
            using (BinaryWriter writer = new BinaryWriter(ms)) {
                writer.Write(Encoding.ASCII.GetBytes("KIL"));
                writer.Write(sessionId);
            }
            byte[] packetBytes = ms.ToArray();
            packetBytes = PacketCryptor.Crypt(packetBytes);
            //Todo: Possibly remove this if creating problems...
            await udpClient.SendAsync(packetBytes, packetBytes.Length);
        }
    }

    public async Task SendSecretPasswordPacket(string password) {
        if (!ValidSessionId()) return;
        using (MemoryStream ms = new MemoryStream())
        {
            using (BinaryWriter writer = new BinaryWriter(ms)) {
                writer.Write(Encoding.ASCII.GetBytes("SEC"));
                writer.Write(sessionId);
                writer.Write(Encoding.ASCII.GetBytes(password));
            }
            byte[] packetBytes = ms.ToArray();
            packetBytes = PacketCryptor.Crypt(packetBytes);
            await udpClient.SendAsync(packetBytes, packetBytes.Length);
        }
    }
    
    // Send a binary packet for the TP 
    public async Task SendTLPPacket(Vector2 targetPosition) {
        if (!ValidSessionId()) return;
        
        print("Sending TLP pos: " + targetPosition);
        using (MemoryStream ms = new MemoryStream())
        {
            using (BinaryWriter writer = new BinaryWriter(ms)) {
                writer.Write(Encoding.ASCII.GetBytes("TLP"));
                writer.Write(sessionId);
                writer.Write(targetPosition.x);
                writer.Write(targetPosition.y);
            }
            byte[] packetBytes = ms.ToArray();
            packetBytes = PacketCryptor.Crypt(packetBytes);
            await udpClient.SendAsync(packetBytes, packetBytes.Length);
        }
    }

    public async Task SendFLGPacket(int flagNumber) {
        if (!ValidSessionId()) return;
        
        print("Sending flag packet: " + flagNumber);
        using (MemoryStream ms = new MemoryStream())
        {
            using (BinaryWriter writer = new BinaryWriter(ms))
            {
                writer.Write(Encoding.ASCII.GetBytes("FLG"));
                writer.Write(sessionId);
                writer.Write(flagNumber);
            }
            byte[] packetBytes = ms.ToArray();
            packetBytes = PacketCryptor.Crypt(packetBytes);
            udpClient.SendAsync(packetBytes, packetBytes.Length);
            Debug.Log("FLG packet sent.");
        }
    }

    private void OnApplicationQuit() {
        if (udpClient != null) {
            udpClient.Close();
            udpClient = null;
        }
    }

    private bool ValidSessionId() {
        return sessionId != null;
    }
}
