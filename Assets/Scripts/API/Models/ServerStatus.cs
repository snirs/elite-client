using System;
using Newtonsoft.Json;

[Serializable]
public class ServerStatus
{
    [JsonProperty("status", NullValueHandling = NullValueHandling.Ignore)]
    public String Status;

    [JsonProperty("version", NullValueHandling = NullValueHandling.Ignore)]
    public Int32 version;

}
