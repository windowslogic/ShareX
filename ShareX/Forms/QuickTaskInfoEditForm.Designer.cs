namespace ShareX
{
    partial class QuickTaskInfoEditForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(QuickTaskInfoEditForm));
            mbAfterCaptureTasks = new ShareX.HelpersLib.MenuButton();
            cmsAfterCapture = new System.Windows.Forms.ContextMenuStrip(components);
            mbAfterUploadTasks = new ShareX.HelpersLib.MenuButton();
            cmsAfterUpload = new System.Windows.Forms.ContextMenuStrip(components);
            lblAfterCaptureTasks = new System.Windows.Forms.Label();
            lblAfterUploadTasks = new System.Windows.Forms.Label();
            lblName = new System.Windows.Forms.Label();
            txtName = new System.Windows.Forms.TextBox();
            btnOK = new System.Windows.Forms.Button();
            SuspendLayout();
            // 
            // mbAfterCaptureTasks
            // 
            resources.ApplyResources(mbAfterCaptureTasks, "mbAfterCaptureTasks");
            mbAfterCaptureTasks.Menu = cmsAfterCapture;
            mbAfterCaptureTasks.Name = "mbAfterCaptureTasks";
            mbAfterCaptureTasks.UseVisualStyleBackColor = true;
            // 
            // cmsAfterCapture
            // 
            cmsAfterCapture.Name = "cmsAfterCapture";
            resources.ApplyResources(cmsAfterCapture, "cmsAfterCapture");
            // 
            // mbAfterUploadTasks
            // 
            resources.ApplyResources(mbAfterUploadTasks, "mbAfterUploadTasks");
            mbAfterUploadTasks.Menu = cmsAfterUpload;
            mbAfterUploadTasks.Name = "mbAfterUploadTasks";
            mbAfterUploadTasks.UseVisualStyleBackColor = true;
            // 
            // cmsAfterUpload
            // 
            cmsAfterUpload.Name = "cmsAfterUpload";
            resources.ApplyResources(cmsAfterUpload, "cmsAfterUpload");
            // 
            // lblAfterCaptureTasks
            // 
            resources.ApplyResources(lblAfterCaptureTasks, "lblAfterCaptureTasks");
            lblAfterCaptureTasks.Name = "lblAfterCaptureTasks";
            // 
            // lblAfterUploadTasks
            // 
            resources.ApplyResources(lblAfterUploadTasks, "lblAfterUploadTasks");
            lblAfterUploadTasks.Name = "lblAfterUploadTasks";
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
            // btnOK
            // 
            resources.ApplyResources(btnOK, "btnOK");
            btnOK.Name = "btnOK";
            btnOK.UseVisualStyleBackColor = true;
            btnOK.Click += btnOK_Click;
            // 
            // QuickTaskInfoEditForm
            // 
            AcceptButton = btnOK;
            resources.ApplyResources(this, "$this");
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.SystemColors.Window;
            Controls.Add(btnOK);
            Controls.Add(txtName);
            Controls.Add(lblName);
            Controls.Add(lblAfterUploadTasks);
            Controls.Add(lblAfterCaptureTasks);
            Controls.Add(mbAfterUploadTasks);
            Controls.Add(mbAfterCaptureTasks);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "QuickTaskInfoEditForm";
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private HelpersLib.MenuButton mbAfterCaptureTasks;
        private HelpersLib.MenuButton mbAfterUploadTasks;
        private System.Windows.Forms.ContextMenuStrip cmsAfterCapture;
        private System.Windows.Forms.ContextMenuStrip cmsAfterUpload;
        private System.Windows.Forms.Label lblAfterCaptureTasks;
        private System.Windows.Forms.Label lblAfterUploadTasks;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Button btnOK;
    }
}