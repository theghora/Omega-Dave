using Discord.Commands;
using Discord.WebSocket;
using System;
using System.Reflection;
using System.Threading.Tasks;
using Discord;
using DiscordBot_Taha_Zaki.Services;
using System.Collections.Generic;
using System.Text;
using Victoria;
using Victoria.Entities;
using Victoria.Queue;

namespace DiscordBot_Taha_Zaki
{
    public class Commander
    {
        private readonly DiscordSocketClient _client;
        private readonly CommandService _cmdservice;
        private readonly IServiceProvider _services;

        public Commander(DiscordSocketClient client, CommandService cmdservice, IServiceProvider services)   // constructor to declare fields
        {
            _client = client;
            _cmdservice = cmdservice;
            _services = services;
        }

        public async Task StartAsync()  // logs the messages
        {
            await _cmdservice.AddModulesAsync(Assembly.GetEntryAssembly(), _services);
            _cmdservice.Log += LogAsync;
            _client.MessageReceived += HandleMessageAsync;
        }

        private async Task HandleMessageAsync(SocketMessage socketMessage)
        {
            // Console.WriteLine(socketMessage.Content);                        *Proof that the bot is reading messages*

            var argPos = 0;
            if (socketMessage.Author.IsBot) return;

            var userMessage = socketMessage as SocketUserMessage;
            if (userMessage is null)
                return;

            if (!userMessage.HasMentionPrefix(_client.CurrentUser, ref argPos))
                return;

            var context = new SocketCommandContext(_client, userMessage);
            var result = await _cmdservice.ExecuteAsync(context, argPos, _services);

        }

        private Task LogAsync(LogMessage logMessage)   // logs messages
        {
            Console.WriteLine(logMessage.Message);
            return Task.CompletedTask;
        }


    }
}
