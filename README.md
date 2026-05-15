# SAS 24W PR challenge

## Name
Glitch Adventure

## Description
Glitch Adventure is an interactive 2D adventure game designed with intentional security vulnerabilities. Players are challenged to explore, exploit, and reverse-engineer in-game systems to progress, gaining hands-on experience with key cybersecurity concepts. Inspired by Capture the Flag (CTF) challenges. Glitch Adventure combines the excitement of classic gaming with practical lessons in reverse engineering, network security, and binary exploitation.

## Badges
![Unity Version](https://img.shields.io/badge/Unity-2022.3%20LTS-blue)   
![Platform](https://img.shields.io/badge/platform-Windows%20%7C%20macOS%20%7C%20Linux-blue)  
![Project Status](https://img.shields.io/badge/status-active-brightgreen)  
![Project Status](https://img.shields.io/badge/status-in--progress-yellow)

## Setup & Installation
To build and run the game, ensure you have the correct Unity build support modules installed.

### Windows
- Install **Unity Hub**: [Download here](https://unity.com/download)
- Open the project in Unity Hub and install the recommended Unity version for this project.

### Linux
The following dependencies will need to be installed to build the project:
- dotnet-sdk-8.0: `sudo apt install -y dotnet-sdk-8.0`
- mono-complete: `sudo apt install -y mono-complete`
- Install **Unity Hub**: [Instructions here](https://docs.unity3d.com/hub/manual/InstallHub.html#install-hub-linux)
- Open the project in Unity Hub and install the recommended Unity version for this project.


## Building the Game 
Tested and built with Unity 2022.3.37f1.  
The specific Unity version should be installed through Unity Hub.  
Use the provided Makefile to build the game for different platforms.
> **Important**: Make sure the **IL2CPP build support** module is installed for your target platform. 
For details, see [Unity Hub: Add modules](https://docs.unity3d.com/hub/manual/AddModules.html).    

>If Unity is located in the non-default location, specify the path via the `UNITY_PATH=<path>` argument.  

**Building on Windows** (tested on Windows 10 Pro, version 22H2):
>Note that Unity has to be closed to use the following build commands.
- For Windows Platform: `make build-game`
- For Linux Platform: 
    - Install the module **Linux Build Support (IL2CPP)**. For details, see [Unity Hub: Add modules](https://docs.unity3d.com/hub/manual/AddModules.html). 
    - `make build-game BUILD_TARGET=StandaloneLinux64`

**Building on Linux**:
- For Linux Platform: 
    - `make obfuscate-helper`
    - Launch the project in Unity Hub, and from there, do a clean build (File > Build settings > Build > Clean Build).
    - From here set a directory for the data and save to start the build.
- For Windows Platform: Unfortunately making a IL2CPP Build for Windows on a Linux machine is not possible, [More Information](https://discussions.unity.com/t/why-is-there-no-windows-il2cpp-build-module-for-macos-installations-of-unity/919172).

> The resulting builds will be located in `Glitch Adventure/Builds`

## Author
Alexander Spiesberger

## License
This game, **Glitch Adventure**, is licensed under the **GNU General Public License v3.0 (GPL-3.0)**.  
You are free to use, modify, and distribute the game, but any modifications must be open-sourced under the same license.  
For full details, see the [LICENSE](LICENSE) file.  
[GNU GPL-3.0 License](https://www.gnu.org/licenses/gpl-3.0.html)

## Visuals
Following is a peek into the game and its challenges.
Click on the image to see a short snippet.

<a href="Preview/Main.gif">
    <img src="Preview/Main.png" width="600">
</a>

---

<a href="Preview/Chall1.gif">
    <img src="Preview/Chall1.png" width="600">
</a>

---

<a href="Preview/Chall2.gif">
    <img src="Preview/Chall2.png" width="600">
</a>

---

<a href="Preview/Chall3.gif">
    <img src="Preview/Chall3.png" width="600">
</a>