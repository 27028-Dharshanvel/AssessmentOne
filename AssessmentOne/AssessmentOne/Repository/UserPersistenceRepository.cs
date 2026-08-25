using System.Text.Json;
using AssessmentOne.Models;

namespace AssessmentOne.Repository
{
    internal class UserPersistenceRepository : IUserRepository
    {
        private readonly string _filePath = "users.json";

        public UserPersistenceRepository()
        {
            if (!File.Exists(this._filePath))
            {
                this.SaveUsers(new List<User>());
            }
        }

        public void AddUser(User user)
        {
            var users = ViewUsers();

            users.Add(user);

            SaveUsers(users);
        }

        public List<User> ViewUsers()
        {
            if (!File.Exists(this._filePath))
            {
                this.SaveUsers(new List<User>());
                return new List<User>();
            }

            string json = File.ReadAllText(_filePath);

            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<User>();
            }

            try
            {
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                return JsonSerializer.Deserialize<List<User>>
                (
                    json,
                    options
                ) ?? new List<User>();
            }
            catch (JsonException)
            {
                return new List<User>();
            }
        }

        public void SaveUsers(List<User> users)
        {
            string json = JsonSerializer.Serialize
            (
                users,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                }
            );

            File.WriteAllText(_filePath, json);
        }
    }
}