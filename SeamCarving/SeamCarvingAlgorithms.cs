using System;

namespace SeamCarving
{
    // Do not change the class name or any function signature.
    // You can add helper functions inside this class if needed.
    public class SeamCarvingAlgorithms
    {
        private const double GRAD_EPS = 1e-11;
        private static int WrapCoord(int idx, int limit)
        {
            return ((idx % limit) + limit) % limit;
        }
        // 1. Calculate Dual-Gradient energy for each pixel in imageMatrix [Height, Width]
        public static double[,] CalculateEnergy(RGBPixel[,] imageMatrix)
        {
            
            int height = imageMatrix.GetLength(0);
            int width = imageMatrix.GetLength(1);

            
            double[,] energyMatrix = new double[height, width];

            
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    
                    int xLeft = WrapCoord(x - 1, width);
                    int xRight = WrapCoord(x + 1, width);
                    int yUp = WrapCoord(y - 1, height);
                    int yDown = WrapCoord(y + 1, height);

                    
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

                    
                    energyMatrix[y, x] = Math.Sqrt(dx2 + dy2) + GRAD_EPS;
                }
            }

           
            return energyMatrix;
        }


        // 2. Find minimum vertical seam using Dynamic Programming (returns column index per row, length = Height)
        public static int[] FindVerticalSeam_DP(double[,] energyMatrix)
        {
            int H = energyMatrix.GetLength(0);
            int W = energyMatrix.GetLength(1);

            double[,] costGrid = new double[H, W]; // minimum path cost ending at (y, x)
            int[,] parent = new int[H, W];         // column chosen in the row above

            // Base case: first row
            for (int x = 0; x < W; x++)
            {
                costGrid[0, x] = energyMatrix[0, x];
                parent[0, x] = -7;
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
                        if (costGrid[y - 1, nx] < bestVal)
                        {
                            bestVal = costGrid[y - 1, nx];
                            bestX = nx;
                        }
                    }

                    costGrid[y, x] = energyMatrix[y, x] + bestVal;
                    parent[y, x] = bestX;
                }
            }

            // Minimum entry in the last row (first minimum from the left)
            int minX = 0;
            for (int x = 1; x < W; x++)
            {
                if (costGrid[H - 1, x] < costGrid[H - 1, minX])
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
          
            int H = energyMatrix.GetLength(0);
            int W = energyMatrix.GetLength(1);

            double[,] distTo = new double[H, W];
            int[,] prevColMap = new int[H, W];

            // Init row 0: cost = its own energy, no parent (-7)
            for (int x = 0; x < W; x++)
            {
                distTo[0, x] = energyMatrix[0, x];
                prevColMap[0, x] = -7;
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
                                prevColMap[y + 1, nx] = x;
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
                seam[y - 1] = prevColMap[y, seam[y]];

            return seam;
        
        }

        // 4. Find minimum horizontal seam using Dynamic Programming (returns row index per column, length = Width)
        public static int[] FindHorizontalSeam_DP(double[,] energyMatrix)
        {
            int H = energyMatrix.GetLength(0);
            int W = energyMatrix.GetLength(1);

            double[,] costGrid = new double[H, W]; // minimum path cost ending at (y, x)
            int[,] parent = new int[H, W];         // row chosen in the column to the left

            // Base case: first column
            for (int y = 0; y < H; y++)
            {
                costGrid[y, 0] = energyMatrix[y, 0];
                parent[y, 0] = -7;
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
                        if (costGrid[ny, x - 1] < bestVal)
                        {
                            bestVal = costGrid[ny, x - 1];
                            bestY = ny;
                        }
                    }

                    costGrid[y, x] = energyMatrix[y, x] + bestVal;
                    parent[y, x] = bestY;
                }
            }

            // Minimum entry in the last column (first minimum from the top)
            int minY = 0;
            for (int y = 1; y < H; y++)
            {
                if (costGrid[y, W - 1] < costGrid[minY, W - 1])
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
    }
}
