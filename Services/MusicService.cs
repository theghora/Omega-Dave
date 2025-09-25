using Discord;
using Discord.WebSocket;
using System.Linq;
using System.Threading.Tasks;
using Victoria;
using Victoria.Entities;
using System;

namespace DiscordBot_Taha_Zaki.Services
{
    public class MusicService
    {
        private LavaRestClient _lavaRestClient;
        private LavaSocketClient _lavaSocketClient;
        private DiscordSocketClient _client;
        private LavaPlayer _player;
        public MusicService(LavaRestClient lavaRestClient, DiscordSocketClient client, LavaSocketClient lavaSocketClient)  // constructor to declare fields
        {
            _lavaRestClient = lavaRestClient;
            _lavaSocketClient = lavaSocketClient;
            _client = client;
        }

        public Task StartAsync()                                  //Initializes on start up
        {
            _client.Ready += ClientReadyAsync;
            _lavaSocketClient.Log += LogAsync;
            _lavaSocketClient.OnTrackFinished += TrackFinished;
            return Task.CompletedTask;
        }

        public async Task ConnectAsync(SocketVoiceChannel voiceChannel, ITextChannel textChannel)  // connects to discord 
           => await _lavaSocketClient.ConnectAsync(voiceChannel, textChannel);

        public async Task LeaveAsync(SocketVoiceChannel voiceChannel)   // leaves voice channel
            => await _lavaSocketClient.DisconnectAsync(voiceChannel);

        public async Task<string> PlayAsync(string search, ulong guildID)     //Searches youtube and plays audio from video
        {
            _player = _lavaSocketClient.GetPlayer(guildID);

            var result = await _lavaRestClient.SearchYouTubeAsync(search);
            if (result.LoadType == LoadType.NoMatches || result.LoadType == LoadType.LoadFailed )
            {
                return "I could not find any matches for that";
            }

            var track = result.Tracks.FirstOrDefault();

            if (_player.IsPlaying)
            {
                _player.Queue.Enqueue(track);
                return $"{track.Title} Has been added to the queue";
            }
            else
            {
                await _player.PlayAsync(track);
                return $"I am now playing: {track.Title}";
            }
        }

        public async Task StopAsync()  //Stops playing audio
        {
            if (_player is null)
                return;
            await _player.StopAsync();
        }

        public async Task<string> SkipAsync()  // skips track in queue
        {
            if (_player is null || _player.Queue.Count is 0)
                return "Nothing in the queue";

            var oldtrack = _player.CurrentTrack;
            await _player.SkipAsync();
            return $"I have skipped: {oldtrack.Title} \nI am Now Playing: {_player.CurrentTrack.Title}";
        }

        public async Task<string> SetVolumeAsync(int vol)   // sets volume to desired audio
        {
            if (_player is null )
                return "I am not playing anything currently";

            if (vol > 150 || vol  < 2)
            {
                return "Please use a number between 2 - 150 to set the volume";
            }
           
            await _player.SetVolumeAsync(vol);
            return $"I set the Volume to: {vol}";
        }

        private async Task ClientReadyAsync()                 
            => await _lavaSocketClient.StartAsync(_client, new Configuration());


        private async Task TrackFinished(LavaPlayer player, LavaTrack track, TrackEndReason reason)      //What happens when track finishes
        {
            if (!reason.ShouldPlayNext())
                return;
            if (!player.Queue.TryDequeue(out var item)|| !(item is LavaTrack nextTrack))
            {
                await player.TextChannel.SendMessageAsync("There are no more songs in the queue");
                return;
            }

            await player.PlayAsync(nextTrack);
        }
        private Task LogAsync(LogMessage logMessage)
        {
            Console.WriteLine(logMessage.Message);
            return Task.CompletedTask;
        }    
    }
}
