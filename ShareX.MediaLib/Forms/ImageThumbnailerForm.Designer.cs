namespace ShareX.MediaLib
{
    partial class ImageThumbnailerForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ImageThumbnailerForm));
            lvImages = new ShareX.HelpersLib.MyListView();
            chImages = new System.Windows.Forms.ColumnHeader();
            btnAdd = new System.Windows.Forms.Button();
            btnRemove = new System.Windows.Forms.Button();
            lblWidth = new System.Windows.Forms.Label();
            nudWidth = new System.Windows.Forms.NumericUpDown();
            lblHeight = new System.Windows.Forms.Label();
            nudHeight = new System.Windows.Forms.NumericUpDown();
            lblOutputFilename = new System.Windows.Forms.Label();
            txtOutputFilename = new System.Windows.Forms.TextBox();
            btnGenerate = new System.Windows.Forms.Button();
            lblOutputFolder = new System.Windows.Forms.Label();
            txtOutputFolder = new System.Windows.Forms.TextBox();
            btnOutputFolder = new System.Windows.Forms.Button();
            lblQuality = new System.Windows.Forms.Label();
            nudQuality = new System.Windows.Forms.NumericUpDown();
            lblQualityPercentage = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)nudWidth).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudHeight).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudQuality).BeginInit();
            SuspendLayout();
            // 
            // lvImages
            // 
            lvImages.AllowDrop = true;
            lvImages.AllowItemDrag = true;
            lvImages.AutoFillColumn = true;
            lvImages.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { chImages });
            lvImages.FullRowSelect = true;
            lvImages.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.None;
            resources.ApplyResources(lvImages, "lvImages");
            lvImages.Name = "lvImages";
            lvImages.UseCompatibleStateImageBehavior = false;
            lvImages.View = System.Windows.Forms.View.Details;
            lvImages.SelectedIndexChanged += lvImages_SelectedIndexChanged;
            lvImages.DragDrop += lvImages_DragDrop;
            lvImages.DragEnter += lvImages_DragEnter;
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
            // lblWidth
            // 
            resources.ApplyResources(lblWidth, "lblWidth");
            lblWidth.Name = "lblWidth";
            // 
            // nudWidth
            // 
            resources.ApplyResources(nudWidth, "nudWidth");
            nudWidth.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            nudWidth.Name = "nudWidth";
            nudWidth.Value = new decimal(new int[] { 150, 0, 0, 0 });
            nudWidth.ValueChanged += nudWidth_ValueChanged;
            // 
            // lblHeight
            // 
            resources.ApplyResources(lblHeight, "lblHeight");
            lblHeight.Name = "lblHeight";
            // 
            // nudHeight
            // 
            resources.ApplyResources(nudHeight, "nudHeight");
            nudHeight.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            nudHeight.Name = "nudHeight";
            nudHeight.Value = new decimal(new int[] { 150, 0, 0, 0 });
            nudHeight.ValueChanged += nudHeight_ValueChanged;
            // 
            // lblOutputFilename
            // 
            resources.ApplyResources(lblOutputFilename, "lblOutputFilename");
            lblOutputFilename.Name = "lblOutputFilename";
            // 
            // txtOutputFilename
            // 
            resources.ApplyResources(txtOutputFilename, "txtOutputFilename");
            txtOutputFilename.Name = "txtOutputFilename";
            txtOutputFilename.TextChanged += txtOutputFilename_TextChanged;
            // 
            // btnGenerate
            // 
            resources.ApplyResources(btnGenerate, "btnGenerate");
            btnGenerate.Name = "btnGenerate";
            btnGenerate.UseVisualStyleBackColor = true;
            btnGenerate.Click += btnGenerate_Click;
            // 
            // lblOutputFolder
            // 
            resources.ApplyResources(lblOutputFolder, "lblOutputFolder");
            lblOutputFolder.Name = "lblOutputFolder";
            // 
            // txtOutputFolder
            // 
            resources.ApplyResources(txtOutputFolder, "txtOutputFolder");
            txtOutputFolder.Name = "txtOutputFolder";
            txtOutputFolder.TextChanged += txtOutputFolder_TextChanged;
            // 
            // btnOutputFolder
            // 
            resources.ApplyResources(btnOutputFolder, "btnOutputFolder");
            btnOutputFolder.Name = "btnOutputFolder";
            btnOutputFolder.UseVisualStyleBackColor = true;
            btnOutputFolder.Click += btnOutputFolder_Click;
            // 
            // lblQuality
            // 
            resources.ApplyResources(lblQuality, "lblQuality");
            lblQuality.Name = "lblQuality";
            // 
            // nudQuality
            // 
            resources.ApplyResources(nudQuality, "nudQuality");
            nudQuality.Name = "nudQuality";
            nudQuality.Value = new decimal(new int[] { 90, 0, 0, 0 });
            // 
            // lblQualityPercentage
            // 
            resources.ApplyResources(lblQualityPercentage, "lblQualityPercentage");
            lblQualityPercentage.Name = "lblQualityPercentage";
            // 
            // ImageThumbnailerForm
            // 
            AcceptButton = btnGenerate;
            resources.ApplyResources(this, "$this");
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            Controls.Add(lblQualityPercentage);
            Controls.Add(nudQuality);
            Controls.Add(lblQuality);
            Controls.Add(btnOutputFolder);
            Controls.Add(txtOutputFolder);
            Controls.Add(lblOutputFolder);
            Controls.Add(btnGenerate);
            Controls.Add(txtOutputFilename);
            Controls.Add(lblOutputFilename);
            Controls.Add(nudHeight);
            Controls.Add(lblHeight);
            Controls.Add(nudWidth);
            Controls.Add(lblWidth);
            Controls.Add(btnRemove);
            Controls.Add(btnAdd);
            Controls.Add(lvImages);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "ImageThumbnailerForm";
            ((System.ComponentModel.ISupportInitialize)nudWidth).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudHeight).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudQuality).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private HelpersLib.MyListView lvImages;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.Label lblWidth;
        private System.Windows.Forms.NumericUpDown nudWidth;
        private System.Windows.Forms.Label lblHeight;
        private System.Windows.Forms.NumericUpDown nudHeight;
        private System.Windows.Forms.Label lblOutputFilename;
        private System.Windows.Forms.TextBox txtOutputFilename;
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.ColumnHeader chImages;
        private System.Windows.Forms.Label lblOutputFolder;
        private System.Windows.Forms.TextBox txtOutputFolder;
        private System.Windows.Forms.Button btnOutputFolder;
        private System.Windows.Forms.Label lblQuality;
        private System.Windows.Forms.NumericUpDown nudQuality;
        private System.Windows.Forms.Label lblQualityPercentage;
    }
}