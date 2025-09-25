using Discord;
using Discord.Commands;
using Discord.WebSocket;
using DiscordBot_Taha_Zaki.Services;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Victoria;
using Victoria.Entities;
using Victoria.Queue;

namespace DiscordBot_Taha_Zaki.Modules
{
    public class MusicCommands: ModuleBase<SocketCommandContext>
    {
        private MusicService _musicservice;

        public MusicCommands(MusicService musicservice)
        {
            _musicservice = musicservice;

        }

        [Command ("join")]
         public async Task Join()
        {
            var user = Context.User as SocketGuildUser;
            if (user.VoiceChannel is null)
            {
                await ReplyAsync("You need to connect to a voice channel first so I can join");
                return;
            }
            else
            {
                await _musicservice.ConnectAsync(user.VoiceChannel, Context.Channel as ITextChannel);
                await ReplyAsync($"I have connected to {user.VoiceChannel.Name}");
            }
        }

        [Command ("leave")]
        public async Task Leave()
        {
            var user = Context.User as SocketGuildUser;
            if (user.VoiceChannel is null)
            {
                await ReplyAsync("Please join the Channel so I can leave");
            }
            else
            {
                await _musicservice.LeaveAsync(user.VoiceChannel);
                await ReplyAsync($"I have left the channel: {user.VoiceChannel.Name}");

            }
        }

        [Command("play")]
        public async Task Play([Remainder]string search)           // Takes everything after the command
        {
            var results = _musicservice.PlayAsync(search, Context.Guild.Id);
            await ReplyAsync(results.Result);
        }
        
        [Command ("stop")]
        public async Task Stop()
        {
            await _musicservice.StopAsync();
            await ReplyAsync("I have stopped playing");
        }

        [Command("skip")]
        public async Task Skip()
        {          
           var result = await _musicservice.SkipAsync();
           await ReplyAsync(result);
        }

        [Command("volume")]
        public async Task Volume(int vol)
           => await ReplyAsync(await _musicservice.SetVolumeAsync(vol));           
    }

}
