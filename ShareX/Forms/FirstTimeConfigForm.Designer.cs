namespace ShareX
{
    partial class FirstTimeConfigForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FirstTimeConfigForm));
            cbRunStartup = new System.Windows.Forms.CheckBox();
            cbShellContextMenuButton = new System.Windows.Forms.CheckBox();
            cbSendToMenu = new System.Windows.Forms.CheckBox();
            cbSteamInApp = new System.Windows.Forms.CheckBox();
            btnOK = new System.Windows.Forms.Button();
            lblNote = new System.Windows.Forms.Label();
            lblTitle = new System.Windows.Forms.Label();
            SuspendLayout();
            // 
            // cbRunStartup
            // 
            resources.ApplyResources(cbRunStartup, "cbRunStartup");
            cbRunStartup.Name = "cbRunStartup";
            cbRunStartup.UseVisualStyleBackColor = false;
            cbRunStartup.CheckedChanged += cbRunStartup_CheckedChanged;
            // 
            // cbShellContextMenuButton
            // 
            resources.ApplyResources(cbShellContextMenuButton, "cbShellContextMenuButton");
            cbShellContextMenuButton.Name = "cbShellContextMenuButton";
            cbShellContextMenuButton.UseVisualStyleBackColor = false;
            cbShellContextMenuButton.CheckedChanged += cbShellContextMenuButton_CheckedChanged;
            // 
            // cbSendToMenu
            // 
            resources.ApplyResources(cbSendToMenu, "cbSendToMenu");
            cbSendToMenu.Name = "cbSendToMenu";
            cbSendToMenu.UseVisualStyleBackColor = false;
            cbSendToMenu.CheckedChanged += cbSendToMenu_CheckedChanged;
            // 
            // cbSteamInApp
            // 
            resources.ApplyResources(cbSteamInApp, "cbSteamInApp");
            cbSteamInApp.Name = "cbSteamInApp";
            cbSteamInApp.UseVisualStyleBackColor = false;
            cbSteamInApp.CheckedChanged += cbSteamInApp_CheckedChanged;
            // 
            // btnOK
            // 
            resources.ApplyResources(btnOK, "btnOK");
            btnOK.Name = "btnOK";
            btnOK.MouseClick += btnOK_MouseClick;
            // 
            // lblNote
            // 
            resources.ApplyResources(lblNote, "lblNote");
            lblNote.Name = "lblNote";
            // 
            // lblTitle
            // 
            resources.ApplyResources(lblTitle, "lblTitle");
            lblTitle.Name = "lblTitle";
            // 
            // FirstTimeConfigForm
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            Controls.Add(lblTitle);
            Controls.Add(lblNote);
            Controls.Add(btnOK);
            Controls.Add(cbSteamInApp);
            Controls.Add(cbSendToMenu);
            Controls.Add(cbShellContextMenuButton);
            Controls.Add(cbRunStartup);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FirstTimeConfigForm";
            TopMost = true;
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.CheckBox cbRunStartup;
        private System.Windows.Forms.CheckBox cbShellContextMenuButton;
        private System.Windows.Forms.CheckBox cbSendToMenu;
        private System.Windows.Forms.CheckBox cbSteamInApp;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Label lblNote;
        private System.Windows.Forms.Label lblTitle;
    }
}