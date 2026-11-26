using System.Security.Cryptography;
using System.Text.Json;
using GestionPressing.Core.Entities;

namespace GestionPressing.Desktop;

public static class UserStore
{
    private static readonly string Folder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "GestionPressing");

    private static readonly string FilePath =
        Path.Combine(Folder, "users.json");

    private const int Iterations = 210000;

    private class UserRecord
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public string UserName { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public string Role { get; set; } = "Employee";
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; }
    }

    public static List<AppUser> Load()
    {
        if (!File.Exists(FilePath))
            return new List<AppUser>();

        try
        {
            var records = JsonSerializer.Deserialize<List<UserRecord>>(
                File.ReadAllText(FilePath)) ?? new();

            return records.Select(r => new AppUser
            {
                Id = r.Id,
                CompanyId = r.CompanyId,
                UserName = r.UserName,
                PasswordHash = r.PasswordHash,
                Role = r.Role,
                IsActive = r.IsActive,
                CreatedAt = r.CreatedAt
            }).ToList();
        }
        catch
        {
            return new List<AppUser>();
        }
    }

    private static void Save(List<AppUser> users)
    {
        Directory.CreateDirectory(Folder);

        var records = users.Select(u => new UserRecord
        {
            Id = u.Id,
            CompanyId = u.CompanyId,
            UserName = u.UserName,
            PasswordHash = u.PasswordHash,
            Role = u.Role,
            IsActive = u.IsActive,
            CreatedAt = u.CreatedAt
        }).ToList();

        File.WriteAllText(
            FilePath,
            JsonSerializer.Serialize(records,
                new JsonSerializerOptions { WriteIndented = true }));
    }

    public static List<AppUser> GetByCompany(int companyId)
    {
        return Load()
            .Where(u => u.CompanyId == companyId)
            .ToList();
    }

    public static bool CreateUser(
        int companyId,
        string username,
        string password,
        string role,
        out string error)
    {
        error = "";

        username = username.Trim();

        if (string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(password))
        {
            error = "Le nom d'utilisateur et le mot de passe sont obligatoires.";
            return false;
        }

        if (password.Length < 8)
        {
            error = "Le mot de passe doit contenir au moins 8 caractères.";
            return false;
        }

        var users = Load();

        if (users.Any(u =>
            u.CompanyId == companyId &&
            u.UserName.Equals(username, StringComparison.OrdinalIgnoreCase)))
        {
            error = "Ce nom d'utilisateur existe déjà dans cette entreprise.";
            return false;
        }

        byte[] salt = RandomNumberGenerator.GetBytes(16);

        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
            password,
            salt,
            Iterations,
            HashAlgorithmName.SHA256,
            32);

        string storedHash =
            $"{Iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";

        users.Add(new AppUser
        {
            Id = users.Count == 0 ? 1 : users.Max(u => u.Id) + 1,
            CompanyId = companyId,
            UserName = username,
            PasswordHash = storedHash,
            Role = role,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        });

        Save(users);
        return true;
    }

    public static bool UpdateRole(
        int companyId, int userId, string role, out string error)
    {
        error = "";
        string[] allowedRoles = { "Administrator", "Manager", "Employee" };

        if (!allowedRoles.Contains(role))
        {
            error = "Rôle invalide.";
            return false;
        }

        var users = Load();
        var user = users.FirstOrDefault(u =>
            u.CompanyId == companyId && u.Id == userId);

        if (user == null)
        {
            error = "Utilisateur introuvable.";
            return false;
        }

        if (user.IsActive &&
            user.Role == "Administrator" &&
            role != "Administrator" &&
            users.Count(u => u.IsActive && u.Role == "Administrator") <= 1)
        {
            error = "Impossible de retirer le rôle du dernier administrateur actif.";
            return false;
        }

        user.Role = role;
        Save(users);
        return true;
    }

    public static bool SetActive(
        int companyId, int userId, bool active, out string error)
    {
        error = "";
        var users = Load();

        var user = users.FirstOrDefault(u =>
            u.CompanyId == companyId && u.Id == userId);

        if (user == null)
        {
            error = "Utilisateur introuvable.";
            return false;
        }

        if (!active &&
            user.IsActive &&
            user.Role == "Administrator" &&
            users.Count(u => u.IsActive && u.Role == "Administrator") <= 1)
        {
            error = "Impossible de désactiver le dernier administrateur actif.";
            return false;
        }

        user.IsActive = active;
        Save(users);
        return true;
    }
    public static AppUser? Authenticate(
        int companyId,
        string username,
        string password)
    {
        var user = Load().FirstOrDefault(u =>
            u.CompanyId == companyId &&
            u.UserName.Equals(username.Trim(),
                StringComparison.OrdinalIgnoreCase) &&
            u.IsActive);

        if (user == null)
            return null;

        try
        {
            string[] parts = user.PasswordHash.Split('.');

            if (parts.Length != 3)
                return null;

            int iterations = int.Parse(parts[0]);
            byte[] salt = Convert.FromBase64String(parts[1]);
            byte[] expected = Convert.FromBase64String(parts[2]);

            byte[] actual = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                iterations,
                HashAlgorithmName.SHA256,
                expected.Length);

            return CryptographicOperations.FixedTimeEquals(actual, expected)
                ? user
                : null;
        }
        catch
        {
            return null;
        }
    }
}

