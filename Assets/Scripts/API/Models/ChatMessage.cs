using System;
using Newtonsoft.Json;


public class ChatMessage
{
    [JsonProperty("userNickname", NullValueHandling = NullValueHandling.Ignore)]
    public String UserNickname;

    [JsonProperty("userUuid", NullValueHandling = NullValueHandling.Ignore)]
    public String UserUuid;

    [JsonProperty("message", NullValueHandling = NullValueHandling.Ignore)]
    public String Message;

    [JsonProperty("type", NullValueHandling = NullValueHandling.Ignore)]
    public ChatMessageType Type;
}
