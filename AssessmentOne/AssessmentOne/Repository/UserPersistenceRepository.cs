using System.Text.Json;
using AssessmentOne.Models;
using AssessmentOne.Repository;
using AssessmentOne.Models;

namespace AssessmentOne.Repository;

/// <summary>
/// User repository with persistence.
/// </summary>
internal class UserPersistenceRepository : IUserRepository
{
    private readonly string _filePath = "users.json";

    /// <summary>
    /// Initializes a new instance of the <see cref="UserPersistenceRepository"/> class.
    /// </summary>
    public UserPersistenceRepository()
    {
        if (!File.Exists(this._filePath))
        {
            this.SaveUsers(new List<User>());
        }
    }

    /// <summary>
    /// Adds a new user to the repository.
    /// </summary>
    /// <param name="user">user</param>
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
                PropertyNameCaseInsensitive = true,
            };

            return JsonSerializer.Deserialize<List<User>>(json, options)
                   ?? new List<User>();
        }
        catch (JsonException)
        {
            return new List<User>();
        }
    }
    public void SaveUsers(List<User> users)
    {
        string json = JsonSerializer.Serialize(
            users,
            new JsonSerializerOptions
            {
                WriteIndented = true,
            });

        File.WriteAllText(_filePath, json);
    }
}