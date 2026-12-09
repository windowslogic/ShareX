namespace ShareX
{
    partial class WatchFolderForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(WatchFolderForm));
            btnPathBrowse = new System.Windows.Forms.Button();
            txtFilter = new System.Windows.Forms.TextBox();
            txtFolderPath = new System.Windows.Forms.TextBox();
            lblFilter = new System.Windows.Forms.Label();
            lblFolderPath = new System.Windows.Forms.Label();
            lblFilterExample = new System.Windows.Forms.Label();
            cbIncludeSubdirectories = new System.Windows.Forms.CheckBox();
            btnCancel = new System.Windows.Forms.Button();
            btnOK = new System.Windows.Forms.Button();
            cbMoveToScreenshotsFolder = new System.Windows.Forms.CheckBox();
            SuspendLayout();
            // 
            // btnPathBrowse
            // 
            resources.ApplyResources(btnPathBrowse, "btnPathBrowse");
            btnPathBrowse.Name = "btnPathBrowse";
            btnPathBrowse.UseVisualStyleBackColor = true;
            btnPathBrowse.Click += btnPathBrowse_Click;
            // 
            // txtFilter
            // 
            resources.ApplyResources(txtFilter, "txtFilter");
            txtFilter.Name = "txtFilter";
            // 
            // txtFolderPath
            // 
            resources.ApplyResources(txtFolderPath, "txtFolderPath");
            txtFolderPath.Name = "txtFolderPath";
            // 
            // lblFilter
            // 
            resources.ApplyResources(lblFilter, "lblFilter");
            lblFilter.Name = "lblFilter";
            // 
            // lblFolderPath
            // 
            resources.ApplyResources(lblFolderPath, "lblFolderPath");
            lblFolderPath.Name = "lblFolderPath";
            // 
            // lblFilterExample
            // 
            resources.ApplyResources(lblFilterExample, "lblFilterExample");
            lblFilterExample.Name = "lblFilterExample";
            // 
            // cbIncludeSubdirectories
            // 
            resources.ApplyResources(cbIncludeSubdirectories, "cbIncludeSubdirectories");
            cbIncludeSubdirectories.Name = "cbIncludeSubdirectories";
            cbIncludeSubdirectories.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            resources.ApplyResources(btnCancel, "btnCancel");
            btnCancel.Name = "btnCancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnOK
            // 
            resources.ApplyResources(btnOK, "btnOK");
            btnOK.Name = "btnOK";
            btnOK.UseVisualStyleBackColor = true;
            btnOK.Click += btnOK_Click;
            // 
            // cbMoveToScreenshotsFolder
            // 
            resources.ApplyResources(cbMoveToScreenshotsFolder, "cbMoveToScreenshotsFolder");
            cbMoveToScreenshotsFolder.Name = "cbMoveToScreenshotsFolder";
            cbMoveToScreenshotsFolder.UseVisualStyleBackColor = true;
            // 
            // WatchFolderForm
            // 
            AcceptButton = btnOK;
            resources.ApplyResources(this, "$this");
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            BackColor = System.Drawing.SystemColors.Window;
            Controls.Add(cbMoveToScreenshotsFolder);
            Controls.Add(btnCancel);
            Controls.Add(btnOK);
            Controls.Add(cbIncludeSubdirectories);
            Controls.Add(lblFilterExample);
            Controls.Add(btnPathBrowse);
            Controls.Add(txtFilter);
            Controls.Add(txtFolderPath);
            Controls.Add(lblFilter);
            Controls.Add(lblFolderPath);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "WatchFolderForm";
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnPathBrowse;
        private System.Windows.Forms.TextBox txtFilter;
        private System.Windows.Forms.TextBox txtFolderPath;
        private System.Windows.Forms.Label lblFilter;
        private System.Windows.Forms.Label lblFolderPath;
        private System.Windows.Forms.Label lblFilterExample;
        private System.Windows.Forms.CheckBox cbIncludeSubdirectories;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.CheckBox cbMoveToScreenshotsFolder;
    }
}