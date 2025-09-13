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
    public partial class UCProcessing : UserControl, IOptionHolder
    {
        public class FileStatus
        {
            public string SourcePath { get; set; } = string.Empty;
            public string TargetPath { get; set; } = string.Empty;
            public bool Success { get; set; } = false;
            public string Message { get; set; } = string.Empty;
        }
        private List<FileStatus> fileStatusList = new List<FileStatus>();
        public List<FileStatus> GetResults() => fileStatusList;
        private int successCount = 0;
        private int failureCount = 0;
        private string currentFile = "-";
        private int totalFiles = 0;
        private void updateStatus()
        {
            lSuccess.Text = successCount.ToString();
            lFailed.Text = failureCount.ToString();
            lCurrent.Text = currentFile;
            pbStatus.Maximum = totalFiles;
            pbStatus.Value = successCount + failureCount;
            Application.DoEvents();
        }
        public UCProcessing()
        {
            InitializeComponent();
            updateStatus();
        }

        public EventHandler? ProcessingFinished;

        public PageType PageType => PageType.Processing;

        public event EventHandler? OptionsChanged;
        private EncodingJobData jobData = new EncodingJobData();
        public EncodingJobData GetJobData()
        {
            return jobData;
        }

        public void SetJobData(EncodingJobData? value)
        {
            this.jobData = value ?? new EncodingJobData();
            fileStatusList.Clear();
            successCount = 0;
            failureCount = 0;
            currentFile = "-";
            totalFiles = jobData.Files.Count;
            updateStatus();
        }
        volatile bool stop = false;
        internal void StartProcess()
        {
            try
            {
                stop = false;
                var files = jobData.Files;
                var sourceEncoding = jobData.SourceEncoding;
                var targetEncoding = jobData.TargetEncoding;
                if (files == null || files.Count == 0 || sourceEncoding == null || targetEncoding == null)
                {
                    MessageBox.Show(this, "Invalid job data.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                foreach (var file in files)
                {
                    if (stop) break;
                    currentFile = file;
                    updateStatus();
                    var status = new FileStatus();
                    status.SourcePath = file;
                    try
                    {
                        string targetPath = file;
                        if (!jobData.OverwriteFiles)
                        {
                            string outDir = jobData.SameAsSourceOutput ? System.IO.Path.GetDirectoryName(file) ?? string.Empty : jobData.OutputDirectory;
                            string fileName = System.IO.Path.GetFileNameWithoutExtension(file);
                            string extension = System.IO.Path.GetExtension(file);
                            string suffix = string.IsNullOrEmpty(jobData.FileSuffix) ? (targetEncoding.Name ?? "_converted") : jobData.FileSuffix;
                            targetPath = System.IO.Path.Combine(outDir, fileName + suffix + extension);
                        }
                        status.TargetPath = targetPath;
                        // Ensure output directory exists
                        string? targetDir = System.IO.Path.GetDirectoryName(targetPath);
                        if (!string.IsNullOrEmpty(targetDir) && !System.IO.Directory.Exists(targetDir))
                        {
                            System.IO.Directory.CreateDirectory(targetDir);
                        }
                        // Read all text with source encoding
                        string content = System.IO.File.ReadAllText(file, sourceEncoding.GetEncoding());
                        // Write all text with target encoding
                        System.IO.File.WriteAllText(targetPath, content, targetEncoding.GetEncoding());
                        status.Success = true;
                        status.Message = "Success";
                        successCount++;
                    }
                    catch (Exception ex)
                    {
                        status.Success = false;
                        status.Message = ex.Message;
                        failureCount++;
                    }
                    fileStatusList.Add(status);
                    updateStatus();
                }
            }
            finally
            {
                currentFile = "-";
                updateStatus();
                ProcessingFinished?.Invoke(this, EventArgs.Empty);

            }
        }

        internal void CancelProcess()
        {
            stop = true;
        }
    }
}
