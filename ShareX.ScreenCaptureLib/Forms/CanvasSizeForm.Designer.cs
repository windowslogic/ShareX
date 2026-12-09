namespace ShareX.ScreenCaptureLib
{
    partial class CanvasSizeForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CanvasSizeForm));
            nudLeft = new System.Windows.Forms.NumericUpDown();
            lblLeft = new System.Windows.Forms.Label();
            lblRight = new System.Windows.Forms.Label();
            nudRight = new System.Windows.Forms.NumericUpDown();
            lblTop = new System.Windows.Forms.Label();
            nudTop = new System.Windows.Forms.NumericUpDown();
            lblBottom = new System.Windows.Forms.Label();
            nudBottom = new System.Windows.Forms.NumericUpDown();
            btnOK = new System.Windows.Forms.Button();
            btnCancel = new System.Windows.Forms.Button();
            cbtnCanvasColor = new ShareX.HelpersLib.ColorButton();
            ((System.ComponentModel.ISupportInitialize)nudLeft).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudRight).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudTop).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudBottom).BeginInit();
            SuspendLayout();
            // 
            // nudLeft
            // 
            resources.ApplyResources(nudLeft, "nudLeft");
            nudLeft.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            nudLeft.Minimum = new decimal(new int[] { 10000, 0, 0, int.MinValue });
            nudLeft.Name = "nudLeft";
            // 
            // lblLeft
            // 
            resources.ApplyResources(lblLeft, "lblLeft");
            lblLeft.Name = "lblLeft";
            // 
            // lblRight
            // 
            resources.ApplyResources(lblRight, "lblRight");
            lblRight.Name = "lblRight";
            // 
            // nudRight
            // 
            resources.ApplyResources(nudRight, "nudRight");
            nudRight.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            nudRight.Minimum = new decimal(new int[] { 10000, 0, 0, int.MinValue });
            nudRight.Name = "nudRight";
            // 
            // lblTop
            // 
            resources.ApplyResources(lblTop, "lblTop");
            lblTop.Name = "lblTop";
            // 
            // nudTop
            // 
            resources.ApplyResources(nudTop, "nudTop");
            nudTop.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            nudTop.Minimum = new decimal(new int[] { 10000, 0, 0, int.MinValue });
            nudTop.Name = "nudTop";
            // 
            // lblBottom
            // 
            resources.ApplyResources(lblBottom, "lblBottom");
            lblBottom.Name = "lblBottom";
            // 
            // nudBottom
            // 
            resources.ApplyResources(nudBottom, "nudBottom");
            nudBottom.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            nudBottom.Minimum = new decimal(new int[] { 10000, 0, 0, int.MinValue });
            nudBottom.Name = "nudBottom";
            // 
            // btnOK
            // 
            resources.ApplyResources(btnOK, "btnOK");
            btnOK.Name = "btnOK";
            btnOK.UseVisualStyleBackColor = true;
            btnOK.Click += btnOK_Click;
            // 
            // btnCancel
            // 
            resources.ApplyResources(btnCancel, "btnCancel");
            btnCancel.Name = "btnCancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // cbtnCanvasColor
            // 
            cbtnCanvasColor.Color = System.Drawing.Color.Transparent;
            cbtnCanvasColor.ColorPickerOptions = null;
            resources.ApplyResources(cbtnCanvasColor, "cbtnCanvasColor");
            cbtnCanvasColor.Name = "cbtnCanvasColor";
            cbtnCanvasColor.UseVisualStyleBackColor = true;
            // 
            // CanvasSizeForm
            // 
            AcceptButton = btnOK;
            resources.ApplyResources(this, "$this");
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.SystemColors.Window;
            Controls.Add(cbtnCanvasColor);
            Controls.Add(btnCancel);
            Controls.Add(btnOK);
            Controls.Add(lblBottom);
            Controls.Add(nudBottom);
            Controls.Add(lblTop);
            Controls.Add(nudTop);
            Controls.Add(lblRight);
            Controls.Add(nudRight);
            Controls.Add(lblLeft);
            Controls.Add(nudLeft);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "CanvasSizeForm";
            Shown += CanvasSizeForm_Shown;
            ((System.ComponentModel.ISupportInitialize)nudLeft).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudRight).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudTop).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudBottom).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.NumericUpDown nudLeft;
        private System.Windows.Forms.Label lblLeft;
        private System.Windows.Forms.Label lblRight;
        private System.Windows.Forms.NumericUpDown nudRight;
        private System.Windows.Forms.Label lblTop;
        private System.Windows.Forms.NumericUpDown nudTop;
        private System.Windows.Forms.Label lblBottom;
        private System.Windows.Forms.NumericUpDown nudBottom;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
        private HelpersLib.ColorButton cbtnCanvasColor;
    }
}