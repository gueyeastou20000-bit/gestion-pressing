using System.Text.Json;
using GestionPressing.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace GestionPressing.Infrastructure.Database;

public static class DatabaseBootstrapper
{
    public static void Initialize()
    {
        using var db = DatabaseConnection.CreateContext();

        db.Database.EnsureCreated();

        string folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "GestionPressing");

        string companiesPath = Path.Combine(folder, "companies.json");
        string usersPath = Path.Combine(folder, "users.json");

        if (!db.Companies.Any())
        {
            if (File.Exists(companiesPath))
            {
                var companies = JsonSerializer.Deserialize<List<Company>>(
                    File.ReadAllText(companiesPath),
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    }) ?? new List<Company>();

                if (companies.Count > 0)
                {
                    db.Companies.AddRange(companies);
                    db.SaveChanges();
                }
            }
        }

        if (!db.Users.Any())
        {
            if (File.Exists(usersPath))
            {
                var users = JsonSerializer.Deserialize<List<AppUser>>(
                    File.ReadAllText(usersPath),
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    }) ?? new List<AppUser>();

                foreach (var user in users)
                {
                    if (!db.Companies.Any(c => c.Id == user.CompanyId))
                    {
                        throw new InvalidOperationException(
                            $"L'entreprise associée à l'utilisateur {user.UserName} est introuvable.");
                    }

                    user.Company = null;
                }

                if (users.Count > 0)
                {
                    db.Users.AddRange(users);
                    db.SaveChanges();
                }
            }
        }
    }
}
