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
    public partial class UCEncodingOptions : UserControl
    {
        public event EventHandler<EncodingInfo?>? SourceEncodingChanged;
        public event EventHandler<EncodingInfo?>? TargetEncodingChanged;
        public EncodingInfo? SourceEncoding
        {
            get { return cbSourceEncoding.SelectedItem as EncodingInfo; }
            set { cbSourceEncoding.SelectedItem = value; }
        }
        public EncodingInfo? TargetEncoding
        {
            get { return cbTargetEncoding.SelectedItem as EncodingInfo; }
            set { cbTargetEncoding.SelectedItem = value; }
        }
        public UCEncodingOptions()
        {
            InitializeComponent();
            //Set combobox fixed and fill encoding list
            var enccodings = TextHelper.AllEncodings;
            cbSourceEncoding.DropDownStyle = ComboBoxStyle.DropDownList;
            cbTargetEncoding.DropDownStyle = ComboBoxStyle.DropDownList;
            foreach (var enc in enccodings)
            {
                cbSourceEncoding.Items.Add(enc);
                cbTargetEncoding.Items.Add(enc);
            }
            //cbSourceEncoding.DisplayMember = nameof(EncodingInfo.Name);
            //cbTargetEncoding.DisplayMember = nameof(EncodingInfo.Name);
            //Set display format for combobox items to "{Name}(CodePage)"
            cbSourceEncoding.Format += (s, e) =>
            {
                if (e.ListItem is EncodingInfo enc)
                {
                    e.Value = $"{enc.Name} ({enc.CodePage})";
                }
            };
            cbTargetEncoding.Format += (s, e) =>
            {
                if (e.ListItem is EncodingInfo enc)
                {
                    e.Value = $"{enc.Name} ({enc.CodePage})";
                }
            };
            //Set default selected encoding to UTF-8
            cbSourceEncoding.SelectedItem = enccodings.FirstOrDefault(e => e.Name.Equals("windows-1254", StringComparison.OrdinalIgnoreCase));
            cbTargetEncoding.SelectedItem = enccodings.FirstOrDefault(e => e.Name.Equals("utf-8", StringComparison.OrdinalIgnoreCase));
            //Raise event when selected encoding changes if is not design mode
            if (!DesignMode)
            {
                cbSourceEncoding.SelectedIndexChanged += (s, e) =>
                {
                    if (cbSourceEncoding.SelectedItem is EncodingInfo enc)
                    {
                        SourceEncodingChanged?.Invoke(this, enc);
                    }
                    else
                    {
                        SourceEncodingChanged?.Invoke(this, null);
                    }
                };
                cbTargetEncoding.SelectedIndexChanged += (s, e) =>
                {
                    if (cbTargetEncoding.SelectedItem is EncodingInfo enc)
                    {
                        TargetEncodingChanged?.Invoke(this, enc);
                    }
                    else
                    {
                        TargetEncodingChanged?.Invoke(this, null);
                    }
                };

                if (cbSourceEncoding.SelectedItem is EncodingInfo enc)
                {
                    SourceEncodingChanged?.Invoke(this, enc);
                }
                else
                {
                    SourceEncodingChanged?.Invoke(this, null);
                }
                if (cbTargetEncoding.SelectedItem is EncodingInfo enc2)
                {
                    TargetEncodingChanged?.Invoke(this, enc2);
                }
                else
                {
                    TargetEncodingChanged?.Invoke(this, null);
                }
            }

        }
    }
}
