using System;
using System.IO;
using System.Text.Json;

namespace QLHaiSan.Services
{
    public class AuthService
    {
        private const string ADMIN_USERNAME = "admin";
        private const string ADMIN_PASSWORD = "admin@6868";
        private static readonly string CREDENTIALS_FILE = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "QLHaiSan",
            "credentials.json"
        );

        public bool Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                return false;
            }

            return username.Trim() == ADMIN_USERNAME && password == ADMIN_PASSWORD;
        }

        public void SaveCredentials(string username, string password, bool remember)
        {
            if (!remember)
            {
                DeleteCredentials();
                return;
            }

            try
            {
                var directory = Path.GetDirectoryName(CREDENTIALS_FILE);
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                var credentials = new SavedCredentials
                {
                    Username = username,
                    Password = password
                };

                var json = JsonSerializer.Serialize(credentials);
                File.WriteAllText(CREDENTIALS_FILE, json);
            }
            catch (Exception)
            {
                // Ignore errors when saving credentials
            }
        }

        public SavedCredentials LoadCredentials()
        {
            try
            {
                if (File.Exists(CREDENTIALS_FILE))
                {
                    var json = File.ReadAllText(CREDENTIALS_FILE);
                    return JsonSerializer.Deserialize<SavedCredentials>(json);
                }
            }
            catch (Exception)
            {
                // Ignore errors when loading credentials
            }

            return null;
        }

        public void DeleteCredentials()
        {
            try
            {
                if (File.Exists(CREDENTIALS_FILE))
                {
                    File.Delete(CREDENTIALS_FILE);
                }
            }
            catch (Exception)
            {
                // Ignore errors when deleting credentials
            }
        }
    }

    public class SavedCredentials
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }
}