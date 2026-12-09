namespace ShareX.ImageEffectsLib
{
    partial class ImageEffectsForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ImageEffectsForm));
            btnSaveImage = new System.Windows.Forms.Button();
            cmsEffects = new System.Windows.Forms.ContextMenuStrip(components);
            cmsLoadImage = new System.Windows.Forms.ContextMenuStrip(components);
            tsmiLoadImageFromFile = new System.Windows.Forms.ToolStripMenuItem();
            tsmiLoadImageFromClipboard = new System.Windows.Forms.ToolStripMenuItem();
            lblPresetName = new System.Windows.Forms.Label();
            txtPresetName = new System.Windows.Forms.TextBox();
            btnClose = new System.Windows.Forms.Button();
            btnOK = new System.Windows.Forms.Button();
            btnUploadImage = new System.Windows.Forms.Button();
            lblPresets = new System.Windows.Forms.Label();
            btnPackager = new System.Windows.Forms.Button();
            btnPresetNew = new System.Windows.Forms.Button();
            btnPresetRemove = new System.Windows.Forms.Button();
            btnPresetDuplicate = new System.Windows.Forms.Button();
            lblEffects = new System.Windows.Forms.Label();
            btnEffectAdd = new System.Windows.Forms.Button();
            btnEffectRemove = new System.Windows.Forms.Button();
            btnEffectDuplicate = new System.Windows.Forms.Button();
            btnEffectClear = new System.Windows.Forms.Button();
            btnEffectRefresh = new System.Windows.Forms.Button();
            ttMain = new System.Windows.Forms.ToolTip(components);
            pgSettings = new System.Windows.Forms.PropertyGrid();
            btnImageEffects = new System.Windows.Forms.Button();
            lblEffectName = new System.Windows.Forms.Label();
            txtEffectName = new System.Windows.Forms.TextBox();
            pbResult = new ShareX.HelpersLib.MyPictureBox();
            lvPresets = new ShareX.HelpersLib.MyListView();
            chPreset = new System.Windows.Forms.ColumnHeader();
            mbLoadImage = new ShareX.HelpersLib.MenuButton();
            lvEffects = new ShareX.HelpersLib.MyListView();
            chEffect = new System.Windows.Forms.ColumnHeader();
            cmsLoadImage.SuspendLayout();
            SuspendLayout();
            // 
            // btnSaveImage
            // 
            resources.ApplyResources(btnSaveImage, "btnSaveImage");
            btnSaveImage.Name = "btnSaveImage";
            btnSaveImage.UseVisualStyleBackColor = true;
            btnSaveImage.Click += btnSaveImage_Click;
            // 
            // cmsEffects
            // 
            cmsEffects.Name = "cmsEffects";
            cmsEffects.ShowImageMargin = false;
            resources.ApplyResources(cmsEffects, "cmsEffects");
            // 
            // cmsLoadImage
            // 
            cmsLoadImage.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { tsmiLoadImageFromFile, tsmiLoadImageFromClipboard });
            cmsLoadImage.Name = "cmsLoadImage";
            cmsLoadImage.ShowImageMargin = false;
            resources.ApplyResources(cmsLoadImage, "cmsLoadImage");
            // 
            // tsmiLoadImageFromFile
            // 
            tsmiLoadImageFromFile.Name = "tsmiLoadImageFromFile";
            resources.ApplyResources(tsmiLoadImageFromFile, "tsmiLoadImageFromFile");
            tsmiLoadImageFromFile.Click += tsmiLoadImageFromFile_Click;
            // 
            // tsmiLoadImageFromClipboard
            // 
            tsmiLoadImageFromClipboard.Name = "tsmiLoadImageFromClipboard";
            resources.ApplyResources(tsmiLoadImageFromClipboard, "tsmiLoadImageFromClipboard");
            tsmiLoadImageFromClipboard.Click += tsmiLoadImageFromClipboard_Click;
            // 
            // lblPresetName
            // 
            resources.ApplyResources(lblPresetName, "lblPresetName");
            lblPresetName.Name = "lblPresetName";
            // 
            // txtPresetName
            // 
            resources.ApplyResources(txtPresetName, "txtPresetName");
            txtPresetName.Name = "txtPresetName";
            txtPresetName.TextChanged += txtPresetName_TextChanged;
            // 
            // btnClose
            // 
            resources.ApplyResources(btnClose, "btnClose");
            btnClose.Name = "btnClose";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // btnOK
            // 
            resources.ApplyResources(btnOK, "btnOK");
            btnOK.Name = "btnOK";
            btnOK.UseVisualStyleBackColor = true;
            btnOK.Click += btnOK_Click;
            // 
            // btnUploadImage
            // 
            resources.ApplyResources(btnUploadImage, "btnUploadImage");
            btnUploadImage.Name = "btnUploadImage";
            btnUploadImage.UseVisualStyleBackColor = true;
            btnUploadImage.Click += btnUploadImage_Click;
            // 
            // lblPresets
            // 
            resources.ApplyResources(lblPresets, "lblPresets");
            lblPresets.Name = "lblPresets";
            // 
            // btnPackager
            // 
            resources.ApplyResources(btnPackager, "btnPackager");
            btnPackager.Name = "btnPackager";
            btnPackager.UseVisualStyleBackColor = true;
            btnPackager.Click += btnPackager_Click;
            // 
            // btnPresetNew
            // 
            btnPresetNew.Image = Properties.Resources.plus;
            resources.ApplyResources(btnPresetNew, "btnPresetNew");
            btnPresetNew.Name = "btnPresetNew";
            ttMain.SetToolTip(btnPresetNew, resources.GetString("btnPresetNew.ToolTip"));
            btnPresetNew.UseVisualStyleBackColor = true;
            btnPresetNew.Click += btnPresetNew_Click;
            // 
            // btnPresetRemove
            // 
            btnPresetRemove.Image = Properties.Resources.minus;
            resources.ApplyResources(btnPresetRemove, "btnPresetRemove");
            btnPresetRemove.Name = "btnPresetRemove";
            ttMain.SetToolTip(btnPresetRemove, resources.GetString("btnPresetRemove.ToolTip"));
            btnPresetRemove.UseVisualStyleBackColor = true;
            btnPresetRemove.Click += btnPresetRemove_Click;
            // 
            // btnPresetDuplicate
            // 
            btnPresetDuplicate.Image = Properties.Resources.document_copy;
            resources.ApplyResources(btnPresetDuplicate, "btnPresetDuplicate");
            btnPresetDuplicate.Name = "btnPresetDuplicate";
            ttMain.SetToolTip(btnPresetDuplicate, resources.GetString("btnPresetDuplicate.ToolTip"));
            btnPresetDuplicate.UseVisualStyleBackColor = true;
            btnPresetDuplicate.Click += btnPresetDuplicate_Click;
            // 
            // lblEffects
            // 
            resources.ApplyResources(lblEffects, "lblEffects");
            lblEffects.Name = "lblEffects";
            // 
            // btnEffectAdd
            // 
            btnEffectAdd.Image = Properties.Resources.plus;
            resources.ApplyResources(btnEffectAdd, "btnEffectAdd");
            btnEffectAdd.Name = "btnEffectAdd";
            ttMain.SetToolTip(btnEffectAdd, resources.GetString("btnEffectAdd.ToolTip"));
            btnEffectAdd.UseVisualStyleBackColor = true;
            btnEffectAdd.Click += btnEffectAdd_Click;
            // 
            // btnEffectRemove
            // 
            btnEffectRemove.Image = Properties.Resources.minus;
            resources.ApplyResources(btnEffectRemove, "btnEffectRemove");
            btnEffectRemove.Name = "btnEffectRemove";
            ttMain.SetToolTip(btnEffectRemove, resources.GetString("btnEffectRemove.ToolTip"));
            btnEffectRemove.UseVisualStyleBackColor = true;
            btnEffectRemove.Click += btnEffectRemove_Click;
            // 
            // btnEffectDuplicate
            // 
            btnEffectDuplicate.Image = Properties.Resources.document_copy;
            resources.ApplyResources(btnEffectDuplicate, "btnEffectDuplicate");
            btnEffectDuplicate.Name = "btnEffectDuplicate";
            ttMain.SetToolTip(btnEffectDuplicate, resources.GetString("btnEffectDuplicate.ToolTip"));
            btnEffectDuplicate.UseVisualStyleBackColor = true;
            btnEffectDuplicate.Click += btnEffectDuplicate_Click;
            // 
            // btnEffectClear
            // 
            btnEffectClear.Image = Properties.Resources.eraser;
            resources.ApplyResources(btnEffectClear, "btnEffectClear");
            btnEffectClear.Name = "btnEffectClear";
            ttMain.SetToolTip(btnEffectClear, resources.GetString("btnEffectClear.ToolTip"));
            btnEffectClear.UseVisualStyleBackColor = true;
            btnEffectClear.Click += btnEffectClear_Click;
            // 
            // btnEffectRefresh
            // 
            btnEffectRefresh.Image = Properties.Resources.arrow_circle_double_135;
            resources.ApplyResources(btnEffectRefresh, "btnEffectRefresh");
            btnEffectRefresh.Name = "btnEffectRefresh";
            ttMain.SetToolTip(btnEffectRefresh, resources.GetString("btnEffectRefresh.ToolTip"));
            btnEffectRefresh.UseVisualStyleBackColor = true;
            btnEffectRefresh.Click += btnEffectRefresh_Click;
            // 
            // ttMain
            // 
            ttMain.AutoPopDelay = 5000;
            ttMain.InitialDelay = 200;
            ttMain.ReshowDelay = 100;
            // 
            // pgSettings
            // 
            resources.ApplyResources(pgSettings, "pgSettings");
            pgSettings.BackColor = System.Drawing.SystemColors.Window;
            pgSettings.Name = "pgSettings";
            pgSettings.PropertySort = System.Windows.Forms.PropertySort.NoSort;
            pgSettings.ToolbarVisible = false;
            pgSettings.PropertyValueChanged += pgSettings_PropertyValueChanged;
            // 
            // btnImageEffects
            // 
            resources.ApplyResources(btnImageEffects, "btnImageEffects");
            btnImageEffects.Name = "btnImageEffects";
            btnImageEffects.UseVisualStyleBackColor = true;
            btnImageEffects.Click += btnImageEffects_Click;
            // 
            // lblEffectName
            // 
            resources.ApplyResources(lblEffectName, "lblEffectName");
            lblEffectName.Name = "lblEffectName";
            // 
            // txtEffectName
            // 
            resources.ApplyResources(txtEffectName, "txtEffectName");
            txtEffectName.Name = "txtEffectName";
            txtEffectName.TextChanged += txtEffectName_TextChanged;
            // 
            // pbResult
            // 
            resources.ApplyResources(pbResult, "pbResult");
            pbResult.BackColor = System.Drawing.SystemColors.Window;
            pbResult.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pbResult.DrawCheckeredBackground = true;
            pbResult.EnableRightClickMenu = true;
            pbResult.FullscreenOnClick = true;
            pbResult.Name = "pbResult";
            pbResult.PictureBoxBackColor = System.Drawing.SystemColors.Control;
            pbResult.ShowImageSizeLabel = true;
            pbResult.DragDrop += pbResult_DragDrop;
            pbResult.DragEnter += pbResult_DragEnter;
            // 
            // lvPresets
            // 
            lvPresets.AllowDrop = true;
            lvPresets.AllowItemDrag = true;
            resources.ApplyResources(lvPresets, "lvPresets");
            lvPresets.AutoFillColumn = true;
            lvPresets.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { chPreset });
            lvPresets.DisableDeselect = true;
            lvPresets.FullRowSelect = true;
            lvPresets.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.None;
            lvPresets.MultiSelect = false;
            lvPresets.Name = "lvPresets";
            lvPresets.UseCompatibleStateImageBehavior = false;
            lvPresets.View = System.Windows.Forms.View.Details;
            lvPresets.ItemMoving += lvPresets_ItemMoving;
            lvPresets.SelectedIndexChanged += lvPresets_SelectedIndexChanged;
            // 
            // chPreset
            // 
            resources.ApplyResources(chPreset, "chPreset");
            // 
            // mbLoadImage
            // 
            resources.ApplyResources(mbLoadImage, "mbLoadImage");
            mbLoadImage.Menu = cmsLoadImage;
            mbLoadImage.Name = "mbLoadImage";
            mbLoadImage.UseVisualStyleBackColor = true;
            // 
            // lvEffects
            // 
            lvEffects.AllowDrop = true;
            lvEffects.AllowItemDrag = true;
            resources.ApplyResources(lvEffects, "lvEffects");
            lvEffects.AutoFillColumn = true;
            lvEffects.CheckBoxes = true;
            lvEffects.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { chEffect });
            lvEffects.DisableDeselect = true;
            lvEffects.FullRowSelect = true;
            lvEffects.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.None;
            lvEffects.MultiSelect = false;
            lvEffects.Name = "lvEffects";
            lvEffects.UseCompatibleStateImageBehavior = false;
            lvEffects.View = System.Windows.Forms.View.Details;
            lvEffects.ItemMoved += lvEffects_ItemMoved;
            lvEffects.ItemChecked += lvEffects_ItemChecked;
            lvEffects.SelectedIndexChanged += lvEffects_SelectedIndexChanged;
            lvEffects.KeyDown += lvEffects_KeyDown;
            // 
            // chEffect
            // 
            resources.ApplyResources(chEffect, "chEffect");
            // 
            // ImageEffectsForm
            // 
            AllowDrop = true;
            resources.ApplyResources(this, "$this");
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            BackColor = System.Drawing.SystemColors.Window;
            Controls.Add(txtEffectName);
            Controls.Add(lblEffectName);
            Controls.Add(btnImageEffects);
            Controls.Add(pbResult);
            Controls.Add(pgSettings);
            Controls.Add(btnEffectRefresh);
            Controls.Add(btnEffectClear);
            Controls.Add(btnEffectDuplicate);
            Controls.Add(btnEffectRemove);
            Controls.Add(btnEffectAdd);
            Controls.Add(lblEffects);
            Controls.Add(lvPresets);
            Controls.Add(btnPresetDuplicate);
            Controls.Add(btnPresetRemove);
            Controls.Add(btnPresetNew);
            Controls.Add(btnPackager);
            Controls.Add(lblPresets);
            Controls.Add(btnUploadImage);
            Controls.Add(btnOK);
            Controls.Add(btnClose);
            Controls.Add(txtPresetName);
            Controls.Add(lblPresetName);
            Controls.Add(mbLoadImage);
            Controls.Add(btnSaveImage);
            Controls.Add(lvEffects);
            Name = "ImageEffectsForm";
            SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            Shown += ImageEffectsForm_Shown;
            DragDrop += ImageEffectsForm_DragDrop;
            DragEnter += ImageEffectsForm_DragEnter;
            cmsLoadImage.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PropertyGrid pgSettings;
        private ShareX.HelpersLib.MyListView lvEffects;
        private System.Windows.Forms.ColumnHeader chEffect;
        private ShareX.HelpersLib.MyPictureBox pbResult;
        private System.Windows.Forms.Button btnSaveImage;
        private System.Windows.Forms.ContextMenuStrip cmsEffects;
        private HelpersLib.MenuButton mbLoadImage;
        private System.Windows.Forms.ContextMenuStrip cmsLoadImage;
        private System.Windows.Forms.ToolStripMenuItem tsmiLoadImageFromFile;
        private System.Windows.Forms.ToolStripMenuItem tsmiLoadImageFromClipboard;
        private System.Windows.Forms.Label lblPresetName;
        private System.Windows.Forms.TextBox txtPresetName;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnUploadImage;
        private System.Windows.Forms.Label lblPresets;
        private System.Windows.Forms.Button btnPackager;
        private System.Windows.Forms.Button btnPresetNew;
        private System.Windows.Forms.Button btnPresetRemove;
        private System.Windows.Forms.Button btnPresetDuplicate;
        private HelpersLib.MyListView lvPresets;
        private System.Windows.Forms.Label lblEffects;
        private System.Windows.Forms.Button btnEffectAdd;
        private System.Windows.Forms.Button btnEffectRemove;
        private System.Windows.Forms.Button btnEffectDuplicate;
        private System.Windows.Forms.Button btnEffectClear;
        private System.Windows.Forms.Button btnEffectRefresh;
        private System.Windows.Forms.ColumnHeader chPreset;
        private System.Windows.Forms.ToolTip ttMain;
        private System.Windows.Forms.Button btnImageEffects;
        private System.Windows.Forms.Label lblEffectName;
        private System.Windows.Forms.TextBox txtEffectName;
    }
}

