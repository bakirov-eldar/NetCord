using System.Text.Json.Serialization;

using NetCord.JsonModels;

namespace NetCord.Gateway.JsonModels.EventArgs;

public class JsonGuildAuditLogEntryCreateEventArgs : JsonAuditLogEntry
{
    [JsonRequired]
    [JsonPropertyName("guild_id")]
    public ulong GuildId { get; set; }
}
