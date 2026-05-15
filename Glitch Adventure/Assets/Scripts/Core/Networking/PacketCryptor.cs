using System;

// Todo: Put it in a lightly obfuscated class library?
public class PacketCryptor {
    public static byte[] Crypt(byte[] data) {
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
}