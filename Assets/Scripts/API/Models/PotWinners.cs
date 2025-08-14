using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json;

[System.Serializable]
public class PotWinners
{
    [JsonProperty("rank", NullValueHandling = NullValueHandling.Ignore)]
    [JsonConverter(typeof(MyStringEnumConverter))]
    public Ranking Rank { get; set; }

    [JsonProperty("highCardsRanks")]
    public List<string> HighCardsRanks { get; set; }

    [JsonProperty("winnersUuid")]
    public List<UuidWithHand> WinnersUuidWithHand { get; set; }

    [JsonProperty("potValue")]
    public decimal potValue { get; set; }

    [JsonProperty("potIndex")]
    public int potIndex { get; set; }

    [JsonProperty("secondCommunityCards")]
    public bool SecondCommunityCards { get; set; }
}
