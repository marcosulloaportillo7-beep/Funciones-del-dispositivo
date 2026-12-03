using System;
using System.Collections.Generic;
using System.Text;
using SQLite;
using Microsoft.Maui.Controls;
using System.IO;

namespace ProyectoIntegrador.Models
{
    public class Persona
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string Apellido { get; set; } = string.Empty;

        public string Telefono { get; set; } = string.Empty;

        public string FotoBase64 { get; set; } = string.Empty;

        public double Latitud { get; set; }

        public double Longitud { get; set; }

        [Ignore]
        public ImageSource FotoImagen
        {
            get
            {
                if (string.IsNullOrEmpty(FotoBase64))
                    return null;

                byte[] bytes = Convert.FromBase64String(FotoBase64);

                return ImageSource.FromStream(() => new MemoryStream(bytes));
            }
        }
    }
}