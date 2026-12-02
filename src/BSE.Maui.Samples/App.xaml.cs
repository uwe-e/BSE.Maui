namespace BSE.Maui.Samples
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new BSE.Maui.Samples.Pages.TabbedPage.MainPage());
        }
    }
}
