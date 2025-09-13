using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FBC.Text.ReEncoder
{
    internal class TextHelper
    {
        private static EncodingInfo[]? _allEncodings;
        public static EncodingInfo[] AllEncodings
        {
            get
            {
                if (_allEncodings == null)
                {
                    Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
                    //var test = Encoding.GetEncodings().ToArray();
                    _allEncodings = Encoding.GetEncodings()
                        /*.Select(e => e.Name).*/
                        .OrderBy(e => e.Name, StringComparer.OrdinalIgnoreCase)
                        .ToArray();
                }

                return _allEncodings;
            }
        }
        public static Encoding GetFileEncoding(string filePath)
        {
            // Default to UTF-8 if no BOM is found
            Encoding encoding = Encoding.UTF8;
            using (var reader = new StreamReader(filePath, true))
            {
                if (reader.Peek() >= 0) // Check if the file is not empty
                {
                    reader.Read(); // Read the first character to trigger BOM detection
                    encoding = reader.CurrentEncoding;
                }
            }
            return encoding; // Return the name of the detected encoding
        }

        public static void ConvertEncoding(string sourceFilePath, string targetFilePath, Encoding sourceEncoding, Encoding targetEncoding)
        {
            string content = File.ReadAllText(sourceFilePath, sourceEncoding);
            File.WriteAllText(targetFilePath, content, targetEncoding);
        }
        public static void ConvertEncoding(string sourceFilePath, string targetFilePath, string sourceEncoding, string targetEncoding)
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            string content = File.ReadAllText(sourceFilePath, Encoding.GetEncoding(sourceEncoding));
            File.WriteAllText(targetFilePath, content, Encoding.GetEncoding(targetEncoding));
            //    string content = File.ReadAllText(sourceFilePath, Encoding.GetEncoding("windows-1254"));
            //    File.WriteAllText(targetFilePath, content, Encoding.UTF8);
        }

    }
}
