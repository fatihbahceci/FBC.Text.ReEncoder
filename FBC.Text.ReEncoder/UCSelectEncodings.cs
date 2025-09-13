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
    public partial class UCSelectEncodings : UserControl, IOptionHolder
    {
        private EncodingJobData jobData = new EncodingJobData();

        public PageType PageType =>  PageType.SelectEncodings;

        public EncodingJobData GetJobData()
        {

            jobData.SourceEncoding = ucEncodingOptions.SourceEncoding;
            jobData.TargetEncoding = ucEncodingOptions.TargetEncoding;
            //jobData.Files = ucFiles.GetFiles();
            return jobData;
        }
        public void SetJobData(EncodingJobData? value)
        {
            jobData = value ?? new EncodingJobData();
            ucEncodingOptions.SourceEncoding = jobData.SourceEncoding;
            ucEncodingOptions.TargetEncoding = jobData.TargetEncoding;
            ucFiles.SetFiles(jobData.Files);
            PickPreviewText();
        }
        public event EventHandler? OptionsChanged;

        public UCSelectEncodings()
        {
            InitializeComponent();
            ucFiles.MultiSelect = false;
        }
        private void PickPreviewText()
        {
            var sourceEnc = ucEncodingOptions.SourceEncoding;
            var selectedFile = ucFiles.GetFirstSelectedFile();
            if (string.IsNullOrEmpty(selectedFile))
            {
                tbPreview.Text = "Please select a file to preview.";
            }
            else if (sourceEnc == null)
            {
                tbPreview.Text = "Please select a source encoding.";
            }
            else
            {
                try
                {
                    var text = File.ReadAllText(selectedFile, sourceEnc.GetEncoding());
                    tbPreview.Text = text;
                }
                catch (Exception ex)
                {
                    tbPreview.Text = $"Error reading file:\r\n{ex.Message}";
                }
            }
        }

        private void ucFiles_SelectedItemsChanged(object sender, EventArgs e)
        {
            PickPreviewText();
        }

        private void ucEncodingOptions_SourceEncodingChanged(object sender, EncodingInfo e)
        {
            PickPreviewText();
            OptionsChanged?.Invoke(this, EventArgs.Empty);
        }
        private void ucEncodingOptions_TargetEncodingChanged(object sender, EncodingInfo e)
        {
            OptionsChanged?.Invoke(this, EventArgs.Empty);
        }
        internal bool IsAnyEncodingSelected()
        {
            return ucEncodingOptions.SourceEncoding != null && ucEncodingOptions.TargetEncoding != null;
        }
    }
}
