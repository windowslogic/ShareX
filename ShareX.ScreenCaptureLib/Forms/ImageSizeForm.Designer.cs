namespace ShareX.ScreenCaptureLib
{
    partial class ImageSizeForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ImageSizeForm));
            nudWidth = new System.Windows.Forms.NumericUpDown();
            nudHeight = new System.Windows.Forms.NumericUpDown();
            lblWidth = new System.Windows.Forms.Label();
            lblHeight = new System.Windows.Forms.Label();
            cbAspectRatio = new System.Windows.Forms.CheckBox();
            btnOK = new System.Windows.Forms.Button();
            btnCancel = new System.Windows.Forms.Button();
            lblWidthPixels = new System.Windows.Forms.Label();
            lblHeightPixels = new System.Windows.Forms.Label();
            lblResampling = new System.Windows.Forms.Label();
            cbResampling = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)nudWidth).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudHeight).BeginInit();
            SuspendLayout();
            // 
            // nudWidth
            // 
            resources.ApplyResources(nudWidth, "nudWidth");
            nudWidth.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            nudWidth.Name = "nudWidth";
            // 
            // nudHeight
            // 
            resources.ApplyResources(nudHeight, "nudHeight");
            nudHeight.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            nudHeight.Name = "nudHeight";
            // 
            // lblWidth
            // 
            resources.ApplyResources(lblWidth, "lblWidth");
            lblWidth.Name = "lblWidth";
            // 
            // lblHeight
            // 
            resources.ApplyResources(lblHeight, "lblHeight");
            lblHeight.Name = "lblHeight";
            // 
            // cbAspectRatio
            // 
            resources.ApplyResources(cbAspectRatio, "cbAspectRatio");
            cbAspectRatio.Checked = true;
            cbAspectRatio.CheckState = System.Windows.Forms.CheckState.Checked;
            cbAspectRatio.Name = "cbAspectRatio";
            cbAspectRatio.UseVisualStyleBackColor = true;
            cbAspectRatio.CheckedChanged += cbAspectRatio_CheckedChanged;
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
            // lblWidthPixels
            // 
            resources.ApplyResources(lblWidthPixels, "lblWidthPixels");
            lblWidthPixels.Name = "lblWidthPixels";
            // 
            // lblHeightPixels
            // 
            resources.ApplyResources(lblHeightPixels, "lblHeightPixels");
            lblHeightPixels.Name = "lblHeightPixels";
            // 
            // lblResampling
            // 
            resources.ApplyResources(lblResampling, "lblResampling");
            lblResampling.Name = "lblResampling";
            // 
            // cbResampling
            // 
            cbResampling.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cbResampling.FormattingEnabled = true;
            resources.ApplyResources(cbResampling, "cbResampling");
            cbResampling.Name = "cbResampling";
            cbResampling.SelectedIndexChanged += cbResampling_SelectedIndexChanged;
            // 
            // ImageSizeForm
            // 
            AcceptButton = btnOK;
            resources.ApplyResources(this, "$this");
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.SystemColors.Window;
            Controls.Add(cbResampling);
            Controls.Add(lblResampling);
            Controls.Add(lblHeightPixels);
            Controls.Add(lblWidthPixels);
            Controls.Add(btnCancel);
            Controls.Add(btnOK);
            Controls.Add(cbAspectRatio);
            Controls.Add(lblHeight);
            Controls.Add(lblWidth);
            Controls.Add(nudHeight);
            Controls.Add(nudWidth);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ImageSizeForm";
            Shown += ResizeSizeForm_Shown;
            ((System.ComponentModel.ISupportInitialize)nudWidth).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudHeight).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.NumericUpDown nudWidth;
        private System.Windows.Forms.NumericUpDown nudHeight;
        private System.Windows.Forms.Label lblWidth;
        private System.Windows.Forms.Label lblHeight;
        private System.Windows.Forms.CheckBox cbAspectRatio;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblWidthPixels;
        private System.Windows.Forms.Label lblHeightPixels;
        private System.Windows.Forms.Label lblResampling;
        private System.Windows.Forms.ComboBox cbResampling;
    }
}