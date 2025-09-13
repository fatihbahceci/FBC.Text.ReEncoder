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
    public partial class UCFinished : UserControl, IOptionHolder
    {
        public UCFinished()
        {
            InitializeComponent();
        }

        public PageType PageType => PageType.Finished;

        public event EventHandler? OptionsChanged;
        private EncodingJobData jobData = new EncodingJobData();
        public EncodingJobData GetJobData()
        {
            return jobData;
        }

        public void SetJobData(EncodingJobData? value)
        {
            this.jobData = value ?? new EncodingJobData();
        }
        public void SetResults(List<UCProcessing.FileStatus> results)
        {
            StringBuilder sb = new StringBuilder();
            int successCount = results.Count(r => r.Success);
            int failureCount = results.Count(r => !r.Success);
            sb.AppendLine($"Processing completed.");
            sb.AppendLine($"Successful: {successCount}");
            sb.AppendLine($"Failed: {failureCount}");
            sb.AppendLine();
            foreach (var result in results)
            {
                if (result.Success)
                {
                    sb.AppendLine($"[OK] {result.SourcePath} -> {result.TargetPath}");
                }
                else
                {
                    sb.AppendLine($"[FAILED] {result.SourcePath} -> {result.TargetPath}");
                    sb.AppendLine($"       {result.Message}");
                }
            }
            tbPreview.Text = sb.ToString();
        }
    }
}
