namespace ShareX.HelpersLib
{
    partial class ColorPickerForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ColorPickerForm));
            btnCancel = new System.Windows.Forms.Button();
            btnOK = new System.Windows.Forms.Button();
            lblOld = new System.Windows.Forms.Label();
            lblNew = new System.Windows.Forms.Label();
            txtHex = new System.Windows.Forms.TextBox();
            lblHex = new System.Windows.Forms.Label();
            nudKey = new System.Windows.Forms.NumericUpDown();
            nudYellow = new System.Windows.Forms.NumericUpDown();
            nudMagenta = new System.Windows.Forms.NumericUpDown();
            nudCyan = new System.Windows.Forms.NumericUpDown();
            lblKey = new System.Windows.Forms.Label();
            lblYellow = new System.Windows.Forms.Label();
            lblMagenta = new System.Windows.Forms.Label();
            lblCyan = new System.Windows.Forms.Label();
            lblHue = new System.Windows.Forms.Label();
            lblBrightnessPerc = new System.Windows.Forms.Label();
            lblSaturationPerc = new System.Windows.Forms.Label();
            nudBlue = new System.Windows.Forms.NumericUpDown();
            nudGreen = new System.Windows.Forms.NumericUpDown();
            nudRed = new System.Windows.Forms.NumericUpDown();
            nudBrightness = new System.Windows.Forms.NumericUpDown();
            nudSaturation = new System.Windows.Forms.NumericUpDown();
            nudHue = new System.Windows.Forms.NumericUpDown();
            rbBlue = new System.Windows.Forms.RadioButton();
            rbGreen = new System.Windows.Forms.RadioButton();
            rbRed = new System.Windows.Forms.RadioButton();
            rbBrightness = new System.Windows.Forms.RadioButton();
            rbSaturation = new System.Windows.Forms.RadioButton();
            rbHue = new System.Windows.Forms.RadioButton();
            lblDecimal = new System.Windows.Forms.Label();
            txtDecimal = new System.Windows.Forms.TextBox();
            lblCyanPerc = new System.Windows.Forms.Label();
            lblMagentaPerc = new System.Windows.Forms.Label();
            lblYellowPerc = new System.Windows.Forms.Label();
            lblKeyPerc = new System.Windows.Forms.Label();
            nudAlpha = new System.Windows.Forms.NumericUpDown();
            lblAlpha = new System.Windows.Forms.Label();
            ttMain = new System.Windows.Forms.ToolTip(components);
            btnScreenColorPicker = new System.Windows.Forms.Button();
            btnClipboardColorPicker = new System.Windows.Forms.Button();
            cbTransparent = new ColorButton();
            cmsCopy = new System.Windows.Forms.ContextMenuStrip(components);
            tsmiCopyAll = new System.Windows.Forms.ToolStripMenuItem();
            tsmiCopyRGB = new System.Windows.Forms.ToolStripMenuItem();
            tsmiCopyHexadecimal = new System.Windows.Forms.ToolStripMenuItem();
            tsmiCopyCMYK = new System.Windows.Forms.ToolStripMenuItem();
            tsmiCopyHSB = new System.Windows.Forms.ToolStripMenuItem();
            tsmiCopyDecimal = new System.Windows.Forms.ToolStripMenuItem();
            tsmiCopyPosition = new System.Windows.Forms.ToolStripMenuItem();
            pCursorPosition = new System.Windows.Forms.Panel();
            txtY = new System.Windows.Forms.TextBox();
            txtX = new System.Windows.Forms.TextBox();
            lblY = new System.Windows.Forms.Label();
            lblX = new System.Windows.Forms.Label();
            lblCursorPosition = new System.Windows.Forms.Label();
            btnClose = new System.Windows.Forms.Button();
            flpColorPalette = new System.Windows.Forms.FlowLayoutPanel();
            rbRecentColors = new System.Windows.Forms.RadioButton();
            rbStandardColors = new System.Windows.Forms.RadioButton();
            flpColorPaletteSelection = new System.Windows.Forms.FlowLayoutPanel();
            lblName = new System.Windows.Forms.Label();
            lblNameValue = new System.Windows.Forms.Label();
            btnClipboardStatus = new System.Windows.Forms.Button();
            mbCopy = new MenuButton();
            pbColorPreview = new MyPictureBox();
            colorPicker = new ColorPicker();
            ((System.ComponentModel.ISupportInitialize)nudKey).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudYellow).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudMagenta).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudCyan).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudBlue).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudGreen).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudRed).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudBrightness).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudSaturation).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudHue).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudAlpha).BeginInit();
            cmsCopy.SuspendLayout();
            pCursorPosition.SuspendLayout();
            flpColorPaletteSelection.SuspendLayout();
            SuspendLayout();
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
            // lblOld
            // 
            resources.ApplyResources(lblOld, "lblOld");
            lblOld.Name = "lblOld";
            // 
            // lblNew
            // 
            resources.ApplyResources(lblNew, "lblNew");
            lblNew.Name = "lblNew";
            // 
            // txtHex
            // 
            resources.ApplyResources(txtHex, "txtHex");
            txtHex.Name = "txtHex";
            txtHex.TextChanged += txtHex_TextChanged;
            // 
            // lblHex
            // 
            resources.ApplyResources(lblHex, "lblHex");
            lblHex.Name = "lblHex";
            // 
            // nudKey
            // 
            nudKey.DecimalPlaces = 1;
            resources.ApplyResources(nudKey, "nudKey");
            nudKey.Name = "nudKey";
            nudKey.Value = new decimal(new int[] { 100, 0, 0, 0 });
            nudKey.ValueChanged += CMYK_ValueChanged;
            // 
            // nudYellow
            // 
            nudYellow.DecimalPlaces = 1;
            resources.ApplyResources(nudYellow, "nudYellow");
            nudYellow.Name = "nudYellow";
            nudYellow.Value = new decimal(new int[] { 100, 0, 0, 0 });
            nudYellow.ValueChanged += CMYK_ValueChanged;
            // 
            // nudMagenta
            // 
            nudMagenta.DecimalPlaces = 1;
            resources.ApplyResources(nudMagenta, "nudMagenta");
            nudMagenta.Name = "nudMagenta";
            nudMagenta.Value = new decimal(new int[] { 100, 0, 0, 0 });
            nudMagenta.ValueChanged += CMYK_ValueChanged;
            // 
            // nudCyan
            // 
            nudCyan.DecimalPlaces = 1;
            resources.ApplyResources(nudCyan, "nudCyan");
            nudCyan.Name = "nudCyan";
            nudCyan.Value = new decimal(new int[] { 100, 0, 0, 0 });
            nudCyan.ValueChanged += CMYK_ValueChanged;
            // 
            // lblKey
            // 
            resources.ApplyResources(lblKey, "lblKey");
            lblKey.Name = "lblKey";
            // 
            // lblYellow
            // 
            resources.ApplyResources(lblYellow, "lblYellow");
            lblYellow.Name = "lblYellow";
            // 
            // lblMagenta
            // 
            resources.ApplyResources(lblMagenta, "lblMagenta");
            lblMagenta.Name = "lblMagenta";
            // 
            // lblCyan
            // 
            resources.ApplyResources(lblCyan, "lblCyan");
            lblCyan.Name = "lblCyan";
            // 
            // lblHue
            // 
            resources.ApplyResources(lblHue, "lblHue");
            lblHue.Name = "lblHue";
            // 
            // lblBrightnessPerc
            // 
            resources.ApplyResources(lblBrightnessPerc, "lblBrightnessPerc");
            lblBrightnessPerc.Name = "lblBrightnessPerc";
            // 
            // lblSaturationPerc
            // 
            resources.ApplyResources(lblSaturationPerc, "lblSaturationPerc");
            lblSaturationPerc.Name = "lblSaturationPerc";
            // 
            // nudBlue
            // 
            resources.ApplyResources(nudBlue, "nudBlue");
            nudBlue.Maximum = new decimal(new int[] { 255, 0, 0, 0 });
            nudBlue.Name = "nudBlue";
            nudBlue.Value = new decimal(new int[] { 255, 0, 0, 0 });
            nudBlue.ValueChanged += RGB_ValueChanged;
            // 
            // nudGreen
            // 
            resources.ApplyResources(nudGreen, "nudGreen");
            nudGreen.Maximum = new decimal(new int[] { 255, 0, 0, 0 });
            nudGreen.Name = "nudGreen";
            nudGreen.Value = new decimal(new int[] { 255, 0, 0, 0 });
            nudGreen.ValueChanged += RGB_ValueChanged;
            // 
            // nudRed
            // 
            resources.ApplyResources(nudRed, "nudRed");
            nudRed.Maximum = new decimal(new int[] { 255, 0, 0, 0 });
            nudRed.Name = "nudRed";
            nudRed.Value = new decimal(new int[] { 255, 0, 0, 0 });
            nudRed.ValueChanged += RGB_ValueChanged;
            // 
            // nudBrightness
            // 
            resources.ApplyResources(nudBrightness, "nudBrightness");
            nudBrightness.Name = "nudBrightness";
            nudBrightness.Value = new decimal(new int[] { 100, 0, 0, 0 });
            nudBrightness.ValueChanged += HSB_ValueChanged;
            // 
            // nudSaturation
            // 
            resources.ApplyResources(nudSaturation, "nudSaturation");
            nudSaturation.Name = "nudSaturation";
            nudSaturation.Value = new decimal(new int[] { 100, 0, 0, 0 });
            nudSaturation.ValueChanged += HSB_ValueChanged;
            // 
            // nudHue
            // 
            resources.ApplyResources(nudHue, "nudHue");
            nudHue.Maximum = new decimal(new int[] { 360, 0, 0, 0 });
            nudHue.Name = "nudHue";
            nudHue.Value = new decimal(new int[] { 360, 0, 0, 0 });
            nudHue.ValueChanged += HSB_ValueChanged;
            // 
            // rbBlue
            // 
            resources.ApplyResources(rbBlue, "rbBlue");
            rbBlue.Name = "rbBlue";
            rbBlue.UseVisualStyleBackColor = true;
            rbBlue.CheckedChanged += rbBlue_CheckedChanged;
            // 
            // rbGreen
            // 
            resources.ApplyResources(rbGreen, "rbGreen");
            rbGreen.Name = "rbGreen";
            rbGreen.UseVisualStyleBackColor = true;
            rbGreen.CheckedChanged += rbGreen_CheckedChanged;
            // 
            // rbRed
            // 
            resources.ApplyResources(rbRed, "rbRed");
            rbRed.Name = "rbRed";
            rbRed.UseVisualStyleBackColor = true;
            rbRed.CheckedChanged += rbRed_CheckedChanged;
            // 
            // rbBrightness
            // 
            resources.ApplyResources(rbBrightness, "rbBrightness");
            rbBrightness.Name = "rbBrightness";
            rbBrightness.UseVisualStyleBackColor = true;
            rbBrightness.CheckedChanged += rbBrightness_CheckedChanged;
            // 
            // rbSaturation
            // 
            resources.ApplyResources(rbSaturation, "rbSaturation");
            rbSaturation.Name = "rbSaturation";
            rbSaturation.UseVisualStyleBackColor = true;
            rbSaturation.CheckedChanged += rbSaturation_CheckedChanged;
            // 
            // rbHue
            // 
            resources.ApplyResources(rbHue, "rbHue");
            rbHue.Checked = true;
            rbHue.Name = "rbHue";
            rbHue.TabStop = true;
            rbHue.UseVisualStyleBackColor = true;
            rbHue.CheckedChanged += rbHue_CheckedChanged;
            // 
            // lblDecimal
            // 
            resources.ApplyResources(lblDecimal, "lblDecimal");
            lblDecimal.Name = "lblDecimal";
            // 
            // txtDecimal
            // 
            resources.ApplyResources(txtDecimal, "txtDecimal");
            txtDecimal.Name = "txtDecimal";
            txtDecimal.TextChanged += txtDecimal_TextChanged;
            // 
            // lblCyanPerc
            // 
            resources.ApplyResources(lblCyanPerc, "lblCyanPerc");
            lblCyanPerc.Name = "lblCyanPerc";
            // 
            // lblMagentaPerc
            // 
            resources.ApplyResources(lblMagentaPerc, "lblMagentaPerc");
            lblMagentaPerc.Name = "lblMagentaPerc";
            // 
            // lblYellowPerc
            // 
            resources.ApplyResources(lblYellowPerc, "lblYellowPerc");
            lblYellowPerc.Name = "lblYellowPerc";
            // 
            // lblKeyPerc
            // 
            resources.ApplyResources(lblKeyPerc, "lblKeyPerc");
            lblKeyPerc.Name = "lblKeyPerc";
            // 
            // nudAlpha
            // 
            resources.ApplyResources(nudAlpha, "nudAlpha");
            nudAlpha.Maximum = new decimal(new int[] { 255, 0, 0, 0 });
            nudAlpha.Name = "nudAlpha";
            nudAlpha.Value = new decimal(new int[] { 255, 0, 0, 0 });
            nudAlpha.ValueChanged += RGB_ValueChanged;
            // 
            // lblAlpha
            // 
            resources.ApplyResources(lblAlpha, "lblAlpha");
            lblAlpha.Name = "lblAlpha";
            // 
            // ttMain
            // 
            ttMain.AutoPopDelay = 5000;
            ttMain.InitialDelay = 100;
            ttMain.ReshowDelay = 100;
            // 
            // btnScreenColorPicker
            // 
            btnScreenColorPicker.Image = Properties.Resources.pipette;
            resources.ApplyResources(btnScreenColorPicker, "btnScreenColorPicker");
            btnScreenColorPicker.Name = "btnScreenColorPicker";
            ttMain.SetToolTip(btnScreenColorPicker, resources.GetString("btnScreenColorPicker.ToolTip"));
            btnScreenColorPicker.UseVisualStyleBackColor = true;
            btnScreenColorPicker.Click += btnScreenColorPicker_Click;
            // 
            // btnClipboardColorPicker
            // 
            btnClipboardColorPicker.Image = Properties.Resources.clipboard_block;
            resources.ApplyResources(btnClipboardColorPicker, "btnClipboardColorPicker");
            btnClipboardColorPicker.Name = "btnClipboardColorPicker";
            ttMain.SetToolTip(btnClipboardColorPicker, resources.GetString("btnClipboardColorPicker.ToolTip"));
            btnClipboardColorPicker.UseVisualStyleBackColor = true;
            btnClipboardColorPicker.Click += btnClipboardColorPicker_Click;
            // 
            // cbTransparent
            // 
            cbTransparent.Color = System.Drawing.Color.Transparent;
            cbTransparent.ColorPickerOptions = null;
            resources.ApplyResources(cbTransparent, "cbTransparent");
            cbTransparent.ManualButtonClick = true;
            cbTransparent.Name = "cbTransparent";
            ttMain.SetToolTip(cbTransparent, resources.GetString("cbTransparent.ToolTip"));
            cbTransparent.UseVisualStyleBackColor = true;
            cbTransparent.Click += cbTransparent_Click;
            // 
            // cmsCopy
            // 
            cmsCopy.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { tsmiCopyAll, tsmiCopyRGB, tsmiCopyHexadecimal, tsmiCopyCMYK, tsmiCopyHSB, tsmiCopyDecimal, tsmiCopyPosition });
            cmsCopy.Name = "cmsCopy";
            cmsCopy.ShowImageMargin = false;
            resources.ApplyResources(cmsCopy, "cmsCopy");
            // 
            // tsmiCopyAll
            // 
            tsmiCopyAll.Name = "tsmiCopyAll";
            resources.ApplyResources(tsmiCopyAll, "tsmiCopyAll");
            tsmiCopyAll.Click += tsmiCopyAll_Click;
            // 
            // tsmiCopyRGB
            // 
            tsmiCopyRGB.Name = "tsmiCopyRGB";
            resources.ApplyResources(tsmiCopyRGB, "tsmiCopyRGB");
            tsmiCopyRGB.Click += tsmiCopyRGB_Click;
            // 
            // tsmiCopyHexadecimal
            // 
            tsmiCopyHexadecimal.Name = "tsmiCopyHexadecimal";
            resources.ApplyResources(tsmiCopyHexadecimal, "tsmiCopyHexadecimal");
            tsmiCopyHexadecimal.Click += tsmiCopyHexadecimal_Click;
            // 
            // tsmiCopyCMYK
            // 
            tsmiCopyCMYK.Name = "tsmiCopyCMYK";
            resources.ApplyResources(tsmiCopyCMYK, "tsmiCopyCMYK");
            tsmiCopyCMYK.Click += tsmiCopyCMYK_Click;
            // 
            // tsmiCopyHSB
            // 
            tsmiCopyHSB.Name = "tsmiCopyHSB";
            resources.ApplyResources(tsmiCopyHSB, "tsmiCopyHSB");
            tsmiCopyHSB.Click += tsmiCopyHSB_Click;
            // 
            // tsmiCopyDecimal
            // 
            tsmiCopyDecimal.Name = "tsmiCopyDecimal";
            resources.ApplyResources(tsmiCopyDecimal, "tsmiCopyDecimal");
            tsmiCopyDecimal.Click += tsmiCopyDecimal_Click;
            // 
            // tsmiCopyPosition
            // 
            tsmiCopyPosition.Name = "tsmiCopyPosition";
            resources.ApplyResources(tsmiCopyPosition, "tsmiCopyPosition");
            tsmiCopyPosition.Click += tsmiCopyPosition_Click;
            // 
            // pCursorPosition
            // 
            pCursorPosition.Controls.Add(txtY);
            pCursorPosition.Controls.Add(txtX);
            pCursorPosition.Controls.Add(lblY);
            pCursorPosition.Controls.Add(lblX);
            pCursorPosition.Controls.Add(lblCursorPosition);
            resources.ApplyResources(pCursorPosition, "pCursorPosition");
            pCursorPosition.Name = "pCursorPosition";
            // 
            // txtY
            // 
            resources.ApplyResources(txtY, "txtY");
            txtY.Name = "txtY";
            txtY.ReadOnly = true;
            // 
            // txtX
            // 
            resources.ApplyResources(txtX, "txtX");
            txtX.Name = "txtX";
            txtX.ReadOnly = true;
            // 
            // lblY
            // 
            resources.ApplyResources(lblY, "lblY");
            lblY.Name = "lblY";
            // 
            // lblX
            // 
            resources.ApplyResources(lblX, "lblX");
            lblX.Name = "lblX";
            // 
            // lblCursorPosition
            // 
            resources.ApplyResources(lblCursorPosition, "lblCursorPosition");
            lblCursorPosition.Name = "lblCursorPosition";
            // 
            // btnClose
            // 
            resources.ApplyResources(btnClose, "btnClose");
            btnClose.Name = "btnClose";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // flpColorPalette
            // 
            resources.ApplyResources(flpColorPalette, "flpColorPalette");
            flpColorPalette.Name = "flpColorPalette";
            // 
            // rbRecentColors
            // 
            resources.ApplyResources(rbRecentColors, "rbRecentColors");
            rbRecentColors.Checked = true;
            rbRecentColors.Name = "rbRecentColors";
            rbRecentColors.TabStop = true;
            rbRecentColors.UseVisualStyleBackColor = true;
            rbRecentColors.CheckedChanged += rbRecentColors_CheckedChanged;
            // 
            // rbStandardColors
            // 
            resources.ApplyResources(rbStandardColors, "rbStandardColors");
            rbStandardColors.Name = "rbStandardColors";
            rbStandardColors.UseVisualStyleBackColor = true;
            // 
            // flpColorPaletteSelection
            // 
            resources.ApplyResources(flpColorPaletteSelection, "flpColorPaletteSelection");
            flpColorPaletteSelection.Controls.Add(rbRecentColors);
            flpColorPaletteSelection.Controls.Add(rbStandardColors);
            flpColorPaletteSelection.Name = "flpColorPaletteSelection";
            // 
            // lblName
            // 
            resources.ApplyResources(lblName, "lblName");
            lblName.Name = "lblName";
            // 
            // lblNameValue
            // 
            resources.ApplyResources(lblNameValue, "lblNameValue");
            lblNameValue.Name = "lblNameValue";
            // 
            // btnClipboardStatus
            // 
            resources.ApplyResources(btnClipboardStatus, "btnClipboardStatus");
            btnClipboardStatus.Image = Properties.Resources.tick;
            btnClipboardStatus.Name = "btnClipboardStatus";
            btnClipboardStatus.UseVisualStyleBackColor = true;
            // 
            // mbCopy
            // 
            resources.ApplyResources(mbCopy, "mbCopy");
            mbCopy.Menu = cmsCopy;
            mbCopy.Name = "mbCopy";
            mbCopy.UseVisualStyleBackColor = true;
            // 
            // pbColorPreview
            // 
            pbColorPreview.BackColor = System.Drawing.SystemColors.Window;
            pbColorPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pbColorPreview.DrawCheckeredBackground = true;
            resources.ApplyResources(pbColorPreview, "pbColorPreview");
            pbColorPreview.Name = "pbColorPreview";
            pbColorPreview.PictureBoxBackColor = System.Drawing.SystemColors.Window;
            pbColorPreview.MouseClick += pbColorPreview_MouseClick;
            // 
            // colorPicker
            // 
            resources.ApplyResources(colorPicker, "colorPicker");
            colorPicker.DrawStyle = DrawStyle.Hue;
            colorPicker.Name = "colorPicker";
            colorPicker.ColorChanged += colorPicker_ColorChanged;
            // 
            // ColorPickerForm
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            BackColor = System.Drawing.SystemColors.Window;
            Controls.Add(btnClipboardStatus);
            Controls.Add(btnClipboardColorPicker);
            Controls.Add(lblName);
            Controls.Add(lblNameValue);
            Controls.Add(flpColorPalette);
            Controls.Add(flpColorPaletteSelection);
            Controls.Add(btnScreenColorPicker);
            Controls.Add(btnClose);
            Controls.Add(pCursorPosition);
            Controls.Add(mbCopy);
            Controls.Add(cbTransparent);
            Controls.Add(nudBlue);
            Controls.Add(nudGreen);
            Controls.Add(nudRed);
            Controls.Add(rbBlue);
            Controls.Add(rbGreen);
            Controls.Add(rbRed);
            Controls.Add(pbColorPreview);
            Controls.Add(lblAlpha);
            Controls.Add(nudAlpha);
            Controls.Add(lblKeyPerc);
            Controls.Add(lblYellowPerc);
            Controls.Add(lblMagentaPerc);
            Controls.Add(lblCyanPerc);
            Controls.Add(txtDecimal);
            Controls.Add(lblDecimal);
            Controls.Add(colorPicker);
            Controls.Add(btnCancel);
            Controls.Add(btnOK);
            Controls.Add(lblOld);
            Controls.Add(lblNew);
            Controls.Add(txtHex);
            Controls.Add(lblHex);
            Controls.Add(nudKey);
            Controls.Add(nudYellow);
            Controls.Add(nudMagenta);
            Controls.Add(nudCyan);
            Controls.Add(lblKey);
            Controls.Add(lblYellow);
            Controls.Add(lblMagenta);
            Controls.Add(lblCyan);
            Controls.Add(lblHue);
            Controls.Add(lblBrightnessPerc);
            Controls.Add(lblSaturationPerc);
            Controls.Add(nudBrightness);
            Controls.Add(nudSaturation);
            Controls.Add(nudHue);
            Controls.Add(rbBrightness);
            Controls.Add(rbSaturation);
            Controls.Add(rbHue);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "ColorPickerForm";
            SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            Shown += ColorPickerForm_Shown;
            ((System.ComponentModel.ISupportInitialize)nudKey).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudYellow).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudMagenta).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudCyan).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudBlue).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudGreen).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudRed).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudBrightness).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudSaturation).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudHue).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudAlpha).EndInit();
            cmsCopy.ResumeLayout(false);
            pCursorPosition.ResumeLayout(false);
            pCursorPosition.PerformLayout();
            flpColorPaletteSelection.ResumeLayout(false);
            flpColorPaletteSelection.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion Windows Form Designer generated code

        private System.Windows.Forms.Label lblOld;
        private System.Windows.Forms.Label lblNew;
        private System.Windows.Forms.Label lblHex;
        private System.Windows.Forms.NumericUpDown nudKey;
        private System.Windows.Forms.NumericUpDown nudYellow;
        private System.Windows.Forms.NumericUpDown nudMagenta;
        private System.Windows.Forms.NumericUpDown nudCyan;
        private System.Windows.Forms.Label lblKey;
        private System.Windows.Forms.Label lblYellow;
        private System.Windows.Forms.Label lblMagenta;
        private System.Windows.Forms.Label lblCyan;
        private System.Windows.Forms.Label lblHue;
        private System.Windows.Forms.Label lblBrightnessPerc;
        private System.Windows.Forms.Label lblSaturationPerc;
        private System.Windows.Forms.NumericUpDown nudBlue;
        private System.Windows.Forms.NumericUpDown nudGreen;
        private System.Windows.Forms.NumericUpDown nudRed;
        private System.Windows.Forms.NumericUpDown nudBrightness;
        private System.Windows.Forms.NumericUpDown nudSaturation;
        private System.Windows.Forms.NumericUpDown nudHue;
        private System.Windows.Forms.RadioButton rbBlue;
        private System.Windows.Forms.RadioButton rbGreen;
        private System.Windows.Forms.RadioButton rbRed;
        private System.Windows.Forms.RadioButton rbBrightness;
        private System.Windows.Forms.RadioButton rbSaturation;
        private System.Windows.Forms.RadioButton rbHue;
        private System.Windows.Forms.Label lblDecimal;
        private System.Windows.Forms.TextBox txtDecimal;
        private System.Windows.Forms.Label lblCyanPerc;
        private System.Windows.Forms.Label lblMagentaPerc;
        private System.Windows.Forms.Label lblYellowPerc;
        private System.Windows.Forms.Label lblKeyPerc;
        private System.Windows.Forms.NumericUpDown nudAlpha;
        private System.Windows.Forms.Label lblAlpha;
        private MyPictureBox pbColorPreview;
        protected ColorPicker colorPicker;
        protected System.Windows.Forms.TextBox txtHex;
        protected System.Windows.Forms.Button btnCancel;
        protected System.Windows.Forms.Button btnOK;
        private ColorButton cbTransparent;
        private System.Windows.Forms.ToolTip ttMain;
        private MenuButton mbCopy;
        private System.Windows.Forms.ContextMenuStrip cmsCopy;
        private System.Windows.Forms.ToolStripMenuItem tsmiCopyAll;
        private System.Windows.Forms.ToolStripMenuItem tsmiCopyRGB;
        private System.Windows.Forms.ToolStripMenuItem tsmiCopyHexadecimal;
        private System.Windows.Forms.ToolStripMenuItem tsmiCopyCMYK;
        private System.Windows.Forms.ToolStripMenuItem tsmiCopyHSB;
        private System.Windows.Forms.ToolStripMenuItem tsmiCopyDecimal;
        private System.Windows.Forms.ToolStripMenuItem tsmiCopyPosition;
        private System.Windows.Forms.Panel pCursorPosition;
        private System.Windows.Forms.Label lblCursorPosition;
        private System.Windows.Forms.Label lblX;
        private System.Windows.Forms.Label lblY;
        private System.Windows.Forms.TextBox txtX;
        private System.Windows.Forms.TextBox txtY;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.FlowLayoutPanel flpColorPalette;
        private System.Windows.Forms.Button btnScreenColorPicker;
        private System.Windows.Forms.RadioButton rbRecentColors;
        private System.Windows.Forms.RadioButton rbStandardColors;
        private System.Windows.Forms.FlowLayoutPanel flpColorPaletteSelection;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblNameValue;
        private System.Windows.Forms.Button btnClipboardColorPicker;
        private System.Windows.Forms.Button btnClipboardStatus;
    }
}