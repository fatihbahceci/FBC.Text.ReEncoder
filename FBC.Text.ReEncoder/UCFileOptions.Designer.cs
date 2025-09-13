namespace FBC.Text.ReEncoder
{
    partial class UCFileOptions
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
            tableLayoutPanel1 = new TableLayoutPanel();
            cbOverwrite = new CheckBox();
            lblOutDir = new Label();
            lblFileSuffix = new Label();
            tbFileSuffix = new TextBox();
            tbOutDir = new TextBox();
            cbSameAsSourceOutput = new CheckBox();
            btnSelectOutputtDir = new Button();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 40F));
            tableLayoutPanel1.Controls.Add(cbOverwrite, 0, 1);
            tableLayoutPanel1.Controls.Add(lblOutDir, 0, 2);
            tableLayoutPanel1.Controls.Add(lblFileSuffix, 0, 4);
            tableLayoutPanel1.Controls.Add(tbFileSuffix, 1, 4);
            tableLayoutPanel1.Controls.Add(tbOutDir, 1, 3);
            tableLayoutPanel1.Controls.Add(cbSameAsSourceOutput, 1, 2);
            tableLayoutPanel1.Controls.Add(btnSelectOutputtDir, 2, 3);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 6;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 33.334446F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3311157F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 33.334446F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Size = new Size(504, 239);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // cbOverwrite
            // 
            cbOverwrite.Anchor = AnchorStyles.Left;
            cbOverwrite.AutoSize = true;
            tableLayoutPanel1.SetColumnSpan(cbOverwrite, 3);
            cbOverwrite.Location = new Point(3, 37);
            cbOverwrite.Name = "cbOverwrite";
            cbOverwrite.Size = new Size(157, 19);
            cbOverwrite.TabIndex = 0;
            cbOverwrite.Text = "Overwrite the source file.";
            cbOverwrite.UseVisualStyleBackColor = true;
            cbOverwrite.CheckedChanged += cbOverwrite_CheckedChanged;
            // 
            // lblOutDir
            // 
            lblOutDir.Anchor = AnchorStyles.Left;
            lblOutDir.AutoSize = true;
            lblOutDir.Location = new Point(3, 111);
            lblOutDir.Name = "lblOutDir";
            tableLayoutPanel1.SetRowSpan(lblOutDir, 2);
            lblOutDir.Size = new Size(47, 15);
            lblOutDir.TabIndex = 1;
            lblOutDir.Text = "Out dir.";
            // 
            // lblFileSuffix
            // 
            lblFileSuffix.Anchor = AnchorStyles.Left;
            lblFileSuffix.AutoSize = true;
            lblFileSuffix.Location = new Point(3, 184);
            lblFileSuffix.Name = "lblFileSuffix";
            lblFileSuffix.Size = new Size(56, 15);
            lblFileSuffix.TabIndex = 1;
            lblFileSuffix.Text = "File suffix";
            // 
            // tbFileSuffix
            // 
            tbFileSuffix.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            tbFileSuffix.Location = new Point(235, 180);
            tbFileSuffix.Name = "tbFileSuffix";
            tbFileSuffix.Size = new Size(226, 23);
            tbFileSuffix.TabIndex = 2;
            tbFileSuffix.TextChanged += tbFileSuffix_TextChanged;
            // 
            // tbOutDir
            // 
            tbOutDir.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            tbOutDir.Location = new Point(235, 127);
            tbOutDir.Name = "tbOutDir";
            tbOutDir.Size = new Size(226, 23);
            tbOutDir.TabIndex = 2;
            tbOutDir.TextChanged += tbOutDir_TextChanged;
            // 
            // cbSameAsSourceOutput
            // 
            cbSameAsSourceOutput.Anchor = AnchorStyles.Left;
            cbSameAsSourceOutput.AutoSize = true;
            cbSameAsSourceOutput.Location = new Point(235, 83);
            cbSameAsSourceOutput.Name = "cbSameAsSourceOutput";
            cbSameAsSourceOutput.Size = new Size(194, 19);
            cbSameAsSourceOutput.TabIndex = 0;
            cbSameAsSourceOutput.Text = "Output dir is same as source file";
            cbSameAsSourceOutput.UseVisualStyleBackColor = true;
            cbSameAsSourceOutput.CheckedChanged += cbSameAsSourceOutput_CheckedChanged;
            // 
            // btnSelectOutputtDir
            // 
            btnSelectOutputtDir.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnSelectOutputtDir.Location = new Point(467, 127);
            btnSelectOutputtDir.Name = "btnSelectOutputtDir";
            btnSelectOutputtDir.Size = new Size(34, 23);
            btnSelectOutputtDir.TabIndex = 3;
            btnSelectOutputtDir.Text = "...";
            btnSelectOutputtDir.UseVisualStyleBackColor = true;
            btnSelectOutputtDir.Click += btnSelectOutputtDir_Click;
            // 
            // UCFileOptions
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tableLayoutPanel1);
            Name = "UCFileOptions";
            Size = new Size(504, 239);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private CheckBox cbOverwrite;
        private Label lblOutDir;
        private TextBox tbOutDir;
        private Button btnSelectOutputtDir;
        private Label lblFileSuffix;
        private TextBox tbFileSuffix;
        private CheckBox cbSameAsSourceOutput;
    }
}
