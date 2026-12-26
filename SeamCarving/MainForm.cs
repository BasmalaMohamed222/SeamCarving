using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using ZGraphTools;

namespace SeamCarving
{
    public partial class MainForm : Form
    {
        private RGBPixel[,] originalImage;
        private RGBPixel[,] currentImage;
        private int[,] originalMask;
        private int[,] currentMask;
        private bool isDrawingMask = false;

        public MainForm()
        {
            InitializeComponent();
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.bmp;*.jpg;*.png";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                originalImage = ImageOperations.OpenImage(ofd.FileName);
                currentImage = (RGBPixel[,])originalImage.Clone();
                int h = ImageOperations.GetHeight(originalImage);
                int w = ImageOperations.GetWidth(originalImage);
                originalMask = new int[h, w];
                currentMask = new int[h, w];
                ImageOperations.DisplayImage(originalImage, picOriginal);
                ImageOperations.DisplayImage(currentImage, picProcessed);

                numTargetWidth.Maximum = w;
                numTargetHeight.Maximum = h;
                numTargetWidth.Value = w;
                numTargetHeight.Value = h;

                lblStatus.Text = string.Format("Loaded {0}x{1}", w, h);
            }
        }

        private void btnCarveDP_Click(object sender, EventArgs e)
        {
            if (currentImage == null)
            {
                MessageBox.Show("Please load an image first.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int targetW = (int)numTargetWidth.Value;
            int targetH = (int)numTargetHeight.Value;

            try
            {
                Stopwatch sw = Stopwatch.StartNew();
                int currentW = ImageOperations.GetWidth(currentImage);
                int currentH = ImageOperations.GetHeight(currentImage);

                int seamsToRemoveW = Math.Max(0, currentW - targetW);
                int seamsToRemoveH = Math.Max(0, currentH - targetH);
                bool useForward = chkForwardEnergy.Checked;

                for (int i = 0; i < seamsToRemoveW; i++)
                {
                    int[] seam;
                    if (useForward)
                    {
                        seam = SeamCarvingAlgorithms.FindVerticalSeam_ForwardDP(currentImage, currentMask);
                    }
                    else
                    {
                        double[,] energy = SeamCarvingAlgorithms.CalculateEnergy(currentImage);
                        SeamCarvingAlgorithms.ApplyMaskToEnergy(energy, currentMask);
                        seam = SeamCarvingAlgorithms.FindVerticalSeam_DP(energy);
                    }
                    currentImage = SeamCarvingAlgorithms.RemoveVerticalSeam(currentImage, seam);
                    currentMask = SeamCarvingAlgorithms.RemoveVerticalSeamFromMask(currentMask, seam);
                }

                for (int i = 0; i < seamsToRemoveH; i++)
                {
                    int[] seam;
                    if (useForward)
                    {
                        seam = SeamCarvingAlgorithms.FindHorizontalSeam_ForwardDP(currentImage, currentMask);
                    }
                    else
                    {
                        double[,] energy = SeamCarvingAlgorithms.CalculateEnergy(currentImage);
                        SeamCarvingAlgorithms.ApplyMaskToEnergy(energy, currentMask);
                        seam = SeamCarvingAlgorithms.FindHorizontalSeam_DP(energy);
                    }
                    currentImage = SeamCarvingAlgorithms.RemoveHorizontalSeam(currentImage, seam);
                    currentMask = SeamCarvingAlgorithms.RemoveHorizontalSeamFromMask(currentMask, seam);
                }
                sw.Stop();

                ImageOperations.DisplayImage(currentImage, picProcessed);
                string modeLabel = useForward ? "DP + Forward Energy" : "DP";
                lblStatus.Text = string.Format("Resized ({0}) to {1}x{2} in {3:F2} ms", modeLabel, targetW, targetH, sw.Elapsed.TotalMilliseconds);
            }
            catch (NotImplementedException ex)
            {
                MessageBox.Show(ex.Message, "Not Implemented Yet", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Execution Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool IsImageResized()
        {
            if (originalImage == null || currentImage == null)
                return false;
            return ImageOperations.GetWidth(currentImage) != ImageOperations.GetWidth(originalImage)
                || ImageOperations.GetHeight(currentImage) != ImageOperations.GetHeight(originalImage);
        }

        private void btnCarveDAG_Click(object sender, EventArgs e)
        {
            if (currentImage == null)
            {
                MessageBox.Show("Please load an image first.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int targetW = (int)numTargetWidth.Value;
            int targetH = (int)numTargetHeight.Value;

            try
            {
                Stopwatch sw = Stopwatch.StartNew();
                int currentW = ImageOperations.GetWidth(currentImage);
                int currentH = ImageOperations.GetHeight(currentImage);

                int seamsToRemoveW = Math.Max(0, currentW - targetW);
                int seamsToRemoveH = Math.Max(0, currentH - targetH);

                for (int i = 0; i < seamsToRemoveW; i++)
                {
                    double[,] energy = SeamCarvingAlgorithms.CalculateEnergy(currentImage);
                    SeamCarvingAlgorithms.ApplyMaskToEnergy(energy, currentMask);
                    int[] seam = SeamCarvingAlgorithms.FindVerticalSeam_DAG(energy);
                    currentImage = SeamCarvingAlgorithms.RemoveVerticalSeam(currentImage, seam);
                    currentMask = SeamCarvingAlgorithms.RemoveVerticalSeamFromMask(currentMask, seam);
                }

                for (int i = 0; i < seamsToRemoveH; i++)
                {
                    double[,] energy = SeamCarvingAlgorithms.CalculateEnergy(currentImage);
                    SeamCarvingAlgorithms.ApplyMaskToEnergy(energy, currentMask);
                    int[] seam = SeamCarvingAlgorithms.FindHorizontalSeam_DP(energy);
                    currentImage = SeamCarvingAlgorithms.RemoveHorizontalSeam(currentImage, seam);
                    currentMask = SeamCarvingAlgorithms.RemoveHorizontalSeamFromMask(currentMask, seam);
                }
                sw.Stop();

                int finalW = ImageOperations.GetWidth(currentImage);
                int finalH = ImageOperations.GetHeight(currentImage);
                ImageOperations.DisplayImage(currentImage, picProcessed);
                lblStatus.Text = string.Format("Resized (DAG) to {0}x{1} in {2:F2} ms", finalW, finalH, sw.Elapsed.TotalMilliseconds);
            }
            catch (NotImplementedException ex)
            {
                MessageBox.Show(ex.Message, "Not Implemented Yet", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Execution Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHighlightSeam_Click(object sender, EventArgs e)
        {
            if (currentImage == null)
            {
                MessageBox.Show("Please load an image first.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            try
            {
                int[] seam;
                if (chkForwardEnergy.Checked)
                {
                    seam = SeamCarvingAlgorithms.FindVerticalSeam_ForwardDP(currentImage, currentMask);
                }
                else
                {
                    double[,] energy = SeamCarvingAlgorithms.CalculateEnergy(currentImage);
                    SeamCarvingAlgorithms.ApplyMaskToEnergy(energy, currentMask);
                    seam = SeamCarvingAlgorithms.FindVerticalSeam_DP(energy);
                }
                RGBPixel[,] highlighted = ImageOperations.HighlightSeam(currentImage, seam, true, Color.Red);
                ImageOperations.DisplayImage(highlighted, picProcessed);
                lblStatus.Text = chkForwardEnergy.Checked
                    ? "Minimum Forward Energy Vertical Seam Highlighted in Red."
                    : "Minimum Energy Vertical Seam Highlighted in Red.";
            }
            catch (NotImplementedException ex)
            {
                MessageBox.Show(ex.Message, "Not Implemented Yet", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Execution Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            if (originalImage == null) return;
            currentImage = (RGBPixel[,])originalImage.Clone();
            if (originalMask != null)
                currentMask = (int[,])originalMask.Clone();
            ImageOperations.DisplayImage(currentImage, picProcessed);
            numTargetWidth.Value = ImageOperations.GetWidth(originalImage);
            numTargetHeight.Value = ImageOperations.GetHeight(originalImage);
            lblStatus.Text = "Image reset to original.";
        }

        private void btnCarveOptimal_Click(object sender, EventArgs e)
        {
            if (currentImage == null)
            {
                MessageBox.Show("Please load an image first.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int targetW = (int)numTargetWidth.Value;
            int targetH = (int)numTargetHeight.Value;

            try
            {
                Stopwatch sw = Stopwatch.StartNew();
                string orderSeq;
                double optCost, vfCost;
                currentImage = SeamCarvingAlgorithms.ResizeOptimalOrder(
                    currentImage,
                    targetW,
                    targetH,
                    chkForwardEnergy.Checked,
                    ref currentMask,
                    out orderSeq,
                    out optCost,
                    out vfCost);
                sw.Stop();

                ImageOperations.DisplayImage(currentImage, picProcessed);
                string preview = orderSeq.Length > 24 ? orderSeq.Substring(0, 24) + "..." : orderSeq;
                lblStatus.Text = string.Format(
                    "Optimal Order ({0}x{1}) in {2:F2} ms | OptCost={3:F1} vs V-First={4:F1} | Order: {5}",
                    targetW, targetH, sw.Elapsed.TotalMilliseconds, optCost, vfCost, preview);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Execution Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClearMask_Click(object sender, EventArgs e)
        {
            if (originalImage == null) return;
            if (IsImageResized())
            {
                lblStatus.Text = "Press Reset";
                MessageBox.Show("Press Reset", "Mask Locked", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            int h = ImageOperations.GetHeight(originalImage);
            int w = ImageOperations.GetWidth(originalImage);
            originalMask = new int[h, w];
            if (currentImage != null)
            {
                currentMask = new int[ImageOperations.GetHeight(currentImage), ImageOperations.GetWidth(currentImage)];
            }
            ImageOperations.DisplayImage(originalImage, picOriginal);
            lblStatus.Text = "Object mask cleared.";
        }

        private void picOriginal_MouseDown(object sender, MouseEventArgs e)
        {
            if (originalImage == null || rbMaskNone.Checked) return;
            if (IsImageResized())
            {
                isDrawingMask = false;
                lblStatus.Text = "Press Reset";
                MessageBox.Show("Press Reset", "Mask Locked", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (e.Button == MouseButtons.Left)
            {
                isDrawingMask = true;
                PaintMaskFromMouse(e.X, e.Y);
            }
        }

        private void picOriginal_MouseMove(object sender, MouseEventArgs e)
        {
            if (!isDrawingMask || originalImage == null || rbMaskNone.Checked || IsImageResized()) return;
            PaintMaskFromMouse(e.X, e.Y);
        }

        private void picOriginal_MouseUp(object sender, MouseEventArgs e)
        {
            isDrawingMask = false;
        }

        private Point PictureBoxToImageCoords(PictureBox pic, int mouseX, int mouseY, int imgW, int imgH)
        {
            int boxW = pic.ClientSize.Width;
            int boxH = pic.ClientSize.Height;
            if (boxW <= 0 || boxH <= 0 || imgW <= 0 || imgH <= 0)
                return new Point(-1, -1);

            float imgAspect = (float)imgW / imgH;
            float boxAspect = (float)boxW / boxH;

            float scale, offsetX = 0, offsetY = 0;
            if (imgAspect > boxAspect)
            {
                scale = (float)boxW / imgW;
                offsetY = (boxH - imgH * scale) / 2.0f;
            }
            else
            {
                scale = (float)boxH / imgH;
                offsetX = (boxW - imgW * scale) / 2.0f;
            }

            int ix = (int)((mouseX - offsetX) / scale);
            int iy = (int)((mouseY - offsetY) / scale);
            return new Point(ix, iy);
        }

        private void PaintMaskFromMouse(int mouseX, int mouseY)
        {
            int h = ImageOperations.GetHeight(originalImage);
            int w = ImageOperations.GetWidth(originalImage);
            Point pt = PictureBoxToImageCoords(picOriginal, mouseX, mouseY, w, h);
            if (pt.X < 0 || pt.X >= w || pt.Y < 0 || pt.Y >= h) return;

            int maskVal = rbMaskProtect.Checked ? 1 : (rbMaskRemove.Checked ? -1 : 0);
            if (maskVal == 0) return;

            int radius = Math.Max(1, (int)numBrushSize.Value / 2);
            int r2 = radius * radius;
            int minY = Math.Max(0, pt.Y - radius);
            int maxY = Math.Min(h - 1, pt.Y + radius);
            int minX = Math.Max(0, pt.X - radius);
            int maxX = Math.Min(w - 1, pt.X + radius);

            for (int y = minY; y <= maxY; y++)
            {
                for (int x = minX; x <= maxX; x++)
                {
                    int dx = x - pt.X;
                    int dy = y - pt.Y;
                    if (dx * dx + dy * dy <= r2)
                    {
                        originalMask[y, x] = maskVal;
                    }
                }
            }

            if (currentImage != null &&
                ImageOperations.GetHeight(currentImage) == h &&
                ImageOperations.GetWidth(currentImage) == w)
            {
                currentMask = (int[,])originalMask.Clone();
            }

            DisplayOriginalWithMask();
        }

        private void DisplayOriginalWithMask()
        {
            if (originalImage == null) return;
            int h = ImageOperations.GetHeight(originalImage);
            int w = ImageOperations.GetWidth(originalImage);
            RGBPixel[,] preview = (RGBPixel[,])originalImage.Clone();

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    if (originalMask[y, x] > 0)
                    {
                        // Semi-transparent green tint for Protect
                        preview[y, x].red = (byte)(preview[y, x].red * 0.55);
                        preview[y, x].green = (byte)Math.Min(255, preview[y, x].green * 0.55 + 115);
                        preview[y, x].blue = (byte)(preview[y, x].blue * 0.55);
                    }
                    else if (originalMask[y, x] < 0)
                    {
                        // Semi-transparent red tint for Remove
                        preview[y, x].red = (byte)Math.Min(255, preview[y, x].red * 0.55 + 115);
                        preview[y, x].green = (byte)(preview[y, x].green * 0.55);
                        preview[y, x].blue = (byte)(preview[y, x].blue * 0.55);
                    }
                }
            }

            ImageOperations.DisplayImage(preview, picOriginal);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (currentImage == null)
            {
                MessageBox.Show("No processed image to save.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "BMP Image|*.bmp";
            sfd.FileName = string.Format("Output_{0}x{1}.bmp", ImageOperations.GetWidth(currentImage), ImageOperations.GetHeight(currentImage));
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                ImageOperations.SaveImage(currentImage, sfd.FileName);
                lblStatus.Text = "Saved output image to: " + sfd.FileName;
            }
        }


        private double TimeVerticalCarving(RGBPixel[,] source, int k, bool useDag)
        {
            RGBPixel[,] img = (RGBPixel[,])source.Clone();
            Stopwatch sw = Stopwatch.StartNew();
            for (int i = 0; i < k; i++)
            {
                double[,] energy = SeamCarvingAlgorithms.CalculateEnergy(img);
                int[] seam;
                if (useDag)
                    seam = SeamCarvingAlgorithms.FindVerticalSeam_DAG(energy);
                else
                    seam = SeamCarvingAlgorithms.FindVerticalSeam_DP(energy);
                img = SeamCarvingAlgorithms.RemoveVerticalSeam(img, seam);
            }
            sw.Stop();
            return sw.Elapsed.TotalMilliseconds;
        }




        private void btnZGraph_Click(object sender, EventArgs e)
        {
            if (originalImage == null)
            {
                MessageBox.Show("Please load an image first.", "Notice",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            try
            {
                const int runs = 5;
                int[] ks = { 5, 10, 15, 20, 25, 30 };
                int width = ImageOperations.GetWidth(originalImage);

                TimeVerticalCarving(originalImage, 1, false);   // warm-up (JIT)
                TimeVerticalCarving(originalImage, 1, true);

                double[] x_seams = new double[ks.Length];
                double[] y_dp = new double[ks.Length];
                double[] y_dag = new double[ks.Length];
                string table = "K\tDP Avg (ms)\tDAG Avg (ms)\n";

                for (int i = 0; i < ks.Length; i++)
                {
                    int k = Math.Min(ks[i], width - 1);   // never remove all columns
                    x_seams[i] = k;

                    double dpSum = 0.0;
                    double dagSum = 0.0;
                    for (int r = 0; r < runs; r++)
                    {
                        dpSum += TimeVerticalCarving(originalImage, k, false);
                        dagSum += TimeVerticalCarving(originalImage, k, true);
                    }

                    y_dp[i] = dpSum / runs;
                    y_dag[i] = dagSum / runs;
                    table += k + "\t" + y_dp[i].ToString("F2") + "\t" + y_dag[i].ToString("F2") + "\n";
                }

                ZGraphForm zf = new ZGraphForm("Seam Carving Execution Time (5-Run Average): DP vs DAG",
                                               "Number of removed seams (K)", "Average Execution Time (ms)");
                zf.add_curve("Dynamic Programming O(W*H)", x_seams, y_dp, Color.Blue);
                zf.add_curve("DAG Shortest Path O(V+E)", x_seams, y_dag, Color.Red);
                zf.Show();

                MessageBox.Show(table, "5-Run Average Timing Table (ms)");
            }
            catch (NotImplementedException ex)
            {
                MessageBox.Show(ex.Message, "Not Implemented Yet",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
