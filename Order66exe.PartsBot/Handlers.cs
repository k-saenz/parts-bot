using Discord.Commands;
using Discord.WebSocket;
using static System.Net.Mime.MediaTypeNames;
using System.Text.RegularExpressions;

namespace Order66exe.PartsBot
{
    internal class Handlers
    {
        private static DiscordSocketClient _client;

        public Handlers(DiscordSocketClient client)
        {
            _client = client;
        }

        private Dictionary<string, string> _commands = new Dictionary<string, string>
        {
            { "bill", "billed" },
            { "price", "priced" },
            { "pull", "pulled" },
            { "p/a", "priced" },
        };

        public async Task OnMessageRecievedAsync(SocketMessage message)
        {
            // Ignore messages from other bots or system messages
            if (message.Author.IsBot || message is not SocketUserMessage userMessage)
                return;

            var argPos = 0;

            // Check if the message starts with a direct ping to the bot
            if (!userMessage.HasMentionPrefix(_client.CurrentUser, ref argPos))
                return;
            
            Console.WriteLine("Recieved message", userMessage.Author.Username + "#" + userMessage.Author.Discriminator, message.Content);

            string pattern = $@"\b({string.Join("|", _commands.Keys.Select(Regex.Escape))})\b";

            var matches = Regex.Matches(userMessage.Content, pattern, RegexOptions.IgnoreCase);

            List<string> replies = [];

            foreach (var match in matches)
            {
                if (_commands.TryGetValue(match.ToString()!.ToLower(), out var reply))
                {
                    replies.Add(reply);
                }
            }

            var response = userMessage.Author.Mention + " ";

            if (replies.Count <= 0)
            {
                response += "huh?";
            }
            else if (replies.Count == 1)
            {
                response += replies.FirstOrDefault();
            }
            else
            {
                response += string.Join(" and ", replies);
            }

            await message.Channel.SendMessageAsync(response, messageReference: new Discord.MessageReference(userMessage.Id));
        }
    }
}
