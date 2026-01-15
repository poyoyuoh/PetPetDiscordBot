using System.Net;
using System.Text.RegularExpressions;
using Discord;
using Discord.Interactions;
using Discord.Net;
using Discord.WebSocket;
using Newtonsoft.Json;

namespace PetPetDiscordBot;

class Program
{
    public class Config
    {
        public string Token { get; set; } = "";
        public ulong TargetServerID { get; set; } = 0u;
        public ulong EmoteServerID { get; set; } = 0u;
        public bool UseServerProfile { get; set; } = false;
    }

    private const int CONNECTION_DELAY = 5000; // wait to make sure the bot is connected properly

    public const string EMOTE_NAME_REGEX = @"^[a-zA-Z0-9_]{1,32}$";

    public const string MEMBERSTOPETPETFILENAME = ".MembersToPetPet.json";

    public const string CACHEDAVATARSFILENAME = ".CachedAvatars.json";

    public static Program? _instance;

    public static EventHandler _eventHandler = new();

    public static PetPet _petpet = new();

    public Config _config = new();

    public DiscordSocketClient _client = new();

    public InteractionService? _interactionService;

    public Dictionary<ulong, string> CachedAvatars { get; set; } = [];

    public Dictionary<ulong, string> MembersToPetPet { get; set; } = [];

    private void Console_CancelKeyPress(object? sender, ConsoleCancelEventArgs e)
    {
        _client.StopAsync();
        _client.LogoutAsync();
        Environment.Exit(0);
    }

    public static async Task Main()
    {
        _instance = new Program();
        await _instance.Start();
    }

    private async Task Start()
    {
        Console.CancelKeyPress += Console_CancelKeyPress;

        Console.Clear();
        if (File.Exists("ascii-text-art.txt"))
        {
            string[] lines = await File.ReadAllLinesAsync("ascii-text-art.txt");
            foreach (string line in lines) await Logger.Log($"{line}");
        }
        else await Logger.Log("the ascii art file got deleted :( skipping...");

        _client = new DiscordSocketClient(new DiscordSocketConfig
        {
            GatewayIntents = GatewayIntents.GuildMembers | GatewayIntents.Guilds
        });

        _interactionService = new InteractionService(_client.Rest, new InteractionServiceConfig(){ AutoServiceScopes = true });

        _client.Log += Logger.DiscordLog;

        _eventHandler.Init(_client, _interactionService);

        if (File.Exists("config.json")) await ReadConfigFile();
        else
        {
            await Logger.Log($"Config file doesn't exist, generating a new default one...");
            await File.WriteAllTextAsync(
                "config.json",
                JsonConvert.SerializeObject(_config, Formatting.Indented)
            );
            await Logger.Log($"Default config file generated, edit it and restart the bot.");
            Environment.Exit(0);
        }

        if (!IsTokenValid(_config.Token))
        {
            await Logger.Log($"The Token provided is invalid.");
            Environment.Exit(0);
        }
        if (!IsServerIDValid(_config.TargetServerID))
        {
            await Logger.Log($"The TargetServerID provided is invalid.");
            Environment.Exit(0);
        }
        if (!IsServerIDValid(_config.EmoteServerID))
        {
            await Logger.Log($"The EmoteServerID provided is invalid.");
            Environment.Exit(0);
        }

        await _client.LoginAsync(TokenType.Bot, _config.Token);
        await _client.StartAsync();

        await Task.Delay(CONNECTION_DELAY);

        Dictionary<ulong, string> OldCachedAvatars = [];
        if (File.Exists(CACHEDAVATARSFILENAME))
        {
            string jsonString = await File.ReadAllTextAsync(CACHEDAVATARSFILENAME);
            Dictionary<ulong, string>? data = JsonConvert.DeserializeObject<Dictionary<ulong, string>>(jsonString);
            if (data != null) OldCachedAvatars = data;
        }

        if (File.Exists(MEMBERSTOPETPETFILENAME))
        {
            string jsonString = await File.ReadAllTextAsync(MEMBERSTOPETPETFILENAME);
            Dictionary<ulong, string>? data = JsonConvert.DeserializeObject<Dictionary<ulong, string>>(jsonString);
            if (data != null) MembersToPetPet = data;
        }

        await Logger.Log("Caching users avatars...");
        await _client.GetGuild(_config.TargetServerID).DownloadUsersAsync();
        foreach (SocketGuildUser user in _client.GetGuild(_config.TargetServerID).Users)
        {
            if (!MembersToPetPet.ContainsKey(user.Id)) continue;
            CachedAvatars.Add(user.Id, GetUserAvatar(user));
        }
        await SaveCachedAvatars();
        await Logger.Log("Caching finished.");

        await Logger.Log("Updating members emotes...");
        foreach (ulong id in CachedAvatars.Keys)
        {
            if (OldCachedAvatars.ContainsKey(id) && MembersToPetPet.ContainsKey(id))
            {
                if (OldCachedAvatars[id] != CachedAvatars[id])
                {
                    for (int attempt = 1; attempt <= 3; attempt++)
                    {
                        try
                        {
                            SocketGuildUser user = _client.GetGuild(_config.TargetServerID).GetUser(id);
                            await _petpet.UploadEmotes(user);
                            await Logger.Log($"Updated user {id} emote {MembersToPetPet[id]}");
                            break;
                        }
                        catch (HttpException ex) when (ex.HttpCode == HttpStatusCode.TooManyRequests)
                        {
                            await Logger.Log($"Rate limit hit, retrying in 60 sec...");
                            if (attempt <= 3)
                                await Task.Delay(60000);
                            else
                            {
                                await Logger.Log($"Rate limit hit 3 times, aborting...");
                                break;
                            }
                        }
                    }
                    // Wait to prevent potential spamming
                    await Task.Delay(10000);
                }
            }
        }
        await Logger.Log("Updating finished.");

        await Task.Delay(Timeout.Infinite);
    }

    private async Task ReadConfigFile()
    {
        string jsonString = await File.ReadAllTextAsync("config.json");
        Config? data = JsonConvert.DeserializeObject<Config>(jsonString);
        if (data == null)
        {
            await Logger.Log($"Config file couldn't be read, abort.");
            Environment.Exit(0);
        }
        else _config = data;
        return;
    }

    public async Task SaveMembersToPetPet()
    {
        await File.WriteAllTextAsync(
            MEMBERSTOPETPETFILENAME,
            JsonConvert.SerializeObject(MembersToPetPet, Formatting.Indented)
        );
        File.SetAttributes(MEMBERSTOPETPETFILENAME, File.GetAttributes(MEMBERSTOPETPETFILENAME) | FileAttributes.Hidden);
        return;
    }

    public async Task SaveCachedAvatars()
    {
        await File.WriteAllTextAsync(
            CACHEDAVATARSFILENAME,
            JsonConvert.SerializeObject(CachedAvatars, Formatting.Indented)
        );
        File.SetAttributes(CACHEDAVATARSFILENAME, File.GetAttributes(CACHEDAVATARSFILENAME) | FileAttributes.Hidden);
        return;
    }

    public string GetUserAvatar(SocketGuildUser user)
    {
        string avatarurl = user.GetAvatarUrl(size: 2048);
        if (_config.UseServerProfile)
            avatarurl = user.GetDisplayAvatarUrl(size: 2048);
        return avatarurl ?? user.GetDefaultAvatarUrl();
    }

    public bool IsTokenValid(string input)
    {
        return input.Length == 72;
    }

    public bool IsServerIDValid(ulong input)
    {
        return !string.IsNullOrWhiteSpace(input.ToString()) || !Regex.IsMatch(input.ToString(), @"^\d{17,19}$");
    }
}
