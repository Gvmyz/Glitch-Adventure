import socket
import struct
import uuid

serverIp = "127.0.0.1"
serverPort = 8080
secretPassword = "Glitch"
flagNumber = 3

def crypt(data):
    """ Encrypts or decrypts data using the same XOR-based scheme. """
    key0, key1, offset = data[0], data[1], data[2]
    encrypted_data = bytearray(data)  # Copy input data

    for i in range(3, len(data)):
        encrypted_data[i] ^= key0 ^ key1
        key0 = (key0 + offset) % 0xFF
        key1 = (key1 + offset) % 0xFF

    return bytes(encrypted_data)

sock = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)

sock.sendto(b"NEW", (serverIp, serverPort))
print("[+] Requesting new session ID...")

uuidResponse, _ = sock.recvfrom(1024)
print(f"[+] Encrypted response: {uuidResponse}")

uuidResponse = crypt(uuidResponse)
print(f"[+] Decrypted response: {uuidResponse}")

sessionBytes = uuidResponse[3:19]

sessionId = uuid.UUID(bytes=sessionBytes)
print(f"[+] Received Session ID: {sessionId}")


packet = b"SEC" + sessionBytes + secretPassword.encode()
packet = crypt(packet)

sock.sendto(packet, (serverIp, serverPort))
print(f"[+] Sent SEC packet: Password = '{secretPassword}'")


flagPacket = b"FLG" + sessionBytes + struct.pack("<i", flagNumber)
flagPacket = crypt(flagPacket)

sock.sendto(flagPacket, (serverIp, serverPort))
print(f"[+] Sent FLG packet for flag {flagNumber}")


sock.settimeout(2)
try:
    response, _ = sock.recvfrom(1024)
    decryptedResponse = crypt(response)
    flagText = decryptedResponse[3:].decode()
    print(f"[+] Received Flag {flagNumber}: {flagText}")
except socket.timeout:
    print("[-] No response from the server")

sock.close()