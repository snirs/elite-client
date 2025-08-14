using System;
using Newtonsoft.Json;

[Serializable]
public class ServerStatusRequest 
{
    [JsonProperty("dateTime", NullValueHandling = NullValueHandling.Ignore)]
    public String DateTime; 

    [JsonProperty("id", NullValueHandling = NullValueHandling.Ignore)]
    public String Id;

    [JsonProperty("buildNumber", NullValueHandling = NullValueHandling.Ignore)]
    public int BuildNumber; 
}
