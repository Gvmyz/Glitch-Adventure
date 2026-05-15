# Helper Class Library

Helper is a small C# class library (`Helper.dll`) that encapsulates specialized game logic for sending certain packets to a server. It’s particularly meant to **hide or obfuscate** the “boss kill” logic, so players are encouraged to find alternative (and intended) ways to manipulate game state.

---

## Overview

The `ObfuscatedUDPClient` class provides:
- A **KillBoss** method that constructs and sends a `"KIL"` packet (including the session ID) via a `UdpClient`.  

When integrated into the game client, this offers a straightforward API for sensitive actions that should **not** be exposed plainly in the main game code.

```csharp
public static bool KillBoss(UdpClient udpClient, byte[] sessionId);
```

## Obfuscation

The obfuscation is done with the tool [ConfuserEx](https://github.com/mkaring/ConfuserEx), located in [Tools](../Tools/ConfuserEx).  
The protections used can be found in [ConfuserEx Project file](../Tools/ConfuserEx/protect.crproj), which at launch directly targets the **Plugins** folder in the Unity Assets.