# CrowdGuard AI: Real-Time Crowd Risk Assessment and Public Safety Monitoring

## Overview

This project performs real-time crowd monitoring and risk assessment using computer vision techniques. The system detects people in video streams using YOLOv8, maps their positions onto a ground plane through homography transformation, computes crowd density, and classifies risk levels based on population concentration.

The generated outputs can be further visualized in Python and Unity for crowd analytics and safety monitoring applications.

---

## Features

* Real-time person detection using YOLOv8
* Ground-plane projection using Homography Transformation
* Crowd density estimation
* Risk level classification (Low, Medium, High)
* CSV export for analytics
* 3D crowd visualization support
* Unity integration support

---

## Project Workflow

1. Load input crowd video
2. Detect people using YOLOv8
3. Extract bottom-center coordinates of each detected person
4. Apply homography transformation
5. Calculate crowd density
6. Determine risk level
7. Export analytics data
8. Visualize results

---

## Technologies Used

* Python
* OpenCV
* YOLOv8 (Ultralytics)
* NumPy
* Pandas
* Matplotlib
* Unity (Visualization)

---

## Installation

### Clone Repository

```bash
git clone https://github.com/yourusername/crowd-risk-project.git
cd crowd-risk-project
```

### Create Virtual Environment

```bash
python -m venv venv
```

Activate environment:

```bash
venv\Scripts\activate
```

### Install Dependencies

```bash
pip install -r requirements.txt
```

---

## Download YOLO Model

```bash
python test_yolo_download.py
```

This automatically downloads:

```text
yolov8n.pt
```

---

## Input Video

Place your video inside:

```text
videos/
```

Update:

```python
VIDEO_PATH = r"videos\crowd.mp4"
```

inside `crowd_main.py`.

---

## Running the Project

### Main Crowd Risk Analysis

```bash
python crowd_main.py
```

### 3D Visualization

```bash
python plot_3d.py
```

---

## Output Files

| File                  | Description                                 |
| --------------------- | ------------------------------------------- |
| ground_points.csv     | Ground-plane coordinates of detected people |
| frame_risk.csv        | Risk level for each frame                   |
| crowd_risk_output.mp4 | Annotated output video                      |
| crowd_stats.csv       | Crowd analytics summary                     |

---

## Applications

* Smart City Monitoring
* Public Event Safety
* Crowd Management
* Emergency Planning
* Transportation Hubs
* Stadium Monitoring

---

## Future Improvements

* Multi-camera support
* Real-time CCTV integration
* Federated Learning architecture
* Predictive crowd behavior analysis
* Live dashboard analytics

---

## Authors

Developed as part of a Computer Vision and Crowd Analytics project.
