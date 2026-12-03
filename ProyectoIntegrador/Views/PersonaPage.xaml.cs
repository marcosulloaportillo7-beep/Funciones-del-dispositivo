using ProyectoIntegrador.Services;
using ProyectoIntegrador.ViewModels;

namespace ProyectoIntegrador.Views;

public partial class PersonaPage : ContentPage
{
	public PersonaPage()
	{
		InitializeComponent();

        string dbPath = Path.Combine(
            FileSystem.AppDataDirectory,
            "personas.db3");

        var database = new DatabaseService(dbPath);

        BindingContext = new PersonaViewModel(database);
    }
}