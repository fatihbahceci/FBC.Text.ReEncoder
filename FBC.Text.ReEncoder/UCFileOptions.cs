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
    public partial class UCFileOptions : UserControl, IOptionHolder
    {
        public UCFileOptions()
        {
            InitializeComponent();
            adjustControls();
        }
        private EncodingJobData jobData = new EncodingJobData();

        public PageType PageType =>  PageType.ProcessOptions;

        public EncodingJobData GetJobData()
        {

            jobData.OverwriteFiles = cbOverwrite.Checked;
            jobData.SameAsSourceOutput = cbSameAsSourceOutput.Checked;
            jobData.OutputDirectory = tbOutDir.Text;
            jobData.FileSuffix = tbFileSuffix.Text;
            return jobData;
        }
        public void SetJobData(EncodingJobData? value)
        {
            jobData = value ?? new EncodingJobData();
            cbOverwrite.Checked = jobData.OverwriteFiles;
            cbSameAsSourceOutput.Checked = jobData.SameAsSourceOutput;
            tbOutDir.Text = jobData.OutputDirectory;
            tbFileSuffix.Text = jobData.FileSuffix;
            adjustControls();
        }

        public event EventHandler? OptionsChanged;
        private void cbOverwrite_CheckedChanged(object sender, EventArgs e)
        {
            adjustControls();
        }
        private void cbSameAsSourceOutput_CheckedChanged(object sender, EventArgs e)
        {
            adjustControls();
        }

        private void adjustControls()
        {
            bool overwrite = cbOverwrite.Checked;
            lblOutDir.Enabled =
            tbOutDir.Enabled =
            btnSelectOutputtDir.Enabled =
            cbSameAsSourceOutput.Enabled =
            lblFileSuffix.Enabled =
            tbFileSuffix.Enabled =
            !overwrite;
            if (overwrite)
            {

            }
            else
            {
                bool sameAsSource = cbSameAsSourceOutput.Checked;
                lblOutDir.Enabled =
                tbOutDir.Enabled =
                btnSelectOutputtDir.Enabled =
                !sameAsSource;

                if (string.IsNullOrEmpty(tbFileSuffix.Text))
                {
                    tbFileSuffix.Text = jobData.TargetEncoding?.Name ?? "_converted";
                }
            }
            OptionsChanged?.Invoke(this, EventArgs.Empty);
        }

        private void btnSelectOutputtDir_Click(object sender, EventArgs e)
        {
            using (var fbd = new FolderBrowserDialog())
            {
                fbd.Description = "Select Output Directory";
                fbd.ShowNewFolderButton = true;
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    tbOutDir.Text = fbd.SelectedPath;
                    adjustControls();
                }
            }
        }

        private void tbOutDir_TextChanged(object sender, EventArgs e)
        {
            adjustControls();
        }

        private void tbFileSuffix_TextChanged(object sender, EventArgs e)
        {
            adjustControls();
        }
    }
}
