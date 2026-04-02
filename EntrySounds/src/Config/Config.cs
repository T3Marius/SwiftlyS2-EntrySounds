namespace EntrySounds;

public sealed class EntrySoundsConfig
{
    public List<EntrySoundTemplate> EntrySounds { get; set; } = new();
}
public sealed class EntrySoundTemplate
{
    public required ulong SteamID { get; set; }
    public List<string> Flags { get; set; } = new();
    public string Sound { get; set; } = string.Empty;
    public float Volume { get; set; } = 1f;
}