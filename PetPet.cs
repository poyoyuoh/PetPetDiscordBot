using Discord;
using Discord.WebSocket;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Gif;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;

namespace PetPetDiscordBot;

class PetPet
{
    public const int DELAY = 2;
    public const int RESOLUTION = 128;
    public const int FRAMES = 10;

    public const string PETPETCACHEPATH = ".petpetcache";

    private static readonly SixLabors.ImageSharp.Image[] PetPetFrames = new SixLabors.ImageSharp.Image[FRAMES];

    public PetPet()
    {
        DirectoryInfo dir = Directory.CreateDirectory(PETPETCACHEPATH);
        dir.Attributes |= FileAttributes.Hidden;
        LoadPetPetFrames();
    }

    private static void LoadPetPetFrames()
    {
        for (int i = 0; i < FRAMES; i++)
        {
            PetPetFrames[i] = SixLabors.ImageSharp.Image.Load<Rgba32>($"assets/PetPetFrames/pet{i}.gif");
            PetPetFrames[i].Mutate(x => x.Resize(RESOLUTION, RESOLUTION));
        }
    }

    public async Task UploadEmotes(SocketGuildUser user)
    {
        string avatarurl = Program._instance!.GetUserAvatar(user);
        await SaveAvatar(avatarurl, user.Id.ToString());
        await CreatePetPet(user.Id.ToString());

        Discord.Image image = new($"{PETPETCACHEPATH}/{user.Id}-Pet.gif");
        string emote_name = Program._instance.MembersToPetPet.FirstOrDefault(x => x.Key == user.Id).Value + "Pet";

        IReadOnlyCollection<GuildEmote> emotes = await Program._instance._client.GetGuild(Program._instance._config.EmoteServerID).GetEmotesAsync();
        GuildEmote? emote = emotes.FirstOrDefault(x => x.Name == Program._instance.MembersToPetPet.FirstOrDefault(x => x.Key == user.Id).Value + "Pet");
        if (emote != null)
            await Program._instance._client.GetGuild(Program._instance._config.EmoteServerID).DeleteEmoteAsync(emote);
        await Program._instance._client.GetGuild(Program._instance._config.EmoteServerID).CreateEmoteAsync(emote_name, image);
        image.Dispose();
        
        if (Program._instance.CachedAvatars.ContainsKey(user.Id))
            Program._instance.CachedAvatars[user.Id] = avatarurl;
        else
            Program._instance.CachedAvatars.Add(user.Id, avatarurl);
        
        await Logger.Log($"added emote {emote_name}.");
        await Program._instance.SaveCachedAvatars();
        return;
    }

    private async Task SaveAvatar(string url, string filename)
    {
        using HttpClient client = new();
        using Stream stream = await client.GetStreamAsync(url);
        FileStream fileStream = File.Create($"{PETPETCACHEPATH}/{filename}.png");
        await stream.CopyToAsync(fileStream);
        fileStream.Close();

        return;
    }

    private async Task CreatePetPet(string filename)
    {
        using Image<Rgba32> avatar = SixLabors.ImageSharp.Image.Load<Rgba32>($"{PETPETCACHEPATH}/{filename}.png");
        avatar.Mutate(x => x.Resize(RESOLUTION, RESOLUTION));
        using Image<Rgba32> img = new(RESOLUTION, RESOLUTION);
        img.Metadata.GetGifMetadata().RepeatCount = 0; 
        
        for (int i = 0; i < FRAMES; i++)
        {
            int j = i < FRAMES / 2 ? i : FRAMES - i;
            double width = 0.8 + j * 0.02;
            double height = 0.8 - j * 0.05;
            double offsetX = (1 - width) * 0.5 + 0.1;
            double offsetY = 1 - height - 0.08;

            using Image<Rgba32> frame = new(RESOLUTION, RESOLUTION);
            using Image<Rgba32> avatar_copy = avatar.Clone();
            avatar_copy.Mutate(x => x.Resize((int)(width * RESOLUTION), (int)(height * RESOLUTION)));

            frame.Mutate(x => x.DrawImage(
                avatar_copy,
                new Point((int)(offsetX * RESOLUTION), (int)(offsetY * RESOLUTION)),
                new Rectangle(0, 0, (int)(width * RESOLUTION), (int)(height * RESOLUTION)),
                1));
            frame.Mutate(x => x.DrawImage(PetPetFrames[i], new Rectangle(0, 0, RESOLUTION, RESOLUTION), 1));
            frame.Frames.RootFrame.Metadata.GetGifMetadata().FrameDelay = DELAY;
            frame.Frames.RootFrame.Metadata.GetGifMetadata().DisposalMethod = GifDisposalMethod.RestoreToBackground;

            img.Frames.AddFrame(frame.Frames.RootFrame);
        }

        // delete first empty frame
        img.Frames.RemoveFrame(0);

        await img.SaveAsGifAsync($"{PETPETCACHEPATH}/{filename}-Pet.gif");
        img.Dispose();
        avatar.Dispose();
        return;
    }
}