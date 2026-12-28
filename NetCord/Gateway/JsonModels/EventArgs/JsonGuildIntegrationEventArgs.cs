using System.Text.Json.Serialization;

using NetCord.JsonModels;

namespace NetCord.Gateway.JsonModels.EventArgs;

public class JsonGuildIntegrationEventArgs : JsonIntegration
{
    [JsonRequired]
    [JsonPropertyName("guild_id")]
    public ulong GuildId { get; set; }

    [JsonPropertyName("scopes")]
    public string[]? Scopes { get; set; }
}
