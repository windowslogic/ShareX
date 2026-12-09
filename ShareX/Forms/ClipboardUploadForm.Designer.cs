namespace ShareX
{
    partial class ClipboardUploadForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ClipboardUploadForm));
            lblQuestion = new System.Windows.Forms.Label();
            btnCancel = new System.Windows.Forms.Button();
            txtClipboard = new System.Windows.Forms.TextBox();
            lbClipboard = new System.Windows.Forms.ListBox();
            cbDontShowThisWindow = new System.Windows.Forms.CheckBox();
            pbClipboard = new ShareX.HelpersLib.MyPictureBox();
            btnUpload = new System.Windows.Forms.Button();
            SuspendLayout();
            // 
            // lblQuestion
            // 
            lblQuestion.BackColor = System.Drawing.Color.RoyalBlue;
            resources.ApplyResources(lblQuestion, "lblQuestion");
            lblQuestion.ForeColor = System.Drawing.Color.White;
            lblQuestion.Name = "lblQuestion";
            // 
            // btnCancel
            // 
            resources.ApplyResources(btnCancel, "btnCancel");
            btnCancel.Name = "btnCancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // txtClipboard
            // 
            resources.ApplyResources(txtClipboard, "txtClipboard");
            txtClipboard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtClipboard.Name = "txtClipboard";
            txtClipboard.ReadOnly = true;
            // 
            // lbClipboard
            // 
            resources.ApplyResources(lbClipboard, "lbClipboard");
            lbClipboard.FormattingEnabled = true;
            lbClipboard.Name = "lbClipboard";
            // 
            // cbDontShowThisWindow
            // 
            resources.ApplyResources(cbDontShowThisWindow, "cbDontShowThisWindow");
            cbDontShowThisWindow.Name = "cbDontShowThisWindow";
            cbDontShowThisWindow.UseVisualStyleBackColor = true;
            cbDontShowThisWindow.CheckedChanged += cbDontShowThisWindow_CheckedChanged;
            // 
            // pbClipboard
            // 
            resources.ApplyResources(pbClipboard, "pbClipboard");
            pbClipboard.BackColor = System.Drawing.SystemColors.Window;
            pbClipboard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pbClipboard.DrawCheckeredBackground = true;
            pbClipboard.FullscreenOnClick = true;
            pbClipboard.Name = "pbClipboard";
            pbClipboard.PictureBoxBackColor = System.Drawing.SystemColors.Window;
            pbClipboard.ShowImageSizeLabel = true;
            // 
            // btnUpload
            // 
            resources.ApplyResources(btnUpload, "btnUpload");
            btnUpload.Name = "btnUpload";
            btnUpload.UseVisualStyleBackColor = true;
            btnUpload.Click += btnUpload_Click;
            // 
            // ClipboardUploadForm
            // 
            AcceptButton = btnUpload;
            resources.ApplyResources(this, "$this");
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            BackColor = System.Drawing.SystemColors.Window;
            Controls.Add(btnUpload);
            Controls.Add(pbClipboard);
            Controls.Add(cbDontShowThisWindow);
            Controls.Add(btnCancel);
            Controls.Add(lblQuestion);
            Controls.Add(txtClipboard);
            Controls.Add(lbClipboard);
            Name = "ClipboardUploadForm";
            SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            FormClosed += ClipboardUploadForm_FormClosed;
            Shown += ClipboardContentViewer_Shown;
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblQuestion;
        private System.Windows.Forms.Button btnCancel;
        public System.Windows.Forms.TextBox txtClipboard;
        private System.Windows.Forms.ListBox lbClipboard;
        private System.Windows.Forms.CheckBox cbDontShowThisWindow;
        private HelpersLib.MyPictureBox pbClipboard;
        private System.Windows.Forms.Button btnUpload;
    }
}