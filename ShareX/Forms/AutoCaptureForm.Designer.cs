namespace ShareX
{
    partial class AutoCaptureForm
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

            if (screenshotTimer != null)
            {
                screenshotTimer.Dispose();
            }

            if (statusTimer != null)
            {
                statusTimer.Dispose();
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AutoCaptureForm));
            ssBar = new System.Windows.Forms.StatusStrip();
            tspbBar = new System.Windows.Forms.ToolStripProgressBar();
            tsslStatus = new System.Windows.Forms.ToolStripStatusLabel();
            btnExecute = new System.Windows.Forms.Button();
            cbWaitUploads = new System.Windows.Forms.CheckBox();
            cbAutoMinimize = new System.Windows.Forms.CheckBox();
            lblRegion = new System.Windows.Forms.Label();
            btnRegion = new System.Windows.Forms.Button();
            nudRepeatTime = new System.Windows.Forms.NumericUpDown();
            lblDuration = new System.Windows.Forms.Label();
            niTray = new System.Windows.Forms.NotifyIcon(components);
            lblDurationSeconds = new System.Windows.Forms.Label();
            gbRegion = new System.Windows.Forms.GroupBox();
            rbFullscreen = new System.Windows.Forms.RadioButton();
            rbCustomRegion = new System.Windows.Forms.RadioButton();
            ssBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudRepeatTime).BeginInit();
            gbRegion.SuspendLayout();
            SuspendLayout();
            // 
            // ssBar
            // 
            ssBar.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { tspbBar, tsslStatus });
            resources.ApplyResources(ssBar, "ssBar");
            ssBar.Name = "ssBar";
            ssBar.SizingGrip = false;
            // 
            // tspbBar
            // 
            tspbBar.Name = "tspbBar";
            resources.ApplyResources(tspbBar, "tspbBar");
            // 
            // tsslStatus
            // 
            tsslStatus.BackColor = System.Drawing.Color.Transparent;
            tsslStatus.Name = "tsslStatus";
            resources.ApplyResources(tsslStatus, "tsslStatus");
            // 
            // btnExecute
            // 
            resources.ApplyResources(btnExecute, "btnExecute");
            btnExecute.Name = "btnExecute";
            btnExecute.UseVisualStyleBackColor = true;
            btnExecute.Click += btnExecute_Click;
            // 
            // cbWaitUploads
            // 
            resources.ApplyResources(cbWaitUploads, "cbWaitUploads");
            cbWaitUploads.Name = "cbWaitUploads";
            cbWaitUploads.UseVisualStyleBackColor = true;
            cbWaitUploads.CheckedChanged += cbWaitUploads_CheckedChanged;
            // 
            // cbAutoMinimize
            // 
            resources.ApplyResources(cbAutoMinimize, "cbAutoMinimize");
            cbAutoMinimize.Name = "cbAutoMinimize";
            cbAutoMinimize.UseVisualStyleBackColor = true;
            cbAutoMinimize.CheckedChanged += cbAutoMinimize_CheckedChanged;
            // 
            // lblRegion
            // 
            resources.ApplyResources(lblRegion, "lblRegion");
            lblRegion.Name = "lblRegion";
            // 
            // btnRegion
            // 
            resources.ApplyResources(btnRegion, "btnRegion");
            btnRegion.Name = "btnRegion";
            btnRegion.UseVisualStyleBackColor = true;
            btnRegion.Click += btnRegion_Click;
            // 
            // nudRepeatTime
            // 
            nudRepeatTime.DecimalPlaces = 1;
            resources.ApplyResources(nudRepeatTime, "nudRepeatTime");
            nudRepeatTime.Maximum = new decimal(new int[] { 86400, 0, 0, 0 });
            nudRepeatTime.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudRepeatTime.Name = "nudRepeatTime";
            nudRepeatTime.Value = new decimal(new int[] { 3, 0, 0, 0 });
            nudRepeatTime.ValueChanged += nudDuration_ValueChanged;
            // 
            // lblDuration
            // 
            resources.ApplyResources(lblDuration, "lblDuration");
            lblDuration.Name = "lblDuration";
            // 
            // niTray
            // 
            resources.ApplyResources(niTray, "niTray");
            niTray.MouseClick += niTray_MouseClick;
            // 
            // lblDurationSeconds
            // 
            resources.ApplyResources(lblDurationSeconds, "lblDurationSeconds");
            lblDurationSeconds.Name = "lblDurationSeconds";
            // 
            // gbRegion
            // 
            gbRegion.Controls.Add(rbFullscreen);
            gbRegion.Controls.Add(rbCustomRegion);
            gbRegion.Controls.Add(btnRegion);
            gbRegion.Controls.Add(lblRegion);
            resources.ApplyResources(gbRegion, "gbRegion");
            gbRegion.Name = "gbRegion";
            gbRegion.TabStop = false;
            // 
            // rbFullscreen
            // 
            resources.ApplyResources(rbFullscreen, "rbFullscreen");
            rbFullscreen.Name = "rbFullscreen";
            rbFullscreen.UseVisualStyleBackColor = true;
            rbFullscreen.CheckedChanged += rbFullscreen_CheckedChanged;
            // 
            // rbCustomRegion
            // 
            resources.ApplyResources(rbCustomRegion, "rbCustomRegion");
            rbCustomRegion.Checked = true;
            rbCustomRegion.Name = "rbCustomRegion";
            rbCustomRegion.TabStop = true;
            rbCustomRegion.UseVisualStyleBackColor = true;
            rbCustomRegion.CheckedChanged += rbCustomRegion_CheckedChanged;
            // 
            // AutoCaptureForm
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            BackColor = System.Drawing.SystemColors.Window;
            Controls.Add(gbRegion);
            Controls.Add(lblDurationSeconds);
            Controls.Add(nudRepeatTime);
            Controls.Add(lblDuration);
            Controls.Add(cbAutoMinimize);
            Controls.Add(cbWaitUploads);
            Controls.Add(btnExecute);
            Controls.Add(ssBar);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "AutoCaptureForm";
            FormClosing += AutoCapture_FormClosing;
            Resize += AutoCapture_Resize;
            ssBar.ResumeLayout(false);
            ssBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudRepeatTime).EndInit();
            gbRegion.ResumeLayout(false);
            gbRegion.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion Windows Form Designer generated code

        private System.Windows.Forms.StatusStrip ssBar;
        private System.Windows.Forms.ToolStripProgressBar tspbBar;
        private System.Windows.Forms.Button btnExecute;
        private System.Windows.Forms.CheckBox cbWaitUploads;
        private System.Windows.Forms.ToolStripStatusLabel tsslStatus;
        private System.Windows.Forms.CheckBox cbAutoMinimize;
        private System.Windows.Forms.Label lblRegion;
        private System.Windows.Forms.Button btnRegion;
        private System.Windows.Forms.NumericUpDown nudRepeatTime;
        private System.Windows.Forms.Label lblDuration;
        private System.Windows.Forms.NotifyIcon niTray;
        private System.Windows.Forms.Label lblDurationSeconds;
        private System.Windows.Forms.GroupBox gbRegion;
        private System.Windows.Forms.RadioButton rbFullscreen;
        private System.Windows.Forms.RadioButton rbCustomRegion;
    }
}