namespace CITA255_FinalProject
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        // Navigation to all pages by button.
        private async void OnBleachClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(BleachPage));
        }

        private async void OnBerserkClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(BerserkPage));
        }

        private async void OnBlackCloverClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(BlackCloverPage));
        }

        private async void OnDragonBallClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(DragonBallPage));
        }

        private async void OnNarutoClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(NarutoPage));
        }
    }
}
