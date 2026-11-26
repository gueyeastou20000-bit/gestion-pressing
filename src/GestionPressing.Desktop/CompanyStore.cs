using System.Text.Json;
using GestionPressing.Core.Entities;

namespace GestionPressing.Desktop;

public static class CompanyStore
{
    private static readonly string Folder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "GestionPressing");

    private static readonly string FilePath =
        Path.Combine(Folder, "companies.json");

    public static List<Company> Load()
    {
        try
        {
            if (!File.Exists(FilePath))
                return new List<Company>();

            return JsonSerializer.Deserialize<List<Company>>(
                File.ReadAllText(FilePath)) ?? new List<Company>();
        }
        catch
        {
            return new List<Company>();
        }
    }

    public static void Save(IEnumerable<Company> companies)
    {
        Directory.CreateDirectory(Folder);

        File.WriteAllText(
            FilePath,
            JsonSerializer.Serialize(companies, new JsonSerializerOptions
            {
                WriteIndented = true
            }));
    }
}
