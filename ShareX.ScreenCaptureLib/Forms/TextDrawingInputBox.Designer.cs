namespace ShareX.ScreenCaptureLib
{
    partial class TextDrawingInputBox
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TextDrawingInputBox));
            txtInput = new System.Windows.Forms.TextBox();
            flpProperties = new System.Windows.Forms.FlowLayoutPanel();
            lblFont = new System.Windows.Forms.Label();
            cbFonts = new System.Windows.Forms.ComboBox();
            lblTextSize = new System.Windows.Forms.Label();
            nudTextSize = new System.Windows.Forms.NumericUpDown();
            btnTextColor = new ShareX.HelpersLib.ColorButton();
            btnGradient = new System.Windows.Forms.Button();
            cbBold = new System.Windows.Forms.CheckBox();
            cbItalic = new System.Windows.Forms.CheckBox();
            cbUnderline = new System.Windows.Forms.CheckBox();
            btnAlignmentHorizontal = new System.Windows.Forms.Button();
            btnAlignmentVertical = new System.Windows.Forms.Button();
            btnOK = new System.Windows.Forms.Button();
            cmsAlignmentHorizontal = new System.Windows.Forms.ContextMenuStrip(components);
            tsmiAlignmentLeft = new System.Windows.Forms.ToolStripMenuItem();
            tsmiAlignmentCenter = new System.Windows.Forms.ToolStripMenuItem();
            tsmiAlignmentRight = new System.Windows.Forms.ToolStripMenuItem();
            cmsAlignmentVertical = new System.Windows.Forms.ContextMenuStrip(components);
            tsmiAlignmentTop = new System.Windows.Forms.ToolStripMenuItem();
            tsmiAlignmentMiddle = new System.Windows.Forms.ToolStripMenuItem();
            tsmiAlignmentBottom = new System.Windows.Forms.ToolStripMenuItem();
            lblTip = new System.Windows.Forms.Label();
            btnCancel = new System.Windows.Forms.Button();
            cmsGradient = new System.Windows.Forms.ContextMenuStrip(components);
            tsmiEnableGradient = new System.Windows.Forms.ToolStripMenuItem();
            tsmiSecondColor = new System.Windows.Forms.ToolStripMenuItem();
            tsmiGradientMode = new System.Windows.Forms.ToolStripMenuItem();
            tsrbmiGradientHorizontal = new ShareX.HelpersLib.ToolStripRadioButtonMenuItem();
            tsrbmiGradientVertical = new ShareX.HelpersLib.ToolStripRadioButtonMenuItem();
            tsrbmiGradientForwardDiagonal = new ShareX.HelpersLib.ToolStripRadioButtonMenuItem();
            tsrbmiGradientBackwardDiagonal = new ShareX.HelpersLib.ToolStripRadioButtonMenuItem();
            ttTextInput = new System.Windows.Forms.ToolTip(components);
            btnSwapEnterKey = new System.Windows.Forms.Button();
            flpProperties.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudTextSize).BeginInit();
            cmsAlignmentHorizontal.SuspendLayout();
            cmsAlignmentVertical.SuspendLayout();
            cmsGradient.SuspendLayout();
            SuspendLayout();
            // 
            // txtInput
            // 
            resources.ApplyResources(txtInput, "txtInput");
            txtInput.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtInput.Name = "txtInput";
            txtInput.KeyDown += txtInput_KeyDown;
            txtInput.KeyUp += txtInput_KeyUp;
            // 
            // flpProperties
            // 
            resources.ApplyResources(flpProperties, "flpProperties");
            flpProperties.Controls.Add(lblFont);
            flpProperties.Controls.Add(cbFonts);
            flpProperties.Controls.Add(lblTextSize);
            flpProperties.Controls.Add(nudTextSize);
            flpProperties.Controls.Add(btnTextColor);
            flpProperties.Controls.Add(btnGradient);
            flpProperties.Controls.Add(cbBold);
            flpProperties.Controls.Add(cbItalic);
            flpProperties.Controls.Add(cbUnderline);
            flpProperties.Controls.Add(btnAlignmentHorizontal);
            flpProperties.Controls.Add(btnAlignmentVertical);
            flpProperties.Name = "flpProperties";
            // 
            // lblFont
            // 
            resources.ApplyResources(lblFont, "lblFont");
            lblFont.Name = "lblFont";
            // 
            // cbFonts
            // 
            resources.ApplyResources(cbFonts, "cbFonts");
            cbFonts.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cbFonts.FormattingEnabled = true;
            cbFonts.Name = "cbFonts";
            cbFonts.SelectedIndexChanged += cbFonts_SelectedIndexChanged;
            // 
            // lblTextSize
            // 
            resources.ApplyResources(lblTextSize, "lblTextSize");
            lblTextSize.Name = "lblTextSize";
            // 
            // nudTextSize
            // 
            resources.ApplyResources(nudTextSize, "nudTextSize");
            nudTextSize.Maximum = new decimal(new int[] { 300, 0, 0, 0 });
            nudTextSize.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            nudTextSize.Name = "nudTextSize";
            nudTextSize.Value = new decimal(new int[] { 10, 0, 0, 0 });
            nudTextSize.ValueChanged += nudTextSize_ValueChanged;
            // 
            // btnTextColor
            // 
            resources.ApplyResources(btnTextColor, "btnTextColor");
            btnTextColor.Color = System.Drawing.Color.Empty;
            btnTextColor.ColorPickerOptions = null;
            btnTextColor.Name = "btnTextColor";
            ttTextInput.SetToolTip(btnTextColor, resources.GetString("btnTextColor.ToolTip"));
            btnTextColor.UseVisualStyleBackColor = true;
            btnTextColor.ColorChanged += btnTextColor_ColorChanged;
            // 
            // btnGradient
            // 
            btnGradient.Image = Properties.Resources.gradient;
            resources.ApplyResources(btnGradient, "btnGradient");
            btnGradient.Name = "btnGradient";
            ttTextInput.SetToolTip(btnGradient, resources.GetString("btnGradient.ToolTip"));
            btnGradient.UseVisualStyleBackColor = true;
            btnGradient.Click += btnGradient_Click;
            // 
            // cbBold
            // 
            resources.ApplyResources(cbBold, "cbBold");
            cbBold.Image = Properties.Resources.edit_bold;
            cbBold.Name = "cbBold";
            ttTextInput.SetToolTip(cbBold, resources.GetString("cbBold.ToolTip"));
            cbBold.UseVisualStyleBackColor = true;
            cbBold.CheckedChanged += cbBold_CheckedChanged;
            // 
            // cbItalic
            // 
            resources.ApplyResources(cbItalic, "cbItalic");
            cbItalic.Image = Properties.Resources.edit_italic;
            cbItalic.Name = "cbItalic";
            ttTextInput.SetToolTip(cbItalic, resources.GetString("cbItalic.ToolTip"));
            cbItalic.UseVisualStyleBackColor = true;
            cbItalic.CheckedChanged += cbItalic_CheckedChanged;
            // 
            // cbUnderline
            // 
            resources.ApplyResources(cbUnderline, "cbUnderline");
            cbUnderline.Image = Properties.Resources.edit_underline;
            cbUnderline.Name = "cbUnderline";
            ttTextInput.SetToolTip(cbUnderline, resources.GetString("cbUnderline.ToolTip"));
            cbUnderline.UseVisualStyleBackColor = true;
            cbUnderline.CheckedChanged += cbUnderline_CheckedChanged;
            // 
            // btnAlignmentHorizontal
            // 
            resources.ApplyResources(btnAlignmentHorizontal, "btnAlignmentHorizontal");
            btnAlignmentHorizontal.Image = Properties.Resources.edit_alignment_center;
            btnAlignmentHorizontal.Name = "btnAlignmentHorizontal";
            ttTextInput.SetToolTip(btnAlignmentHorizontal, resources.GetString("btnAlignmentHorizontal.ToolTip"));
            btnAlignmentHorizontal.UseVisualStyleBackColor = true;
            btnAlignmentHorizontal.Click += btnAlignmentHorizontal_Click;
            // 
            // btnAlignmentVertical
            // 
            resources.ApplyResources(btnAlignmentVertical, "btnAlignmentVertical");
            btnAlignmentVertical.Image = Properties.Resources.edit_vertical_alignment_middle;
            btnAlignmentVertical.Name = "btnAlignmentVertical";
            ttTextInput.SetToolTip(btnAlignmentVertical, resources.GetString("btnAlignmentVertical.ToolTip"));
            btnAlignmentVertical.UseVisualStyleBackColor = true;
            btnAlignmentVertical.Click += btnAlignmentVertical_Click;
            // 
            // btnOK
            // 
            resources.ApplyResources(btnOK, "btnOK");
            btnOK.Name = "btnOK";
            btnOK.UseVisualStyleBackColor = true;
            btnOK.Click += btnOK_Click;
            // 
            // cmsAlignmentHorizontal
            // 
            cmsAlignmentHorizontal.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { tsmiAlignmentLeft, tsmiAlignmentCenter, tsmiAlignmentRight });
            cmsAlignmentHorizontal.Name = "cmsAlignmentHorizontal";
            resources.ApplyResources(cmsAlignmentHorizontal, "cmsAlignmentHorizontal");
            // 
            // tsmiAlignmentLeft
            // 
            tsmiAlignmentLeft.Image = Properties.Resources.edit_alignment;
            tsmiAlignmentLeft.Name = "tsmiAlignmentLeft";
            resources.ApplyResources(tsmiAlignmentLeft, "tsmiAlignmentLeft");
            tsmiAlignmentLeft.Click += tsmiAlignmentLeft_Click;
            // 
            // tsmiAlignmentCenter
            // 
            tsmiAlignmentCenter.Image = Properties.Resources.edit_alignment_center;
            tsmiAlignmentCenter.Name = "tsmiAlignmentCenter";
            resources.ApplyResources(tsmiAlignmentCenter, "tsmiAlignmentCenter");
            tsmiAlignmentCenter.Click += tsmiAlignmentCenter_Click;
            // 
            // tsmiAlignmentRight
            // 
            tsmiAlignmentRight.Image = Properties.Resources.edit_alignment_right;
            tsmiAlignmentRight.Name = "tsmiAlignmentRight";
            resources.ApplyResources(tsmiAlignmentRight, "tsmiAlignmentRight");
            tsmiAlignmentRight.Click += tsmiAlignmentRight_Click;
            // 
            // cmsAlignmentVertical
            // 
            cmsAlignmentVertical.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { tsmiAlignmentTop, tsmiAlignmentMiddle, tsmiAlignmentBottom });
            cmsAlignmentVertical.Name = "cmsAlignmentVertical";
            resources.ApplyResources(cmsAlignmentVertical, "cmsAlignmentVertical");
            // 
            // tsmiAlignmentTop
            // 
            tsmiAlignmentTop.Image = Properties.Resources.edit_vertical_alignment_top;
            tsmiAlignmentTop.Name = "tsmiAlignmentTop";
            resources.ApplyResources(tsmiAlignmentTop, "tsmiAlignmentTop");
            tsmiAlignmentTop.Click += tsmiAlignmentTop_Click;
            // 
            // tsmiAlignmentMiddle
            // 
            tsmiAlignmentMiddle.Image = Properties.Resources.edit_vertical_alignment_middle;
            tsmiAlignmentMiddle.Name = "tsmiAlignmentMiddle";
            resources.ApplyResources(tsmiAlignmentMiddle, "tsmiAlignmentMiddle");
            tsmiAlignmentMiddle.Click += tsmiAlignmentMiddle_Click;
            // 
            // tsmiAlignmentBottom
            // 
            tsmiAlignmentBottom.Image = Properties.Resources.edit_vertical_alignment;
            tsmiAlignmentBottom.Name = "tsmiAlignmentBottom";
            resources.ApplyResources(tsmiAlignmentBottom, "tsmiAlignmentBottom");
            tsmiAlignmentBottom.Click += tsmiAlignmentBottom_Click;
            // 
            // lblTip
            // 
            resources.ApplyResources(lblTip, "lblTip");
            lblTip.Name = "lblTip";
            // 
            // btnCancel
            // 
            resources.ApplyResources(btnCancel, "btnCancel");
            btnCancel.Name = "btnCancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // cmsGradient
            // 
            cmsGradient.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { tsmiEnableGradient, tsmiSecondColor, tsmiGradientMode });
            cmsGradient.Name = "cmsGradient";
            resources.ApplyResources(cmsGradient, "cmsGradient");
            // 
            // tsmiEnableGradient
            // 
            tsmiEnableGradient.CheckOnClick = true;
            tsmiEnableGradient.Name = "tsmiEnableGradient";
            resources.ApplyResources(tsmiEnableGradient, "tsmiEnableGradient");
            tsmiEnableGradient.Click += tsmiEnableGradient_Click;
            // 
            // tsmiSecondColor
            // 
            tsmiSecondColor.Name = "tsmiSecondColor";
            resources.ApplyResources(tsmiSecondColor, "tsmiSecondColor");
            tsmiSecondColor.Click += tsmiSecondColor_Click;
            // 
            // tsmiGradientMode
            // 
            tsmiGradientMode.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { tsrbmiGradientHorizontal, tsrbmiGradientVertical, tsrbmiGradientForwardDiagonal, tsrbmiGradientBackwardDiagonal });
            tsmiGradientMode.Name = "tsmiGradientMode";
            resources.ApplyResources(tsmiGradientMode, "tsmiGradientMode");
            // 
            // tsrbmiGradientHorizontal
            // 
            tsrbmiGradientHorizontal.CheckOnClick = true;
            tsrbmiGradientHorizontal.Name = "tsrbmiGradientHorizontal";
            resources.ApplyResources(tsrbmiGradientHorizontal, "tsrbmiGradientHorizontal");
            tsrbmiGradientHorizontal.Click += tsrbmiGradientHorizontal_Click;
            // 
            // tsrbmiGradientVertical
            // 
            tsrbmiGradientVertical.CheckOnClick = true;
            tsrbmiGradientVertical.Name = "tsrbmiGradientVertical";
            resources.ApplyResources(tsrbmiGradientVertical, "tsrbmiGradientVertical");
            tsrbmiGradientVertical.Click += tsrbmiGradientVertical_Click;
            // 
            // tsrbmiGradientForwardDiagonal
            // 
            tsrbmiGradientForwardDiagonal.CheckOnClick = true;
            tsrbmiGradientForwardDiagonal.Name = "tsrbmiGradientForwardDiagonal";
            resources.ApplyResources(tsrbmiGradientForwardDiagonal, "tsrbmiGradientForwardDiagonal");
            tsrbmiGradientForwardDiagonal.Click += tsrbmiGradientForwardDiagonal_Click;
            // 
            // tsrbmiGradientBackwardDiagonal
            // 
            tsrbmiGradientBackwardDiagonal.CheckOnClick = true;
            tsrbmiGradientBackwardDiagonal.Name = "tsrbmiGradientBackwardDiagonal";
            resources.ApplyResources(tsrbmiGradientBackwardDiagonal, "tsrbmiGradientBackwardDiagonal");
            tsrbmiGradientBackwardDiagonal.Click += tsrbmiGradientBackwardDiagonal_Click;
            // 
            // ttTextInput
            // 
            ttTextInput.AutoPopDelay = 5000;
            ttTextInput.InitialDelay = 200;
            ttTextInput.ReshowDelay = 100;
            // 
            // btnSwapEnterKey
            // 
            resources.ApplyResources(btnSwapEnterKey, "btnSwapEnterKey");
            btnSwapEnterKey.Image = Properties.Resources.keyboard_enter;
            btnSwapEnterKey.Name = "btnSwapEnterKey";
            btnSwapEnterKey.UseVisualStyleBackColor = true;
            btnSwapEnterKey.Click += btnSwapEnterKey_Click;
            // 
            // TextDrawingInputBox
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.SystemColors.Window;
            Controls.Add(btnSwapEnterKey);
            Controls.Add(btnCancel);
            Controls.Add(lblTip);
            Controls.Add(btnOK);
            Controls.Add(flpProperties);
            Controls.Add(txtInput);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "TextDrawingInputBox";
            SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            Shown += TextDrawingInputBox_Shown;
            flpProperties.ResumeLayout(false);
            flpProperties.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudTextSize).EndInit();
            cmsAlignmentHorizontal.ResumeLayout(false);
            cmsAlignmentVertical.ResumeLayout(false);
            cmsGradient.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtInput;
        private HelpersLib.ColorButton btnTextColor;
        private System.Windows.Forms.FlowLayoutPanel flpProperties;
        private System.Windows.Forms.Label lblTextSize;
        private System.Windows.Forms.NumericUpDown nudTextSize;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.CheckBox cbBold;
        private System.Windows.Forms.CheckBox cbItalic;
        private System.Windows.Forms.CheckBox cbUnderline;
        private System.Windows.Forms.Label lblFont;
        private System.Windows.Forms.ComboBox cbFonts;
        private System.Windows.Forms.Button btnAlignmentHorizontal;
        private System.Windows.Forms.Button btnAlignmentVertical;
        private System.Windows.Forms.ContextMenuStrip cmsAlignmentHorizontal;
        private System.Windows.Forms.ContextMenuStrip cmsAlignmentVertical;
        private System.Windows.Forms.ToolStripMenuItem tsmiAlignmentLeft;
        private System.Windows.Forms.ToolStripMenuItem tsmiAlignmentCenter;
        private System.Windows.Forms.ToolStripMenuItem tsmiAlignmentRight;
        private System.Windows.Forms.ToolStripMenuItem tsmiAlignmentTop;
        private System.Windows.Forms.ToolStripMenuItem tsmiAlignmentMiddle;
        private System.Windows.Forms.ToolStripMenuItem tsmiAlignmentBottom;
        private System.Windows.Forms.Label lblTip;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnGradient;
        private System.Windows.Forms.ContextMenuStrip cmsGradient;
        private System.Windows.Forms.ToolStripMenuItem tsmiEnableGradient;
        private System.Windows.Forms.ToolStripMenuItem tsmiSecondColor;
        private System.Windows.Forms.ToolStripMenuItem tsmiGradientMode;
        private HelpersLib.ToolStripRadioButtonMenuItem tsrbmiGradientHorizontal;
        private HelpersLib.ToolStripRadioButtonMenuItem tsrbmiGradientVertical;
        private HelpersLib.ToolStripRadioButtonMenuItem tsrbmiGradientForwardDiagonal;
        private HelpersLib.ToolStripRadioButtonMenuItem tsrbmiGradientBackwardDiagonal;
        private System.Windows.Forms.ToolTip ttTextInput;
        private System.Windows.Forms.Button btnSwapEnterKey;
    }
}