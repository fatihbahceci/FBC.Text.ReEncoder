namespace FBC.Text.ReEncoder
{
    partial class UCSelectFiles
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
            gjkhghjg = new FlowLayoutPanel();
            btnSelectFiles = new Button();
            btnRemoveSelected = new Button();
            ucFiles = new UCFileList();
            btnClear = new Button();
            gjkhghjg.SuspendLayout();
            SuspendLayout();
            // 
            // gjkhghjg
            // 
            gjkhghjg.Controls.Add(btnSelectFiles);
            gjkhghjg.Controls.Add(btnRemoveSelected);
            gjkhghjg.Controls.Add(btnClear);
            gjkhghjg.Dock = DockStyle.Bottom;
            gjkhghjg.Location = new Point(0, 289);
            gjkhghjg.Name = "gjkhghjg";
            gjkhghjg.Size = new Size(494, 31);
            gjkhghjg.TabIndex = 1;
            // 
            // btnSelectFiles
            // 
            btnSelectFiles.Location = new Point(3, 3);
            btnSelectFiles.Name = "btnSelectFiles";
            btnSelectFiles.Size = new Size(140, 23);
            btnSelectFiles.TabIndex = 0;
            btnSelectFiles.Text = "Select Files...";
            btnSelectFiles.UseVisualStyleBackColor = true;
            btnSelectFiles.Click += btnSelectFiles_Click;
            // 
            // btnRemoveSelected
            // 
            btnRemoveSelected.Location = new Point(149, 3);
            btnRemoveSelected.Name = "btnRemoveSelected";
            btnRemoveSelected.Size = new Size(162, 23);
            btnRemoveSelected.TabIndex = 1;
            btnRemoveSelected.Text = "Remove Selected(s)";
            btnRemoveSelected.UseVisualStyleBackColor = true;
            btnRemoveSelected.Click += btnRemoveSelected_Click;
            // 
            // ucFiles
            // 
            ucFiles.Dock = DockStyle.Fill;
            ucFiles.Location = new Point(0, 0);
            ucFiles.Name = "ucFiles";
            ucFiles.Size = new Size(494, 289);
            ucFiles.TabIndex = 2;
            ucFiles.SelectedItemsChanged += ucFiles_SelectedItemsChanged;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(317, 3);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(75, 23);
            btnClear.TabIndex = 2;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // UCSelectFiles
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(ucFiles);
            Controls.Add(gjkhghjg);
            Name = "UCSelectFiles";
            Size = new Size(494, 320);
            gjkhghjg.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private FlowLayoutPanel gjkhghjg;
        private Button btnSelectFiles;
        private Button btnRemoveSelected;
        private UCFileList ucFiles;
        private Button btnClear;
    }
}
