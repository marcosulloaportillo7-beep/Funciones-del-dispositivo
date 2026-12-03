using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Devices.Sensors;
using ProyectoIntegrador.Models;
using ProyectoIntegrador.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Text;
using System.Windows.Input;

namespace ProyectoIntegrador.ViewModels
{
    public partial class PersonaViewModel : ObservableObject
    {
        [ObservableProperty]
        private string nombre;

        [ObservableProperty]
        private string apellido;

        [ObservableProperty]
        private string telefono;

        [ObservableProperty]
        private string fotoBase64;

        [ObservableProperty]
        private ImageSource fotoPreview;

        [ObservableProperty]
        private double latitud;

        [ObservableProperty]
        private double longitud;

        private readonly DatabaseService _database;

        [ObservableProperty]
        private ObservableCollection<Persona> personas = new();

        public PersonaViewModel(DatabaseService database)
        {
            _database = database;

            _ = CargarPersonas();
        }

        [RelayCommand]
        public async Task TomarFoto()
        {
            try
            {
                var permiso = await Permissions.CheckStatusAsync<Permissions.Camera>();

                if (permiso != PermissionStatus.Granted)
                    permiso = await Permissions.RequestAsync<Permissions.Camera>();

                if (permiso != PermissionStatus.Granted)
                {
                    await Application.Current.MainPage.DisplayAlert(
                        "Permiso", 
                        "Debe permitir el acceso a la cámara", 
                        "OK");
                    return;
                }

                var foto = await MediaPicker.CapturePhotoAsync();

                if (foto == null)
                    return;

                using var stream = await foto.OpenReadAsync();
                using var memory = new MemoryStream();

                await stream.CopyToAsync(memory);

                byte[] bytes = memory.ToArray();

                FotoBase64 = Convert.ToBase64String(bytes);

                FotoPreview = ImageSource.FromStream(() => new MemoryStream(bytes));
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert(
                    "Error",
                    ex.ToString(),
                    "OK");
            }
        }

        [RelayCommand]
        public async Task SeleccionarFoto()
        {
            var foto = await MediaPicker.PickPhotoAsync();

            if (foto == null)
                return;

            using var stream = await foto.OpenReadAsync();

            using var memory = new MemoryStream();

            await stream.CopyToAsync(memory);

            byte[] bytes = memory.ToArray();

            FotoBase64 = Convert.ToBase64String(bytes);

            FotoPreview = ImageSource.FromStream(() => new MemoryStream(bytes));
        }

        [RelayCommand]
        public async Task ObtenerUbicacion()
        {
            var permiso = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();

            if (permiso != PermissionStatus.Granted)
                permiso = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();

            if (permiso != PermissionStatus.Granted)
            {
                await Application.Current.MainPage.DisplayAlert(
                    "Permiso", 
                    "Debe permitir la ubicación", 
                    "OK");
                return;
            }

            Location location = await Geolocation.GetLocationAsync();

            if (location != null)
            {
                Latitud = location.Latitude;
                Longitud = location.Longitude;
            }
        }

        [RelayCommand]
        public async Task Guardar()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(Nombre))
                {
                    await Application.Current.MainPage.DisplayAlert("Error", "Ingrese el nombre", "OK");
                    return;
                }

                Persona persona = new()
                {
                    Nombre = Nombre,
                    Apellido = Apellido,
                    Telefono = Telefono,
                    FotoBase64 = FotoBase64,
                    Latitud = Latitud,
                    Longitud = Longitud
                };

                await _database.GuardarPersona(persona);

                await CargarPersonas();

                await Application.Current.MainPage.DisplayAlert("Correcto", "Registro guardado", "OK");
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert(
                    "Error",
                    ex.Message,
                    "OK");
            }
        }

        [RelayCommand]
        public async Task AbrirMapa()
        {
            await Map.OpenAsync(
                Latitud,
                Longitud,
                new MapLaunchOptions
                {
                    Name = Nombre
                });
        }

        [RelayCommand]
        public async Task CargarPersonas()
        {
            var lista = await _database.ObtenerPersonas();

            Personas.Clear();

            foreach (var persona in lista)
            {
                Personas.Add(persona);
            }
        }

    }

}