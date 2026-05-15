import json
import matplotlib.pyplot as plt

log_file = "ghost_positions.log"

x_coords = []
y_coords = []
timestamps = []

# Read and parse the log file if contains x and y
with open(log_file, "r") as f:
    for line in f:
        try:
            data = json.loads(line.strip())
            if "x" in data and "y" in data:
                x_coords.append(data["x"])
                y_coords.append(data["y"])
                timestamps.append(data.get("timestamp"))
        except json.JSONDecodeError:
            continue

if not x_coords:
    print("No ghost position data found in the log file.")
    exit(1)

# Size of plot
plt.figure(figsize=(20, 10))
plt.plot(x_coords, y_coords, marker='o', linestyle='-', color='blue')

# Plot Annotations
plt.title("Ghost Path & Secret Password: Glitch")
plt.xlabel("X Coordinate")
plt.ylabel("Y Coordinate")
plt.grid(True)

# Annotate Start and End
plt.annotate("Start", (x_coords[0], y_coords[0]), textcoords="offset points", xytext=(5, 5), color='green')
plt.annotate("End", (x_coords[-1], y_coords[-1]), textcoords="offset points", xytext=(5, 5), color='red')

plt.text(0.5, 0.95, "Secret Password: Glitch", transform=plt.gca().transAxes,
         fontsize=14, color='purple', ha='center',
         bbox=dict(facecolor='white', alpha=0.5))

# Display the plot
plt.show()
