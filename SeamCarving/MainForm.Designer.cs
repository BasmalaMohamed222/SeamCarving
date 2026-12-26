namespace SeamCarving
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.picOriginal = new System.Windows.Forms.PictureBox();
            this.picProcessed = new System.Windows.Forms.PictureBox();
            this.btnOpen = new System.Windows.Forms.Button();
            this.btnCarveDP = new System.Windows.Forms.Button();
            this.btnCarveDAG = new System.Windows.Forms.Button();
            this.btnHighlightSeam = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnZGraph = new System.Windows.Forms.Button();
            this.numTargetWidth = new System.Windows.Forms.NumericUpDown();
            this.numTargetHeight = new System.Windows.Forms.NumericUpDown();
            this.lblWidth = new System.Windows.Forms.Label();
            this.lblHeight = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.chkForwardEnergy = new System.Windows.Forms.CheckBox();
            this.btnCarveOptimal = new System.Windows.Forms.Button();
            this.grpMask = new System.Windows.Forms.GroupBox();
            this.rbMaskNone = new System.Windows.Forms.RadioButton();
            this.rbMaskProtect = new System.Windows.Forms.RadioButton();
            this.rbMaskRemove = new System.Windows.Forms.RadioButton();
            this.lblBrush = new System.Windows.Forms.Label();
            this.numBrushSize = new System.Windows.Forms.NumericUpDown();
            this.btnClearMask = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.picOriginal)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picProcessed)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTargetWidth)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTargetHeight)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numBrushSize)).BeginInit();
            this.grpMask.SuspendLayout();
            this.SuspendLayout();
            // 
            // picOriginal
            // 
            this.picOriginal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picOriginal.Location = new System.Drawing.Point(12, 12);
            this.picOriginal.Name = "picOriginal";
            this.picOriginal.Size = new System.Drawing.Size(420, 360);
            this.picOriginal.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picOriginal.TabIndex = 0;
            this.picOriginal.TabStop = false;
            this.picOriginal.MouseDown += new System.Windows.Forms.MouseEventHandler(this.picOriginal_MouseDown);
            this.picOriginal.MouseMove += new System.Windows.Forms.MouseEventHandler(this.picOriginal_MouseMove);
            this.picOriginal.MouseUp += new System.Windows.Forms.MouseEventHandler(this.picOriginal_MouseUp);
            // 
            // picProcessed
            // 
            this.picProcessed.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picProcessed.Location = new System.Drawing.Point(448, 12);
            this.picProcessed.Name = "picProcessed";
            this.picProcessed.Size = new System.Drawing.Size(420, 360);
            this.picProcessed.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picProcessed.TabIndex = 1;
            this.picProcessed.TabStop = false;
            // 
            // btnOpen
            // 
            this.btnOpen.Location = new System.Drawing.Point(12, 385);
            this.btnOpen.Name = "btnOpen";
            this.btnOpen.Size = new System.Drawing.Size(110, 32);
            this.btnOpen.TabIndex = 2;
            this.btnOpen.Text = "Load Image";
            this.btnOpen.UseVisualStyleBackColor = true;
            this.btnOpen.Click += new System.EventHandler(this.btnOpen_Click);
            // 
            // btnCarveDP
            // 
            this.btnCarveDP.BackColor = System.Drawing.Color.LightSkyBlue;
            this.btnCarveDP.Location = new System.Drawing.Point(130, 385);
            this.btnCarveDP.Name = "btnCarveDP";
            this.btnCarveDP.Size = new System.Drawing.Size(120, 32);
            this.btnCarveDP.TabIndex = 3;
            this.btnCarveDP.Text = "Carve (DP)";
            this.btnCarveDP.UseVisualStyleBackColor = false;
            this.btnCarveDP.Click += new System.EventHandler(this.btnCarveDP_Click);
            // 
            // btnCarveDAG
            // 
            this.btnCarveDAG.BackColor = System.Drawing.Color.LightSalmon;
            this.btnCarveDAG.Location = new System.Drawing.Point(258, 385);
            this.btnCarveDAG.Name = "btnCarveDAG";
            this.btnCarveDAG.Size = new System.Drawing.Size(120, 32);
            this.btnCarveDAG.TabIndex = 4;
            this.btnCarveDAG.Text = "Carve (DAG)";
            this.btnCarveDAG.UseVisualStyleBackColor = false;
            this.btnCarveDAG.Click += new System.EventHandler(this.btnCarveDAG_Click);
            // 
            // btnHighlightSeam
            // 
            this.btnHighlightSeam.Location = new System.Drawing.Point(386, 385);
            this.btnHighlightSeam.Name = "btnHighlightSeam";
            this.btnHighlightSeam.Size = new System.Drawing.Size(115, 32);
            this.btnHighlightSeam.TabIndex = 5;
            this.btnHighlightSeam.Text = "Show 1 Seam";
            this.btnHighlightSeam.UseVisualStyleBackColor = true;
            this.btnHighlightSeam.Click += new System.EventHandler(this.btnHighlightSeam_Click);
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(509, 385);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(85, 32);
            this.btnReset.TabIndex = 6;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(602, 385);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(115, 32);
            this.btnSave.TabIndex = 7;
            this.btnSave.Text = "Save Output";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnZGraph
            // 
            this.btnZGraph.BackColor = System.Drawing.Color.PaleGreen;
            this.btnZGraph.Location = new System.Drawing.Point(725, 385);
            this.btnZGraph.Name = "btnZGraph";
            this.btnZGraph.Size = new System.Drawing.Size(145, 32);
            this.btnZGraph.TabIndex = 8;
            this.btnZGraph.Text = "Timing Graph";
            this.btnZGraph.UseVisualStyleBackColor = false;
            this.btnZGraph.Click += new System.EventHandler(this.btnZGraph_Click);
            // 
            // numTargetWidth
            // 
            this.numTargetWidth.Location = new System.Drawing.Point(220, 430);
            this.numTargetWidth.Maximum = new decimal(new int[] { 4000, 0, 0, 0 });
            this.numTargetWidth.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numTargetWidth.Name = "numTargetWidth";
            this.numTargetWidth.Size = new System.Drawing.Size(75, 20);
            this.numTargetWidth.TabIndex = 9;
            this.numTargetWidth.Value = new decimal(new int[] { 100, 0, 0, 0 });
            // 
            // numTargetHeight
            // 
            this.numTargetHeight.Location = new System.Drawing.Point(400, 430);
            this.numTargetHeight.Maximum = new decimal(new int[] { 4000, 0, 0, 0 });
            this.numTargetHeight.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numTargetHeight.Name = "numTargetHeight";
            this.numTargetHeight.Size = new System.Drawing.Size(75, 20);
            this.numTargetHeight.TabIndex = 10;
            this.numTargetHeight.Value = new decimal(new int[] { 100, 0, 0, 0 });
            // 
            // lblWidth
            // 
            this.lblWidth.AutoSize = true;
            this.lblWidth.Location = new System.Drawing.Point(145, 432);
            this.lblWidth.Name = "lblWidth";
            this.lblWidth.Size = new System.Drawing.Size(72, 13);
            this.lblWidth.TabIndex = 11;
            this.lblWidth.Text = "Target Width:";
            // 
            // lblHeight
            // 
            this.lblHeight.AutoSize = true;
            this.lblHeight.Location = new System.Drawing.Point(320, 432);
            this.lblHeight.Name = "lblHeight";
            this.lblHeight.Size = new System.Drawing.Size(75, 13);
            this.lblHeight.TabIndex = 12;
            this.lblHeight.Text = "Target Height:";
            // 
            // chkForwardEnergy
            // 
            this.chkForwardEnergy.AutoSize = true;
            this.chkForwardEnergy.Location = new System.Drawing.Point(500, 431);
            this.chkForwardEnergy.Name = "chkForwardEnergy";
            this.chkForwardEnergy.Size = new System.Drawing.Size(110, 17);
            this.chkForwardEnergy.TabIndex = 14;
            this.chkForwardEnergy.Text = "Forward Energy";
            this.chkForwardEnergy.UseVisualStyleBackColor = true;
            // 
            // btnCarveOptimal
            // 
            this.btnCarveOptimal.BackColor = System.Drawing.Color.Khaki;
            this.btnCarveOptimal.Location = new System.Drawing.Point(625, 425);
            this.btnCarveOptimal.Name = "btnCarveOptimal";
            this.btnCarveOptimal.Size = new System.Drawing.Size(130, 28);
            this.btnCarveOptimal.TabIndex = 15;
            this.btnCarveOptimal.Text = "Carve (Optimal Order)";
            this.btnCarveOptimal.UseVisualStyleBackColor = false;
            this.btnCarveOptimal.Click += new System.EventHandler(this.btnCarveOptimal_Click);
            // 
            // grpMask
            // 
            this.grpMask.Controls.Add(this.btnClearMask);
            this.grpMask.Controls.Add(this.numBrushSize);
            this.grpMask.Controls.Add(this.lblBrush);
            this.grpMask.Controls.Add(this.rbMaskRemove);
            this.grpMask.Controls.Add(this.rbMaskProtect);
            this.grpMask.Controls.Add(this.rbMaskNone);
            this.grpMask.Location = new System.Drawing.Point(12, 462);
            this.grpMask.Name = "grpMask";
            this.grpMask.Size = new System.Drawing.Size(856, 52);
            this.grpMask.TabIndex = 16;
            this.grpMask.TabStop = false;
            this.grpMask.Text = "Object Mask (Drag mouse on Original Image to paint)";
            // 
            // rbMaskNone
            // 
            this.rbMaskNone.AutoSize = true;
            this.rbMaskNone.Checked = true;
            this.rbMaskNone.Location = new System.Drawing.Point(15, 22);
            this.rbMaskNone.Name = "rbMaskNone";
            this.rbMaskNone.Size = new System.Drawing.Size(85, 17);
            this.rbMaskNone.TabIndex = 0;
            this.rbMaskNone.TabStop = true;
            this.rbMaskNone.Text = "None (View)";
            this.rbMaskNone.UseVisualStyleBackColor = true;
            // 
            // rbMaskProtect
            // 
            this.rbMaskProtect.AutoSize = true;
            this.rbMaskProtect.ForeColor = System.Drawing.Color.DarkGreen;
            this.rbMaskProtect.Location = new System.Drawing.Point(120, 22);
            this.rbMaskProtect.Name = "rbMaskProtect";
            this.rbMaskProtect.Size = new System.Drawing.Size(130, 17);
            this.rbMaskProtect.TabIndex = 1;
            this.rbMaskProtect.Text = "Protect Object (Green)";
            this.rbMaskProtect.UseVisualStyleBackColor = true;
            // 
            // rbMaskRemove
            // 
            this.rbMaskRemove.AutoSize = true;
            this.rbMaskRemove.ForeColor = System.Drawing.Color.DarkRed;
            this.rbMaskRemove.Location = new System.Drawing.Point(270, 22);
            this.rbMaskRemove.Name = "rbMaskRemove";
            this.rbMaskRemove.Size = new System.Drawing.Size(130, 17);
            this.rbMaskRemove.TabIndex = 2;
            this.rbMaskRemove.Text = "Remove Object (Red)";
            this.rbMaskRemove.UseVisualStyleBackColor = true;
            // 
            // lblBrush
            // 
            this.lblBrush.AutoSize = true;
            this.lblBrush.Location = new System.Drawing.Point(430, 24);
            this.lblBrush.Name = "lblBrush";
            this.lblBrush.Size = new System.Drawing.Size(60, 13);
            this.lblBrush.TabIndex = 3;
            this.lblBrush.Text = "Brush Size:";
            // 
            // numBrushSize
            // 
            this.numBrushSize.Location = new System.Drawing.Point(495, 21);
            this.numBrushSize.Maximum = new decimal(new int[] { 60, 0, 0, 0 });
            this.numBrushSize.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numBrushSize.Name = "numBrushSize";
            this.numBrushSize.Size = new System.Drawing.Size(55, 20);
            this.numBrushSize.TabIndex = 4;
            this.numBrushSize.Value = new decimal(new int[] { 12, 0, 0, 0 });
            // 
            // btnClearMask
            // 
            this.btnClearMask.Location = new System.Drawing.Point(575, 18);
            this.btnClearMask.Name = "btnClearMask";
            this.btnClearMask.Size = new System.Drawing.Size(100, 26);
            this.btnClearMask.TabIndex = 5;
            this.btnClearMask.Text = "Clear Mask";
            this.btnClearMask.UseVisualStyleBackColor = true;
            this.btnClearMask.Click += new System.EventHandler(this.btnClearMask_Click);
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.Location = new System.Drawing.Point(12, 524);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(325, 15);
            this.lblStatus.TabIndex = 13;
            this.lblStatus.Text = "Ready. Load an image and implement SeamCarvingAlgorithms.";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(884, 555);
            this.Controls.Add(this.grpMask);
            this.Controls.Add(this.btnCarveOptimal);
            this.Controls.Add(this.chkForwardEnergy);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lblHeight);
            this.Controls.Add(this.lblWidth);
            this.Controls.Add(this.numTargetHeight);
            this.Controls.Add(this.numTargetWidth);
            this.Controls.Add(this.btnZGraph);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnHighlightSeam);
            this.Controls.Add(this.btnCarveDAG);
            this.Controls.Add(this.btnCarveDP);
            this.Controls.Add(this.btnOpen);
            this.Controls.Add(this.picProcessed);
            this.Controls.Add(this.picOriginal);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FCIS Algorithms Project - Content-Aware Image Resizing (Student Template)";
            ((System.ComponentModel.ISupportInitialize)(this.picOriginal)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picProcessed)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTargetWidth)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTargetHeight)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numBrushSize)).EndInit();
            this.grpMask.ResumeLayout(false);
            this.grpMask.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.PictureBox picOriginal;
        private System.Windows.Forms.PictureBox picProcessed;
        private System.Windows.Forms.Button btnOpen;
        private System.Windows.Forms.Button btnCarveDP;
        private System.Windows.Forms.Button btnCarveDAG;
        private System.Windows.Forms.Button btnHighlightSeam;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnZGraph;
        private System.Windows.Forms.NumericUpDown numTargetWidth;
        private System.Windows.Forms.NumericUpDown numTargetHeight;
        private System.Windows.Forms.Label lblWidth;
        private System.Windows.Forms.Label lblHeight;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.CheckBox chkForwardEnergy;
        private System.Windows.Forms.Button btnCarveOptimal;
        private System.Windows.Forms.GroupBox grpMask;
        private System.Windows.Forms.RadioButton rbMaskNone;
        private System.Windows.Forms.RadioButton rbMaskProtect;
        private System.Windows.Forms.RadioButton rbMaskRemove;
        private System.Windows.Forms.Label lblBrush;
        private System.Windows.Forms.NumericUpDown numBrushSize;
        private System.Windows.Forms.Button btnClearMask;
    }
}
