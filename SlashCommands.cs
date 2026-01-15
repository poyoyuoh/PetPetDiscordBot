using Discord;
using Discord.Interactions;
using System.Text.RegularExpressions;

namespace PetPetDiscordBot;

public class SlashCommands : InteractionModuleBase<SocketInteractionContext>
{
    [RequireUserPermission(GuildPermission.Administrator)]
    [RequireOwner]
    [SlashCommand("add", "Add a user to the petpet list")]
    public async Task AddPetPetCommand([Summary("target", "The user you want to add to the list")] IUser user, [Summary("Name", "The name of the pet emote")] string name)
    {
        await Program._instance!._client.GetGuild(Program._instance._config.TargetServerID).DownloadUsersAsync();
        if (Program._instance._client.GetGuild(Program._instance._config.TargetServerID).GetUser(user.Id) != null)
        {
            if (!Program._instance.MembersToPetPet.ContainsKey(user.Id))
            {
                if (!string.IsNullOrWhiteSpace(name) && name.Length <= 29 && Regex.IsMatch(name, Program.EMOTE_NAME_REGEX))
                {
                    Program._instance.MembersToPetPet.Add(user.Id, name);
                    await RespondAsync($"Added {user.Mention} to the list of users to pet. Updating emotes...", ephemeral: true);
                    await Program._petpet.UploadEmotes(Program._instance!._client.GetGuild(Program._instance._config.TargetServerID).GetUser(user.Id));
                    await Program._instance.SaveMembersToPetPet();
                }
                else await RespondAsync($"The name is invalid. The max number of character is 29. Emote name can only include letters, numbers, and underscores.", ephemeral: true);
            }
        }
        else await RespondAsync($"The user is not in the server.", ephemeral: true);
        return;
    }

    [RequireUserPermission(GuildPermission.Administrator)]
    [RequireOwner]
    [SlashCommand("remove", "Remove a user from the petpet list")]
    public async Task RemovePetPetCommand([Summary("target", "The user you want to remove from the list")] IUser user)
    {
        if (Program._instance!.MembersToPetPet.ContainsKey(user.Id))
        {
            await RespondAsync($"Removed {user.Mention} to the list of users to pet. Updating emotes...", ephemeral: true);
            IReadOnlyCollection<GuildEmote> emotes = await Program._instance._client.GetGuild(Program._instance._config.EmoteServerID).GetEmotesAsync();
            GuildEmote? emote = emotes.FirstOrDefault(x => x.Name == Program._instance.MembersToPetPet.FirstOrDefault(x => x.Key == user.Id).Value + "Pet");
            if (emote != null)
                await Program._instance._client.GetGuild(Program._instance._config.EmoteServerID).DeleteEmoteAsync(emote);
            Program._instance.MembersToPetPet.Remove(user.Id);
            Program._instance.CachedAvatars.Remove(user.Id);
            await Program._instance.SaveMembersToPetPet();
            await Program._instance.SaveCachedAvatars();
        }
        else await RespondAsync($"The user is not in the petpet list.", ephemeral: true);
        return;
    }

    [RequireUserPermission(GuildPermission.Administrator)]
    [RequireOwner]
    [SlashCommand("update", "Update a user in the petpet list")]
    public async Task UpdatePetPetCommand([Summary("target", "The user you want to update from the list")] IUser user, [Summary("Name", "The name of the pet emote")] string name)
    {
        if (Program._instance!._client.GetGuild(Program._instance._config.TargetServerID).GetUser(user.Id) != null)
        {
            if (Program._instance.MembersToPetPet.ContainsKey(user.Id))
            {
                if (!string.IsNullOrWhiteSpace(name) && name.Length <= 29 && Regex.IsMatch(name, Program.EMOTE_NAME_REGEX))
                {
                    string old_name = Program._instance.MembersToPetPet[user.Id];
                    Program._instance.MembersToPetPet[user.Id] = name;
                    await RespondAsync($"Updated {user.Mention} in the list of users to pet. Updating emotes...", ephemeral: true);
                    IReadOnlyCollection<GuildEmote> emotes = await Program._instance._client.GetGuild(Program._instance._config.EmoteServerID).GetEmotesAsync();
                    GuildEmote? emote = emotes.FirstOrDefault(x => x.Name == old_name + "Pet");
                    if (emote != null)
                        await Program._instance._client.GetGuild(Program._instance._config.EmoteServerID).DeleteEmoteAsync(emote);
                    await Program._petpet.UploadEmotes(Program._instance!._client.GetGuild(Program._instance._config.TargetServerID).GetUser(user.Id));
                    await Program._instance.SaveMembersToPetPet();
                }
                else await RespondAsync("The name is invalid. The max number of character is 29. Emote name can only include letters, numbers, and underscores.", ephemeral: true);
            }
            else await RespondAsync("User is not in the petpet list.", ephemeral: true);
        }
        else await RespondAsync($"The user is not in the server.", ephemeral: true);
        return;
    }

    [RequireOwner]
    [SlashCommand("restart", "Restart the bot (if enabled with systemd)")]
    public async Task RestartCommand()
    {
        await RespondAsync($"Restarting the bot...", ephemeral: true);
        await Program._instance!._client.StopAsync();
        await Program._instance._client.LogoutAsync();
        Environment.Exit(1);
    }

    [RequireOwner]
    [SlashCommand("stop", "Stop the bot")]
    public async Task StopCommand()
    {
        await RespondAsync($"Stopping the bot...", ephemeral: true);
        await Program._instance!._client.StopAsync();
        await Program._instance._client.LogoutAsync();
        Environment.Exit(0);
    }
}
