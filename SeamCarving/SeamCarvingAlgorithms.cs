using System;

namespace SeamCarving
{
    // Do not change the class name or any function signature.
    // You can add helper functions inside this class if needed.
    public class SeamCarvingAlgorithms
    {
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

        
            const double GRAD_EPS = 1e-11;

            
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
            // Write your code here
            throw new NotImplementedException();
        }

        // 3. Find minimum vertical seam using DAG Shortest Path (returns column index per row, length = Height)
        public static int[] FindVerticalSeam_DAG(double[,] energyMatrix)
        {
            // Write your code here
            throw new NotImplementedException();
        }

        // 4. Find minimum horizontal seam using Dynamic Programming (returns row index per column, length = Width)
        public static int[] FindHorizontalSeam_DP(double[,] energyMatrix)
        {
            // Write your code here
            throw new NotImplementedException();
        }

        // 5. Remove vertical seam and return new image of size [Height, Width - 1]
        public static RGBPixel[,] RemoveVerticalSeam(RGBPixel[,] imageMatrix, int[] seam)
        {
            // Write your code here
            throw new NotImplementedException();
        }

        // 6. Remove horizontal seam and return new image of size [Height - 1, Width]
        public static RGBPixel[,] RemoveHorizontalSeam(RGBPixel[,] imageMatrix, int[] seam)
        {
            // Write your code here
            throw new NotImplementedException();
        }
    }
}
