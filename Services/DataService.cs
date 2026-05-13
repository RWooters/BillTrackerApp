using System.IO;
using System.Text.Json;
using BillTrackerApp.Models;

namespace BillTrackerApp.Services;

public class DataService
{
    private static readonly string DataDirectory = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "BillTrackerApp");

    private static readonly string FilePath = Path.Combine(DataDirectory, "bills.json");

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    public static List<Bill> LoadBills()
    {
        try
        {
            if (!File.Exists(FilePath))
            {
                return new List<Bill>();
            }

            var json = File.ReadAllText(FilePath);
            var bills = JsonSerializer.Deserialize<List<Bill>>(json, JsonOptions) ?? new List<Bill>();
            return bills;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error loading bills: {ex.Message}");
            return new List<Bill>();
        }
    }

    public static void SaveBills(IEnumerable<Bill> bills)
    {
        try
        {
            if (!Directory.Exists(DataDirectory))
            {
                Directory.CreateDirectory(DataDirectory);
            }

            var json = JsonSerializer.Serialize(bills, JsonOptions);
            File.WriteAllText(FilePath, json);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error saving bills: {ex.Message}");
        }
    }
}
