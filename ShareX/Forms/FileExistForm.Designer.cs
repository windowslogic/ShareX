namespace ShareX
{
    partial class FileExistForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FileExistForm));
            lblTitle = new System.Windows.Forms.Label();
            btnOverwrite = new System.Windows.Forms.Button();
            btnCancel = new System.Windows.Forms.Button();
            btnUniqueName = new System.Windows.Forms.Button();
            btnNewName = new System.Windows.Forms.Button();
            txtNewName = new System.Windows.Forms.TextBox();
            SuspendLayout();
            // 
            // lblTitle
            // 
            resources.ApplyResources(lblTitle, "lblTitle");
            lblTitle.Name = "lblTitle";
            // 
            // btnOverwrite
            // 
            resources.ApplyResources(btnOverwrite, "btnOverwrite");
            btnOverwrite.Name = "btnOverwrite";
            btnOverwrite.UseVisualStyleBackColor = true;
            btnOverwrite.Click += btnOverwrite_Click;
            // 
            // btnCancel
            // 
            resources.ApplyResources(btnCancel, "btnCancel");
            btnCancel.Name = "btnCancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnUniqueName
            // 
            resources.ApplyResources(btnUniqueName, "btnUniqueName");
            btnUniqueName.Name = "btnUniqueName";
            btnUniqueName.UseVisualStyleBackColor = true;
            btnUniqueName.Click += btnUniqueName_Click;
            // 
            // btnNewName
            // 
            resources.ApplyResources(btnNewName, "btnNewName");
            btnNewName.Name = "btnNewName";
            btnNewName.UseVisualStyleBackColor = true;
            btnNewName.Click += btnNewName_Click;
            // 
            // txtNewName
            // 
            resources.ApplyResources(txtNewName, "txtNewName");
            txtNewName.Name = "txtNewName";
            txtNewName.TextChanged += txtNewName_TextChanged;
            txtNewName.KeyDown += txtNewName_KeyDown;
            txtNewName.KeyUp += txtNewName_KeyUp;
            // 
            // FileExistForm
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            BackColor = System.Drawing.SystemColors.Window;
            Controls.Add(txtNewName);
            Controls.Add(btnNewName);
            Controls.Add(btnUniqueName);
            Controls.Add(btnCancel);
            Controls.Add(btnOverwrite);
            Controls.Add(lblTitle);
            MaximizeBox = false;
            Name = "FileExistForm";
            TopMost = true;
            Shown += FileExistForm_Shown;
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnOverwrite;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnUniqueName;
        private System.Windows.Forms.Button btnNewName;
        private System.Windows.Forms.TextBox txtNewName;
    }
}