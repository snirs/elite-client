using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;

[Serializable]
public class PotValue 
{
    [JsonProperty("value", NullValueHandling = NullValueHandling.Ignore)]
    public decimal Value;

    [JsonProperty("commission", NullValueHandling = NullValueHandling.Ignore)]
    public decimal Commission;

    [JsonProperty("houseCommission", NullValueHandling = NullValueHandling.Ignore)]
    public decimal HouseCommission;

    [JsonProperty("jackpotCommission", NullValueHandling = NullValueHandling.Ignore)]
    public decimal JackpotCommission;

    [JsonProperty("index", NullValueHandling = NullValueHandling.Ignore)]
    public Int32 Index;

    [JsonProperty("roundValue", NullValueHandling = NullValueHandling.Ignore)]
    public decimal RoundValue;
}
