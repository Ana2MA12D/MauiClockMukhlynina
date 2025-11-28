namespace MauiClockMukhlynina
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            StartClock();
        }

        private void StartClock()
        {
            UpdateClock();

            Dispatcher.StartTimer(TimeSpan.FromSeconds(0.1), () => 
            {
                UpdateClock();
                return true;
            });
        }

        private void UpdateClock()
        {
            var now = DateTime.Now;
            TimeLabel.Text = now.ToString("HH:mm:ss");

            UpdateNeedlePosition(now);
        }

        private void UpdateNeedlePosition(DateTime time)
        {
            double seconds = time.Second;

            double milliseconds = time.Millisecond / 1000.0;
            double totalSeconds = seconds + milliseconds;

            double angle = (totalSeconds / 60.0) * 360.0;

            Needle.Rotation = angle;
        }
    }
}