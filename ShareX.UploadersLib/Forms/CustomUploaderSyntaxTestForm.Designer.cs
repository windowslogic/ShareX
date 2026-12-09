namespace ShareX.UploadersLib
{
    partial class CustomUploaderSyntaxTestForm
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
            lblResponseText = new System.Windows.Forms.Label();
            lblURLSyntax = new System.Windows.Forms.Label();
            lblResult = new System.Windows.Forms.Label();
            txtResult = new System.Windows.Forms.TextBox();
            rtbURLSyntax = new System.Windows.Forms.RichTextBox();
            pURLSyntax = new System.Windows.Forms.Panel();
            pResponseText = new System.Windows.Forms.Panel();
            rtbResponseText = new System.Windows.Forms.RichTextBox();
            pURLSyntax.SuspendLayout();
            pResponseText.SuspendLayout();
            SuspendLayout();
            // 
            // lblResponseText
            // 
            lblResponseText.AutoSize = true;
            lblResponseText.Location = new System.Drawing.Point(15, 18);
            lblResponseText.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblResponseText.Name = "lblResponseText";
            lblResponseText.Size = new System.Drawing.Size(83, 15);
            lblResponseText.TabIndex = 4;
            lblResponseText.Text = "Response text:";
            // 
            // lblURLSyntax
            // 
            lblURLSyntax.AutoSize = true;
            lblURLSyntax.Location = new System.Drawing.Point(15, 240);
            lblURLSyntax.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblURLSyntax.Name = "lblURLSyntax";
            lblURLSyntax.Size = new System.Drawing.Size(68, 15);
            lblURLSyntax.TabIndex = 0;
            lblURLSyntax.Text = "URL syntax:";
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Location = new System.Drawing.Point(15, 295);
            lblResult.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblResult.Name = "lblResult";
            lblResult.Size = new System.Drawing.Size(42, 15);
            lblResult.TabIndex = 2;
            lblResult.Text = "Result:";
            // 
            // txtResult
            // 
            txtResult.Location = new System.Drawing.Point(19, 314);
            txtResult.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            txtResult.Multiline = true;
            txtResult.Name = "txtResult";
            txtResult.ReadOnly = true;
            txtResult.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            txtResult.Size = new System.Drawing.Size(662, 64);
            txtResult.TabIndex = 3;
            // 
            // rtbURLSyntax
            // 
            rtbURLSyntax.BorderStyle = System.Windows.Forms.BorderStyle.None;
            rtbURLSyntax.DetectUrls = false;
            rtbURLSyntax.Dock = System.Windows.Forms.DockStyle.Fill;
            rtbURLSyntax.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            rtbURLSyntax.Location = new System.Drawing.Point(2, 2);
            rtbURLSyntax.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            rtbURLSyntax.Multiline = false;
            rtbURLSyntax.Name = "rtbURLSyntax";
            rtbURLSyntax.Size = new System.Drawing.Size(656, 17);
            rtbURLSyntax.TabIndex = 0;
            rtbURLSyntax.Text = "";
            rtbURLSyntax.TextChanged += rtbURLSyntax_TextChanged;
            // 
            // pURLSyntax
            // 
            pURLSyntax.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pURLSyntax.Controls.Add(rtbURLSyntax);
            pURLSyntax.Location = new System.Drawing.Point(19, 258);
            pURLSyntax.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            pURLSyntax.Name = "pURLSyntax";
            pURLSyntax.Padding = new System.Windows.Forms.Padding(2);
            pURLSyntax.Size = new System.Drawing.Size(662, 23);
            pURLSyntax.TabIndex = 1;
            // 
            // pResponseText
            // 
            pResponseText.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pResponseText.Controls.Add(rtbResponseText);
            pResponseText.Location = new System.Drawing.Point(19, 37);
            pResponseText.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            pResponseText.Name = "pResponseText";
            pResponseText.Padding = new System.Windows.Forms.Padding(2);
            pResponseText.Size = new System.Drawing.Size(662, 194);
            pResponseText.TabIndex = 5;
            // 
            // rtbResponseText
            // 
            rtbResponseText.BorderStyle = System.Windows.Forms.BorderStyle.None;
            rtbResponseText.DetectUrls = false;
            rtbResponseText.Dock = System.Windows.Forms.DockStyle.Fill;
            rtbResponseText.Location = new System.Drawing.Point(2, 2);
            rtbResponseText.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            rtbResponseText.Name = "rtbResponseText";
            rtbResponseText.Size = new System.Drawing.Size(656, 188);
            rtbResponseText.TabIndex = 0;
            rtbResponseText.Text = "";
            // 
            // CustomUploaderSyntaxTestForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(700, 397);
            Controls.Add(pResponseText);
            Controls.Add(pURLSyntax);
            Controls.Add(txtResult);
            Controls.Add(lblResult);
            Controls.Add(lblURLSyntax);
            Controls.Add(lblResponseText);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            MaximizeBox = false;
            Name = "CustomUploaderSyntaxTestForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "ShareX - Custom Uploader Syntax Test";
            pURLSyntax.ResumeLayout(false);
            pResponseText.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblResponseText;
        private System.Windows.Forms.Label lblURLSyntax;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.TextBox txtResult;
        private System.Windows.Forms.RichTextBox rtbURLSyntax;
        private System.Windows.Forms.Panel pURLSyntax;
        private System.Windows.Forms.Panel pResponseText;
        private System.Windows.Forms.RichTextBox rtbResponseText;
    }
}