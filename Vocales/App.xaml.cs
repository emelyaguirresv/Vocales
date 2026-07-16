using Microsoft.Extensions.DependencyInjection;

namespace Vocales
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            MainPage = new NavigationPage(new MainPage());
        }
    }
}