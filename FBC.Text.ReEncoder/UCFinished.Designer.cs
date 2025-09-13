namespace FBC.Text.ReEncoder
{
    partial class UCFinished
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tbPreview = new TextBox();
            SuspendLayout();
            // 
            // tbPreview
            // 
            tbPreview.Dock = DockStyle.Fill;
            tbPreview.Font = new Font("Lucida Console", 9F);
            tbPreview.Location = new Point(0, 0);
            tbPreview.Multiline = true;
            tbPreview.Name = "tbPreview";
            tbPreview.ReadOnly = true;
            tbPreview.ScrollBars = ScrollBars.Both;
            tbPreview.Size = new Size(644, 504);
            tbPreview.TabIndex = 2;
            tbPreview.WordWrap = false;
            // 
            // UCFinished
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tbPreview);
            Name = "UCFinished";
            Size = new Size(644, 504);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox tbPreview;
    }
}
