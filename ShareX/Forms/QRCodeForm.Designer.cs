namespace ShareX
{
    partial class QRCodeForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(QRCodeForm));
            txtText = new System.Windows.Forms.TextBox();
            lblQRCodeSizeHint = new System.Windows.Forms.Label();
            lblQRCodeSize = new System.Windows.Forms.Label();
            nudQRCodeSize = new System.Windows.Forms.NumericUpDown();
            pbQRCode = new ShareX.HelpersLib.MyPictureBox();
            lblQRCode = new System.Windows.Forms.Label();
            lblText = new System.Windows.Forms.Label();
            btnCopyImage = new System.Windows.Forms.Button();
            btnSaveImage = new System.Windows.Forms.Button();
            btnUploadImage = new System.Windows.Forms.Button();
            btnScanScreen = new System.Windows.Forms.Button();
            btnScanRegion = new System.Windows.Forms.Button();
            btnScanImageFile = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)nudQRCodeSize).BeginInit();
            SuspendLayout();
            // 
            // txtText
            // 
            resources.ApplyResources(txtText, "txtText");
            txtText.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtText.Name = "txtText";
            txtText.TextChanged += txtText_TextChanged;
            // 
            // lblQRCodeSizeHint
            // 
            resources.ApplyResources(lblQRCodeSizeHint, "lblQRCodeSizeHint");
            lblQRCodeSizeHint.Name = "lblQRCodeSizeHint";
            // 
            // lblQRCodeSize
            // 
            resources.ApplyResources(lblQRCodeSize, "lblQRCodeSize");
            lblQRCodeSize.Name = "lblQRCodeSize";
            // 
            // nudQRCodeSize
            // 
            nudQRCodeSize.Increment = new decimal(new int[] { 64, 0, 0, 0 });
            resources.ApplyResources(nudQRCodeSize, "nudQRCodeSize");
            nudQRCodeSize.Maximum = new decimal(new int[] { 2048, 0, 0, 0 });
            nudQRCodeSize.Name = "nudQRCodeSize";
            nudQRCodeSize.ValueChanged += nudQRCodeSize_ValueChanged;
            // 
            // pbQRCode
            // 
            resources.ApplyResources(pbQRCode, "pbQRCode");
            pbQRCode.BackColor = System.Drawing.SystemColors.Window;
            pbQRCode.FullscreenOnClick = true;
            pbQRCode.Name = "pbQRCode";
            pbQRCode.PictureBoxBackColor = System.Drawing.SystemColors.Window;
            // 
            // lblQRCode
            // 
            resources.ApplyResources(lblQRCode, "lblQRCode");
            lblQRCode.Name = "lblQRCode";
            // 
            // lblText
            // 
            resources.ApplyResources(lblText, "lblText");
            lblText.Name = "lblText";
            // 
            // btnCopyImage
            // 
            resources.ApplyResources(btnCopyImage, "btnCopyImage");
            btnCopyImage.Name = "btnCopyImage";
            btnCopyImage.UseVisualStyleBackColor = true;
            btnCopyImage.Click += btnCopyImage_Click;
            // 
            // btnSaveImage
            // 
            resources.ApplyResources(btnSaveImage, "btnSaveImage");
            btnSaveImage.Name = "btnSaveImage";
            btnSaveImage.UseVisualStyleBackColor = true;
            btnSaveImage.Click += btnSaveImage_Click;
            // 
            // btnUploadImage
            // 
            resources.ApplyResources(btnUploadImage, "btnUploadImage");
            btnUploadImage.Name = "btnUploadImage";
            btnUploadImage.UseVisualStyleBackColor = true;
            btnUploadImage.Click += btnUploadImage_Click;
            // 
            // btnScanScreen
            // 
            resources.ApplyResources(btnScanScreen, "btnScanScreen");
            btnScanScreen.Name = "btnScanScreen";
            btnScanScreen.UseVisualStyleBackColor = true;
            btnScanScreen.Click += btnScanScreen_Click;
            // 
            // btnScanRegion
            // 
            resources.ApplyResources(btnScanRegion, "btnScanRegion");
            btnScanRegion.Name = "btnScanRegion";
            btnScanRegion.UseVisualStyleBackColor = true;
            btnScanRegion.Click += btnScanRegion_Click;
            // 
            // btnScanImageFile
            // 
            resources.ApplyResources(btnScanImageFile, "btnScanImageFile");
            btnScanImageFile.Name = "btnScanImageFile";
            btnScanImageFile.UseVisualStyleBackColor = true;
            btnScanImageFile.Click += btnScanImageFile_Click;
            // 
            // QRCodeForm
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.SystemColors.Window;
            Controls.Add(btnScanImageFile);
            Controls.Add(btnScanRegion);
            Controls.Add(btnScanScreen);
            Controls.Add(btnUploadImage);
            Controls.Add(btnSaveImage);
            Controls.Add(btnCopyImage);
            Controls.Add(lblText);
            Controls.Add(lblQRCode);
            Controls.Add(pbQRCode);
            Controls.Add(lblQRCodeSizeHint);
            Controls.Add(lblQRCodeSize);
            Controls.Add(nudQRCodeSize);
            Controls.Add(txtText);
            Name = "QRCodeForm";
            SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            Shown += QRCodeForm_Shown;
            Resize += QRCodeForm_Resize;
            ((System.ComponentModel.ISupportInitialize)nudQRCodeSize).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtText;
        private System.Windows.Forms.NumericUpDown nudQRCodeSize;
        private HelpersLib.MyPictureBox pbQRCode;
        private System.Windows.Forms.Label lblQRCodeSize;
        private System.Windows.Forms.Label lblQRCodeSizeHint;
        private System.Windows.Forms.Label lblQRCode;
        private System.Windows.Forms.Label lblText;
        private System.Windows.Forms.Button btnCopyImage;
        private System.Windows.Forms.Button btnSaveImage;
        private System.Windows.Forms.Button btnUploadImage;
        private System.Windows.Forms.Button btnScanScreen;
        private System.Windows.Forms.Button btnScanRegion;
        private System.Windows.Forms.Button btnScanImageFile;
    }
}