using Microsoft.Extensions.DependencyInjection;

namespace Analisis_de_ressultados_Vale_2
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new NavigationPage(new MenuPage());
        }

        
    }
}