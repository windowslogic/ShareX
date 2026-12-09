namespace ShareX.MediaLib
{
    partial class ImageBeautifierForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ImageBeautifierForm));
            lblMargin = new System.Windows.Forms.Label();
            tbMargin = new System.Windows.Forms.TrackBar();
            lblPadding = new System.Windows.Forms.Label();
            tbPadding = new System.Windows.Forms.TrackBar();
            cbSmartPadding = new System.Windows.Forms.CheckBox();
            lblRoundedCorner = new System.Windows.Forms.Label();
            tbRoundedCorner = new System.Windows.Forms.TrackBar();
            lblShadowRadius = new System.Windows.Forms.Label();
            tbShadowRadius = new System.Windows.Forms.TrackBar();
            lblBackground = new System.Windows.Forms.Label();
            lblMarginValue = new System.Windows.Forms.Label();
            lblPaddingValue = new System.Windows.Forms.Label();
            lblRoundedCornerValue = new System.Windows.Forms.Label();
            lblShadowRadiusValue = new System.Windows.Forms.Label();
            tlpMain = new System.Windows.Forms.TableLayoutPanel();
            pbPreview = new ShareX.HelpersLib.MyPictureBox();
            pOptions = new System.Windows.Forms.Panel();
            btnShadowExpand = new System.Windows.Forms.Button();
            gbShadow = new System.Windows.Forms.GroupBox();
            lblShadowAngleValue = new System.Windows.Forms.Label();
            lblShadowDistanceValue = new System.Windows.Forms.Label();
            lblShadowOpacityValue = new System.Windows.Forms.Label();
            btnShadowColor = new ShareX.HelpersLib.ColorButton();
            tbShadowAngle = new System.Windows.Forms.TrackBar();
            lblShadowAngle = new System.Windows.Forms.Label();
            tbShadowDistance = new System.Windows.Forms.TrackBar();
            lblShadowOpacity = new System.Windows.Forms.Label();
            lblShadowDistance = new System.Windows.Forms.Label();
            tbShadowOpacity = new System.Windows.Forms.TrackBar();
            btnResetOptions = new System.Windows.Forms.Button();
            lblBackgroundImageFilePath = new System.Windows.Forms.Label();
            btnBackgroundImageFilePathBrowse = new System.Windows.Forms.Button();
            cbBackgroundType = new System.Windows.Forms.ComboBox();
            btnPrint = new System.Windows.Forms.Button();
            btnSave = new System.Windows.Forms.Button();
            btnUpload = new System.Windows.Forms.Button();
            btnSaveAs = new System.Windows.Forms.Button();
            btnCopy = new System.Windows.Forms.Button();
            pbBackground = new System.Windows.Forms.PictureBox();
            ttMain = new System.Windows.Forms.ToolTip(components);
            ((System.ComponentModel.ISupportInitialize)tbMargin).BeginInit();
            ((System.ComponentModel.ISupportInitialize)tbPadding).BeginInit();
            ((System.ComponentModel.ISupportInitialize)tbRoundedCorner).BeginInit();
            ((System.ComponentModel.ISupportInitialize)tbShadowRadius).BeginInit();
            tlpMain.SuspendLayout();
            pOptions.SuspendLayout();
            gbShadow.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)tbShadowAngle).BeginInit();
            ((System.ComponentModel.ISupportInitialize)tbShadowDistance).BeginInit();
            ((System.ComponentModel.ISupportInitialize)tbShadowOpacity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbBackground).BeginInit();
            SuspendLayout();
            // 
            // lblMargin
            // 
            resources.ApplyResources(lblMargin, "lblMargin");
            lblMargin.Name = "lblMargin";
            // 
            // tbMargin
            // 
            resources.ApplyResources(tbMargin, "tbMargin");
            tbMargin.Maximum = 300;
            tbMargin.Name = "tbMargin";
            tbMargin.TickFrequency = 10;
            tbMargin.Scroll += tbMargin_Scroll;
            tbMargin.MouseUp += tbMargin_MouseUp;
            // 
            // lblPadding
            // 
            resources.ApplyResources(lblPadding, "lblPadding");
            lblPadding.Name = "lblPadding";
            // 
            // tbPadding
            // 
            resources.ApplyResources(tbPadding, "tbPadding");
            tbPadding.Maximum = 200;
            tbPadding.Name = "tbPadding";
            tbPadding.TickFrequency = 10;
            tbPadding.Scroll += tbPadding_Scroll;
            tbPadding.MouseUp += tbPadding_MouseUp;
            // 
            // cbSmartPadding
            // 
            resources.ApplyResources(cbSmartPadding, "cbSmartPadding");
            cbSmartPadding.Name = "cbSmartPadding";
            cbSmartPadding.UseVisualStyleBackColor = true;
            cbSmartPadding.CheckedChanged += cbSmartPadding_CheckedChanged;
            // 
            // lblRoundedCorner
            // 
            resources.ApplyResources(lblRoundedCorner, "lblRoundedCorner");
            lblRoundedCorner.Name = "lblRoundedCorner";
            // 
            // tbRoundedCorner
            // 
            resources.ApplyResources(tbRoundedCorner, "tbRoundedCorner");
            tbRoundedCorner.Maximum = 50;
            tbRoundedCorner.Name = "tbRoundedCorner";
            tbRoundedCorner.TickFrequency = 5;
            tbRoundedCorner.Scroll += tbRoundedCorner_Scroll;
            tbRoundedCorner.MouseUp += tbRoundedCorner_MouseUp;
            // 
            // lblShadowRadius
            // 
            resources.ApplyResources(lblShadowRadius, "lblShadowRadius");
            lblShadowRadius.Name = "lblShadowRadius";
            // 
            // tbShadowRadius
            // 
            resources.ApplyResources(tbShadowRadius, "tbShadowRadius");
            tbShadowRadius.Maximum = 100;
            tbShadowRadius.Name = "tbShadowRadius";
            tbShadowRadius.TickFrequency = 5;
            tbShadowRadius.Scroll += tbShadowRadius_Scroll;
            // 
            // lblBackground
            // 
            resources.ApplyResources(lblBackground, "lblBackground");
            lblBackground.Name = "lblBackground";
            // 
            // lblMarginValue
            // 
            resources.ApplyResources(lblMarginValue, "lblMarginValue");
            lblMarginValue.Name = "lblMarginValue";
            // 
            // lblPaddingValue
            // 
            resources.ApplyResources(lblPaddingValue, "lblPaddingValue");
            lblPaddingValue.Name = "lblPaddingValue";
            // 
            // lblRoundedCornerValue
            // 
            resources.ApplyResources(lblRoundedCornerValue, "lblRoundedCornerValue");
            lblRoundedCornerValue.Name = "lblRoundedCornerValue";
            // 
            // lblShadowRadiusValue
            // 
            resources.ApplyResources(lblShadowRadiusValue, "lblShadowRadiusValue");
            lblShadowRadiusValue.Name = "lblShadowRadiusValue";
            // 
            // tlpMain
            // 
            resources.ApplyResources(tlpMain, "tlpMain");
            tlpMain.Controls.Add(pbPreview, 1, 0);
            tlpMain.Controls.Add(pOptions, 0, 0);
            tlpMain.Name = "tlpMain";
            // 
            // pbPreview
            // 
            pbPreview.BackColor = System.Drawing.SystemColors.Window;
            resources.ApplyResources(pbPreview, "pbPreview");
            pbPreview.DrawCheckeredBackground = true;
            pbPreview.EnableRightClickMenu = true;
            pbPreview.FullscreenOnClick = true;
            pbPreview.Name = "pbPreview";
            pbPreview.PictureBoxBackColor = System.Drawing.SystemColors.Window;
            pbPreview.ShowImageSizeLabel = true;
            // 
            // pOptions
            // 
            pOptions.Controls.Add(btnShadowExpand);
            pOptions.Controls.Add(gbShadow);
            pOptions.Controls.Add(btnResetOptions);
            pOptions.Controls.Add(lblBackgroundImageFilePath);
            pOptions.Controls.Add(btnBackgroundImageFilePathBrowse);
            pOptions.Controls.Add(cbBackgroundType);
            pOptions.Controls.Add(btnPrint);
            pOptions.Controls.Add(btnSave);
            pOptions.Controls.Add(btnUpload);
            pOptions.Controls.Add(btnSaveAs);
            pOptions.Controls.Add(btnCopy);
            pOptions.Controls.Add(pbBackground);
            pOptions.Controls.Add(lblMargin);
            pOptions.Controls.Add(tbMargin);
            pOptions.Controls.Add(lblRoundedCornerValue);
            pOptions.Controls.Add(lblPadding);
            pOptions.Controls.Add(lblPaddingValue);
            pOptions.Controls.Add(tbPadding);
            pOptions.Controls.Add(lblMarginValue);
            pOptions.Controls.Add(cbSmartPadding);
            pOptions.Controls.Add(lblRoundedCorner);
            pOptions.Controls.Add(lblBackground);
            pOptions.Controls.Add(tbRoundedCorner);
            resources.ApplyResources(pOptions, "pOptions");
            pOptions.Name = "pOptions";
            // 
            // btnShadowExpand
            // 
            btnShadowExpand.Image = Properties.Resources.plus_white;
            resources.ApplyResources(btnShadowExpand, "btnShadowExpand");
            btnShadowExpand.Name = "btnShadowExpand";
            btnShadowExpand.Tag = "+";
            btnShadowExpand.UseVisualStyleBackColor = true;
            btnShadowExpand.Click += btnShadowExpand_Click;
            // 
            // gbShadow
            // 
            gbShadow.Controls.Add(lblShadowAngleValue);
            gbShadow.Controls.Add(lblShadowDistanceValue);
            gbShadow.Controls.Add(lblShadowOpacityValue);
            gbShadow.Controls.Add(btnShadowColor);
            gbShadow.Controls.Add(tbShadowRadius);
            gbShadow.Controls.Add(tbShadowAngle);
            gbShadow.Controls.Add(lblShadowRadiusValue);
            gbShadow.Controls.Add(lblShadowAngle);
            gbShadow.Controls.Add(lblShadowRadius);
            gbShadow.Controls.Add(tbShadowDistance);
            gbShadow.Controls.Add(lblShadowOpacity);
            gbShadow.Controls.Add(lblShadowDistance);
            gbShadow.Controls.Add(tbShadowOpacity);
            resources.ApplyResources(gbShadow, "gbShadow");
            gbShadow.Name = "gbShadow";
            gbShadow.TabStop = false;
            // 
            // lblShadowAngleValue
            // 
            resources.ApplyResources(lblShadowAngleValue, "lblShadowAngleValue");
            lblShadowAngleValue.Name = "lblShadowAngleValue";
            // 
            // lblShadowDistanceValue
            // 
            resources.ApplyResources(lblShadowDistanceValue, "lblShadowDistanceValue");
            lblShadowDistanceValue.Name = "lblShadowDistanceValue";
            // 
            // lblShadowOpacityValue
            // 
            resources.ApplyResources(lblShadowOpacityValue, "lblShadowOpacityValue");
            lblShadowOpacityValue.Name = "lblShadowOpacityValue";
            // 
            // btnShadowColor
            // 
            btnShadowColor.Color = System.Drawing.Color.Empty;
            btnShadowColor.ColorPickerOptions = null;
            resources.ApplyResources(btnShadowColor, "btnShadowColor");
            btnShadowColor.Name = "btnShadowColor";
            btnShadowColor.UseVisualStyleBackColor = true;
            btnShadowColor.ColorChanged += btnShadowColor_ColorChanged;
            // 
            // tbShadowAngle
            // 
            resources.ApplyResources(tbShadowAngle, "tbShadowAngle");
            tbShadowAngle.Maximum = 360;
            tbShadowAngle.Name = "tbShadowAngle";
            tbShadowAngle.TickFrequency = 45;
            tbShadowAngle.Scroll += tbShadowAngle_Scroll;
            // 
            // lblShadowAngle
            // 
            resources.ApplyResources(lblShadowAngle, "lblShadowAngle");
            lblShadowAngle.Name = "lblShadowAngle";
            // 
            // tbShadowDistance
            // 
            resources.ApplyResources(tbShadowDistance, "tbShadowDistance");
            tbShadowDistance.Maximum = 100;
            tbShadowDistance.Name = "tbShadowDistance";
            tbShadowDistance.TickFrequency = 10;
            tbShadowDistance.Scroll += tbShadowDistance_Scroll;
            // 
            // lblShadowOpacity
            // 
            resources.ApplyResources(lblShadowOpacity, "lblShadowOpacity");
            lblShadowOpacity.Name = "lblShadowOpacity";
            // 
            // lblShadowDistance
            // 
            resources.ApplyResources(lblShadowDistance, "lblShadowDistance");
            lblShadowDistance.Name = "lblShadowDistance";
            // 
            // tbShadowOpacity
            // 
            resources.ApplyResources(tbShadowOpacity, "tbShadowOpacity");
            tbShadowOpacity.Maximum = 100;
            tbShadowOpacity.Name = "tbShadowOpacity";
            tbShadowOpacity.SmallChange = 10;
            tbShadowOpacity.TickFrequency = 10;
            tbShadowOpacity.Scroll += tbShadowOpacity_Scroll;
            // 
            // btnResetOptions
            // 
            resources.ApplyResources(btnResetOptions, "btnResetOptions");
            btnResetOptions.Name = "btnResetOptions";
            btnResetOptions.UseVisualStyleBackColor = true;
            btnResetOptions.Click += btnResetOptions_Click;
            // 
            // lblBackgroundImageFilePath
            // 
            resources.ApplyResources(lblBackgroundImageFilePath, "lblBackgroundImageFilePath");
            lblBackgroundImageFilePath.Name = "lblBackgroundImageFilePath";
            // 
            // btnBackgroundImageFilePathBrowse
            // 
            resources.ApplyResources(btnBackgroundImageFilePathBrowse, "btnBackgroundImageFilePathBrowse");
            btnBackgroundImageFilePathBrowse.Name = "btnBackgroundImageFilePathBrowse";
            btnBackgroundImageFilePathBrowse.UseVisualStyleBackColor = true;
            btnBackgroundImageFilePathBrowse.Click += btnBackgroundImageFilePathBrowse_Click;
            // 
            // cbBackgroundType
            // 
            cbBackgroundType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cbBackgroundType.FormattingEnabled = true;
            resources.ApplyResources(cbBackgroundType, "cbBackgroundType");
            cbBackgroundType.Name = "cbBackgroundType";
            cbBackgroundType.SelectedIndexChanged += cbBackgroundType_SelectedIndexChanged;
            // 
            // btnPrint
            // 
            resources.ApplyResources(btnPrint, "btnPrint");
            btnPrint.Image = Properties.Resources.printer;
            btnPrint.Name = "btnPrint";
            ttMain.SetToolTip(btnPrint, resources.GetString("btnPrint.ToolTip"));
            btnPrint.UseVisualStyleBackColor = true;
            btnPrint.Click += btnPrint_Click;
            // 
            // btnSave
            // 
            resources.ApplyResources(btnSave, "btnSave");
            btnSave.Image = Properties.Resources.disk_black;
            btnSave.Name = "btnSave";
            ttMain.SetToolTip(btnSave, resources.GetString("btnSave.ToolTip"));
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnUpload
            // 
            resources.ApplyResources(btnUpload, "btnUpload");
            btnUpload.Image = Properties.Resources.upload_cloud;
            btnUpload.Name = "btnUpload";
            ttMain.SetToolTip(btnUpload, resources.GetString("btnUpload.ToolTip"));
            btnUpload.UseVisualStyleBackColor = true;
            btnUpload.Click += btnUpload_Click;
            // 
            // btnSaveAs
            // 
            resources.ApplyResources(btnSaveAs, "btnSaveAs");
            btnSaveAs.Image = Properties.Resources.disks_black;
            btnSaveAs.Name = "btnSaveAs";
            ttMain.SetToolTip(btnSaveAs, resources.GetString("btnSaveAs.ToolTip"));
            btnSaveAs.UseVisualStyleBackColor = true;
            btnSaveAs.Click += btnSaveAs_Click;
            // 
            // btnCopy
            // 
            resources.ApplyResources(btnCopy, "btnCopy");
            btnCopy.Image = Properties.Resources.document_copy;
            btnCopy.Name = "btnCopy";
            ttMain.SetToolTip(btnCopy, resources.GetString("btnCopy.ToolTip"));
            btnCopy.UseVisualStyleBackColor = true;
            btnCopy.Click += btnCopy_Click;
            // 
            // pbBackground
            // 
            pbBackground.Cursor = System.Windows.Forms.Cursors.Hand;
            resources.ApplyResources(pbBackground, "pbBackground");
            pbBackground.Name = "pbBackground";
            pbBackground.TabStop = false;
            pbBackground.Click += pbBackground_Click;
            // 
            // ImageBeautifierForm
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            Controls.Add(tlpMain);
            Name = "ImageBeautifierForm";
            SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            Shown += ImageBeautifierForm_Shown;
            ((System.ComponentModel.ISupportInitialize)tbMargin).EndInit();
            ((System.ComponentModel.ISupportInitialize)tbPadding).EndInit();
            ((System.ComponentModel.ISupportInitialize)tbRoundedCorner).EndInit();
            ((System.ComponentModel.ISupportInitialize)tbShadowRadius).EndInit();
            tlpMain.ResumeLayout(false);
            pOptions.ResumeLayout(false);
            pOptions.PerformLayout();
            gbShadow.ResumeLayout(false);
            gbShadow.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)tbShadowAngle).EndInit();
            ((System.ComponentModel.ISupportInitialize)tbShadowDistance).EndInit();
            ((System.ComponentModel.ISupportInitialize)tbShadowOpacity).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbBackground).EndInit();
            ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label lblMargin;
        private System.Windows.Forms.TrackBar tbMargin;
        private System.Windows.Forms.Label lblPadding;
        private System.Windows.Forms.TrackBar tbPadding;
        private System.Windows.Forms.CheckBox cbSmartPadding;
        private System.Windows.Forms.Label lblRoundedCorner;
        private System.Windows.Forms.TrackBar tbRoundedCorner;
        private System.Windows.Forms.Label lblShadowRadius;
        private System.Windows.Forms.TrackBar tbShadowRadius;
        private System.Windows.Forms.Label lblBackground;
        private System.Windows.Forms.Label lblMarginValue;
        private System.Windows.Forms.Label lblPaddingValue;
        private System.Windows.Forms.Label lblRoundedCornerValue;
        private System.Windows.Forms.Label lblShadowRadiusValue;
        private System.Windows.Forms.TableLayoutPanel tlpMain;
        private System.Windows.Forms.Panel pOptions;
        private HelpersLib.MyPictureBox pbPreview;
        private System.Windows.Forms.PictureBox pbBackground;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnUpload;
        private System.Windows.Forms.Button btnSaveAs;
        private System.Windows.Forms.Button btnCopy;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.ToolTip ttMain;
        private System.Windows.Forms.ComboBox cbBackgroundType;
        private System.Windows.Forms.Button btnBackgroundImageFilePathBrowse;
        private System.Windows.Forms.Label lblBackgroundImageFilePath;
        private System.Windows.Forms.Button btnResetOptions;
        private System.Windows.Forms.TrackBar tbShadowOpacity;
        private System.Windows.Forms.Label lblShadowOpacity;
        private HelpersLib.ColorButton btnShadowColor;
        private System.Windows.Forms.TrackBar tbShadowAngle;
        private System.Windows.Forms.Label lblShadowAngle;
        private System.Windows.Forms.TrackBar tbShadowDistance;
        private System.Windows.Forms.Label lblShadowDistance;
        private System.Windows.Forms.GroupBox gbShadow;
        private System.Windows.Forms.Label lblShadowAngleValue;
        private System.Windows.Forms.Label lblShadowDistanceValue;
        private System.Windows.Forms.Label lblShadowOpacityValue;
        private System.Windows.Forms.Button btnShadowExpand;
    }
}