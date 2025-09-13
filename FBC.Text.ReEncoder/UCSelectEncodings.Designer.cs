namespace FBC.Text.ReEncoder
{
    partial class UCSelectEncodings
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
            splitContainer1 = new SplitContainer();
            groupBox3 = new GroupBox();
            ucFiles = new UCFileList();
            groupBox2 = new GroupBox();
            tbPreview = new TextBox();
            groupBox1 = new GroupBox();
            ucEncodingOptions = new UCEncodingOptions();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(groupBox3);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(groupBox2);
            splitContainer1.Panel2.Controls.Add(groupBox1);
            splitContainer1.Size = new Size(859, 537);
            splitContainer1.SplitterDistance = 286;
            splitContainer1.TabIndex = 0;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(ucFiles);
            groupBox3.Dock = DockStyle.Fill;
            groupBox3.Location = new Point(0, 0);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(286, 537);
            groupBox3.TabIndex = 0;
            groupBox3.TabStop = false;
            groupBox3.Text = "[ Pick a file to preview encoding results ]";
            // 
            // ucFiles
            // 
            ucFiles.Dock = DockStyle.Fill;
            ucFiles.Location = new Point(3, 19);
            ucFiles.MultiSelect = true;
            ucFiles.Name = "ucFiles";
            ucFiles.Size = new Size(280, 515);
            ucFiles.TabIndex = 0;
            ucFiles.SelectedItemsChanged += ucFiles_SelectedItemsChanged;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(tbPreview);
            groupBox2.Dock = DockStyle.Fill;
            groupBox2.Location = new Point(0, 105);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(569, 432);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "[File Preview]";
            // 
            // tbPreview
            // 
            tbPreview.Dock = DockStyle.Fill;
            tbPreview.Location = new Point(3, 19);
            tbPreview.Multiline = true;
            tbPreview.Name = "tbPreview";
            tbPreview.ReadOnly = true;
            tbPreview.ScrollBars = ScrollBars.Both;
            tbPreview.Size = new Size(563, 410);
            tbPreview.TabIndex = 0;
            tbPreview.WordWrap = false;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(ucEncodingOptions);
            groupBox1.Dock = DockStyle.Top;
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(569, 105);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "[ Encoding Options ]";
            // 
            // ucEncodingOptions
            // 
            ucEncodingOptions.Dock = DockStyle.Left;
            ucEncodingOptions.Location = new Point(3, 19);
            ucEncodingOptions.Name = "ucEncodingOptions";
            ucEncodingOptions.Size = new Size(376, 83);
            ucEncodingOptions.TabIndex = 0;
            ucEncodingOptions.SourceEncodingChanged += ucEncodingOptions_SourceEncodingChanged;
            ucEncodingOptions.TargetEncodingChanged += ucEncodingOptions_TargetEncodingChanged;
            // 
            // UCSelectEncodings
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(splitContainer1);
            Name = "UCSelectEncodings";
            Size = new Size(859, 537);
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitContainer1;
        private GroupBox groupBox2;
        private GroupBox groupBox1;
        private UCEncodingOptions ucEncodingOptions;
        private TextBox tbPreview;
        private GroupBox groupBox3;
        private UCFileList ucFiles;
    }
}
