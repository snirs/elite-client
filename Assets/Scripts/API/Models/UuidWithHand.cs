
using System;
using Newtonsoft.Json;

[Serializable]
public class UuidWithHand
{ 
    [JsonProperty("uuid")]
    public string Uuid { get; set; }

    [JsonProperty("handRanking")]
    public HandRanking HandRanking;


}
