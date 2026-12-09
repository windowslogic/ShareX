namespace ShareX
{
    partial class HotkeySettingsForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HotkeySettingsForm));
            btnDuplicate = new System.Windows.Forms.Button();
            flpHotkeys = new System.Windows.Forms.FlowLayoutPanel();
            btnEdit = new System.Windows.Forms.Button();
            btnRemove = new System.Windows.Forms.Button();
            btnAdd = new System.Windows.Forms.Button();
            btnMoveUp = new System.Windows.Forms.Button();
            btnMoveDown = new System.Windows.Forms.Button();
            btnHotkeysDisabled = new System.Windows.Forms.Button();
            btnReset = new System.Windows.Forms.Button();
            SuspendLayout();
            // 
            // btnDuplicate
            // 
            resources.ApplyResources(btnDuplicate, "btnDuplicate");
            btnDuplicate.Name = "btnDuplicate";
            btnDuplicate.UseVisualStyleBackColor = true;
            btnDuplicate.Click += btnDuplicate_Click;
            // 
            // flpHotkeys
            // 
            resources.ApplyResources(flpHotkeys, "flpHotkeys");
            flpHotkeys.Name = "flpHotkeys";
            flpHotkeys.Layout += flpHotkeys_Layout;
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
            // btnAdd
            // 
            resources.ApplyResources(btnAdd, "btnAdd");
            btnAdd.Name = "btnAdd";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnMoveUp
            // 
            resources.ApplyResources(btnMoveUp, "btnMoveUp");
            btnMoveUp.Name = "btnMoveUp";
            btnMoveUp.UseVisualStyleBackColor = true;
            btnMoveUp.Click += btnMoveUp_Click;
            // 
            // btnMoveDown
            // 
            resources.ApplyResources(btnMoveDown, "btnMoveDown");
            btnMoveDown.Name = "btnMoveDown";
            btnMoveDown.UseVisualStyleBackColor = true;
            btnMoveDown.Click += btnMoveDown_Click;
            // 
            // btnHotkeysDisabled
            // 
            resources.ApplyResources(btnHotkeysDisabled, "btnHotkeysDisabled");
            btnHotkeysDisabled.Name = "btnHotkeysDisabled";
            btnHotkeysDisabled.UseVisualStyleBackColor = true;
            btnHotkeysDisabled.Click += btnHotkeysDisabled_Click;
            // 
            // btnReset
            // 
            resources.ApplyResources(btnReset, "btnReset");
            btnReset.Name = "btnReset";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // HotkeySettingsForm
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            BackColor = System.Drawing.SystemColors.Window;
            Controls.Add(btnReset);
            Controls.Add(btnHotkeysDisabled);
            Controls.Add(btnMoveDown);
            Controls.Add(btnMoveUp);
            Controls.Add(btnDuplicate);
            Controls.Add(flpHotkeys);
            Controls.Add(btnEdit);
            Controls.Add(btnRemove);
            Controls.Add(btnAdd);
            Name = "HotkeySettingsForm";
            SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            FormClosed += HotkeySettingsForm_FormClosed;
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnDuplicate;
        private System.Windows.Forms.FlowLayoutPanel flpHotkeys;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnMoveUp;
        private System.Windows.Forms.Button btnMoveDown;
        private System.Windows.Forms.Button btnHotkeysDisabled;
        private System.Windows.Forms.Button btnReset;
    }
}