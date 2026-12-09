namespace ShareX
{
    partial class AfterUploadForm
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AfterUploadForm));
            pbPreview = new ShareX.HelpersLib.MyPictureBox();
            btnCopyImage = new System.Windows.Forms.Button();
            btnCopyLink = new System.Windows.Forms.Button();
            btnOpenLink = new System.Windows.Forms.Button();
            btnOpenFile = new System.Windows.Forms.Button();
            btnOpenFolder = new System.Windows.Forms.Button();
            tmrClose = new System.Windows.Forms.Timer(components);
            btnClose = new System.Windows.Forms.Button();
            lvClipboardFormats = new ShareX.HelpersLib.MyListView();
            chDescription = new System.Windows.Forms.ColumnHeader();
            chFormat = new System.Windows.Forms.ColumnHeader();
            SuspendLayout();
            // 
            // pbPreview
            // 
            resources.ApplyResources(pbPreview, "pbPreview");
            pbPreview.BackColor = System.Drawing.SystemColors.Window;
            pbPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pbPreview.DrawCheckeredBackground = true;
            pbPreview.EnableRightClickMenu = true;
            pbPreview.FullscreenOnClick = true;
            pbPreview.Name = "pbPreview";
            pbPreview.PictureBoxBackColor = System.Drawing.SystemColors.Window;
            pbPreview.ShowImageSizeLabel = true;
            // 
            // btnCopyImage
            // 
            resources.ApplyResources(btnCopyImage, "btnCopyImage");
            btnCopyImage.Name = "btnCopyImage";
            btnCopyImage.UseVisualStyleBackColor = true;
            btnCopyImage.Click += btnCopyImage_Click;
            // 
            // btnCopyLink
            // 
            resources.ApplyResources(btnCopyLink, "btnCopyLink");
            btnCopyLink.Name = "btnCopyLink";
            btnCopyLink.UseVisualStyleBackColor = true;
            btnCopyLink.Click += btnCopyLink_Click;
            // 
            // btnOpenLink
            // 
            resources.ApplyResources(btnOpenLink, "btnOpenLink");
            btnOpenLink.Name = "btnOpenLink";
            btnOpenLink.UseVisualStyleBackColor = true;
            btnOpenLink.Click += btnOpenLink_Click;
            // 
            // btnOpenFile
            // 
            resources.ApplyResources(btnOpenFile, "btnOpenFile");
            btnOpenFile.Name = "btnOpenFile";
            btnOpenFile.UseVisualStyleBackColor = true;
            btnOpenFile.Click += btnOpenFile_Click;
            // 
            // btnOpenFolder
            // 
            resources.ApplyResources(btnOpenFolder, "btnOpenFolder");
            btnOpenFolder.Name = "btnOpenFolder";
            btnOpenFolder.UseVisualStyleBackColor = true;
            btnOpenFolder.Click += btnFolderOpen_Click;
            // 
            // tmrClose
            // 
            tmrClose.Interval = 60000;
            tmrClose.Tick += tmrClose_Tick;
            // 
            // btnClose
            // 
            resources.ApplyResources(btnClose, "btnClose");
            btnClose.Name = "btnClose";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // lvClipboardFormats
            // 
            resources.ApplyResources(lvClipboardFormats, "lvClipboardFormats");
            lvClipboardFormats.AutoFillColumn = true;
            lvClipboardFormats.AutoFillColumnIndex = 1;
            lvClipboardFormats.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { chDescription, chFormat });
            lvClipboardFormats.FullRowSelect = true;
            lvClipboardFormats.GridLines = true;
            lvClipboardFormats.Name = "lvClipboardFormats";
            lvClipboardFormats.UseCompatibleStateImageBehavior = false;
            lvClipboardFormats.View = System.Windows.Forms.View.Details;
            lvClipboardFormats.MouseDoubleClick += lvClipboardFormats_MouseDoubleClick;
            // 
            // chDescription
            // 
            resources.ApplyResources(chDescription, "chDescription");
            // 
            // chFormat
            // 
            resources.ApplyResources(chFormat, "chFormat");
            // 
            // AfterUploadForm
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            BackColor = System.Drawing.SystemColors.Window;
            Controls.Add(lvClipboardFormats);
            Controls.Add(btnClose);
            Controls.Add(btnOpenLink);
            Controls.Add(btnOpenFile);
            Controls.Add(btnOpenFolder);
            Controls.Add(btnCopyLink);
            Controls.Add(btnCopyImage);
            Controls.Add(pbPreview);
            Name = "AfterUploadForm";
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private HelpersLib.MyPictureBox pbPreview;
        private System.Windows.Forms.Timer tmrClose;
        private System.Windows.Forms.Button btnOpenFolder;
        private System.Windows.Forms.Button btnCopyImage;
        private System.Windows.Forms.Button btnOpenLink;
        private System.Windows.Forms.Button btnCopyLink;
        private System.Windows.Forms.Button btnOpenFile;
        private System.Windows.Forms.Button btnClose;
        private HelpersLib.MyListView lvClipboardFormats;
        private System.Windows.Forms.ColumnHeader chDescription;
        private System.Windows.Forms.ColumnHeader chFormat;
    }
}