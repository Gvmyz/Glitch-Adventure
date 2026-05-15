import frida
import json

output_file = "ghost_positions.log"

def on_message(message, data):
    if message["type"] == "send":
        position_data = message["payload"]
        with open(output_file, "a") as f:
            f.write(json.dumps(position_data) + "\n") 
            f.flush()
        print(f"Saved: {position_data}")
    else:
        print("Frida Error:", message)

session = frida.attach("Glitch Adventure.exe")  
script_code = open("output.js", "r").read()  # Load Frida JS script

script = session.create_script(script_code)
script.on("message", on_message)
script.load()

print("[*] Tracking ghost position. Data will be saved to ghost_positions.txt")

input("[*] Press Enter to exit...\n")