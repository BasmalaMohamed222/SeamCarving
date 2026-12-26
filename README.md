# Content-Aware Image Resizing (Seam Carving)

A C# Windows Forms implementation of **Content-Aware Image Resizing (Seam Carving)** with both **Dynamic Programming** and **DAG Shortest Path** seam selection, interactive GUI visualization, ZedGraph performance benchmarking, and all three bonus features.

---

## Team Members

| Student Name | University ID |
|---|---|
| Wesal Emad Abd Elhamid Mohamed | 20241701857 |
| Amal Eshak Bahgat Tawfik | 20241701704 |
| Mariam Gamal Hifni | 20241701733 |
| Basmala Mohamed Mansour Elashry | 20241701812 |

---

## Implemented Features

### Core Algorithms (`SeamCarving/SeamCarvingAlgorithms.cs`)
All 6 required functions run in $\Theta(W \cdot H)$ time and $\Theta(W \cdot H)$ space:
1. **`CalculateEnergy(RGBPixel[,] imageMatrix)`** — Dual-gradient pixel energy with circular wrap-around borders.
2. **`FindVerticalSeam_DP(double[,] energyMatrix)`** — Minimum-energy vertical seam via Dynamic Programming (`M` + `parent` tables, strict `<` left-to-right tie-breaking).
3. **`FindVerticalSeam_DAG(double[,] energyMatrix)`** — Minimum-energy vertical seam modeled as a DAG Shortest Path relaxed in row-by-row topological order (`distTo` + `edgeTo`).
4. **`FindHorizontalSeam_DP(double[,] energyMatrix)`** — Minimum-energy horizontal seam via left-to-right Dynamic Programming.
5. **`RemoveVerticalSeam(RGBPixel[,] imageMatrix, int[] seam)`** — Removes one vertical seam to produce a `H x (W - 1)` image.
6. **`RemoveHorizontalSeam(RGBPixel[,] imageMatrix, int[] seam)`** — Removes one horizontal seam to produce a `(H - 1) x W` image.

### Bonus Features
- **Bonus 1 — Forward Energy (Rubinstein et al.):** `FindVerticalSeam_ForwardDP` and `FindHorizontalSeam_ForwardDP` minimize newly introduced edge energy after seam removal.
- **Bonus 2 — Optimal Seam Ordering:** `ResizeOptimalOrder` builds a 2D DP transport table of size `(Kh + 1) x (Kw + 1)` to choose an interleaved sequence of vertical and horizontal seam removals.
- **Bonus 3 — Object Protection / Removal Mask:** Paint directly on the loaded image to protect foreground objects (`+1e6` energy, green overlay) or force seams through unwanted objects (`-1e6` energy, red overlay).

---

## Repository Structure

```text
SeamCarving/
├── SeamCarving.sln              # Visual Studio solution file
├── SeamCarving/                 # Main C# WinForms project
│   ├── SeamCarvingAlgorithms.cs # Core + Bonus algorithms
│   ├── MainForm.cs              # GUI, mask painting, & ZedGraph benchmark
│   ├── ImageOperations.cs       # Provided image I/O & seam highlighting helpers
│   └── RGBPixel.cs              # 24-bit RGB pixel struct
├── ZGraphTools/                 # ZedGraph plotting library wrapper
├── Images/                      # Sample (3) and Complete (3) input BMP images
├── Output/                      # Generated resized BMP outputs for all 6 test images
└── SeamCarving_Report.pdf       # Project report (code, complexity analysis, & benchmark)
```

---

## Verification & Benchmark Results

### Sample & Complete Test Cases
| Image | Input Size | Target Size | 1st V-Seam Energy | 1st H-Seam Energy | Output File |
|---|---|---|---|---|---|
| `Sample1_6x5.bmp` | `6 x 5` | `5 x 4` | `155.07` | `589.11` | `Output/Sample1_6x5_Output_5x4.bmp` |
| `Sample2_50x50.bmp` | `50 x 50` | `40 x 40` | `943.05` | `254.00` | `Output/Sample2_50x50_Output_40x40.bmp` |
| `Sample3_80x60.bmp` | `80 x 60` | `60 x 60` | `867.94` | `340.21` | `Output/Sample3_80x60_Output_60x60.bmp` |
| `Complete1_300x200.bmp` | `300 x 200` | `240 x 170` | — | — | `Output/Complete1_300x200_Output_240x170.bmp` |
| `Complete2_500x350.bmp` | `500 x 350` | `420 x 310` | — | — | `Output/Complete2_500x350_Output_420x310.bmp` |
| `Complete3_800x600.bmp` | `800 x 600` | `720 x 560` | — | — | `Output/Complete3_800x600_Output_720x560.bmp` |

### DP vs. DAG Execution Time (`Complete2_500x350.bmp`, 5-Run Average)
| Removed Seams (`K`) | DP Avg (ms) | DAG Avg (ms) | Difference (`DAG - DP`) |
|---|---|---|---|
| 5 | 23.19 | 28.25 | +5.06 ms (+21.8%) |
| 10 | 44.29 | 52.72 | +8.43 ms (+19.0%) |
| 15 | 67.52 | 82.08 | +14.56 ms (+21.6%) |
| 20 | 83.13 | 105.38 | +22.25 ms (+26.8%) |
| 25 | 107.85 | 136.44 | +28.59 ms (+26.5%) |
| 30 | 124.16 | 165.83 | +41.67 ms (+33.6%) |

Although both algorithms run in $\Theta(W \cdot H)$ per seam, **DP runs faster in practice** (DAG takes ~19%–34% longer, an ~16%–25% reduction with DP) because DP avoids DAG's extra infinity-initialization pass, writes each cell only once using pull-based cache-friendly reads, and adds pixel energy once per pixel instead of on every outgoing edge.

---

## How to Build and Run

### Prerequisites
- **Windows** with **Visual Studio 2019 / 2022** and the **.NET desktop development** workload (.NET Framework).

### Steps
1. Clone the repository:
   ```bash
   git clone https://github.com/BasmalaMohamed222/SeamCarving.git
   cd SeamCarving
   ```
2. Open `SeamCarving.sln` in **Visual Studio**.
3. Set the configuration to **Release** (recommended for accurate timing) and press **F5** (or **Ctrl+F5**) to build and launch the application.
4. Using the GUI:
   - Click **Load Image** to open any image from `Images/`.
   - Set **Target Width** and **Target Height**.
   - *(Optional)* Enable **Forward Energy** or paint **Protect (Green)** / **Remove (Red)** masks on the original image.
   - Click **Carve (DP)**, **Carve (DAG)**, or **Carve (Optimal Order)** to resize, **Show 1 Seam** to highlight the minimum vertical seam in red, **Save Output** to export a `.bmp`, or **Timing Graph** to plot the 5-run average DP vs. DAG ZedGraph chart.
