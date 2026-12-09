namespace ShareX
{
    partial class ActionsToolbarEditForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ActionsToolbarEditForm));
            btnRemove = new System.Windows.Forms.Button();
            btnAdd = new ShareX.HelpersLib.MenuButton();
            cmsAction = new System.Windows.Forms.ContextMenuStrip(components);
            lvActions = new ShareX.HelpersLib.MyListView();
            chAction = new System.Windows.Forms.ColumnHeader();
            ilMain = new System.Windows.Forms.ImageList(components);
            SuspendLayout();
            // 
            // btnRemove
            // 
            resources.ApplyResources(btnRemove, "btnRemove");
            btnRemove.Name = "btnRemove";
            btnRemove.UseVisualStyleBackColor = true;
            btnRemove.Click += btnRemove_Click;
            // 
            // btnAdd
            // 
            resources.ApplyResources(btnAdd, "btnAdd");
            btnAdd.Menu = cmsAction;
            btnAdd.Name = "btnAdd";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // cmsAction
            // 
            cmsAction.Name = "cmsAction";
            resources.ApplyResources(cmsAction, "cmsAction");
            // 
            // lvActions
            // 
            lvActions.AllowDrop = true;
            lvActions.AllowItemDrag = true;
            resources.ApplyResources(lvActions, "lvActions");
            lvActions.AutoFillColumn = true;
            lvActions.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { chAction });
            lvActions.FullRowSelect = true;
            lvActions.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.None;
            lvActions.MultiSelect = false;
            lvActions.Name = "lvActions";
            lvActions.SmallImageList = ilMain;
            lvActions.UseCompatibleStateImageBehavior = false;
            lvActions.View = System.Windows.Forms.View.Details;
            lvActions.ItemMoved += lvActions_ItemMoved;
            // 
            // chAction
            // 
            resources.ApplyResources(chAction, "chAction");
            // 
            // ilMain
            // 
            ilMain.ColorDepth = System.Windows.Forms.ColorDepth.Depth32Bit;
            resources.ApplyResources(ilMain, "ilMain");
            ilMain.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // ActionsToolbarEditForm
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.SystemColors.Window;
            Controls.Add(lvActions);
            Controls.Add(btnAdd);
            Controls.Add(btnRemove);
            Name = "ActionsToolbarEditForm";
            SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btnRemove;
        private HelpersLib.MenuButton btnAdd;
        private System.Windows.Forms.ContextMenuStrip cmsAction;
        private HelpersLib.MyListView lvActions;
        private System.Windows.Forms.ColumnHeader chAction;
        private System.Windows.Forms.ImageList ilMain;
    }
}