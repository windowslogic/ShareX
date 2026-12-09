namespace ShareX
{
    partial class BeforeUploadForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BeforeUploadForm));
            btnOK = new System.Windows.Forms.Button();
            btnCancel = new System.Windows.Forms.Button();
            lblTitle = new System.Windows.Forms.Label();
            pbPreview = new ShareX.HelpersLib.MyPictureBox();
            ucBeforeUpload = new BeforeUploadControl();
            SuspendLayout();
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
            // lblTitle
            // 
            resources.ApplyResources(lblTitle, "lblTitle");
            lblTitle.Name = "lblTitle";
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
            // ucBeforeUpload
            // 
            resources.ApplyResources(ucBeforeUpload, "ucBeforeUpload");
            ucBeforeUpload.Name = "ucBeforeUpload";
            // 
            // BeforeUploadForm
            // 
            AcceptButton = btnOK;
            resources.ApplyResources(this, "$this");
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            BackColor = System.Drawing.SystemColors.Window;
            Controls.Add(pbPreview);
            Controls.Add(lblTitle);
            Controls.Add(btnCancel);
            Controls.Add(btnOK);
            Controls.Add(ucBeforeUpload);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "BeforeUploadForm";
            SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            TopMost = true;
            Shown += BeforeUploadForm_Shown;
            ResumeLayout(false);

        }

        #endregion

        private BeforeUploadControl ucBeforeUpload;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblTitle;
        private HelpersLib.MyPictureBox pbPreview;
    }
}