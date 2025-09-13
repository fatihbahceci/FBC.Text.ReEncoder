namespace FBC.Text.ReEncoder
{
    public static class Extensions
    {
        public static string PreviousButtonText(this PageType currentPage) => currentPage switch
        {
            PageType.SelectFiles => "Cancel",
            PageType.SelectEncodings => "Back",
            PageType.ProcessOptions => "Back",
            PageType.ReadyToProcess => "Back",
            PageType.Processing => "Processing...",
            PageType.Finished => "New Job",
            _ => throw new NotImplementedException(),
        };
        public static string PreviousButtonText(this IOptionHolder optionHolder)
        {
            var currentPage = optionHolder.PageType;
            return PreviousButtonText(currentPage);
        }
        public static string NextButtonText(this PageType currentPage) => currentPage switch
        {
            PageType.SelectFiles => "Next",
            PageType.SelectEncodings => "Next",
            PageType.ProcessOptions => "Next",
            PageType.ReadyToProcess => "Start",
            PageType.Processing => "Cancel",
            PageType.Finished => "Close",
            _ => throw new NotImplementedException(),
        };
        public static string NextButtonText(this IOptionHolder optionHolder)
        {
            var currentPage = optionHolder.PageType;
            return NextButtonText(currentPage);
        }
        public static bool CanGoPrevious(this PageType currentPage) => currentPage switch
        {
            PageType.SelectFiles => true, // Cancel
            PageType.SelectEncodings => true,
            PageType.ProcessOptions => true,
            PageType.ReadyToProcess => true,
            PageType.Processing => false,
            PageType.Finished => true,
            _ => throw new NotImplementedException(),
        };
        public static bool CanGoPrevious(this IOptionHolder optionHolder)
        {
            var currentPage = optionHolder.PageType;
            if (!CanGoPrevious(currentPage))
                return false;
            return true;
        }
        public static bool CanGoNext(this PageType currentPage) => currentPage switch
        {
            PageType.SelectFiles => true,
            PageType.SelectEncodings => true,
            PageType.ProcessOptions => true,
            PageType.ReadyToProcess => true,
            PageType.Processing => false,
            PageType.Finished => true,
            _ => throw new NotImplementedException(),
        };
        public static bool CanGoNext(this IOptionHolder optionHolder)
        {
            var currentPage = optionHolder.PageType;
            if (!CanGoNext(currentPage))
                return false;
            return currentPage switch
            {
                PageType.SelectFiles => string.IsNullOrEmpty(optionHolder.GetJobData().ValidateFiles()),
                PageType.SelectEncodings => string.IsNullOrEmpty(optionHolder.GetJobData().ValidateEncodings()),
                PageType.ProcessOptions => string.IsNullOrEmpty(optionHolder.GetJobData().Validate()),
                PageType.ReadyToProcess => true,
                PageType.Processing => false,
                PageType.Finished => true,
                _ => throw new NotImplementedException(),
            };
        }

        public static string Title(this PageType currentPage) => currentPage switch
        {
            PageType.SelectFiles => "Select Files",
            PageType.SelectEncodings => "Select Encodings",
            PageType.ProcessOptions => "Process Options",
            PageType.ReadyToProcess => "Ready to Process",
            PageType.Processing => "Processing",
            PageType.Finished => "Finished",
            _ => throw new NotImplementedException(),
        };
        public static string Title(this IOptionHolder optionHolder)
        {
            var currentPage = optionHolder.PageType;
            return Title(currentPage);
        }
        public static string Description(this PageType currentPage) => currentPage switch
        {
            PageType.SelectFiles => "Select the files you want to re-encode.",
            PageType.SelectEncodings => "Select the source and target encodings.",
            PageType.ProcessOptions => "Set file options for the re-encoding process.",
            PageType.ReadyToProcess => "Review your settings before starting the re-encoding process.",
            PageType.Processing => "The files are being re-encoded. Please wait...",
            PageType.Finished => "The re-encoding process is complete. Review the summary below.",
            _ => throw new NotImplementedException(),
        };
        public static string Description(this IOptionHolder optionHolder)
        {
            var currentPage = optionHolder.PageType;
            return Description(currentPage);
        }
    }
}
