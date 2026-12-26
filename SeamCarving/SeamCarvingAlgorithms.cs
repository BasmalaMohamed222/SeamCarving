using System;

namespace SeamCarving
{
    // Do not change the class name or any function signature.
    // You can add helper functions inside this class if needed.
    public class SeamCarvingAlgorithms
    {
        // 1. Calculate Dual-Gradient energy for each pixel in imageMatrix [Height, Width]
        public static double[,] CalculateEnergy(RGBPixel[,] imageMatrix)
        {
            if (imageMatrix == null)
                throw new ArgumentNullException(nameof(imageMatrix));

            int height = imageMatrix.GetLength(0);
            int width = imageMatrix.GetLength(1);
            if (height <= 0 || width <= 0)
                throw new ArgumentException("Image dimensions must be positive.", nameof(imageMatrix));

            
            double[,] energyMatrix = new double[height, width];

            
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    
                    int xLeft = (width == 1) ? 0 : ((x == 0) ? width - 1 : x - 1);
                    int xRight = (width == 1) ? 0 : ((x == width - 1) ? 0 : x + 1);
                    int yUp = (height == 1) ? 0 : ((y == 0) ? height - 1 : y - 1);
                    int yDown = (height == 1) ? 0 : ((y == height - 1) ? 0 : y + 1);

                    
                    RGBPixel leftPixel = imageMatrix[y, xLeft];
                    RGBPixel rightPixel = imageMatrix[y, xRight];
                    RGBPixel upPixel = imageMatrix[yUp, x];
                    RGBPixel downPixel = imageMatrix[yDown, x];

                    
                    int rx = (int)rightPixel.red - (int)leftPixel.red;
                    int gx = (int)rightPixel.green - (int)leftPixel.green;
                    int bx = (int)rightPixel.blue - (int)leftPixel.blue;

                    
                    double dx2 = (rx * rx) + (gx * gx) + (bx * bx);

                    
                    int ry = (int)downPixel.red - (int)upPixel.red;
                    int gy = (int)downPixel.green - (int)upPixel.green; 
                    int by = (int)downPixel.blue - (int)upPixel.blue;

                    
                    double dy2 = (ry * ry) + (gy * gy) + (by * by);

                    
                    energyMatrix[y, x] = Math.Sqrt(dx2 + dy2);
                }
            }

           
            return energyMatrix;
        }


        // 2. Find minimum vertical seam using Dynamic Programming (returns column index per row, length = Height)
        public static int[] FindVerticalSeam_DP(double[,] energyMatrix)
        {
            if (energyMatrix == null)
                throw new ArgumentNullException(nameof(energyMatrix));

            int H = energyMatrix.GetLength(0);
            int W = energyMatrix.GetLength(1);
            if (H <= 0 || W <= 0)
                throw new ArgumentException("Energy matrix dimensions must be positive.", nameof(energyMatrix));

            double[,] M = new double[H, W]; // minimum path cost ending at (y, x)
            int[,] parent = new int[H, W];  // column chosen in the row above

            // Base case: first row
            for (int x = 0; x < W; x++)
            {
                M[0, x] = energyMatrix[0, x];
                parent[0, x] = -1;
            }

            // Fill the remaining rows
            for (int y = 1; y < H; y++)
            {
                for (int x = 0; x < W; x++)
                {
                    int bestX = -1;
                    double bestVal = double.PositiveInfinity;

                    // Check x-1, then x, then x+1 with strict '<'  =>  ties pick the smaller index
                    for (int nx = Math.Max(0, x - 1); nx <= Math.Min(W - 1, x + 1); nx++)
                    {
                        if (M[y - 1, nx] < bestVal)
                        {
                            bestVal = M[y - 1, nx];
                            bestX = nx;
                        }
                    }

                    M[y, x] = energyMatrix[y, x] + bestVal;
                    parent[y, x] = bestX;
                }
            }

            // Minimum entry in the last row (first minimum from the left)
            int minX = 0;
            for (int x = 1; x < W; x++)
            {
                if (M[H - 1, x] < M[H - 1, minX])
                    minX = x;
            }

            // Backtracking
            int[] seam = new int[H];
            seam[H - 1] = minX;
            for (int y = H - 1; y > 0; y--)
                seam[y - 1] = parent[y, seam[y]];

            return seam;
        }

        // 3. Find minimum vertical seam using DAG Shortest Path (returns column index per row, length = Height)
        public static int[] FindVerticalSeam_DAG(double[,] energyMatrix)
        {
            if (energyMatrix == null)
                throw new ArgumentNullException(nameof(energyMatrix));

            int H = energyMatrix.GetLength(0);
            int W = energyMatrix.GetLength(1);
            if (H <= 0 || W <= 0)
                throw new ArgumentException("Energy matrix dimensions must be positive.", nameof(energyMatrix));

            double[,] distTo = new double[H, W];
            int[,] edgeTo = new int[H, W];

            // Init row 0: cost = its own energy, no parent (-1)
            for (int x = 0; x < W; x++)
            {
                distTo[0, x] = energyMatrix[0, x];
                edgeTo[0, x] = -1;
            }

            // Init other rows: cost = infinity
            for (int y = 1; y < H; y++)
                for (int x = 0; x < W; x++)
                    distTo[y, x] = double.PositiveInfinity;

            // Relax every edge once, row by row (topological order)
            for (int y = 0; y < H - 1; y++)
                for (int x = 0; x < W; x++)
                    for (int nx = x - 1; nx <= x + 1; nx++)
                        if (nx >= 0 && nx < W)
                            if (distTo[y, x] + energyMatrix[y + 1, nx] < distTo[y + 1, nx])   // strict <
                            {
                                distTo[y + 1, nx] = distTo[y, x] + energyMatrix[y + 1, nx];
                                edgeTo[y + 1, nx] = x;
                            }

            // Best end in last row (first minimum from the left)
            int minX = 0;
            for (int x = 1; x < W; x++)
                if (distTo[H - 1, x] < distTo[H - 1, minX])
                    minX = x;

            // Backtrack
            int[] seam = new int[H];
            seam[H - 1] = minX;
            for (int y = H - 1; y > 0; y--)
                seam[y - 1] = edgeTo[y, seam[y]];

            return seam;
        
        }

        // 4. Find minimum horizontal seam using Dynamic Programming (returns row index per column, length = Width)
        public static int[] FindHorizontalSeam_DP(double[,] energyMatrix)
        {
            if (energyMatrix == null)
                throw new ArgumentNullException(nameof(energyMatrix));

            int H = energyMatrix.GetLength(0);
            int W = energyMatrix.GetLength(1);
            if (H <= 0 || W <= 0)
                throw new ArgumentException("Energy matrix dimensions must be positive.", nameof(energyMatrix));

            double[,] M = new double[H, W]; // minimum path cost ending at (y, x)
            int[,] parent = new int[H, W];  // row chosen in the column to the left

            // Base case: first column
            for (int y = 0; y < H; y++)
            {
                M[y, 0] = energyMatrix[y, 0];
                parent[y, 0] = -1;
            }

            // Outer loop on x (columns), inner loop on y (rows)
            for (int x = 1; x < W; x++)
            {
                for (int y = 0; y < H; y++)
                {
                    int bestY = -1;
                    double bestVal = double.PositiveInfinity;

                    // Check y-1, then y, then y+1 with strict '<'  =>  ties pick the smaller index
                    for (int ny = Math.Max(0, y - 1); ny <= Math.Min(H - 1, y + 1); ny++)
                    {
                        if (M[ny, x - 1] < bestVal)
                        {
                            bestVal = M[ny, x - 1];
                            bestY = ny;
                        }
                    }

                    M[y, x] = energyMatrix[y, x] + bestVal;
                    parent[y, x] = bestY;
                }
            }

            // Minimum entry in the last column (first minimum from the top)
            int minY = 0;
            for (int y = 1; y < H; y++)
            {
                if (M[y, W - 1] < M[minY, W - 1])
                    minY = y;
            }

            // Backtracking
            int[] seam = new int[W];
            seam[W - 1] = minY;
            for (int x = W - 1; x > 0; x--)
                seam[x - 1] = parent[seam[x], x];

            return seam;
        }

        // 5. Remove vertical seam and return new image of size [Height, Width - 1]
        public static RGBPixel[,] RemoveVerticalSeam(RGBPixel[,] imageMatrix, int[] seam)
        {
            if (imageMatrix == null)
                throw new ArgumentNullException(nameof(imageMatrix));
            if (seam == null)
                throw new ArgumentNullException(nameof(seam));

            int height = imageMatrix.GetLength(0);
            int width = imageMatrix.GetLength(1);

            if (width <= 1)
                throw new ArgumentException("Image width must be greater than 1 to remove a vertical seam.", nameof(imageMatrix));
            if (seam.Length != height)
                throw new ArgumentException("Vertical seam length must match image height.", nameof(seam));

            RGBPixel[,] result = new RGBPixel[height, width - 1];

            for (int y = 0; y < height; y++)
            {
                int skipX = seam[y];
                if (skipX < 0 || skipX >= width)
                    throw new ArgumentOutOfRangeException(nameof(seam), "Seam column index is out of bounds.");

                for (int x = 0; x < skipX; x++)
                    result[y, x] = imageMatrix[y, x];

                for (int x = skipX + 1; x < width; x++)
                    result[y, x - 1] = imageMatrix[y, x];
            }

            return result;
        }

        // 6. Remove horizontal seam and return new image of size [Height - 1, Width]
        public static RGBPixel[,] RemoveHorizontalSeam(RGBPixel[,] imageMatrix, int[] seam)
        {
            if (imageMatrix == null)
                throw new ArgumentNullException(nameof(imageMatrix));
            if (seam == null)
                throw new ArgumentNullException(nameof(seam));

            int height = imageMatrix.GetLength(0);
            int width = imageMatrix.GetLength(1);

            if (height <= 1)
                throw new ArgumentException("Image height must be greater than 1 to remove a horizontal seam.", nameof(imageMatrix));
            if (seam.Length != width)
                throw new ArgumentException("Horizontal seam length must match image width.", nameof(seam));

            RGBPixel[,] result = new RGBPixel[height - 1, width];

            for (int x = 0; x < width; x++)
            {
                int skipY = seam[x];
                if (skipY < 0 || skipY >= height)
                    throw new ArgumentOutOfRangeException(nameof(seam), "Seam row index is out of bounds.");

                for (int y = 0; y < skipY; y++)
                    result[y, x] = imageMatrix[y, x];

                for (int y = skipY + 1; y < height; y++)
                    result[y - 1, x] = imageMatrix[y, x];
            }

            return result;
        }

        // ==================== BONUS HELPERS & IMPLEMENTATIONS ====================

        public const double PROTECT_ENERGY = 1e6;
        public const double REMOVE_ENERGY = -1e6;

        // Compute Euclidean RGB color difference between two pixels (used by Forward Energy)
        private static double ColorDiff(RGBPixel a, RGBPixel b)
        {
            int dr = (int)a.red - (int)b.red;
            int dg = (int)a.green - (int)b.green;
            int db = (int)a.blue - (int)b.blue;
            return Math.Sqrt((dr * dr) + (dg * dg) + (db * db));
        }

        // Compute total energy along a seam on a given energy matrix
        public static double GetSeamEnergy(double[,] energyMatrix, int[] seam, bool isVertical)
        {
            double total = 0.0;
            if (isVertical)
            {
                for (int y = 0; y < seam.Length; y++)
                    total += energyMatrix[y, seam[y]];
            }
            else
            {
                for (int x = 0; x < seam.Length; x++)
                    total += energyMatrix[seam[x], x];
            }
            return total;
        }

        // BONUS 3: Apply protection (+1) and removal (-1) mask weights to an energy matrix
        public static void ApplyMaskToEnergy(double[,] energyMatrix, int[,] maskMatrix)
        {
            if (maskMatrix == null) return;
            int H = energyMatrix.GetLength(0);
            int W = energyMatrix.GetLength(1);
            for (int y = 0; y < H; y++)
            {
                for (int x = 0; x < W; x++)
                {
                    if (maskMatrix[y, x] > 0)
                        energyMatrix[y, x] += PROTECT_ENERGY;
                    else if (maskMatrix[y, x] < 0)
                        energyMatrix[y, x] += REMOVE_ENERGY;
                }
            }
        }

        private static double GetMaskOffset(int[,] maskMatrix, int y, int x)
        {
            if (maskMatrix == null) return 0.0;
            if (maskMatrix[y, x] > 0) return PROTECT_ENERGY;
            if (maskMatrix[y, x] < 0) return REMOVE_ENERGY;
            return 0.0;
        }

        // BONUS 3: Update mask matrix after removing a vertical seam
        public static int[,] RemoveVerticalSeamFromMask(int[,] maskMatrix, int[] seam)
        {
            if (maskMatrix == null) return null;
            int height = maskMatrix.GetLength(0);
            int width = maskMatrix.GetLength(1);
            int[,] result = new int[height, width - 1];

            for (int y = 0; y < height; y++)
            {
                int skipX = seam[y];
                for (int x = 0; x < skipX; x++)
                    result[y, x] = maskMatrix[y, x];
                for (int x = skipX + 1; x < width; x++)
                    result[y, x - 1] = maskMatrix[y, x];
            }
            return result;
        }

        // BONUS 3: Update mask matrix after removing a horizontal seam
        public static int[,] RemoveHorizontalSeamFromMask(int[,] maskMatrix, int[] seam)
        {
            if (maskMatrix == null) return null;
            int height = maskMatrix.GetLength(0);
            int width = maskMatrix.GetLength(1);
            int[,] result = new int[height - 1, width];

            for (int x = 0; x < width; x++)
            {
                int skipY = seam[x];
                for (int y = 0; y < skipY; y++)
                    result[y, x] = maskMatrix[y, x];
                for (int y = skipY + 1; y < height; y++)
                    result[y - 1, x] = maskMatrix[y, x];
            }
            return result;
        }

        // BONUS 1: Forward Energy Vertical Seam (Rubinstein et al.)
        public static int[] FindVerticalSeam_ForwardDP(RGBPixel[,] imageMatrix, int[,] maskMatrix = null)
        {
            double dummy;
            return FindVerticalSeam_ForwardDP(imageMatrix, maskMatrix, out dummy);
        }

        public static int[] FindVerticalSeam_ForwardDP(RGBPixel[,] imageMatrix, int[,] maskMatrix, out double minCost)
        {
            int H = imageMatrix.GetLength(0);
            int W = imageMatrix.GetLength(1);

            double[,] M = new double[H, W];
            int[,] parent = new int[H, W];

            // Base case: row 0
            for (int x = 0; x < W; x++)
            {
                int xLeft = (W == 1) ? 0 : ((x == 0) ? W - 1 : x - 1);
                int xRight = (W == 1) ? 0 : ((x == W - 1) ? 0 : x + 1);
                double cU = ColorDiff(imageMatrix[0, xRight], imageMatrix[0, xLeft]);
                M[0, x] = cU + GetMaskOffset(maskMatrix, 0, x);
                parent[0, x] = -1;
            }

            // Fill remaining rows using forward energy transitions
            for (int y = 1; y < H; y++)
            {
                for (int x = 0; x < W; x++)
                {
                    int xLeft = (W == 1) ? 0 : ((x == 0) ? W - 1 : x - 1);
                    int xRight = (W == 1) ? 0 : ((x == W - 1) ? 0 : x + 1);
                    double cU = ColorDiff(imageMatrix[y, xRight], imageMatrix[y, xLeft]);

                    double bestVal = double.PositiveInfinity;
                    int bestX = -1;

                    // From (y - 1, x - 1)
                    if (x > 0)
                    {
                        double cL = cU + ColorDiff(imageMatrix[y - 1, x], imageMatrix[y, xLeft]);
                        double cand = M[y - 1, x - 1] + cL;
                        if (cand < bestVal)
                        {
                            bestVal = cand;
                            bestX = x - 1;
                        }
                    }

                    // From (y - 1, x)
                    {
                        double cand = M[y - 1, x] + cU;
                        if (cand < bestVal)
                        {
                            bestVal = cand;
                            bestX = x;
                        }
                    }

                    // From (y - 1, x + 1)
                    if (x < W - 1)
                    {
                        double cR = cU + ColorDiff(imageMatrix[y - 1, x], imageMatrix[y, xRight]);
                        double cand = M[y - 1, x + 1] + cR;
                        if (cand < bestVal)
                        {
                            bestVal = cand;
                            bestX = x + 1;
                        }
                    }

                    M[y, x] = bestVal + GetMaskOffset(maskMatrix, y, x);
                    parent[y, x] = bestX;
                }
            }

            int minX = 0;
            for (int x = 1; x < W; x++)
            {
                if (M[H - 1, x] < M[H - 1, minX])
                    minX = x;
            }
            minCost = M[H - 1, minX];

            int[] seam = new int[H];
            seam[H - 1] = minX;
            for (int y = H - 1; y > 0; y--)
                seam[y - 1] = parent[y, seam[y]];

            return seam;
        }

        // BONUS 1: Forward Energy Horizontal Seam (Rubinstein et al.)
        public static int[] FindHorizontalSeam_ForwardDP(RGBPixel[,] imageMatrix, int[,] maskMatrix = null)
        {
            double dummy;
            return FindHorizontalSeam_ForwardDP(imageMatrix, maskMatrix, out dummy);
        }

        public static int[] FindHorizontalSeam_ForwardDP(RGBPixel[,] imageMatrix, int[,] maskMatrix, out double minCost)
        {
            int H = imageMatrix.GetLength(0);
            int W = imageMatrix.GetLength(1);

            double[,] M = new double[H, W];
            int[,] parent = new int[H, W];

            // Base case: column 0
            for (int y = 0; y < H; y++)
            {
                int yUp = (H == 1) ? 0 : ((y == 0) ? H - 1 : y - 1);
                int yDown = (H == 1) ? 0 : ((y == H - 1) ? 0 : y + 1);
                double cL = ColorDiff(imageMatrix[yDown, 0], imageMatrix[yUp, 0]);
                M[y, 0] = cL + GetMaskOffset(maskMatrix, y, 0);
                parent[y, 0] = -1;
            }

            // Fill remaining columns using forward energy transitions
            for (int x = 1; x < W; x++)
            {
                for (int y = 0; y < H; y++)
                {
                    int yUp = (H == 1) ? 0 : ((y == 0) ? H - 1 : y - 1);
                    int yDown = (H == 1) ? 0 : ((y == H - 1) ? 0 : y + 1);
                    double cL = ColorDiff(imageMatrix[yDown, x], imageMatrix[yUp, x]);

                    double bestVal = double.PositiveInfinity;
                    int bestY = -1;

                    // From (y - 1, x - 1)
                    if (y > 0)
                    {
                        double cU = cL + ColorDiff(imageMatrix[y, x - 1], imageMatrix[yUp, x]);
                        double cand = M[y - 1, x - 1] + cU;
                        if (cand < bestVal)
                        {
                            bestVal = cand;
                            bestY = y - 1;
                        }
                    }

                    // From (y, x - 1)
                    {
                        double cand = M[y, x - 1] + cL;
                        if (cand < bestVal)
                        {
                            bestVal = cand;
                            bestY = y;
                        }
                    }

                    // From (y + 1, x - 1)
                    if (y < H - 1)
                    {
                        double cD = cL + ColorDiff(imageMatrix[y, x - 1], imageMatrix[yDown, x]);
                        double cand = M[y + 1, x - 1] + cD;
                        if (cand < bestVal)
                        {
                            bestVal = cand;
                            bestY = y + 1;
                        }
                    }

                    M[y, x] = bestVal + GetMaskOffset(maskMatrix, y, x);
                    parent[y, x] = bestY;
                }
            }

            int minY = 0;
            for (int y = 1; y < H; y++)
            {
                if (M[y, W - 1] < M[minY, W - 1])
                    minY = y;
            }
            minCost = M[minY, W - 1];

            int[] seam = new int[W];
            seam[W - 1] = minY;
            for (int x = W - 1; x > 0; x--)
                seam[x - 1] = parent[seam[x], x];

            return seam;
        }

        // Helper for Bonus 2: find best vertical seam and its total cost
        private static int[] FindBestVerticalSeamWithCost(RGBPixel[,] img, int[,] mask, bool useForwardEnergy, out double seamCost)
        {
            if (useForwardEnergy)
                return FindVerticalSeam_ForwardDP(img, mask, out seamCost);

            double[,] energy = CalculateEnergy(img);
            ApplyMaskToEnergy(energy, mask);
            int[] seam = FindVerticalSeam_DP(energy);
            seamCost = GetSeamEnergy(energy, seam, true);
            return seam;
        }

        // Helper for Bonus 2: find best horizontal seam and its total cost
        private static int[] FindBestHorizontalSeamWithCost(RGBPixel[,] img, int[,] mask, bool useForwardEnergy, out double seamCost)
        {
            if (useForwardEnergy)
                return FindHorizontalSeam_ForwardDP(img, mask, out seamCost);

            double[,] energy = CalculateEnergy(img);
            ApplyMaskToEnergy(energy, mask);
            int[] seam = FindHorizontalSeam_DP(energy);
            seamCost = GetSeamEnergy(energy, seam, false);
            return seam;
        }

        // BONUS 2: Optimal Seam Ordering using 2D DP Transport Map T[(Kh + 1) x (Kw + 1)]
        public static RGBPixel[,] ResizeOptimalOrder(
            RGBPixel[,] imageMatrix,
            int targetWidth,
            int targetHeight,
            bool useForwardEnergy,
            ref int[,] maskMatrix,
            out string orderSequence,
            out double optimalCost,
            out double verticalFirstCost)
        {
            int W = imageMatrix.GetLength(1);
            int H = imageMatrix.GetLength(0);
            int Kw = Math.Max(0, W - targetWidth);
            int Kh = Math.Max(0, H - targetHeight);

            // Compute baseline vertical-first cost for comparison
            verticalFirstCost = 0.0;
            {
                RGBPixel[,] vfImg = (RGBPixel[,])imageMatrix.Clone();
                int[,] vfMask = maskMatrix != null ? (int[,])maskMatrix.Clone() : null;
                for (int c = 0; c < Kw; c++)
                {
                    double cCost;
                    int[] vSeam = FindBestVerticalSeamWithCost(vfImg, vfMask, useForwardEnergy, out cCost);
                    verticalFirstCost += cCost;
                    vfImg = RemoveVerticalSeam(vfImg, vSeam);
                    vfMask = RemoveVerticalSeamFromMask(vfMask, vSeam);
                }
                for (int r = 0; r < Kh; r++)
                {
                    double rCost;
                    int[] hSeam = FindBestHorizontalSeamWithCost(vfImg, vfMask, useForwardEnergy, out rCost);
                    verticalFirstCost += rCost;
                    vfImg = RemoveHorizontalSeam(vfImg, hSeam);
                    vfMask = RemoveHorizontalSeamFromMask(vfMask, hSeam);
                }
                if (Kw == 0 || Kh == 0)
                {
                    optimalCost = verticalFirstCost;
                    orderSequence = new string('V', Kw) + new string('H', Kh);
                    maskMatrix = vfMask;
                    return vfImg;
                }
            }

            // 2D DP Transport Map T[r, c] of size (Kh + 1) x (Kw + 1)
            double[,] T = new double[Kh + 1, Kw + 1];
            char[,] choice = new char[Kh + 1, Kw + 1];

            RGBPixel[][,] prevRowImages = new RGBPixel[Kw + 1][,];
            RGBPixel[][,] currRowImages = new RGBPixel[Kw + 1][,];
            int[][,] prevRowMasks = maskMatrix != null ? new int[Kw + 1][,] : null;
            int[][,] currRowMasks = maskMatrix != null ? new int[Kw + 1][,] : null;

            for (int r = 0; r <= Kh; r++)
            {
                for (int c = 0; c <= Kw; c++)
                {
                    if (r == 0 && c == 0)
                    {
                        T[0, 0] = 0.0;
                        choice[0, 0] = ' ';
                        currRowImages[0] = (RGBPixel[,])imageMatrix.Clone();
                        if (currRowMasks != null)
                            currRowMasks[0] = (int[,])maskMatrix.Clone();
                        continue;
                    }

                    double costFromVertical = double.PositiveInfinity;
                    int[] bestVSeam = null;
                    if (c > 0)
                    {
                        double vCost;
                        int[,] vMask = currRowMasks != null ? currRowMasks[c - 1] : null;
                        bestVSeam = FindBestVerticalSeamWithCost(currRowImages[c - 1], vMask, useForwardEnergy, out vCost);
                        costFromVertical = T[r, c - 1] + vCost;
                    }

                    double costFromHorizontal = double.PositiveInfinity;
                    int[] bestHSeam = null;
                    if (r > 0)
                    {
                        double hCost;
                        int[,] hMask = prevRowMasks != null ? prevRowMasks[c] : null;
                        bestHSeam = FindBestHorizontalSeamWithCost(prevRowImages[c], hMask, useForwardEnergy, out hCost);
                        costFromHorizontal = T[r - 1, c] + hCost;
                    }

                    if (costFromVertical <= costFromHorizontal)
                    {
                        T[r, c] = costFromVertical;
                        choice[r, c] = 'V';
                        currRowImages[c] = RemoveVerticalSeam(currRowImages[c - 1], bestVSeam);
                        if (currRowMasks != null)
                            currRowMasks[c] = RemoveVerticalSeamFromMask(currRowMasks[c - 1], bestVSeam);
                    }
                    else
                    {
                        T[r, c] = costFromHorizontal;
                        choice[r, c] = 'H';
                        currRowImages[c] = RemoveHorizontalSeam(prevRowImages[c], bestHSeam);
                        if (currRowMasks != null)
                            currRowMasks[c] = RemoveHorizontalSeamFromMask(prevRowMasks[c], bestHSeam);
                    }
                }

                // Shift current row to previous row for next iteration
                prevRowImages = currRowImages;
                currRowImages = new RGBPixel[Kw + 1][,];
                if (maskMatrix != null)
                {
                    prevRowMasks = currRowMasks;
                    currRowMasks = new int[Kw + 1][,];
                }
            }

            // Backtrack optimal seam order from (Kh, Kw) to (0, 0)
            char[] seq = new char[Kw + Kh];
            int rr = Kh, cc = Kw;
            for (int idx = Kw + Kh - 1; idx >= 0; idx--)
            {
                char ch = choice[rr, cc];
                seq[idx] = ch;
                if (ch == 'V') cc--;
                else rr--;
            }
            orderSequence = new string(seq);
            optimalCost = T[Kh, Kw];

            if (maskMatrix != null)
                maskMatrix = prevRowMasks[Kw];

            return prevRowImages[Kw];
        }
    }
}
