using System.Text.Json.Serialization;

using NetCord.JsonModels;

namespace NetCord.Gateway.JsonModels.EventArgs;

public class JsonGuildThreadUserUpdateEventArgs : JsonThreadUser
{
    [JsonRequired]
    [JsonPropertyName("guild_id")]
    public ulong GuildId { get; set; }
}
