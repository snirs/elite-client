using System;
using Newtonsoft.Json;

public class ChatMessageRequest : DefaultUserRequest
{
    [JsonProperty("message", NullValueHandling = NullValueHandling.Ignore)]
    public String message;
}
