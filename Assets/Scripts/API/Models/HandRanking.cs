using System;
using Newtonsoft.Json;
using System.Collections.Generic;

[Serializable]
public class HandRanking 
{
	[JsonProperty("rank", NullValueHandling = NullValueHandling.Ignore)]
	public Ranking Rank;

	[JsonProperty("highCardsRanks", NullValueHandling = NullValueHandling.Ignore)]
	public List<string> HighCardsRanks;

	[JsonProperty("cardsEvaluated", NullValueHandling = NullValueHandling.Ignore, ItemConverterType = typeof(CardJsonConverter))]
	public List<Card> CardsEvaluated;
}
