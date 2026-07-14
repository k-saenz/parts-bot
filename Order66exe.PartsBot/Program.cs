using Discord;
using Discord.WebSocket;
using Microsoft.Extensions.Configuration;

namespace Order66exe.PartsBot
{
    public class Program
    {
        private static DiscordSocketClient _client;
        private static DiscordSocketConfig _discordSocketConfig;
        private static DiscordSettings _settings;
        private static IConfiguration _config;

        public static async Task Main(string[] args)
        {
            SetVariables();

            var handlers = new Handlers(_client);

            // Event handlers
            _client.Log += Logger.Log;
            _client.MessageReceived += handlers.OnMessageRecievedAsync;

            await _client.LoginAsync(TokenType.Bot, _settings.Token);
            await _client.StartAsync();

            _client.Ready += () =>
            {
                Console.WriteLine("Bot is Online");
                return Task.CompletedTask;
            };

            // Block this task until the program is closed.
            await Task.Delay(-1);
        }

        private static void SetVariables()
        {
            _discordSocketConfig = new DiscordSocketConfig
            {
                GatewayIntents = GatewayIntents.Guilds | GatewayIntents.GuildMessages | GatewayIntents.MessageContent
            };

            _client = new DiscordSocketClient(_discordSocketConfig);

            _config = SettingsAccessor.GetConfiguration();
            _settings = SettingsAccessor.GetDiscordSettings(_config);
        }
    }
}
