namespace FBC.Text.ReEncoder
{
    partial class UCProcessing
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            pbStatus = new ProgressBar();
            lSuccess = new Label();
            lFailed = new Label();
            lCurrent = new Label();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 4;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24.1379318F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 75.86207F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Controls.Add(label1, 1, 1);
            tableLayoutPanel1.Controls.Add(label2, 1, 2);
            tableLayoutPanel1.Controls.Add(label3, 1, 3);
            tableLayoutPanel1.Controls.Add(pbStatus, 1, 4);
            tableLayoutPanel1.Controls.Add(lSuccess, 2, 1);
            tableLayoutPanel1.Controls.Add(lFailed, 2, 2);
            tableLayoutPanel1.Controls.Add(lCurrent, 2, 3);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 6;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel1.Size = new Size(592, 387);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Left;
            label1.AutoSize = true;
            label1.Location = new Point(23, 244);
            label1.Name = "label1";
            label1.Size = new Size(48, 15);
            label1.TabIndex = 0;
            label1.Text = "Success";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Left;
            label2.AutoSize = true;
            label2.Location = new Point(23, 274);
            label2.Name = "label2";
            label2.Size = new Size(38, 15);
            label2.TabIndex = 0;
            label2.Text = "Failed";
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Left;
            label3.AutoSize = true;
            label3.Location = new Point(23, 304);
            label3.Name = "label3";
            label3.Size = new Size(47, 15);
            label3.TabIndex = 0;
            label3.Text = "Current";
            // 
            // pbStatus
            // 
            pbStatus.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel1.SetColumnSpan(pbStatus, 2);
            pbStatus.Location = new Point(23, 330);
            pbStatus.Name = "pbStatus";
            pbStatus.Size = new Size(545, 23);
            pbStatus.TabIndex = 1;
            // 
            // lSuccess
            // 
            lSuccess.Anchor = AnchorStyles.Left;
            lSuccess.AutoSize = true;
            lSuccess.Location = new Point(156, 244);
            lSuccess.Name = "lSuccess";
            lSuccess.Size = new Size(12, 15);
            lSuccess.TabIndex = 0;
            lSuccess.Text = "-";
            // 
            // lFailed
            // 
            lFailed.Anchor = AnchorStyles.Left;
            lFailed.AutoSize = true;
            lFailed.Location = new Point(156, 274);
            lFailed.Name = "lFailed";
            lFailed.Size = new Size(12, 15);
            lFailed.TabIndex = 0;
            lFailed.Text = "-";
            // 
            // lCurrent
            // 
            lCurrent.Anchor = AnchorStyles.Left;
            lCurrent.AutoSize = true;
            lCurrent.Location = new Point(156, 304);
            lCurrent.Name = "lCurrent";
            lCurrent.Size = new Size(12, 15);
            lCurrent.TabIndex = 0;
            lCurrent.Text = "-";
            // 
            // UCProcessing
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tableLayoutPanel1);
            Name = "UCProcessing";
            Size = new Size(592, 387);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private Label label1;
        private Label label2;
        private Label label3;
        private ProgressBar pbStatus;
        private Label lSuccess;
        private Label lFailed;
        private Label lCurrent;
    }
}
