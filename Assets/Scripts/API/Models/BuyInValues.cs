using System;
using Newtonsoft.Json;

[Serializable]
public class BuyInValues 
{

    [JsonProperty("tableMinBuyIn", NullValueHandling = NullValueHandling.Ignore)]
    public decimal TableMinBuyIn { get; set; }

    [JsonProperty("tableMaxBuyIn", NullValueHandling = NullValueHandling.Ignore)]
    public decimal TableMaxBuyIn { get; set; }

    //[JsonProperty("userMaxBuyIn", NullValueHandling = NullValueHandling.Ignore)]
    //public int UserMaxBuyIn { get; set; }

    [JsonProperty("userBalance", NullValueHandling = NullValueHandling.Ignore)]
    public decimal UserBalance { get; set; }

    [JsonProperty("amountForReturn", NullValueHandling = NullValueHandling.Ignore)]
    public decimal AmountForReturn { get; set; }

}
