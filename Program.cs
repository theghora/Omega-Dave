using System;
using System.Threading.Tasks;

namespace DiscordBot_Taha_Zaki
{
    class Program
    {
        static async Task Main(string[] args)     // expression body method to go to MusicBotClient class
            => await new MusicBotClient().Startasync();
    }
}
