namespace FBC.Text.ReEncoder
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            header = new FlowLayoutPanel();
            lblTitle = new Label();
            lblDescription = new Label();
            footer = new FlowLayoutPanel();
            btnRight = new Button();
            btnLeft = new Button();
            docker = new Panel();
            header.SuspendLayout();
            footer.SuspendLayout();
            SuspendLayout();
            // 
            // header
            // 
            header.Controls.Add(lblTitle);
            header.Controls.Add(lblDescription);
            header.Dock = DockStyle.Top;
            header.FlowDirection = FlowDirection.TopDown;
            header.Location = new Point(0, 0);
            header.Name = "header";
            header.Padding = new Padding(8);
            header.Size = new Size(790, 100);
            header.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTitle.Location = new Point(11, 8);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(57, 21);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "label1";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Segoe UI", 9F);
            lblDescription.Location = new Point(11, 29);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(38, 15);
            lblDescription.TabIndex = 1;
            lblDescription.Text = "label2";
            // 
            // footer
            // 
            footer.Controls.Add(btnRight);
            footer.Controls.Add(btnLeft);
            footer.Dock = DockStyle.Bottom;
            footer.FlowDirection = FlowDirection.RightToLeft;
            footer.Location = new Point(0, 464);
            footer.Name = "footer";
            footer.Size = new Size(790, 39);
            footer.TabIndex = 1;
            // 
            // btnRight
            // 
            btnRight.Location = new Point(712, 3);
            btnRight.Name = "btnRight";
            btnRight.Size = new Size(75, 23);
            btnRight.TabIndex = 0;
            btnRight.Text = "button1";
            btnRight.UseVisualStyleBackColor = true;
            btnRight.Click += btnRight_Click;
            // 
            // btnLeft
            // 
            btnLeft.Location = new Point(631, 3);
            btnLeft.Name = "btnLeft";
            btnLeft.Size = new Size(75, 23);
            btnLeft.TabIndex = 1;
            btnLeft.Text = "button2";
            btnLeft.UseVisualStyleBackColor = true;
            btnLeft.Click += btnLeft_Click;
            // 
            // docker
            // 
            docker.Dock = DockStyle.Fill;
            docker.Location = new Point(0, 100);
            docker.Name = "docker";
            docker.Size = new Size(790, 364);
            docker.TabIndex = 2;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(790, 503);
            Controls.Add(docker);
            Controls.Add(footer);
            Controls.Add(header);
            MinimumSize = new Size(640, 480);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Encoding";
            header.ResumeLayout(false);
            header.PerformLayout();
            footer.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel header;
        private Label lblTitle;
        private Label lblDescription;
        private FlowLayoutPanel footer;
        private Panel docker;
        private Button btnRight;
        private Button btnLeft;
    }
}
