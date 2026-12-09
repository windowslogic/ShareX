namespace ShareX.ScreenCaptureLib
{
    partial class StickerPackForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StickerPackForm));
            lblFolder = new System.Windows.Forms.Label();
            txtFolder = new System.Windows.Forms.TextBox();
            lblName = new System.Windows.Forms.Label();
            txtName = new System.Windows.Forms.TextBox();
            cbStickers = new System.Windows.Forms.ComboBox();
            btnAdd = new System.Windows.Forms.Button();
            btnRemove = new System.Windows.Forms.Button();
            btnFolderBrowse = new System.Windows.Forms.Button();
            SuspendLayout();
            // 
            // lblFolder
            // 
            resources.ApplyResources(lblFolder, "lblFolder");
            lblFolder.Name = "lblFolder";
            // 
            // txtFolder
            // 
            resources.ApplyResources(txtFolder, "txtFolder");
            txtFolder.Name = "txtFolder";
            txtFolder.TextChanged += txtFolder_TextChanged;
            // 
            // lblName
            // 
            resources.ApplyResources(lblName, "lblName");
            lblName.Name = "lblName";
            // 
            // txtName
            // 
            resources.ApplyResources(txtName, "txtName");
            txtName.Name = "txtName";
            txtName.TextChanged += txtName_TextChanged;
            // 
            // cbStickers
            // 
            cbStickers.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cbStickers.FormattingEnabled = true;
            resources.ApplyResources(cbStickers, "cbStickers");
            cbStickers.Name = "cbStickers";
            cbStickers.SelectedIndexChanged += cbStickers_SelectedIndexChanged;
            // 
            // btnAdd
            // 
            resources.ApplyResources(btnAdd, "btnAdd");
            btnAdd.Name = "btnAdd";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnRemove
            // 
            resources.ApplyResources(btnRemove, "btnRemove");
            btnRemove.Name = "btnRemove";
            btnRemove.UseVisualStyleBackColor = true;
            btnRemove.Click += btnRemove_Click;
            // 
            // btnFolderBrowse
            // 
            resources.ApplyResources(btnFolderBrowse, "btnFolderBrowse");
            btnFolderBrowse.Name = "btnFolderBrowse";
            btnFolderBrowse.UseVisualStyleBackColor = true;
            btnFolderBrowse.Click += btnFolderBrowse_Click;
            // 
            // StickerPackForm
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            Controls.Add(btnFolderBrowse);
            Controls.Add(btnRemove);
            Controls.Add(btnAdd);
            Controls.Add(cbStickers);
            Controls.Add(txtName);
            Controls.Add(lblName);
            Controls.Add(txtFolder);
            Controls.Add(lblFolder);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "StickerPackForm";
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblFolder;
        private System.Windows.Forms.TextBox txtFolder;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.ComboBox cbStickers;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.Button btnFolderBrowse;
    }
}