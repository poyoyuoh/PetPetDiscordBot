using Discord;
using Discord.Interactions;
using Discord.WebSocket;

namespace PetPetDiscordBot;

class EventHandler
{
    public void Init(DiscordSocketClient _client, InteractionService _interactionService)
    {
        _client.GuildMemberUpdated += GuildMemberUpdated;
        _client.JoinedGuild += JoinedGuild;
        _client.Ready += Ready;
        _client.InteractionCreated += InteractionCreated;
        _interactionService.SlashCommandExecuted += SlashCommandExecuted;
    }

    private async Task JoinedGuild(SocketGuild guild)
    {
        if (guild.Id == Program._instance!._config.TargetServerID)
            await Program._instance._interactionService!.RegisterCommandsToGuildAsync(Program._instance._config.TargetServerID);
        return;
    }

    private async Task GuildMemberUpdated(Cacheable<SocketGuildUser, ulong> cacheable, SocketGuildUser user)
    {
        if (user.Guild.Id != Program._instance!._config.TargetServerID)
            return;
        
        if (!Program._instance.MembersToPetPet.ContainsKey(user.Id))
            return;
        
        if (Program._instance.CachedAvatars[user.Id] == Program._instance.GetUserAvatar(user))
            return;

        await Program._petpet.UploadEmotes(user);
        await Program._instance.SaveMembersToPetPet();
        return;
    }

    private async Task Ready()
    {
        await Program._instance!._interactionService!.AddModulesAsync(System.Reflection.Assembly.GetEntryAssembly(), null);
        await Program._instance._interactionService.RegisterCommandsToGuildAsync(Program._instance._config.TargetServerID);
        return;
    }

    private async Task InteractionCreated(SocketInteraction interaction)
    {
        var ctx = new SocketInteractionContext(Program._instance!._client, interaction);
        await Program._instance._interactionService!.ExecuteCommandAsync(ctx, null);
        return;
    }

    private async Task SlashCommandExecuted(SlashCommandInfo command, IInteractionContext context, IResult result)
    {
        if (result.IsSuccess)
            return;

        if (result.Error != InteractionCommandError.UnmetPrecondition)
            return;

         string reason = result.ErrorReason ?? string.Empty;

        string message;

        if (reason.Contains("owner", StringComparison.OrdinalIgnoreCase))
        {
            message = "You must be the bot owner to use this command.";
        }
        else if (reason.Contains("administrator", StringComparison.OrdinalIgnoreCase))
        {
            message = "You must be a server administrator to use this command.";
        }
        else
        {
            message = reason;
        }

        if (!context.Interaction.HasResponded)
            await context.Interaction.RespondAsync(message, ephemeral: true);
    }
}