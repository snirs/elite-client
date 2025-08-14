using System;

using Newtonsoft.Json;


[Serializable]
public class CardDiscardRequest : DefaultUserRequest
{
    [JsonProperty("cardId", NullValueHandling = NullValueHandling.Ignore)]
    public Int32 CardId;
}
