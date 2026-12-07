using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace HoKHub.Services
{
    public static class SeedData
    {
        public static void Apply()
        {
            string source = Path.Combine(AppContext.BaseDirectory, "SeedData");
            string target = Database.DefaultFolder;
            string db = Path.Combine(source, "hokhub.db");

            if (!File.Exists(db) || File.Exists(Path.Combine(target, "hokhub.db")))
            {
                return;
            }

            Directory.CreateDirectory(Path.Combine(target, "Images"));
            File.Copy(db, Path.Combine(target, "hokhub.db"));

            string images = Path.Combine(source, "Images");
            if (Directory.Exists(images))
            {
                foreach (var file in Directory.GetFiles(images))
                {
                    File.Copy(file, Path.Combine(target, "Images", Path.GetFileName(file)), true);
                }
            }
        }
    }
}
