# PetPetDiscordBot
 A petting bot for discord, but different than your usual bot with /petpet command.

 This bot create emotes from members in the "Target" server, and store them in the emote server, so that people can join the emote server and use all the pet emotes in it.

# Usage
 To host it, either build it yourself or download the already build version.
 
 Open the config.json file in your text editor, provide your token in the token field, get the target and emote server id and set the TargetServerID and EmoteServerID field with them. (you can have the same id for both if you want to store the emotes in the same place as the target server). UseServerProfile is self explanatory, it just mean if you want to use the user's global pfp or their pfp in the target server.

 THE BOT MUST HAVE THE SERVER MEMBERS INTENT TO WORK!!! So don't forget to set it to true in your discord developer portal.

 Make sure the bot is in both target and emote server, in the emote server the bot must have the "Create Expressions" and "Manage Expressions" permission. In the target server, the bot must have the "applications.commands" scope to add slash commands, so don't forget it when creating a OAuth2 URL.

 To add a user to the list, just do "/add" and provide the required arguments. There is also "/remove" to remove a user and "/update" to update a user emote's name. Note that the only people allowed to use those command are the admin and the bot's owner.

 For the bot owner's, there is also "/restart" and "/stop" for managing the bot.

# Build
 This project is in .NET 10
 - Download the .NET SDK
    - On Windows download the SDK here (Make sure to click on the 64x in the sdk category in windows and in the installers column): https://dotnet.microsoft.com/en-us/download/dotnet/10.0
    - On Arch Linux:
        ```
        sudo pacman -S dotnet-sdk
        ```
 - Download git
    - On Windows download here: https://git-scm.com/install/windows
    - On Arch Linux:
        ```
        sudo pacman -S git
        ```
 - Open cmd/terminal in the folder you want to have the bot and git clone the project:
    ```
    git clone https://github.com/poyoyuoh/PetPetDiscordBot
    ```
 - Open cmd/terminal in the PetPetDiscordBot folder and do these commands:
    ```
    dotnet restore
    dotnet publish
    ```
 - The bot is now built and can be find in the bin folder

# License
 Released under the [MIT](https://mit-license.org/) license.

 The PetPet frames come from [VenPlugs](https://github.com/VenPlugs/petpet) and are under the [Apache-2.0 license](https://www.apache.org/licenses/LICENSE-2.0) license.