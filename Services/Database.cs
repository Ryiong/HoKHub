using HoKHub.Models;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace HoKHub.Services
{
    public class Database
    {
        private readonly string _connectionString;
        public string ImageFolder { get; }
        public static string DefaultFolder => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "HoKHub");

        public Database(string? folder = null)
        {
            folder ??= DefaultFolder;
            ImageFolder = Path.Combine(folder, "Images");
            Directory.CreateDirectory(ImageFolder);

            _connectionString = new SqliteConnectionStringBuilder
            {
                DataSource = Path.Combine(folder, "hokhub.db")
            }.ToString();

            CreateTables();
        }

        private void CreateTables()
        {
            using var connection = Open();
            using var command = Command(connection, @"
                CREATE TABLE IF NOT EXISTS Heroes (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL UNIQUE COLLATE NOCASE,
                    Roles INTEGER NOT NULL,
                    ImageFile TEXT NOT NULL,
                    SplashFile TEXT NOT NULL DEFAULT ''
                );
                CREATE TABLE IF NOT EXISTS Backgrounds (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL UNIQUE COLLATE NOCASE,
                    ImageFile TEXT NOT NULL
                );");
            command.ExecuteNonQuery();

            using var check = Command(connection,
                "SELECT COUNT(*) FROM pragma_table_info('Heroes') WHERE name = 'SplashFile'");
            if (Convert.ToInt64(check.ExecuteScalar()) == 0)
            {
                using var alter = Command(connection,
                    "ALTER TABLE Heroes ADD COLUMN SplashFile TEXT NOT NULL DEFAULT ''");
                alter.ExecuteNonQuery();
            }
        }

        private SqliteConnection Open()
        {
            var connection = new SqliteConnection(_connectionString);
            connection.Open();
            return connection;
        }

        private static SqliteCommand Command(SqliteConnection connection, string sql,
            params (string Name, object Value)[] parameters)
        {
            var command = connection.CreateCommand();
            command.CommandText = sql;
            foreach (var (name, value) in parameters)
                command.Parameters.AddWithValue(name, value);
            return command;
        }

        public string GetImagePath(string imageFile) => Path.Combine(ImageFolder, imageFile);
        public void DeleteBackground(long id) => Delete("Backgrounds", id, "ImageFile");
        public List<Background> GetBackgrounds()
        {
            using var connection = Open();
            using var command = Command(connection,
                "SELECT Id, Name, ImageFile FROM Backgrounds ORDER BY Name");
            using var reader = command.ExecuteReader();

            var list = new List<Background>();
            while (reader.Read())
                list.Add(new Background
                {
                    Id = reader.GetInt64(0),
                    Name = reader.GetString(1),
                    ImageFile = reader.GetString(2)
                });
            return list;
        }
        public Background AddBackground(string name, string sourceImage)
        {
            name = CheckName(name);
            string file = ImportImage(sourceImage);
            long id = Insert(
                "INSERT INTO Backgrounds (Name, ImageFile) VALUES ($name, $file)",
                new[] { file }, $"Background \"{name}\" đã tồn tại.",
                ("$name", name), ("$file", file));

            return new Background { Id = id, Name = name, ImageFile = file };
        }

        public void DeleteHero(long id) => Delete("Heroes", id, "ImageFile", "SplashFile");
        public List<Hero> GetHeroes(HeroRole role = HeroRole.None)
        {
            using var connection = Open();
            using var command = Command(connection,
                "SELECT Id, Name, Roles, ImageFile, SplashFile FROM Heroes " +
                "WHERE $role = 0 OR (Roles & $role) <> 0 ORDER BY Name",
                ("$role", (int)role));
            using var reader = command.ExecuteReader();

            var list = new List<Hero>();
            while (reader.Read())
                list.Add(new Hero
                {
                    Id = reader.GetInt64(0),
                    Name = reader.GetString(1),
                    Roles = (HeroRole)reader.GetInt32(2),
                    ImageFile = reader.GetString(3),
                    SplashFile = reader.GetString(4)
                });
            return list;
        }

        public Hero AddHero(string name, HeroRole roles, string sourceImage, string splashImage)
        {
            name = CheckName(name);
            if (roles == HeroRole.None)
                throw new ArgumentException("Hãy chọn ít nhất một vai trò.");

            string file = ImportImage(sourceImage);
            string sFile;
            try
            {
                sFile = ImportImage(splashImage);
            }
            catch
            {
                DeleteImage(file);
                throw;
            }
            long id = Insert(
                "INSERT INTO Heroes (Name, Roles, ImageFile, SplashFile) VALUES ($name, $roles, $file, $sFile)",
                new[] { file, sFile }, $"Tướng \"{name}\" đã tồn tại.",
                ("$name", name), ("$roles", (int)roles), ("$file", file), ("$sFile", sFile));

            return new Hero { Id = id, Name = name, Roles = roles, ImageFile = file, SplashFile = sFile };
        }

        //Private InApp
        private long Insert(string sql, string[] importedFiles, string duplicateMessage,
            params (string Name, object Value)[] parameters)
        {
            try
            {
                using var connection = Open();
                using var command = Command(connection, sql + "; SELECT last_insert_rowid();", parameters);
                return (long)command.ExecuteScalar()!;
            }
            catch (SqliteException ex)
            {
                foreach (var file in importedFiles)
                    DeleteImage(file);
                if (ex.SqliteErrorCode == 19)
                    throw new InvalidOperationException(duplicateMessage, ex);
                throw;
            }
        }

        private void Delete(string table, long id, params string[] imageColumns)
        {
            using var connection = Open();
            var files = new List<string>();

            using (var select = Command(connection,
                $"SELECT {string.Join(", ", imageColumns)} FROM {table} WHERE Id = $id", ("$id", id)))
            using (var reader = select.ExecuteReader())
            {
                if (!reader.Read())
                    return;
                for (int i = 0; i < imageColumns.Length; i++)
                    files.Add(reader.GetString(i));
            }

            using var delete = Command(connection, $"DELETE FROM {table} WHERE Id = $id", ("$id", id));
            delete.ExecuteNonQuery();

            foreach (var file in files)
                DeleteImage(file);
        }

        private void DeleteImage(string file)
        {
            if (!string.IsNullOrEmpty(file))
                File.Delete(GetImagePath(file));
        }

        private static string CheckName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Tên không được để trống.");
            return name.Trim();
        }

        private string ImportImage(string sourceImage)
        {
            if (!File.Exists(sourceImage))
                throw new FileNotFoundException("Không tìm thấy file ảnh.", sourceImage);

            string file = Guid.NewGuid().ToString("N") + Path.GetExtension(sourceImage).ToLowerInvariant();
            File.Copy(sourceImage, GetImagePath(file));
            return file;
        }

    }
}