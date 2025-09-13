using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FBC.Text.ReEncoder
{
    public partial class UCSelectFiles : UserControl, IOptionHolder
    {
        public UCSelectFiles()
        {
            InitializeComponent();
            btnRemoveSelected.Enabled = false;
            ucFiles.MultiSelect = true;
        }

        private EncodingJobData jobData = new EncodingJobData();

        public PageType PageType => PageType.SelectFiles;

        public EncodingJobData GetJobData()
        {

            jobData.Files = ucFiles.GetFiles();
            return jobData;
        }
        public void SetJobData(EncodingJobData? value)
        {
            jobData = value ?? new EncodingJobData();
            ucFiles.SetFiles(jobData.Files);
        }
        public event EventHandler? OptionsChanged;


        private void btnSelectFiles_Click(object sender, EventArgs e)
        {
            var dlg = new OpenFileDialog
            {
                Multiselect = true,
                Title = "Select Text Files",
                Filter = "Text Files|*.txt;*.csv;*.log;*.xml;*.json| Subtitle Files|*.srt;*.sub;*.ass| All Files|*.*"
            };
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                ucFiles.AddFiles(dlg.FileNames);
                OptionsChanged?.Invoke(this, EventArgs.Empty);
            }
        }
        private void btnRemoveSelected_Click(object sender, EventArgs e)
        {
            ucFiles.RemoveSelectedFiles();
            btnRemoveSelected.Enabled = ucFiles.SelectedItemCount > 0;
            OptionsChanged?.Invoke(this, EventArgs.Empty);
        }

        private void ucFiles_SelectedItemsChanged(object sender, EventArgs e)
        {
            btnRemoveSelected.Enabled = ucFiles.SelectedItemCount > 0;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ucFiles.ClearFiles();
            btnRemoveSelected.Enabled = false;
            OptionsChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}