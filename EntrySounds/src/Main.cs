using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using SwiftlyS2.Shared;
using SwiftlyS2.Shared.Plugins;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.Misc;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;
using SwiftlyS2.Shared.Sounds;

namespace EntrySounds;

public sealed class Main(ISwiftlyCore core) : BasePlugin(core)
{
    private ServiceProvider? _provider;
    private EntrySoundsConfig Config { get; set; } = new();

    public override void Load(bool hotReload)
    {
        Core.Configuration.InitializeJsonWithModel<EntrySoundsConfig>("config.jsonc", "Main")
            .Configure(builder => builder.AddJsonFile("config.jsonc", false, true));

        ServiceCollection services = new();
        services.AddSwiftly(Core)
                .AddOptionsWithValidateOnStart<EntrySoundsConfig>()
                .BindConfiguration("Main");

        _provider = services.BuildServiceProvider();
        Config = _provider.GetRequiredService<IOptions<EntrySoundsConfig>>().Value;
    }
    public override void Unload()
    {
        _provider?.Dispose();
    }
    [GameEventHandler(HookMode.Post)]
    public HookResult EventPlayerConnectFull(EventPlayerConnectFull e)
    {
        if (e.UserIdPlayer is not IPlayer player)
            return HookResult.Continue;

        foreach (var template in Config.EntrySounds)
        {
            if (!PlayerHasPermission(player, template.SteamID, template.Flags))
                continue;

            PlaySoundToAll(template.Sound, template.Volume);

        }

        return HookResult.Continue;
    }
    private bool PlayerHasPermission(IPlayer player, ulong steamId, List<string> flags)
    {
        return player.SteamID == steamId ||
               (flags.Count > 0 && Core.Permission.PlayerHasPermissions(player.SteamID, flags));
    }
    private void PlaySoundToAll(string sound, float volume)
    {
        var players = Core.PlayerManager.GetAllValidPlayers();

        var soundEvent = new SoundEvent
        {
            Name = sound,
            Volume = volume,
        };

        foreach (var player in players)
        {
            soundEvent.Recipients.AddRecipient(player.PlayerID);
            soundEvent.Emit();
        }
    }
}