namespace ShareX
{
    partial class QuickTaskMenuEditorForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(QuickTaskMenuEditorForm));
            lvPresets = new ShareX.HelpersLib.MyListView();
            chName = new System.Windows.Forms.ColumnHeader();
            btnAdd = new System.Windows.Forms.Button();
            btnEdit = new System.Windows.Forms.Button();
            btnRemove = new System.Windows.Forms.Button();
            btnReset = new System.Windows.Forms.Button();
            btnClose = new System.Windows.Forms.Button();
            lblTip = new System.Windows.Forms.Label();
            SuspendLayout();
            // 
            // lvPresets
            // 
            lvPresets.AllowDrop = true;
            lvPresets.AllowItemDrag = true;
            resources.ApplyResources(lvPresets, "lvPresets");
            lvPresets.AutoFillColumn = true;
            lvPresets.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { chName });
            lvPresets.FullRowSelect = true;
            lvPresets.GridLines = true;
            lvPresets.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.None;
            lvPresets.Name = "lvPresets";
            lvPresets.UseCompatibleStateImageBehavior = false;
            lvPresets.View = System.Windows.Forms.View.Details;
            lvPresets.ItemMoved += lvPresets_ItemMoved;
            lvPresets.MouseDoubleClick += lvPresets_MouseDoubleClick;
            // 
            // chName
            // 
            resources.ApplyResources(chName, "chName");
            // 
            // btnAdd
            // 
            resources.ApplyResources(btnAdd, "btnAdd");
            btnAdd.Name = "btnAdd";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEdit
            // 
            resources.ApplyResources(btnEdit, "btnEdit");
            btnEdit.Name = "btnEdit";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnRemove
            // 
            resources.ApplyResources(btnRemove, "btnRemove");
            btnRemove.Name = "btnRemove";
            btnRemove.UseVisualStyleBackColor = true;
            btnRemove.Click += btnRemove_Click;
            // 
            // btnReset
            // 
            resources.ApplyResources(btnReset, "btnReset");
            btnReset.Name = "btnReset";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // btnClose
            // 
            resources.ApplyResources(btnClose, "btnClose");
            btnClose.Name = "btnClose";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // lblTip
            // 
            resources.ApplyResources(lblTip, "lblTip");
            lblTip.Name = "lblTip";
            // 
            // QuickTaskMenuEditorForm
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.SystemColors.Window;
            Controls.Add(lblTip);
            Controls.Add(btnClose);
            Controls.Add(btnReset);
            Controls.Add(btnRemove);
            Controls.Add(btnEdit);
            Controls.Add(btnAdd);
            Controls.Add(lvPresets);
            Name = "QuickTaskMenuEditorForm";
            SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private HelpersLib.MyListView lvPresets;
        private System.Windows.Forms.ColumnHeader chName;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblTip;
    }
}