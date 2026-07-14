using Microsoft.Extensions.Configuration;

namespace Order66exe.PartsBot
{
    internal class SettingsAccessor
    {
        public static IConfiguration GetConfiguration()
        {
            return new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .AddEnvironmentVariables().Build();
        }

        public static DiscordSettings GetDiscordSettings(IConfiguration config)
        {
            return config.GetRequiredSection("DiscordSettings").Get<DiscordSettings>() ?? throw new Exception("No DiscordSettings found");
        }

    }
}
