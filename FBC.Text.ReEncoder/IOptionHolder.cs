namespace FBC.Text.ReEncoder
{
    public interface IOptionHolder
    {
        public EncodingJobData GetJobData();
        public void SetJobData(EncodingJobData? value);
        public event EventHandler? OptionsChanged;
        public PageType PageType { get; }
    }
}
