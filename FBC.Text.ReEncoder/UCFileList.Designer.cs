namespace FBC.Text.ReEncoder
{
    partial class UCFileList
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
            lvFileList = new ListView();
            chFileName = new ColumnHeader();
            chPath = new ColumnHeader();
            SuspendLayout();
            // 
            // lvFileList
            // 
            lvFileList.Columns.AddRange(new ColumnHeader[] { chFileName, chPath });
            lvFileList.Dock = DockStyle.Fill;
            lvFileList.Location = new Point(0, 0);
            lvFileList.Name = "lvFileList";
            lvFileList.Size = new Size(387, 271);
            lvFileList.TabIndex = 0;
            lvFileList.UseCompatibleStateImageBehavior = false;
            lvFileList.View = View.Details;
            // 
            // chFileName
            // 
            chFileName.Text = "File Name";
            // 
            // chPath
            // 
            chPath.Text = "Path";
            // 
            // UCFileList
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lvFileList);
            Name = "UCFileList";
            Size = new Size(387, 271);
            ResumeLayout(false);
        }

        #endregion

        private ListView lvFileList;
        private ColumnHeader chFileName;
        private ColumnHeader chPath;
    }
}
