# **Exploiting the Second Flag: Forging Packets in Glitch Adventure**  

This guide demonstrates how to exploit a vulnerability in the game's teleportation system by forging UDP packets. The exploit sends a fake teleportation packet (`TLP`) to convince the server that you teleported to a specific location, and then sends a flag request packet (`FLG`) to retrieve the second flag.

---

### **How the Game Works**  
- The game **sends teleportation (`TLP`) packets** to update the player's position after a teleport on the server.  
- When requesting a flag (`FLG` packet), the **server checks whether the player has teleported close enough** to the flag location before sending the flag text.  
- A false teleportation packet is sendable which would allow users to retrieve the second flag.

### **Exploitable Weakness**  
2. The **server blindly trusts** teleportation coordinates sent. 
3. An attacker is able to **spoof a teleportation packet** and then request the flag without ever moving in-game.  

---

### Exploitation Steps

### 1. Session Initialization
- **Request a New Session ID:**  
  Send a `NEW` packet to the server to obtain a new session ID.
- **Decrypt the Response:**  
  The server's response is encrypted with an XOR-based scheme. Decrypt it to extract the session bytes (typically from indexes 3 to 19) and convert them into a UUID. This session ID is required for subsequent packets.

### 2. Forging the Teleport Packet
- **Construct the TLP Packet:**  
  Build a packet with the header `TLP`, followed by the session bytes, and then append the target coordinates (`-25.0` and `-16.0`) formatted as little-endian floats.
- **Encrypt the Packet:**  
  Encrypt the constructed packet using the same XOR-based algorithm.
- **Send the Packet:**  
  Transmit the encrypted TLP packet to the server over UDP.

### 3. Requesting the Flag
- **Construct the FLG Packet:**  
  Create a flag request packet with the header `FLG`, include the session bytes, and append the flag number (in this case, `2`) as a little-endian integer.
- **Encrypt and Send the Packet:**  
  Encrypt the flag request packet and send it to the server.
- **Receive the Flag:**  
  Listen for the server's response, decrypt it using the same XOR-based scheme, and extract the flag text.

---

## Running the Exploit

The Proof of Concept (PoC) is implemented in a Python script named `teleportation_exploit.py`. To run the exploit, simply execute:  
```sh
python teleportation_exploit.py
```
>Note: Ensure you update the server IP and port in the script if necessary.

## Conclusion
By forging the teleportation packet and then sending a flag request, this exploit bypasses the in-game movement restrictions and tricks the server into granting the second flag. This approach highlights the risks associated with weak packet validation and simple encryption schemes

Happy Hacking!