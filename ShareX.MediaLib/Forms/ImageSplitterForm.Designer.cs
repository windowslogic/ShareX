namespace ShareX.MediaLib
{
    partial class ImageSplitterForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ImageSplitterForm));
            lblImageFilePath = new System.Windows.Forms.Label();
            lblRowCount = new System.Windows.Forms.Label();
            lblColumnCount = new System.Windows.Forms.Label();
            nudRowCount = new System.Windows.Forms.NumericUpDown();
            nudColumnCount = new System.Windows.Forms.NumericUpDown();
            txtImageFilePath = new System.Windows.Forms.TextBox();
            lblOutputFolder = new System.Windows.Forms.Label();
            txtOutputFolder = new System.Windows.Forms.TextBox();
            btnImageFilePathBrowse = new System.Windows.Forms.Button();
            btnOutputFolderBrowse = new System.Windows.Forms.Button();
            btnSplitImage = new System.Windows.Forms.Button();
            btnCopyChatEmoji = new System.Windows.Forms.Button();
            lblColumnRow = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)nudRowCount).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudColumnCount).BeginInit();
            SuspendLayout();
            // 
            // lblImageFilePath
            // 
            resources.ApplyResources(lblImageFilePath, "lblImageFilePath");
            lblImageFilePath.Name = "lblImageFilePath";
            // 
            // lblRowCount
            // 
            resources.ApplyResources(lblRowCount, "lblRowCount");
            lblRowCount.Name = "lblRowCount";
            // 
            // lblColumnCount
            // 
            resources.ApplyResources(lblColumnCount, "lblColumnCount");
            lblColumnCount.Name = "lblColumnCount";
            // 
            // nudRowCount
            // 
            resources.ApplyResources(nudRowCount, "nudRowCount");
            nudRowCount.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudRowCount.Name = "nudRowCount";
            nudRowCount.Value = new decimal(new int[] { 1, 0, 0, 0 });
            nudRowCount.ValueChanged += nudRowCount_ValueChanged;
            // 
            // nudColumnCount
            // 
            resources.ApplyResources(nudColumnCount, "nudColumnCount");
            nudColumnCount.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudColumnCount.Name = "nudColumnCount";
            nudColumnCount.Value = new decimal(new int[] { 1, 0, 0, 0 });
            nudColumnCount.ValueChanged += nudColumnCount_ValueChanged;
            // 
            // txtImageFilePath
            // 
            resources.ApplyResources(txtImageFilePath, "txtImageFilePath");
            txtImageFilePath.Name = "txtImageFilePath";
            txtImageFilePath.TextChanged += txtImageFilePath_TextChanged;
            // 
            // lblOutputFolder
            // 
            resources.ApplyResources(lblOutputFolder, "lblOutputFolder");
            lblOutputFolder.Name = "lblOutputFolder";
            // 
            // txtOutputFolder
            // 
            resources.ApplyResources(txtOutputFolder, "txtOutputFolder");
            txtOutputFolder.Name = "txtOutputFolder";
            txtOutputFolder.TextChanged += txtOutputFolder_TextChanged;
            // 
            // btnImageFilePathBrowse
            // 
            resources.ApplyResources(btnImageFilePathBrowse, "btnImageFilePathBrowse");
            btnImageFilePathBrowse.Name = "btnImageFilePathBrowse";
            btnImageFilePathBrowse.UseVisualStyleBackColor = true;
            btnImageFilePathBrowse.Click += BtnImageFilePathBrowse_Click;
            // 
            // btnOutputFolderBrowse
            // 
            resources.ApplyResources(btnOutputFolderBrowse, "btnOutputFolderBrowse");
            btnOutputFolderBrowse.Name = "btnOutputFolderBrowse";
            btnOutputFolderBrowse.UseVisualStyleBackColor = true;
            btnOutputFolderBrowse.Click += BtnOutputFolderBrowse_Click;
            // 
            // btnSplitImage
            // 
            resources.ApplyResources(btnSplitImage, "btnSplitImage");
            btnSplitImage.Name = "btnSplitImage";
            btnSplitImage.UseVisualStyleBackColor = true;
            btnSplitImage.Click += BtnSplitImage_Click;
            // 
            // btnCopyChatEmoji
            // 
            resources.ApplyResources(btnCopyChatEmoji, "btnCopyChatEmoji");
            btnCopyChatEmoji.Name = "btnCopyChatEmoji";
            btnCopyChatEmoji.UseVisualStyleBackColor = true;
            btnCopyChatEmoji.Click += btnCopyChatEmoji_Click;
            // 
            // lblColumnRow
            // 
            resources.ApplyResources(lblColumnRow, "lblColumnRow");
            lblColumnRow.Name = "lblColumnRow";
            // 
            // ImageSplitterForm
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            BackColor = System.Drawing.SystemColors.Window;
            Controls.Add(lblColumnRow);
            Controls.Add(btnCopyChatEmoji);
            Controls.Add(btnSplitImage);
            Controls.Add(btnOutputFolderBrowse);
            Controls.Add(btnImageFilePathBrowse);
            Controls.Add(txtOutputFolder);
            Controls.Add(lblOutputFolder);
            Controls.Add(txtImageFilePath);
            Controls.Add(nudColumnCount);
            Controls.Add(nudRowCount);
            Controls.Add(lblColumnCount);
            Controls.Add(lblRowCount);
            Controls.Add(lblImageFilePath);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "ImageSplitterForm";
            ((System.ComponentModel.ISupportInitialize)nudRowCount).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudColumnCount).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblImageFilePath;
        private System.Windows.Forms.Label lblRowCount;
        private System.Windows.Forms.Label lblColumnCount;
        private System.Windows.Forms.NumericUpDown nudRowCount;
        private System.Windows.Forms.NumericUpDown nudColumnCount;
        private System.Windows.Forms.TextBox txtImageFilePath;
        private System.Windows.Forms.Label lblOutputFolder;
        private System.Windows.Forms.TextBox txtOutputFolder;
        private System.Windows.Forms.Button btnImageFilePathBrowse;
        private System.Windows.Forms.Button btnOutputFolderBrowse;
        private System.Windows.Forms.Button btnSplitImage;
        private System.Windows.Forms.Button btnCopyChatEmoji;
        private System.Windows.Forms.Label lblColumnRow;
    }
}