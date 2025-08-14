using System;
using Newtonsoft.Json;

[Serializable]
public class DoubleAllInRequest : DefaultUserRequest
{

    [JsonProperty("doubleAllIn", NullValueHandling = NullValueHandling.Ignore)]
    public bool DoubleAllIn { get; set; }

   
}
