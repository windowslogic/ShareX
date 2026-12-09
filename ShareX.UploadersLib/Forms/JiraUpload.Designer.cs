namespace ShareX.UploadersLib
{
    partial class JiraUpload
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(JiraUpload));
            lblIssueId = new System.Windows.Forms.Label();
            txtIssueId = new System.Windows.Forms.TextBox();
            lblSummary = new System.Windows.Forms.Label();
            btnUpload = new System.Windows.Forms.Button();
            btnCancel = new System.Windows.Forms.Button();
            gpSummary = new System.Windows.Forms.GroupBox();
            gpSummary.SuspendLayout();
            SuspendLayout();
            // 
            // lblIssueId
            // 
            resources.ApplyResources(lblIssueId, "lblIssueId");
            lblIssueId.Name = "lblIssueId";
            // 
            // txtIssueId
            // 
            resources.ApplyResources(txtIssueId, "txtIssueId");
            txtIssueId.Name = "txtIssueId";
            txtIssueId.TextChanged += txtIssueId_TextChanged;
            // 
            // lblSummary
            // 
            resources.ApplyResources(lblSummary, "lblSummary");
            lblSummary.Name = "lblSummary";
            // 
            // btnUpload
            // 
            resources.ApplyResources(btnUpload, "btnUpload");
            btnUpload.Name = "btnUpload";
            btnUpload.UseVisualStyleBackColor = true;
            btnUpload.Click += btnSend_Click;
            // 
            // btnCancel
            // 
            resources.ApplyResources(btnCancel, "btnCancel");
            btnCancel.Name = "btnCancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // gpSummary
            // 
            resources.ApplyResources(gpSummary, "gpSummary");
            gpSummary.Controls.Add(lblSummary);
            gpSummary.Name = "gpSummary";
            gpSummary.TabStop = false;
            // 
            // JiraUpload
            // 
            AcceptButton = btnUpload;
            resources.ApplyResources(this, "$this");
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            BackColor = System.Drawing.SystemColors.Window;
            Controls.Add(txtIssueId);
            Controls.Add(lblIssueId);
            Controls.Add(gpSummary);
            Controls.Add(btnCancel);
            Controls.Add(btnUpload);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "JiraUpload";
            Load += JiraUpload_Load;
            gpSummary.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblIssueId;
        private System.Windows.Forms.Label lblSummary;
        private System.Windows.Forms.Button btnUpload;
        private System.Windows.Forms.TextBox txtIssueId;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.GroupBox gpSummary;
    }
}