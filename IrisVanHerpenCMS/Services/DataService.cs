using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;
using IrisVanHerpenCMS.Models;

namespace IrisVanHerpenCMS.Services
{
    public static class DataService
    {
        private static readonly string DataFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
        private static readonly string UsersFilePath = Path.Combine(DataFolder, "users.xml");
        private static readonly string DressesFilePath = Path.Combine(DataFolder, "dresses.xml");
        public static readonly string RtfFolder = Path.Combine(DataFolder, "rtf");
        public static readonly string ImagesFolder = Path.Combine(DataFolder, "images");

        static DataService()
        {
            Directory.CreateDirectory(DataFolder);
            Directory.CreateDirectory(RtfFolder);
            Directory.CreateDirectory(ImagesFolder);
            EnsureDefaultUsersExist();
        }

        private static void EnsureDefaultUsersExist()
        {
            if (!File.Exists(UsersFilePath))
            {
                var users = new List<User>
                {
                    new User { Username = "admin", Password = "admin123", Role = UserRole.Admin },
                    new User { Username = "visitor", Password = "visitor123", Role = UserRole.Visitor }
                };
                SaveUsers(users);
            }
        }

        public static List<User> LoadUsers()
        {
            if (!File.Exists(UsersFilePath))
                return new List<User>();

            try
            {
                var serializer = new XmlSerializer(typeof(List<User>), new XmlRootAttribute("Users"));
                using var reader = new StreamReader(UsersFilePath);
                return (List<User>?)serializer.Deserialize(reader) ?? new List<User>();
            }
            catch
            {
                return new List<User>();
            }
        }

        public static void SaveUsers(List<User> users)
        {
            var serializer = new XmlSerializer(typeof(List<User>), new XmlRootAttribute("Users"));
            using var writer = new StreamWriter(UsersFilePath);
            serializer.Serialize(writer, users);
        }

        public static List<Dress> LoadDresses()
        {
            if (!File.Exists(DressesFilePath))
                return new List<Dress>();

            try
            {
                var serializer = new XmlSerializer(typeof(List<Dress>), new XmlRootAttribute("Dresses"));
                using var reader = new StreamReader(DressesFilePath);
                return (List<Dress>?)serializer.Deserialize(reader) ?? new List<Dress>();
            }
            catch
            {
                return new List<Dress>();
            }
        }

        public static void SaveDresses(List<Dress> dresses)
        {
            var serializer = new XmlSerializer(typeof(List<Dress>), new XmlRootAttribute("Dresses"));
            using var writer = new StreamWriter(DressesFilePath);
            serializer.Serialize(writer, dresses);
        }

        public static string GetRelativePath(string absolutePath)
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            Uri baseUri = new Uri(baseDir);
            Uri fullUri = new Uri(absolutePath);
            return Uri.UnescapeDataString(baseUri.MakeRelativeUri(fullUri).ToString()).Replace('/', Path.DirectorySeparatorChar);
        }

        public static string GetAbsolutePath(string relativePath)
        {
            if (Path.IsPathRooted(relativePath))
                return relativePath;
            // Normalize slashes for Windows
            string normalized = relativePath.Replace('/', Path.DirectorySeparatorChar);
            return Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, normalized));
        }

        public static string CreateRtfFile(string dressId)
        {
            string fileName = $"{dressId}.rtf";
            string fullPath = Path.Combine(RtfFolder, fileName);
            if (!File.Exists(fullPath))
                File.WriteAllText(fullPath, @"{\rtf1\ansi }");
            return GetRelativePath(fullPath);
        }

        public static void DeleteRtfFile(string relativePath)
        {
            try
            {
                string fullPath = GetAbsolutePath(relativePath);
                if (File.Exists(fullPath))
                    File.Delete(fullPath);
            }
            catch { }
        }
    }
}
