namespace CITA255_FinalProject
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // To register the navigation routes for each anime wallpaper page.
            Routing.RegisterRoute(nameof(BleachPage), typeof(BleachPage));
            Routing.RegisterRoute(nameof(BerserkPage), typeof(BerserkPage));
            Routing.RegisterRoute(nameof(BlackCloverPage), typeof(BlackCloverPage));
            Routing.RegisterRoute(nameof(DragonBallPage), typeof(DragonBallPage));
            Routing.RegisterRoute(nameof(NarutoPage), typeof(NarutoPage));
        }
    }
}
