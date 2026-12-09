namespace ShareX.MediaLib
{
    partial class VideoConverterForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(VideoConverterForm));
            lblInputFilePath = new System.Windows.Forms.Label();
            txtInputFilePath = new System.Windows.Forms.TextBox();
            btnInputFilePathBrowse = new System.Windows.Forms.Button();
            txtOutputFolder = new System.Windows.Forms.TextBox();
            lblOutputFolder = new System.Windows.Forms.Label();
            btnOutputFolderBrowse = new System.Windows.Forms.Button();
            lblOutputFileName = new System.Windows.Forms.Label();
            txtOutputFileName = new System.Windows.Forms.TextBox();
            cbVideoEncoder = new System.Windows.Forms.ComboBox();
            lblVideoQuality = new System.Windows.Forms.Label();
            btnEncode = new System.Windows.Forms.Button();
            txtArguments = new System.Windows.Forms.TextBox();
            cbAutoOpenFolder = new System.Windows.Forms.CheckBox();
            pbProgress = new ShareX.HelpersLib.BlackStyleProgressBar();
            cbUseCustomArguments = new System.Windows.Forms.CheckBox();
            lblVideoEncoder = new System.Windows.Forms.Label();
            tbVideoQuality = new System.Windows.Forms.TrackBar();
            lblVideoQualityValue = new System.Windows.Forms.Label();
            lblVideoQualityHigher = new System.Windows.Forms.Label();
            lblVideoQualityLower = new System.Windows.Forms.Label();
            nudVideoQualityBitrate = new System.Windows.Forms.NumericUpDown();
            lblVideoQualityBitrateHint = new System.Windows.Forms.Label();
            cbVideoQualityUseBitrate = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)tbVideoQuality).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudVideoQualityBitrate).BeginInit();
            SuspendLayout();
            // 
            // lblInputFilePath
            // 
            resources.ApplyResources(lblInputFilePath, "lblInputFilePath");
            lblInputFilePath.Name = "lblInputFilePath";
            // 
            // txtInputFilePath
            // 
            resources.ApplyResources(txtInputFilePath, "txtInputFilePath");
            txtInputFilePath.Name = "txtInputFilePath";
            txtInputFilePath.TextChanged += txtInputFilePath_TextChanged;
            // 
            // btnInputFilePathBrowse
            // 
            resources.ApplyResources(btnInputFilePathBrowse, "btnInputFilePathBrowse");
            btnInputFilePathBrowse.Name = "btnInputFilePathBrowse";
            btnInputFilePathBrowse.UseVisualStyleBackColor = true;
            btnInputFilePathBrowse.Click += btnInputFilePathBrowse_Click;
            // 
            // txtOutputFolder
            // 
            resources.ApplyResources(txtOutputFolder, "txtOutputFolder");
            txtOutputFolder.Name = "txtOutputFolder";
            txtOutputFolder.TextChanged += txtOutputFolder_TextChanged;
            // 
            // lblOutputFolder
            // 
            resources.ApplyResources(lblOutputFolder, "lblOutputFolder");
            lblOutputFolder.Name = "lblOutputFolder";
            // 
            // btnOutputFolderBrowse
            // 
            resources.ApplyResources(btnOutputFolderBrowse, "btnOutputFolderBrowse");
            btnOutputFolderBrowse.Name = "btnOutputFolderBrowse";
            btnOutputFolderBrowse.UseVisualStyleBackColor = true;
            btnOutputFolderBrowse.Click += btnOutputFolderBrowse_Click;
            // 
            // lblOutputFileName
            // 
            resources.ApplyResources(lblOutputFileName, "lblOutputFileName");
            lblOutputFileName.Name = "lblOutputFileName";
            // 
            // txtOutputFileName
            // 
            resources.ApplyResources(txtOutputFileName, "txtOutputFileName");
            txtOutputFileName.Name = "txtOutputFileName";
            txtOutputFileName.TextChanged += txtOutputFileName_TextChanged;
            // 
            // cbVideoEncoder
            // 
            cbVideoEncoder.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cbVideoEncoder.FormattingEnabled = true;
            resources.ApplyResources(cbVideoEncoder, "cbVideoEncoder");
            cbVideoEncoder.Name = "cbVideoEncoder";
            cbVideoEncoder.SelectedIndexChanged += cbVideoEncoder_SelectedIndexChanged;
            // 
            // lblVideoQuality
            // 
            resources.ApplyResources(lblVideoQuality, "lblVideoQuality");
            lblVideoQuality.Name = "lblVideoQuality";
            // 
            // btnEncode
            // 
            resources.ApplyResources(btnEncode, "btnEncode");
            btnEncode.Name = "btnEncode";
            btnEncode.UseVisualStyleBackColor = true;
            btnEncode.Click += btnEncode_Click;
            // 
            // txtArguments
            // 
            resources.ApplyResources(txtArguments, "txtArguments");
            txtArguments.Name = "txtArguments";
            txtArguments.TextChanged += txtArguments_TextChanged;
            // 
            // cbAutoOpenFolder
            // 
            resources.ApplyResources(cbAutoOpenFolder, "cbAutoOpenFolder");
            cbAutoOpenFolder.Name = "cbAutoOpenFolder";
            cbAutoOpenFolder.UseVisualStyleBackColor = true;
            cbAutoOpenFolder.CheckedChanged += cbAutoOpenFolder_CheckedChanged;
            // 
            // pbProgress
            // 
            resources.ApplyResources(pbProgress, "pbProgress");
            pbProgress.ForeColor = System.Drawing.Color.White;
            pbProgress.Name = "pbProgress";
            pbProgress.ShowPercentageText = true;
            // 
            // cbUseCustomArguments
            // 
            resources.ApplyResources(cbUseCustomArguments, "cbUseCustomArguments");
            cbUseCustomArguments.Name = "cbUseCustomArguments";
            cbUseCustomArguments.UseVisualStyleBackColor = true;
            cbUseCustomArguments.CheckedChanged += cbUseCustomArguments_CheckedChanged;
            // 
            // lblVideoEncoder
            // 
            resources.ApplyResources(lblVideoEncoder, "lblVideoEncoder");
            lblVideoEncoder.Name = "lblVideoEncoder";
            // 
            // tbVideoQuality
            // 
            resources.ApplyResources(tbVideoQuality, "tbVideoQuality");
            tbVideoQuality.BackColor = System.Drawing.SystemColors.Window;
            tbVideoQuality.Name = "tbVideoQuality";
            tbVideoQuality.TickStyle = System.Windows.Forms.TickStyle.None;
            tbVideoQuality.ValueChanged += tbVideoQuality_ValueChanged;
            // 
            // lblVideoQualityValue
            // 
            resources.ApplyResources(lblVideoQualityValue, "lblVideoQualityValue");
            lblVideoQualityValue.Name = "lblVideoQualityValue";
            // 
            // lblVideoQualityHigher
            // 
            resources.ApplyResources(lblVideoQualityHigher, "lblVideoQualityHigher");
            lblVideoQualityHigher.Name = "lblVideoQualityHigher";
            // 
            // lblVideoQualityLower
            // 
            resources.ApplyResources(lblVideoQualityLower, "lblVideoQualityLower");
            lblVideoQualityLower.Name = "lblVideoQualityLower";
            // 
            // nudVideoQualityBitrate
            // 
            resources.ApplyResources(nudVideoQualityBitrate, "nudVideoQualityBitrate");
            nudVideoQualityBitrate.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudVideoQualityBitrate.Minimum = new decimal(new int[] { 100, 0, 0, 0 });
            nudVideoQualityBitrate.Name = "nudVideoQualityBitrate";
            nudVideoQualityBitrate.Value = new decimal(new int[] { 3000, 0, 0, 0 });
            nudVideoQualityBitrate.ValueChanged += nudVideoQualityBitrate_ValueChanged;
            // 
            // lblVideoQualityBitrateHint
            // 
            resources.ApplyResources(lblVideoQualityBitrateHint, "lblVideoQualityBitrateHint");
            lblVideoQualityBitrateHint.Name = "lblVideoQualityBitrateHint";
            // 
            // cbVideoQualityUseBitrate
            // 
            resources.ApplyResources(cbVideoQualityUseBitrate, "cbVideoQualityUseBitrate");
            cbVideoQualityUseBitrate.Name = "cbVideoQualityUseBitrate";
            cbVideoQualityUseBitrate.UseVisualStyleBackColor = true;
            cbVideoQualityUseBitrate.CheckedChanged += cbVideoQualityUseBitrate_CheckedChanged;
            // 
            // VideoConverterForm
            // 
            AllowDrop = true;
            resources.ApplyResources(this, "$this");
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            BackColor = System.Drawing.SystemColors.Window;
            Controls.Add(cbVideoQualityUseBitrate);
            Controls.Add(lblVideoQualityBitrateHint);
            Controls.Add(nudVideoQualityBitrate);
            Controls.Add(lblVideoEncoder);
            Controls.Add(lblVideoQualityValue);
            Controls.Add(cbUseCustomArguments);
            Controls.Add(cbAutoOpenFolder);
            Controls.Add(lblVideoQualityHigher);
            Controls.Add(lblVideoQualityLower);
            Controls.Add(txtOutputFileName);
            Controls.Add(lblOutputFileName);
            Controls.Add(tbVideoQuality);
            Controls.Add(btnOutputFolderBrowse);
            Controls.Add(cbVideoEncoder);
            Controls.Add(lblOutputFolder);
            Controls.Add(lblVideoQuality);
            Controls.Add(txtOutputFolder);
            Controls.Add(btnInputFilePathBrowse);
            Controls.Add(txtInputFilePath);
            Controls.Add(lblInputFilePath);
            Controls.Add(btnEncode);
            Controls.Add(pbProgress);
            Controls.Add(txtArguments);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "VideoConverterForm";
            FormClosing += VideoConverterForm_FormClosing;
            DragDrop += VideoConverterForm_DragDrop;
            DragEnter += VideoConverterForm_DragEnter;
            ((System.ComponentModel.ISupportInitialize)tbVideoQuality).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudVideoQualityBitrate).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblInputFilePath;
        private System.Windows.Forms.TextBox txtInputFilePath;
        private System.Windows.Forms.Button btnInputFilePathBrowse;
        private System.Windows.Forms.TextBox txtOutputFolder;
        private System.Windows.Forms.Label lblOutputFolder;
        private System.Windows.Forms.Button btnOutputFolderBrowse;
        private System.Windows.Forms.Label lblOutputFileName;
        private System.Windows.Forms.TextBox txtOutputFileName;
        private System.Windows.Forms.ComboBox cbVideoEncoder;
        private System.Windows.Forms.Label lblVideoQuality;
        private System.Windows.Forms.Button btnEncode;
        private System.Windows.Forms.TextBox txtArguments;
        private HelpersLib.BlackStyleProgressBar pbProgress;
        private System.Windows.Forms.CheckBox cbAutoOpenFolder;
        private System.Windows.Forms.CheckBox cbUseCustomArguments;
        private System.Windows.Forms.Label lblVideoEncoder;
        private System.Windows.Forms.TrackBar tbVideoQuality;
        private System.Windows.Forms.Label lblVideoQualityValue;
        private System.Windows.Forms.Label lblVideoQualityHigher;
        private System.Windows.Forms.Label lblVideoQualityLower;
        private System.Windows.Forms.NumericUpDown nudVideoQualityBitrate;
        private System.Windows.Forms.Label lblVideoQualityBitrateHint;
        private System.Windows.Forms.CheckBox cbVideoQualityUseBitrate;
    }
}