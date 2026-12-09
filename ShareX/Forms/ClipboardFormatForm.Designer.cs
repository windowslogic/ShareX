namespace ShareX
{
    partial class ClipboardFormatForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ClipboardFormatForm));
            txtFormat = new System.Windows.Forms.TextBox();
            txtDescription = new System.Windows.Forms.TextBox();
            lblFilter = new System.Windows.Forms.Label();
            lblFolderPath = new System.Windows.Forms.Label();
            lblExample = new System.Windows.Forms.Label();
            btnCancel = new System.Windows.Forms.Button();
            btnOK = new System.Windows.Forms.Button();
            SuspendLayout();
            // 
            // txtFormat
            // 
            resources.ApplyResources(txtFormat, "txtFormat");
            txtFormat.Name = "txtFormat";
            // 
            // txtDescription
            // 
            resources.ApplyResources(txtDescription, "txtDescription");
            txtDescription.Name = "txtDescription";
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
            // lblExample
            // 
            resources.ApplyResources(lblExample, "lblExample");
            lblExample.Name = "lblExample";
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
            // ClipboardFormatForm
            // 
            AcceptButton = btnOK;
            resources.ApplyResources(this, "$this");
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            BackColor = System.Drawing.SystemColors.Window;
            Controls.Add(btnCancel);
            Controls.Add(btnOK);
            Controls.Add(lblExample);
            Controls.Add(txtFormat);
            Controls.Add(txtDescription);
            Controls.Add(lblFilter);
            Controls.Add(lblFolderPath);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ClipboardFormatForm";
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtFormat;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Label lblFilter;
        private System.Windows.Forms.Label lblFolderPath;
        private System.Windows.Forms.Label lblExample;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnOK;
    }
}