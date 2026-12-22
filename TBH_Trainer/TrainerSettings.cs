using System.Text.Json;

namespace TBH_Trainer;

/// <summary>
/// The few choices that survive a restart. Kept next to the exe, where an update leaves it alone.
/// </summary>
internal sealed class TrainerSettings
{
    /// <summary>Connect by itself once the game has loaded.</summary>
    public bool AutoConnect { get; set; } = true;

    /// <summary>After Connect: empty the bag, then corrode gear below lv90. Off by default: it deletes gear for good.</summary>
    public bool EmptyBagThenCorrodeOnConnect { get; set; }

    private static string FilePath => Path.Combine(AppContext.BaseDirectory, "KEWI_TBH.settings.json");

    public static TrainerSettings Load()
    {
        try { return JsonSerializer.Deserialize<TrainerSettings>(File.ReadAllText(FilePath)) ?? new(); }
        catch { return new(); }   // missing or damaged: defaults, which delete nothing
    }

    /// <returns>Null when saved, otherwise why not.</returns>
    public string? Save()
    {
        try
        {
            File.WriteAllText(FilePath, JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
            return null;
        }
        catch (Exception ex) { return ex.Message; }
    }
}
