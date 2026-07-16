namespace Vocales
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void BtnA_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new VocalAPage());
        }

        private async void BtnE_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new VocalEPage());
        }

        private async void BtnI_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new VocalIPage());
        }

        private async void BtnO_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new VocalOPage());
        }

        private async void BtnU_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new VocalUPage());
        }
    }
}   
