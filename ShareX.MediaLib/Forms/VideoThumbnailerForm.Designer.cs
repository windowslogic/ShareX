namespace ShareX.MediaLib
{
    partial class VideoThumbnailerForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(VideoThumbnailerForm));
            txtMediaPath = new System.Windows.Forms.TextBox();
            btnStart = new System.Windows.Forms.Button();
            pgOptions = new System.Windows.Forms.PropertyGrid();
            btnBrowse = new System.Windows.Forms.Button();
            pbProgress = new System.Windows.Forms.ProgressBar();
            SuspendLayout();
            // 
            // txtMediaPath
            // 
            resources.ApplyResources(txtMediaPath, "txtMediaPath");
            txtMediaPath.Name = "txtMediaPath";
            // 
            // btnStart
            // 
            resources.ApplyResources(btnStart, "btnStart");
            btnStart.Name = "btnStart";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += btnStart_Click;
            // 
            // pgOptions
            // 
            resources.ApplyResources(pgOptions, "pgOptions");
            pgOptions.BackColor = System.Drawing.SystemColors.Window;
            pgOptions.Name = "pgOptions";
            pgOptions.PropertySort = System.Windows.Forms.PropertySort.Categorized;
            pgOptions.ToolbarVisible = false;
            // 
            // btnBrowse
            // 
            resources.ApplyResources(btnBrowse, "btnBrowse");
            btnBrowse.Name = "btnBrowse";
            btnBrowse.UseVisualStyleBackColor = true;
            btnBrowse.Click += btnBrowse_Click;
            // 
            // pbProgress
            // 
            resources.ApplyResources(pbProgress, "pbProgress");
            pbProgress.Name = "pbProgress";
            // 
            // VideoThumbnailerForm
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            BackColor = System.Drawing.SystemColors.Window;
            Controls.Add(btnBrowse);
            Controls.Add(pgOptions);
            Controls.Add(txtMediaPath);
            Controls.Add(btnStart);
            Controls.Add(pbProgress);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            Name = "VideoThumbnailerForm";
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtMediaPath;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.PropertyGrid pgOptions;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.ProgressBar pbProgress;
    }
}