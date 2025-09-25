using System;
using System.Collections.Generic;
using System.Text;
using Discord.WebSocket;
using Discord.Commands;
using Discord;
using System.Threading.Tasks;
using Victoria;
using Microsoft.Extensions.DependencyInjection;
using DiscordBot_Taha_Zaki.Services;

namespace DiscordBot_Taha_Zaki
{
    public class MusicBotClient
    {
        private DiscordSocketClient _client;
        private CommandService _cmdService;
        private IServiceProvider _services;
        public MusicBotClient(DiscordSocketClient client = null, CommandService cmdService = null)
        {
            _client = client ?? new DiscordSocketClient(new DiscordSocketConfig
            {
                AlwaysDownloadUsers = true,
                MessageCacheSize = 50,
                LogLevel = LogSeverity.Debug
            }) ;

            _cmdService = cmdService ?? new CommandService(new CommandServiceConfig
            {
                LogLevel = LogSeverity.Verbose,
                CaseSensitiveCommands = false,
               // DefaultRunMode = RunMode.Async,

            });
        }
        
        public async Task Startasync()    // Uses token here to initialize bot
        {
            await _client.LoginAsync(TokenType.Bot, "Nzk4MjMwNjUzMjQxMzkzMjEz.X_yAOg.l_5Tpdzy95gmcIG3FcKZottvPmU");
            await _client.StartAsync();
            _client.Log += LogAsync;
            _services = SetUpServices();

            var cmdhandler = new Commander(_client, _cmdService, _services);

            await  cmdhandler.StartAsync();

            await _services.GetRequiredService<MusicService>().StartAsync();

            await Task.Delay(-1);
        }

        private Task LogAsync(LogMessage logMessage)   // logs mesages
        {
            Console.WriteLine(logMessage.Message);
            return Task.CompletedTask;
        }

        private IServiceProvider SetUpServices()      // dependancy injection
            => new ServiceCollection()
            .AddSingleton(_client)
            .AddSingleton(_cmdService)
            .AddSingleton<LavaRestClient>()
            .AddSingleton<LavaSocketClient>()
            .AddSingleton<MusicService>()
            .BuildServiceProvider();
    }
}
