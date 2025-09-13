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
    public partial class UCReadyToProcess : UserControl, IOptionHolder
    {
        public UCReadyToProcess()
        {
            InitializeComponent();
            tbPreview.Text = _jobData.Summary();
        }

        public PageType PageType => PageType.ReadyToProcess;

        public event EventHandler? OptionsChanged;
        private EncodingJobData? _jobData = new EncodingJobData();
        public EncodingJobData GetJobData()
        {
            return _jobData ?? new EncodingJobData();
        }

        public void SetJobData(EncodingJobData? value)
        {
            this._jobData = value ?? new EncodingJobData();
            tbPreview.Text = _jobData.Summary();
        }
    }
}
