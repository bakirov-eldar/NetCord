using System.Text.Json.Serialization;

using NetCord.JsonModels;

namespace NetCord.Gateway.JsonModels.EventArgs;

public class JsonGuildUserEventArgs : JsonGuildUser
{
    [JsonRequired]
    [JsonPropertyName("guild_id")]
    public ulong GuildId { get; set; }

    [JsonPropertyName("collectibles")]
    public JsonCollectibles? GuildCollectibles { get; set; }
}
