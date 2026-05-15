# **Exploiting the First Flag of the Unbeatable Boss**

The first challenge is an unkillable boss that, without cheating, won't be able to get defeated and present the flag.  
In this guide, we will explore **two different ways** to modify the game behavior and defeat the **"Unbeatable Boss"** challenge in **Glitch Adventure**.

---
## **1. Using Cheat Engine**
Cheat Engine allows us to **modify memory values** directly while the game is running.

### **Steps to Find and Modify Health**
1. **Attach Cheat Engine** to the game process.
2. Search for the **boss’s health value** using **Float** type:
   - Start with an **Unknown Initial Value** search.
   - Deal damage to the boss and search for **Decreased Value**.
   - In case the boss is regenerating, search for **Increased Value**.
   - Repeat until you find the **current health** address.
3. Once you have the address, change its value to **0**.
4. The boss will no longer regenerate and die since there are no integrity checks in place.

>**Important:** No **server-side validation** or checksum verification is present, allowing direct memory modifications.

---

## **2. Exploiting with Frida**
Frida allows us to **hook into the game process at runtime** and manipulate behavior dynamically.  
For the IL2CPP build, we’ve prepared a Proof of Concept (PoC) that disables the boss’s healing function.

### Prerequisites
- Install frida by running: `pip install frida-tools`.
- Install the required dependencies by running `npm install` in the Solutions folder.



### **How the PoC Works**
- The provided `build.js` script generates an IL2CPP-compatible exploit (outputting `output.js`) that intercepts the boss’s healing function (`BossPriestHealthSystem`) and method signature: `Heal(float amount)`.
- Frida attaches to the running game process and loads `output.js`, effectively neutralizing the healing function.

### Steps to Execute the PoC
1. Launch the game.
2. Generate the Exploit script: `node build.js`
3. Launch the exploit with Frida: `frida -n "Glitch Adventure.exe" -l output.js`.
4. With the exploit active, the boss’s healing method is bypassed, allowing you to defeat the boss and capture the first flag.

---

## Alternative Methods
If the above methods do not suit your needs, alternative methods can be considered. As an example:  
- Using tools like [Il2CppDumper](https://github.com/Perfare/Il2CppDumper) to dump and patch the game.

---

By using any of these methods, you can successfully defeat the **"Unbeatable Boss" challenge** and capture the **first flag**!   
Other methods will also work.

Happy Hacking!