using System.Text.Json;

namespace NetCord.Gateway;

/// <summary>
/// An event dispatched by the Discord Gateway.
/// </summary>
public class GatewayDispatch(JsonModels.JsonGatewayMessage jsonModel) : IJsonModel<JsonModels.JsonGatewayMessage>
{
    JsonModels.JsonGatewayMessage IJsonModel<JsonModels.JsonGatewayMessage>.JsonModel => jsonModel;

    /// <summary>
    /// The opcode of the Gateway message.
    /// </summary>
    public GatewayOpcode Opcode => jsonModel.Opcode;

    /// <summary>
    /// The name of the dispatched event, such as <c>MESSAGE_CREATE</c>.
    /// </summary>
    public string Event => jsonModel.Event!;

    /// <summary>
    /// The sequence number of the dispatched event.
    /// </summary>
    public int SequenceNumber => jsonModel.SequenceNumber.GetValueOrDefault();

    /// <summary>
    /// The raw event data. Use <see cref="Discord.SerializerOptions"/> to deserialize it into a NetCord JSON model.
    /// </summary>
    public JsonElement Data => jsonModel.Data.GetValueOrDefault();
}
