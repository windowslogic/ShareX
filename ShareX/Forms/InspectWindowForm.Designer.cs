
namespace ShareX
{
    partial class InspectWindowForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(InspectWindowForm));
            rtbInfo = new System.Windows.Forms.RichTextBox();
            pInfo = new System.Windows.Forms.Panel();
            btnInspectWindow = new System.Windows.Forms.Button();
            btnInspectControl = new System.Windows.Forms.Button();
            btnRefresh = new System.Windows.Forms.Button();
            cmsWindowList = new System.Windows.Forms.ContextMenuStrip(components);
            cbTopMost = new System.Windows.Forms.CheckBox();
            lblOpacity = new System.Windows.Forms.Label();
            nudOpacity = new System.Windows.Forms.NumericUpDown();
            lblOpacityTip = new System.Windows.Forms.Label();
            mbWindowList = new ShareX.HelpersLib.MenuButton();
            pInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudOpacity).BeginInit();
            SuspendLayout();
            // 
            // rtbInfo
            // 
            rtbInfo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            rtbInfo.DetectUrls = false;
            resources.ApplyResources(rtbInfo, "rtbInfo");
            rtbInfo.Name = "rtbInfo";
            rtbInfo.ReadOnly = true;
            // 
            // pInfo
            // 
            resources.ApplyResources(pInfo, "pInfo");
            pInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pInfo.Controls.Add(rtbInfo);
            pInfo.Name = "pInfo";
            // 
            // btnInspectWindow
            // 
            resources.ApplyResources(btnInspectWindow, "btnInspectWindow");
            btnInspectWindow.Name = "btnInspectWindow";
            btnInspectWindow.UseVisualStyleBackColor = true;
            btnInspectWindow.Click += btnInspectWindow_Click;
            // 
            // btnInspectControl
            // 
            resources.ApplyResources(btnInspectControl, "btnInspectControl");
            btnInspectControl.Name = "btnInspectControl";
            btnInspectControl.UseVisualStyleBackColor = true;
            btnInspectControl.Click += btnInspectControl_Click;
            // 
            // btnRefresh
            // 
            resources.ApplyResources(btnRefresh, "btnRefresh");
            btnRefresh.Name = "btnRefresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // cmsWindowList
            // 
            cmsWindowList.Name = "cmsWindowList";
            resources.ApplyResources(cmsWindowList, "cmsWindowList");
            // 
            // cbTopMost
            // 
            resources.ApplyResources(cbTopMost, "cbTopMost");
            cbTopMost.Name = "cbTopMost";
            cbTopMost.UseVisualStyleBackColor = true;
            cbTopMost.CheckedChanged += cbTopMost_CheckedChanged;
            // 
            // lblOpacity
            // 
            resources.ApplyResources(lblOpacity, "lblOpacity");
            lblOpacity.Name = "lblOpacity";
            // 
            // nudOpacity
            // 
            nudOpacity.Increment = new decimal(new int[] { 10, 0, 0, 0 });
            resources.ApplyResources(nudOpacity, "nudOpacity");
            nudOpacity.Minimum = new decimal(new int[] { 10, 0, 0, 0 });
            nudOpacity.Name = "nudOpacity";
            nudOpacity.Value = new decimal(new int[] { 100, 0, 0, 0 });
            nudOpacity.ValueChanged += nudOpacity_ValueChanged;
            // 
            // lblOpacityTip
            // 
            resources.ApplyResources(lblOpacityTip, "lblOpacityTip");
            lblOpacityTip.Name = "lblOpacityTip";
            // 
            // mbWindowList
            // 
            resources.ApplyResources(mbWindowList, "mbWindowList");
            mbWindowList.Menu = cmsWindowList;
            mbWindowList.Name = "mbWindowList";
            mbWindowList.UseVisualStyleBackColor = true;
            mbWindowList.MouseDown += mbWindowList_MouseDown;
            // 
            // InspectWindowForm
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            Controls.Add(lblOpacityTip);
            Controls.Add(nudOpacity);
            Controls.Add(lblOpacity);
            Controls.Add(cbTopMost);
            Controls.Add(mbWindowList);
            Controls.Add(btnRefresh);
            Controls.Add(btnInspectControl);
            Controls.Add(btnInspectWindow);
            Controls.Add(pInfo);
            Name = "InspectWindowForm";
            pInfo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)nudOpacity).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RichTextBox rtbInfo;
        private System.Windows.Forms.Panel pInfo;
        private System.Windows.Forms.Button btnInspectWindow;
        private System.Windows.Forms.Button btnInspectControl;
        private System.Windows.Forms.Button btnRefresh;
        private HelpersLib.MenuButton mbWindowList;
        private System.Windows.Forms.ContextMenuStrip cmsWindowList;
        private System.Windows.Forms.CheckBox cbTopMost;
        private System.Windows.Forms.Label lblOpacity;
        private System.Windows.Forms.NumericUpDown nudOpacity;
        private System.Windows.Forms.Label lblOpacityTip;
    }
}