namespace ShareX.ScreenCaptureLib
{
    partial class NewImageForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(NewImageForm));
            lblHeightPixels = new System.Windows.Forms.Label();
            lblWidthPixels = new System.Windows.Forms.Label();
            lblHeight = new System.Windows.Forms.Label();
            lblWidth = new System.Windows.Forms.Label();
            nudHeight = new System.Windows.Forms.NumericUpDown();
            nudWidth = new System.Windows.Forms.NumericUpDown();
            cbTransparent = new System.Windows.Forms.CheckBox();
            btnChangeColor = new ShareX.HelpersLib.ColorButton();
            btnOK = new System.Windows.Forms.Button();
            btnCancel = new System.Windows.Forms.Button();
            gbBackgroundColor = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)nudHeight).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudWidth).BeginInit();
            gbBackgroundColor.SuspendLayout();
            SuspendLayout();
            // 
            // lblHeightPixels
            // 
            resources.ApplyResources(lblHeightPixels, "lblHeightPixels");
            lblHeightPixels.Name = "lblHeightPixels";
            // 
            // lblWidthPixels
            // 
            resources.ApplyResources(lblWidthPixels, "lblWidthPixels");
            lblWidthPixels.Name = "lblWidthPixels";
            // 
            // lblHeight
            // 
            resources.ApplyResources(lblHeight, "lblHeight");
            lblHeight.Name = "lblHeight";
            // 
            // lblWidth
            // 
            resources.ApplyResources(lblWidth, "lblWidth");
            lblWidth.Name = "lblWidth";
            // 
            // nudHeight
            // 
            resources.ApplyResources(nudHeight, "nudHeight");
            nudHeight.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            nudHeight.Name = "nudHeight";
            nudHeight.Value = new decimal(new int[] { 512, 0, 0, 0 });
            // 
            // nudWidth
            // 
            resources.ApplyResources(nudWidth, "nudWidth");
            nudWidth.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            nudWidth.Name = "nudWidth";
            nudWidth.Value = new decimal(new int[] { 512, 0, 0, 0 });
            // 
            // cbTransparent
            // 
            resources.ApplyResources(cbTransparent, "cbTransparent");
            cbTransparent.Name = "cbTransparent";
            cbTransparent.UseVisualStyleBackColor = true;
            cbTransparent.CheckedChanged += cbTransparent_CheckedChanged;
            // 
            // btnChangeColor
            // 
            btnChangeColor.Color = System.Drawing.Color.Empty;
            btnChangeColor.ColorPickerOptions = null;
            resources.ApplyResources(btnChangeColor, "btnChangeColor");
            btnChangeColor.Name = "btnChangeColor";
            btnChangeColor.UseVisualStyleBackColor = true;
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
            // gbBackgroundColor
            // 
            gbBackgroundColor.Controls.Add(cbTransparent);
            gbBackgroundColor.Controls.Add(btnChangeColor);
            resources.ApplyResources(gbBackgroundColor, "gbBackgroundColor");
            gbBackgroundColor.Name = "gbBackgroundColor";
            gbBackgroundColor.TabStop = false;
            // 
            // NewImageForm
            // 
            AcceptButton = btnOK;
            resources.ApplyResources(this, "$this");
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.SystemColors.Window;
            Controls.Add(gbBackgroundColor);
            Controls.Add(btnCancel);
            Controls.Add(btnOK);
            Controls.Add(lblHeightPixels);
            Controls.Add(lblWidthPixels);
            Controls.Add(lblHeight);
            Controls.Add(lblWidth);
            Controls.Add(nudHeight);
            Controls.Add(nudWidth);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "NewImageForm";
            ((System.ComponentModel.ISupportInitialize)nudHeight).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudWidth).EndInit();
            gbBackgroundColor.ResumeLayout(false);
            gbBackgroundColor.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblHeightPixels;
        private System.Windows.Forms.Label lblWidthPixels;
        private System.Windows.Forms.Label lblHeight;
        private System.Windows.Forms.Label lblWidth;
        private System.Windows.Forms.NumericUpDown nudHeight;
        private System.Windows.Forms.NumericUpDown nudWidth;
        private System.Windows.Forms.CheckBox cbTransparent;
        private HelpersLib.ColorButton btnChangeColor;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.GroupBox gbBackgroundColor;
    }
}