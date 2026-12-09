namespace ShareX.ScreenCaptureLib
{
    partial class ScrollingCaptureOptionsForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ScrollingCaptureOptionsForm));
            lblStartDelay = new System.Windows.Forms.Label();
            nudStartDelay = new System.Windows.Forms.NumericUpDown();
            lblScrollDelay = new System.Windows.Forms.Label();
            nudScrollDelay = new System.Windows.Forms.NumericUpDown();
            cbAutoScrollTop = new System.Windows.Forms.CheckBox();
            lblScrollAmount = new System.Windows.Forms.Label();
            nudScrollAmount = new System.Windows.Forms.NumericUpDown();
            cbAutoUpload = new System.Windows.Forms.CheckBox();
            lblStartDelayHint = new System.Windows.Forms.Label();
            lblScrollDelayHint = new System.Windows.Forms.Label();
            lblScrollAmountHint = new System.Windows.Forms.Label();
            btnOK = new System.Windows.Forms.Button();
            btnCancel = new System.Windows.Forms.Button();
            cbShowRegion = new System.Windows.Forms.CheckBox();
            cbAutoIgnoreBottomEdge = new System.Windows.Forms.CheckBox();
            cbScrollMethod = new System.Windows.Forms.ComboBox();
            lblScrollMethod = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)nudStartDelay).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudScrollDelay).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudScrollAmount).BeginInit();
            SuspendLayout();
            // 
            // lblStartDelay
            // 
            resources.ApplyResources(lblStartDelay, "lblStartDelay");
            lblStartDelay.Name = "lblStartDelay";
            // 
            // nudStartDelay
            // 
            nudStartDelay.Increment = new decimal(new int[] { 100, 0, 0, 0 });
            resources.ApplyResources(nudStartDelay, "nudStartDelay");
            nudStartDelay.Maximum = new decimal(new int[] { 5000, 0, 0, 0 });
            nudStartDelay.Minimum = new decimal(new int[] { 100, 0, 0, 0 });
            nudStartDelay.Name = "nudStartDelay";
            nudStartDelay.Value = new decimal(new int[] { 500, 0, 0, 0 });
            // 
            // lblScrollDelay
            // 
            resources.ApplyResources(lblScrollDelay, "lblScrollDelay");
            lblScrollDelay.Name = "lblScrollDelay";
            // 
            // nudScrollDelay
            // 
            nudScrollDelay.Increment = new decimal(new int[] { 100, 0, 0, 0 });
            resources.ApplyResources(nudScrollDelay, "nudScrollDelay");
            nudScrollDelay.Maximum = new decimal(new int[] { 5000, 0, 0, 0 });
            nudScrollDelay.Minimum = new decimal(new int[] { 100, 0, 0, 0 });
            nudScrollDelay.Name = "nudScrollDelay";
            nudScrollDelay.Value = new decimal(new int[] { 500, 0, 0, 0 });
            // 
            // cbAutoScrollTop
            // 
            resources.ApplyResources(cbAutoScrollTop, "cbAutoScrollTop");
            cbAutoScrollTop.Name = "cbAutoScrollTop";
            cbAutoScrollTop.UseVisualStyleBackColor = true;
            // 
            // lblScrollAmount
            // 
            resources.ApplyResources(lblScrollAmount, "lblScrollAmount");
            lblScrollAmount.Name = "lblScrollAmount";
            // 
            // nudScrollAmount
            // 
            resources.ApplyResources(nudScrollAmount, "nudScrollAmount");
            nudScrollAmount.Maximum = new decimal(new int[] { 6, 0, 0, 0 });
            nudScrollAmount.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudScrollAmount.Name = "nudScrollAmount";
            nudScrollAmount.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // cbAutoUpload
            // 
            resources.ApplyResources(cbAutoUpload, "cbAutoUpload");
            cbAutoUpload.Name = "cbAutoUpload";
            cbAutoUpload.UseVisualStyleBackColor = true;
            // 
            // lblStartDelayHint
            // 
            resources.ApplyResources(lblStartDelayHint, "lblStartDelayHint");
            lblStartDelayHint.Name = "lblStartDelayHint";
            // 
            // lblScrollDelayHint
            // 
            resources.ApplyResources(lblScrollDelayHint, "lblScrollDelayHint");
            lblScrollDelayHint.Name = "lblScrollDelayHint";
            // 
            // lblScrollAmountHint
            // 
            resources.ApplyResources(lblScrollAmountHint, "lblScrollAmountHint");
            lblScrollAmountHint.Name = "lblScrollAmountHint";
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
            // cbShowRegion
            // 
            resources.ApplyResources(cbShowRegion, "cbShowRegion");
            cbShowRegion.Name = "cbShowRegion";
            cbShowRegion.UseVisualStyleBackColor = true;
            // 
            // cbAutoIgnoreBottomEdge
            // 
            resources.ApplyResources(cbAutoIgnoreBottomEdge, "cbAutoIgnoreBottomEdge");
            cbAutoIgnoreBottomEdge.Name = "cbAutoIgnoreBottomEdge";
            cbAutoIgnoreBottomEdge.UseVisualStyleBackColor = true;
            // 
            // cbScrollMethod
            // 
            cbScrollMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cbScrollMethod.FormattingEnabled = true;
            resources.ApplyResources(cbScrollMethod, "cbScrollMethod");
            cbScrollMethod.Name = "cbScrollMethod";
            cbScrollMethod.SelectedIndexChanged += cbScrollMethod_SelectedIndexChanged;
            // 
            // lblScrollMethod
            // 
            resources.ApplyResources(lblScrollMethod, "lblScrollMethod");
            lblScrollMethod.Name = "lblScrollMethod";
            // 
            // ScrollingCaptureOptionsForm
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            Controls.Add(lblScrollMethod);
            Controls.Add(cbScrollMethod);
            Controls.Add(cbAutoIgnoreBottomEdge);
            Controls.Add(cbShowRegion);
            Controls.Add(btnCancel);
            Controls.Add(btnOK);
            Controls.Add(lblScrollAmountHint);
            Controls.Add(lblScrollDelayHint);
            Controls.Add(lblStartDelayHint);
            Controls.Add(cbAutoUpload);
            Controls.Add(nudScrollAmount);
            Controls.Add(lblScrollAmount);
            Controls.Add(cbAutoScrollTop);
            Controls.Add(nudScrollDelay);
            Controls.Add(lblScrollDelay);
            Controls.Add(nudStartDelay);
            Controls.Add(lblStartDelay);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "ScrollingCaptureOptionsForm";
            ((System.ComponentModel.ISupportInitialize)nudStartDelay).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudScrollDelay).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudScrollAmount).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblStartDelay;
        private System.Windows.Forms.NumericUpDown nudStartDelay;
        private System.Windows.Forms.Label lblScrollDelay;
        private System.Windows.Forms.NumericUpDown nudScrollDelay;
        private System.Windows.Forms.CheckBox cbAutoScrollTop;
        private System.Windows.Forms.Label lblScrollAmount;
        private System.Windows.Forms.NumericUpDown nudScrollAmount;
        private System.Windows.Forms.CheckBox cbAutoUpload;
        private System.Windows.Forms.Label lblStartDelayHint;
        private System.Windows.Forms.Label lblScrollDelayHint;
        private System.Windows.Forms.Label lblScrollAmountHint;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.CheckBox cbShowRegion;
        private System.Windows.Forms.CheckBox cbAutoIgnoreBottomEdge;
        private System.Windows.Forms.ComboBox cbScrollMethod;
        private System.Windows.Forms.Label lblScrollMethod;
    }
}