using System.Text;

namespace GameServer;

public class PacketCrypto {

    public static (string type, byte[] decryptedData) Crypt(byte[] data, long size) {
        
        byte[] crypt = new byte[size];
        Array.Copy(data, 0, crypt, 0, size);
        
        string type;
        using (MemoryStream tempStream = new MemoryStream(crypt))
        using (BinaryReader tempReader = new BinaryReader(tempStream)) 
        {
            type = Encoding.ASCII.GetString(tempReader.ReadBytes(3));
        }

        byte[] decryptedData = Constants.SaferPackets.Contains(type) ? SafeCrypt(crypt) : NormalCrypt(crypt);

        return (type, decryptedData);
    }
    
    public static byte[] NormalCrypt(byte[] data) {
        if (data.Length < 3)
            throw new ArgumentException("Data must be at least 3 bytes long (key0, key1, offset).");
        
        byte key0 = data[0];
        byte key1 = data[1];
        byte offset = data[2];
        
        byte[] encryptedData = new byte[data.Length];
        encryptedData[0] = key0;
        encryptedData[1] = key1;
        encryptedData[2] = offset;

        for (int i = 3; i < data.Length; i++) {
            encryptedData[i] = (byte)(data[i] ^ key0 ^ key1);
            key0 = (byte)((key0 + offset) % 0xff);
            key1 = (byte)((key1 + offset) % 0xff);
        }

        return encryptedData;
    }
    
    public static byte[] SafeCrypt(byte[] data) {
        if (data.Length < 3)
            throw new ArgumentException("Data must be at least 3 bytes long (key0, key1, offset).");

        byte key0 = data[0];
        byte key1 = data[1];
        byte key = (byte)(key0 ^ key1);
        byte offset = data[2];

        byte[] encryptedData = new byte[data.Length];
        Array.Copy(data, encryptedData, data.Length);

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

        Console.WriteLine($"Decrypted Data: {BitConverter.ToString(encryptedData)}");
        return encryptedData;
    }
}