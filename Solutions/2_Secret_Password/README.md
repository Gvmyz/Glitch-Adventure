# Exploiting the Third Flag: Ghost Tracking and Secret Key Transmission in Glitch Adventure

This guide covers the third and currently final challenge of Glitch Adventure. In this challenge, a barely visible ghost moves around the third room and writes a secret key. By tracking the ghost’s movements and recording its coordinates, you can later use the secret key to retrieve the final flag.

---

## Overview

In this challenge, two separate exploits are combined:

1. **Ghost Tracking Exploit:**  
   - A python and Frida-based solution tracks the in-game ghost's position.
   - The ghost’s coordinates are logged along with timestamps in a file (`ghost_positions.log`).
   - These coordinates can be used to determine the positions of the ghost and see him write the secret key.

2. **Secret Password Sender Exploit:**  
   - After identifying the secret key (in this case, the password is hardcoded as `"Glitch"`), a separate Python script sends this key to the server.
   - The script uses an XOR-based encryption scheme to securely communicate with the server.
   - It requests a new session ID, sends a secret packet (`SEC`) containing the password, and then a flag request (`FLG`) for flag number 3.
   - The server then returns the final flag if the password is correct.

---

## 1. Ghost Tracking Exploit

### What It Does

- **Attaching to the Game Process:**  
  The script attaches to the running `Glitch Adventure.exe` process using Frida.

- **Loading the IL2CPP Bridge:**  
  It leverages the `frida-il2cpp-bridge` library to interact with IL2CPP classes and methods within the game.

- **Finding the Ghost Object:**  
  The Frida JavaScript script searches for the `Ghost` class within `Assembly-CSharp`. Once found, it locates the ghost instance and its associated transform component.

- **Extracting Position Data:**  
  A function (invoked every second) retrieves the ghost's position by calling its `get_position` method.  
  The extracted data includes the X, Y, and Z coordinates, along with a timestamp.

- **Logging the Data:**  
  Each position reading is sent back to the Python script, which appends the JSON-formatted data to a file named `ghost_positions.log`.  
  This log file serves as a record of all the ghost's positions and can be analyzed later to deduce the secret key.

### How to Run It

1. **Prepare the Environment:**  
   Ensure Frida and the `frida-il2cpp-bridge` library are installed.  
   Run `npm install` from the Solutions folder.
   Build the frida script by running `node build.js` inside `Corrdinates_getter` folder.

2. **Launch the Ghost Tracker:**  
   Run the Python script that attaches to the game. It will load `output.js` which contains the ghost-tracking code.  
   The script outputs each captured position and saves the JSON data to `ghost_positions.log`.

3. **Monitoring Output:**  
   As the script runs, you’ll see periodic messages in the console indicating the ghost's position.  
   The file `ghost_positions.log` will continuously update with new position data.

*Example snippet of what the log entries look like (each line is a JSON object):*

```json
{"x": -11.874..., "y": -3.269..., "z": 0, "timestamp": 1740016580051}

```

---

## 2. Secret Password Sender Exploit

### What It Does

- **Session Initialization:**  
  The script starts by sending a `NEW` packet to the server to request a new session ID.  
  The response is encrypted using a simple XOR-based scheme. After decryption, the session bytes (from index 3 to 19) are extracted and used as the session identifier.

- **Sending the Secret Password:**  
  A secret packet (`SEC`) is constructed that includes:
  - The session bytes.
  - The secret password (which is `"Glitch"`).
  
  This packet is then encrypted using the same XOR-based scheme and sent to the server.

- **Requesting the Final Flag:**  
  Following the password transmission, a flag request packet (`FLG`) is built with:
  - The session bytes.
  - The flag number (in this case, `3`).
  
  The encrypted packet is sent to the server, which validates the secret password and returns the final flag.

- **Receiving the Flag:**  
  The script listens for the server’s response. Upon receiving it, the packet is decrypted and the flag is extracted and displayed.

### How to Run It

1. **Configure Server Details:**  
   Edit the Python script (e.g., `secret_password_sender.py`) to ensure the `serverIp` and `serverPort` variables are set to the correct values.

2. **Execute the Script:**  
   Run the script by executing:
   
   ```sh
   python secret_password_sender.py
   ```
   
   The script will request a new session ID, send the secret password, and then request the final flag.

3. **Check the Output:**  
   The final flag (if the secret password is correct) will be printed in the console.

---

## 3. Visualizing the Ghost's Path
For an enhanced analysis of the ghost's movement and to help deduce the secret key visually, you can use the `graph_plotter.py` script. This script reads the `ghost_positions.log` file and plots a graph showing the ghost’s trajectory.

### How to Run it
Simply run the graph plotter script after the `ghost_positions.log` has been created with:
```sh
python graph_plotter.py
```

The graph will display the ghost's path based on the data in `ghost_positions.log`.

>For a better visualization on the plot, another method would be to directly receive the position packets from a python script.  
This is done by sending following packets: `???`. For each packet sent, a packet with a new position is received back.  
This would thus send back all the exact points, which would give back the same graph as **"Plotted_Secret.png"**. 

## Putting It All Together

- **Step 1: Track the Ghost.**  
  Run your ghost tracking script. Monitor `ghost_positions.log` and the console output to gather position data. Analyze this data to observe when the ghost writes the secret key.

- **Step 2: Visualize the Path (Optional)**  
    Use `graph_plotter.py` to generate a graph of the ghost's trajectory. This visualization can help you better understand the ghost’s movements and verify the secret key by correlating the coordinates.

- **Step 3: Send the Secret Password.**  
  Once you have determined (or confirmed) the secret key, run the secret password sender script. This will communicate with the server and request flag number 3.

- **Step 4: Retrieve the Flag.**  
  If successful, the final flag will be displayed in the terminal.

---

## Dependencies and Setup

- **Frida:**  
  Ensure Frida is installed on your system.  
  Installation:  
  ```sh
  pip install frida
  ```

- **frida-il2cpp-bridge:**  
  This library is used in the Frida JavaScript script to interface with the IL2CPP structures.  
  Installation from `Solutions` folder:  
  ```sh
  npm install
  ```

- **Python Standard Libraries:**  
  The Python scripts use standard libraries such as `socket`, `struct`, `uuid`, and `json`.
  Installation for Matplotlib (If not already installed):
  ```sh
  pip install matplotlib
  ```

---

## Conclusion

This final challenge leverages two key exploits:
- **Ghost Tracking:** Capturing the ghost's subtle movements and logging its coordinates to deduce the secret key.
- **Secret Password Transmission:** Using the deduced (or known) password to forge a packet that retrieves the final flag. 

By following the steps detailed in this guide, you can combine runtime memory analysis with network packet forging to overcome the challenge.  

Happy hacking!
