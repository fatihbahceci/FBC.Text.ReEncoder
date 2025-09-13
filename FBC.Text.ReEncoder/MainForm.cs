using System.Diagnostics;

namespace FBC.Text.ReEncoder
{
    public partial class MainForm : Form
    {
        private UserControl currentControl = null!;

        private void adjustButtons()
        {
            IOptionHolder optionHolder = (IOptionHolder)currentControl;
            btnLeft.Text = optionHolder.PreviousButtonText();
            btnRight.Text = optionHolder.NextButtonText();
            btnLeft.Enabled = optionHolder.CanGoPrevious();
            btnRight.Enabled = optionHolder.CanGoNext();
            lblTitle.Text = optionHolder.Title();
            lblDescription.Text = optionHolder.Description();
        }
        public MainForm()
        {
            InitializeComponent();
            putUserControl(new UCSelectFiles());
            adjustButtons();
        }
        private void putUserControl(UserControl userControl)
        {
            docker.Controls.Clear();
            userControl.Dock = DockStyle.Fill;
            docker.Controls.Add(userControl);
            userControl.BringToFront();
            userControl.Focus();
            if (currentControl != null)
            {
                ((IOptionHolder)userControl)!.SetJobData(((IOptionHolder)currentControl)!.GetJobData());
            }
            currentControl = userControl;
            ((IOptionHolder)currentControl)!.OptionsChanged += (s, e) => adjustButtons();
            adjustButtons();
        }

        private void btnRight_Click(object sender, EventArgs e)
        {
            IOptionHolder optionHolder = (IOptionHolder)currentControl;

            var validationResult = optionHolder.PageType switch
            {
                PageType.SelectFiles => optionHolder.GetJobData().ValidateFiles(),
                PageType.SelectEncodings => optionHolder.GetJobData().ValidateEncodings(),
                PageType.ProcessOptions => optionHolder.GetJobData().Validate(),
                _ => string.Empty
            };
            if (!string.IsNullOrEmpty(validationResult))
            {
                MessageBox.Show(this, validationResult, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            switch (optionHolder.PageType)
            {
                /*  SelectFiles,
                 * SelectEncodings,
                 * ProcessOptions,
                 * ReadyToProcess,
                 * Processing,
                 * Finished
                 */
                case PageType.SelectFiles:
                    putUserControl(new UCSelectEncodings());
                    break;
                case PageType.SelectEncodings:
                    putUserControl(new UCFileOptions());
                    break;
                case PageType.ProcessOptions:
                    putUserControl(new UCReadyToProcess());
                    break;
                case PageType.ReadyToProcess:
                    var ucProcessing = new UCProcessing();
                    putUserControl(ucProcessing);
                    ucProcessing.ProcessingFinished += (s, e) =>
                    {
                        var finishedControl = new UCFinished();
                        finishedControl.SetResults((s as UCProcessing)?.GetResults() ?? new List<UCProcessing.FileStatus>());
                        putUserControl(finishedControl);
                    };
                    ucProcessing.StartProcess();
                    break;
                case PageType.Processing:
                    if (MessageBox.Show(this, "Are you sure you want to cancel the operation?", "Cancel", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        (currentControl as UCProcessing)?.CancelProcess();
                    }
                    break;
                case PageType.Finished:
                    Close();
                    break;
                default:
                    throw new NotImplementedException("Unknown page type");
            }
        }

        private void btnLeft_Click(object sender, EventArgs e)
        {

            IOptionHolder optionHolder = (IOptionHolder)currentControl;
            switch (optionHolder.PageType)
            {
                case PageType.SelectFiles:
                    if (MessageBox.Show(this, "Are you sure you want to cancel the operation?", "Cancel", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        Close();
                    }
                    break;
                case PageType.SelectEncodings:
                    putUserControl(new UCSelectFiles());
                    break;
                case PageType.ProcessOptions:
                    putUserControl(new UCSelectEncodings());
                    break;
                case PageType.ReadyToProcess:
                    putUserControl(new UCFileOptions());
                    break;
                case PageType.Processing:
                    // Do nothing, cannot go back while processing
                    break;
                case PageType.Finished:
                    // Start a new job
                    currentControl = null;
                    putUserControl(new UCSelectFiles());
                    break;
                default:
                    throw new NotImplementedException("Unknown page type");
            }
        }
    }
}
