using Microsoft.Extensions.DependencyInjection;
using ProyectoIntegrador.Views;

namespace ProyectoIntegrador
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new NavigationPage(new PersonaPage()));
        }
    }
}