namespace ShareX.ScreenCaptureLib
{
    partial class StickerForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StickerForm));
            tscMain = new System.Windows.Forms.ToolStripContainer();
            ilvStickers = new Manina.Windows.Forms.ImageListView();
            tsMain = new System.Windows.Forms.ToolStrip();
            tslSearch = new System.Windows.Forms.ToolStripLabel();
            tstbSearch = new System.Windows.Forms.ToolStripTextBox();
            tslStickers = new System.Windows.Forms.ToolStripLabel();
            tscbStickers = new System.Windows.Forms.ToolStripComboBox();
            tsbEditStickers = new System.Windows.Forms.ToolStripButton();
            tslSize = new System.Windows.Forms.ToolStripLabel();
            tsnudSize = new ShareX.HelpersLib.ToolStripNumericUpDown();
            tscMain.ContentPanel.SuspendLayout();
            tscMain.TopToolStripPanel.SuspendLayout();
            tscMain.SuspendLayout();
            tsMain.SuspendLayout();
            SuspendLayout();
            // 
            // tscMain
            // 
            // 
            // tscMain.ContentPanel
            // 
            tscMain.ContentPanel.Controls.Add(ilvStickers);
            resources.ApplyResources(tscMain.ContentPanel, "tscMain.ContentPanel");
            resources.ApplyResources(tscMain, "tscMain");
            tscMain.Name = "tscMain";
            // 
            // tscMain.TopToolStripPanel
            // 
            tscMain.TopToolStripPanel.Controls.Add(tsMain);
            // 
            // ilvStickers
            // 
            ilvStickers.AllowItemReorder = false;
            ilvStickers.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(ilvStickers, "ilvStickers");
            ilvStickers.MultiSelect = false;
            ilvStickers.Name = "ilvStickers";
            ilvStickers.UseWIC = true;
            ilvStickers.ItemClick += ilvStickers_ItemClick;
            // 
            // tsMain
            // 
            resources.ApplyResources(tsMain, "tsMain");
            tsMain.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            tsMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { tslSearch, tstbSearch, tslStickers, tscbStickers, tsbEditStickers, tslSize, tsnudSize });
            tsMain.Name = "tsMain";
            tsMain.Stretch = true;
            // 
            // tslSearch
            // 
            tslSearch.Margin = new System.Windows.Forms.Padding(2, 1, 0, 2);
            tslSearch.Name = "tslSearch";
            resources.ApplyResources(tslSearch, "tslSearch");
            // 
            // tstbSearch
            // 
            tstbSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            tstbSearch.Name = "tstbSearch";
            resources.ApplyResources(tstbSearch, "tstbSearch");
            tstbSearch.KeyDown += tstbSearch_KeyDown;
            tstbSearch.KeyUp += tstbSearch_KeyUp;
            tstbSearch.TextChanged += tstbSearch_TextChanged;
            // 
            // tslStickers
            // 
            tslStickers.Margin = new System.Windows.Forms.Padding(2, 1, 0, 2);
            tslStickers.Name = "tslStickers";
            resources.ApplyResources(tslStickers, "tslStickers");
            // 
            // tscbStickers
            // 
            tscbStickers.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(tscbStickers, "tscbStickers");
            tscbStickers.Name = "tscbStickers";
            tscbStickers.SelectedIndexChanged += tscbStickers_SelectedIndexChanged;
            // 
            // tsbEditStickers
            // 
            tsbEditStickers.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            tsbEditStickers.Image = Properties.Resources.gear;
            resources.ApplyResources(tsbEditStickers, "tsbEditStickers");
            tsbEditStickers.Name = "tsbEditStickers";
            tsbEditStickers.Click += tsbEditStickers_Click;
            // 
            // tslSize
            // 
            tslSize.Margin = new System.Windows.Forms.Padding(2, 1, 0, 2);
            tslSize.Name = "tslSize";
            resources.ApplyResources(tslSize, "tslSize");
            // 
            // tsnudSize
            // 
            tsnudSize.Name = "tsnudSize";
            resources.ApplyResources(tsnudSize, "tsnudSize");
            tsnudSize.ValueChanged += tsnudSize_ValueChanged;
            // 
            // StickerForm
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            Controls.Add(tscMain);
            Name = "StickerForm";
            Shown += StickerForm_Shown;
            tscMain.ContentPanel.ResumeLayout(false);
            tscMain.TopToolStripPanel.ResumeLayout(false);
            tscMain.TopToolStripPanel.PerformLayout();
            tscMain.ResumeLayout(false);
            tscMain.PerformLayout();
            tsMain.ResumeLayout(false);
            tsMain.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private Manina.Windows.Forms.ImageListView ilvStickers;
        private System.Windows.Forms.ToolStripContainer tscMain;
        private System.Windows.Forms.ToolStrip tsMain;
        private System.Windows.Forms.ToolStripLabel tslSearch;
        private System.Windows.Forms.ToolStripTextBox tstbSearch;
        private System.Windows.Forms.ToolStripLabel tslStickers;
        private System.Windows.Forms.ToolStripLabel tslSize;
        private System.Windows.Forms.ToolStripComboBox tscbStickers;
        private HelpersLib.ToolStripNumericUpDown tsnudSize;
        private System.Windows.Forms.ToolStripButton tsbEditStickers;
    }
}