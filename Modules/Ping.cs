using Discord.Commands;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace DiscordBot_Taha_Zaki.Modules
{
    public class Ping : ModuleBase<SocketCommandContext>
    {
        [Command ("say hello dave")]
        public async Task hello()
        {
            await ReplyAsync("Hello everyone!!");
        }

        [Command("ping")]
        public async Task pong()
        {
            await ReplyAsync("PONNG!!!");
        }


    }
}
