using System;
using Newtonsoft.Json;

[Serializable]
public class JackpotWinner
{
    [JsonProperty("winnerUuid", NullValueHandling = NullValueHandling.Ignore)]
    public String WinnerUuid { get; set; }

    [JsonProperty("jackpotAmount", NullValueHandling = NullValueHandling.Ignore)]
    public decimal JackpotAmount;
}
