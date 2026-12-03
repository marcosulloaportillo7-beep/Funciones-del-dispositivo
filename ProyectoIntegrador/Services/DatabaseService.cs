using ProyectoIntegrador.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoIntegrador.Services
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection database;

        public DatabaseService(string dbPath)
        {
            database = new SQLiteAsyncConnection(dbPath);

            database.CreateTableAsync<Persona>().Wait();
        }

        public Task<int> GuardarPersona(Persona persona)
        {
            return database.InsertAsync(persona);
        }

        public Task<List<Persona>> ObtenerPersonas()
        {
            return database.Table<Persona>().ToListAsync();
        }
    }
}
