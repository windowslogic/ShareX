namespace ShareX.ImageEffectsLib
{
    partial class ImageEffectPackagerForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ImageEffectPackagerForm));
            btnPackage = new System.Windows.Forms.Button();
            lblAssetsFolderPath = new System.Windows.Forms.Label();
            lblPackageFilePath = new System.Windows.Forms.Label();
            txtPackageFilePath = new System.Windows.Forms.TextBox();
            btnPackageFilePathBrowse = new System.Windows.Forms.Button();
            txtAssetsFolderPath = new System.Windows.Forms.TextBox();
            btnAssetsFolderPathBrowse = new System.Windows.Forms.Button();
            btnOpenImageEffectsFolder = new System.Windows.Forms.Button();
            SuspendLayout();
            // 
            // btnPackage
            // 
            resources.ApplyResources(btnPackage, "btnPackage");
            btnPackage.Name = "btnPackage";
            btnPackage.UseVisualStyleBackColor = true;
            btnPackage.Click += btnPackage_Click;
            // 
            // lblAssetsFolderPath
            // 
            resources.ApplyResources(lblAssetsFolderPath, "lblAssetsFolderPath");
            lblAssetsFolderPath.Name = "lblAssetsFolderPath";
            // 
            // lblPackageFilePath
            // 
            resources.ApplyResources(lblPackageFilePath, "lblPackageFilePath");
            lblPackageFilePath.Name = "lblPackageFilePath";
            // 
            // txtPackageFilePath
            // 
            resources.ApplyResources(txtPackageFilePath, "txtPackageFilePath");
            txtPackageFilePath.Name = "txtPackageFilePath";
            txtPackageFilePath.TextChanged += txtPackageFilePath_TextChanged;
            // 
            // btnPackageFilePathBrowse
            // 
            resources.ApplyResources(btnPackageFilePathBrowse, "btnPackageFilePathBrowse");
            btnPackageFilePathBrowse.Name = "btnPackageFilePathBrowse";
            btnPackageFilePathBrowse.UseVisualStyleBackColor = true;
            btnPackageFilePathBrowse.Click += btnPackageFilePathBrowse_Click;
            // 
            // txtAssetsFolderPath
            // 
            resources.ApplyResources(txtAssetsFolderPath, "txtAssetsFolderPath");
            txtAssetsFolderPath.Name = "txtAssetsFolderPath";
            txtAssetsFolderPath.TextChanged += txtAssetsFolderPath_TextChanged;
            // 
            // btnAssetsFolderPathBrowse
            // 
            resources.ApplyResources(btnAssetsFolderPathBrowse, "btnAssetsFolderPathBrowse");
            btnAssetsFolderPathBrowse.Name = "btnAssetsFolderPathBrowse";
            btnAssetsFolderPathBrowse.UseVisualStyleBackColor = true;
            btnAssetsFolderPathBrowse.Click += btnAssetsFolderPathBrowse_Click;
            // 
            // btnOpenImageEffectsFolder
            // 
            resources.ApplyResources(btnOpenImageEffectsFolder, "btnOpenImageEffectsFolder");
            btnOpenImageEffectsFolder.Name = "btnOpenImageEffectsFolder";
            btnOpenImageEffectsFolder.UseVisualStyleBackColor = true;
            btnOpenImageEffectsFolder.Click += btnOpenImageEffectsFolder_Click;
            // 
            // ImageEffectPackagerForm
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            Controls.Add(btnOpenImageEffectsFolder);
            Controls.Add(btnAssetsFolderPathBrowse);
            Controls.Add(txtAssetsFolderPath);
            Controls.Add(btnPackageFilePathBrowse);
            Controls.Add(txtPackageFilePath);
            Controls.Add(lblPackageFilePath);
            Controls.Add(lblAssetsFolderPath);
            Controls.Add(btnPackage);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "ImageEffectPackagerForm";
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnPackage;
        private System.Windows.Forms.Label lblAssetsFolderPath;
        private System.Windows.Forms.Label lblPackageFilePath;
        private System.Windows.Forms.TextBox txtPackageFilePath;
        private System.Windows.Forms.Button btnPackageFilePathBrowse;
        private System.Windows.Forms.TextBox txtAssetsFolderPath;
        private System.Windows.Forms.Button btnAssetsFolderPathBrowse;
        private System.Windows.Forms.Button btnOpenImageEffectsFolder;
    }
}