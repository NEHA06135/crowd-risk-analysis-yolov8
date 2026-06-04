import pandas as pd
import matplotlib.pyplot as plt

# 1. Load CSVs
frame_risk = pd.read_csv("frame_risk.csv")
crowd_stats = pd.read_csv("crowd_stats.csv")
ground_points = pd.read_csv("ground_points.csv")

# 2. Density vs frame
plt.figure()
plt.plot(frame_risk["frame_id"], frame_risk["density"])
plt.xlabel("Frame ID")
plt.ylabel("Density (people/m²)")
plt.title("Crowd density over time")
plt.grid(True)
plt.show()

# 3. Person count vs frame
plt.figure()
plt.plot(crowd_stats["frame_id"], crowd_stats["person_count"])
plt.xlabel("Frame ID")
plt.ylabel("Person count")
plt.title("Person count over time")
plt.grid(True)
plt.show()

# 4. Risk distribution
risk_counts = frame_risk["risk"].value_counts()
plt.figure()
risk_counts.plot(kind="bar", color=["green","orange","red"])
plt.xlabel("Risk level")
plt.ylabel("Number of frames")
plt.title("Time spent in each risk level")
plt.show()

# 5. Spatial scatter for one frame (e.g., frame 1)
gp_f1 = ground_points[ground_points["frame_id"] == 1]
plt.figure()
plt.scatter(gp_f1["gx"], gp_f1["gy"], s=20)
plt.xlabel("gx (meters)")
plt.ylabel("gy (meters)")
plt.title("People positions on ground plane (frame 1)")
plt.gca().set_aspect("equal", adjustable="box")
plt.grid(True)
plt.show()
