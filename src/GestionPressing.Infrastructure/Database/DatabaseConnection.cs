using System.Data.Common;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;

namespace GestionPressing.Infrastructure.Database;

public static class DatabaseConnection
{
    private sealed class DatabaseConfiguration
    {
        public string Server { get; set; } = "localhost";
        public uint Port { get; set; } = 3306;
        public string Database { get; set; } = "gestionpressing";
        public string User { get; set; } = "gestionpressing_app";
        public string Password { get; set; } = string.Empty;
    }

    public static DbContextOptions<ApplicationDbContext> CreateOptions()
    {
        string folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "GestionPressing");

        string configPath = Path.Combine(folder, "database.json");

        if (!File.Exists(configPath))
            throw new FileNotFoundException(
                "Configuration MySQL introuvable.", configPath);

        var config = JsonSerializer.Deserialize<DatabaseConfiguration>(
            File.ReadAllText(configPath),
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        if (config == null || string.IsNullOrWhiteSpace(config.Password))
            throw new InvalidOperationException(
                "La configuration MySQL est invalide ou le mot de passe est vide.");

        var builder = new DbConnectionStringBuilder
        {
            ["Server"] = config.Server,
            ["Port"] = config.Port,
            ["Database"] = config.Database,
            ["User ID"] = config.User,
            ["Password"] = config.Password,
            ["Character Set"] = "utf8mb4"
        };

        var options = new DbContextOptionsBuilder<ApplicationDbContext>();
        options.UseMySQL(builder.ConnectionString);

        return options.Options;
    }

    public static ApplicationDbContext CreateContext()
    {
        return new ApplicationDbContext(CreateOptions());
    }
}
