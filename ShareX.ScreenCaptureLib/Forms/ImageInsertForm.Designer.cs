namespace ShareX.ScreenCaptureLib
{
    partial class ImageInsertForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ImageInsertForm));
            btnCenter = new System.Windows.Forms.Button();
            btnCanvasExpandDown = new System.Windows.Forms.Button();
            btnCanvasExpandRight = new System.Windows.Forms.Button();
            SuspendLayout();
            // 
            // btnCenter
            // 
            resources.ApplyResources(btnCenter, "btnCenter");
            btnCenter.Image = Properties.Resources.layout_center;
            btnCenter.Name = "btnCenter";
            btnCenter.UseVisualStyleBackColor = true;
            btnCenter.Click += btnCenter_Click;
            // 
            // btnCanvasExpandDown
            // 
            resources.ApplyResources(btnCanvasExpandDown, "btnCanvasExpandDown");
            btnCanvasExpandDown.Image = Properties.Resources.layout_split_vertical;
            btnCanvasExpandDown.Name = "btnCanvasExpandDown";
            btnCanvasExpandDown.UseVisualStyleBackColor = true;
            btnCanvasExpandDown.Click += btnCanvasExpandDown_Click;
            // 
            // btnCanvasExpandRight
            // 
            resources.ApplyResources(btnCanvasExpandRight, "btnCanvasExpandRight");
            btnCanvasExpandRight.Image = Properties.Resources.layout_split;
            btnCanvasExpandRight.Name = "btnCanvasExpandRight";
            btnCanvasExpandRight.UseVisualStyleBackColor = true;
            btnCanvasExpandRight.Click += btnCanvasExpandRight_Click;
            // 
            // ImageInsertForm
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            Controls.Add(btnCanvasExpandRight);
            Controls.Add(btnCanvasExpandDown);
            Controls.Add(btnCenter);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ImageInsertForm";
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnCenter;
        private System.Windows.Forms.Button btnCanvasExpandDown;
        private System.Windows.Forms.Button btnCanvasExpandRight;
    }
}