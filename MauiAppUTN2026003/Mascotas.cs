using System;
using System.Collections.Generic;
using System.Text;
using Dapper;  // este using es obligatorio para usar Dapper
using Microsoft.Data.Sqlite;

namespace MauiAppUTN2026003
{
    public class Mascotas
    {
        private string connectionString; 
        private SqliteConnection connection;

        public Mascotas()
        {
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "zoologico.db"); // garantiza que funcione tanto en windows, andorid e iOS
            connectionString = $"Data Source={dbPath};";
            connection = new SqliteConnection(connectionString);
            connection.Open();

            // Crear la tabla de mascotas si no existe
            connection.Execute(@"
                CREATE TABLE IF NOT EXISTS Mascotas (
                    Id INTEGER PRIMARY KEY,
                    Nombre TEXT NOT NULL,
                    Raza TEXT NOT NULL,
                    Edad INTEGER NOT NULL )"
                );
        }

        // CRUD de mascotas

        // C-rate
        public Mascota Create(int id, string nombre, string raza, int edad)
        {
            var nuevaMascota = new Mascota
            {
                Id = id,
                Nombre = nombre,
                Raza = raza,
                Edad = edad
            };

            var recordsAfected = connection.Execute(
                "INSERT INTO Mascotas (Id, Nombre, Raza, Edad) " +
                "VALUES (@Id, @Nombre, @Raza, @Edad)", 
                nuevaMascota);

            if (recordsAfected == 0)
                throw new Exception("No se pudo insertar la mascota en la base de datos.");
            else
                return nuevaMascota;
        }

        // R-read
        public Mascota ReadById(int id)
        {
            var data = connection.Query<Mascota>(
                "SELECT * FROM Mascotas WHERE Id = @IdMascota", 
                new { IdMascota = id })
                .ToList();

            if (data.Count == 0)
                return null;
            else
                return data[0];
        }

        // R-ead all
        public List<Mascota> ReadAll()
        {
            var data = connection.Query<Mascota>("SELECT * FROM Mascotas").ToList();
            return data;
        }

        // U-pdate
        public void Update(int id, string nombre, string raza, int edad)
        {
            var recordsAffected = connection.Execute(
                "UPDATE Mascotas SET Nombre = @Nombre, Raza = @Raza, Edad = @Edad " +
                "WHERE Id = @Id", 
                new { Id = id, Nombre = nombre, Raza = raza, Edad = edad });

            if(recordsAffected == 0) 
                throw new Exception("No se pudo actualizar la mascota en la base de datos.");
        }

        // D-elete
        public void Delete(int id)
        {
            var recordsAffected = connection.Execute(
                "DELETE FROM Mascotas WHERE Id = @IdMascota", 
                new { IdMascota = id });

            if(recordsAffected == 0)
                throw new Exception($"No se pudo eliminar la mascota con Id {id} de la base de datos.");
        }
    }
}
