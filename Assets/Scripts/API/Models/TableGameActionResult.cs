using System;
using Newtonsoft.Json;
using System.Collections.Generic;

[Serializable]
public class TableGameActionResult
{

	[JsonProperty("gameId", NullValueHandling = NullValueHandling.Ignore)]
	public int GameID { get; set; }

	[JsonProperty("tableUuid", NullValueHandling = NullValueHandling.Ignore)]
	public String TableUuid { get; set; }

	[JsonProperty("lcUuid", NullValueHandling = NullValueHandling.Ignore)]
	public String LockedChangeUuid { get; set; }

	[JsonProperty("tableLocked", NullValueHandling = NullValueHandling.Ignore)]
	public Boolean TableLocked { get; set; }

	[JsonProperty("tableGameUuid", NullValueHandling = NullValueHandling.Ignore)]
	public String GameUuid { get; set; }

	[JsonProperty("tableName", NullValueHandling = NullValueHandling.Ignore)]
	public String TableName { get; set; }

	[JsonProperty("minBuyIn", NullValueHandling = NullValueHandling.Ignore)]
	public int MinBuyIn { get; set; }

	[JsonProperty("maxBuyIn", NullValueHandling = NullValueHandling.Ignore)]
	public int MaxBuyIn { get; set; }

	[JsonProperty("maxPlayers", NullValueHandling = NullValueHandling.Ignore)]
	public int MaxPlayers { get; set; }


	[JsonProperty("smallBlind")]
	public int SmallBlind { get; set; }


	[JsonProperty("bigBlind")]
	public int BigBlind { get; set; }


	[JsonProperty("type", NullValueHandling = NullValueHandling.Ignore)]
	public String Type { get; set; }


	[JsonProperty("jackpotPrize")]
	public decimal JackpotPrize { get; set; }

	//[JsonProperty("jackpotMax")]
	//public int JackpotMax { get; set; }

	[JsonProperty("time", NullValueHandling = NullValueHandling.Ignore)]
	private DateTime _time;
	public DateTime Time
	{
		get { return _time; }
		set
		{
			_time = value;
		}
	}

	[JsonProperty("gameResults", NullValueHandling = NullValueHandling.Ignore)]
	private List<GameResult> _gameResults;
	public List<GameResult> GameResults
	{
		get { return _gameResults; }
		set
		{
			_gameResults = value;
		}
	}



}
