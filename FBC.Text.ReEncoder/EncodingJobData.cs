using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FBC.Text.ReEncoder
{
    public class EncodingJobData
    {
        public List<string> Files { get; set; } = new List<string>();
        public EncodingInfo? SourceEncoding { get; set; }
        public EncodingInfo? TargetEncoding { get; set; }
        public bool OverwriteFiles { get; set; }
        public bool SameAsSourceOutput { get; set; }
        public string OutputDirectory { get; set; } = string.Empty;
        public string FileSuffix { get; set; } = string.Empty;
        public EncodingJobData()
        {
            Files = new List<string>();
            SourceEncoding = TextHelper.AllEncodings.FirstOrDefault(e => e.Name == "windows-1254") ?? TextHelper.AllEncodings.FirstOrDefault();
            TargetEncoding = TextHelper.AllEncodings.FirstOrDefault(e => e.Name == "utf-8") ?? TextHelper.AllEncodings.FirstOrDefault();
            OverwriteFiles = false;
            SameAsSourceOutput = true;
            OutputDirectory = string.Empty;
            FileSuffix = "_utf8";
        }
        public string ValidateFiles()
        {
            StringBuilder sb = new StringBuilder();
            if (Files == null || Files.Count == 0)
            {
                sb.AppendLine("No files selected.");
            }
            else
            {
                foreach (var file in Files)
                {
                    if (!System.IO.File.Exists(file))
                    {
                        sb.AppendLine($"File does not exist: {file}");
                    }
                }
            }
            return sb.ToString().Trim(' ', '\r', '\n');
        }
        public string ValidateEncodings()
        {
            StringBuilder sb = new StringBuilder(ValidateFiles());
            if (SourceEncoding == null)
            {
                sb.AppendLine("Source encoding not selected.");
            }
            if (TargetEncoding == null)
            {
                sb.AppendLine("Target encoding not selected.");
            }
            return sb.ToString().Trim(' ', '\r', '\n');
        }
        public string Validate()
        {
            StringBuilder sb = new StringBuilder(ValidateEncodings());
            if (!OverwriteFiles)
            {
                if (SameAsSourceOutput)
                {
                    if (string.IsNullOrEmpty(FileSuffix))
                    {
                        sb.AppendLine("File suffix not specified.");
                    }
                    else
                    if (FileSuffix.IndexOfAny(System.IO.Path.GetInvalidFileNameChars()) >= 0)
                    {
                        sb.AppendLine("File suffix contains invalid characters.");
                    }
                }
                else
                {
                    if (string.IsNullOrEmpty(OutputDirectory))
                    {
                        sb.AppendLine("Output directory not specified.");
                    }
                    else
                    if (!System.IO.Directory.Exists(OutputDirectory))
                    {
                        sb.AppendLine("Output directory does not exist.");
                    }
                }

            }
            return sb.ToString().Trim(' ', '\r', '\n');
        }
        public string Summary()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"Files to process     : {Files.Count}");
            sb.AppendLine($"Source Encoding      : {(SourceEncoding != null ? SourceEncoding.Name : "Not selected")}");
            sb.AppendLine($"Target Encoding      : {(TargetEncoding != null ? TargetEncoding.Name : "Not selected")}");
            sb.AppendLine($"Overwrite Files      : {OverwriteFiles}");
            sb.AppendLine($"Same As Source Output: {SameAsSourceOutput}");
            sb.AppendLine($"Output Directory     : {OutputDirectory}");
            sb.AppendLine($"File Suffix          : {FileSuffix}");
            return sb.ToString().Trim(' ', '\r', '\n');
        }
    }
}