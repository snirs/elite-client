using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;

[Serializable]
public class UserAction: DefaultUserRequest
{
	[JsonProperty("betAmount", NullValueHandling = NullValueHandling.Ignore)]
	private decimal _betAmount;
	public decimal BetAmount
	{
		get { return _betAmount; }
		set
		{
			_betAmount = value;
		}
	}

	[JsonProperty("currentRoundAction", NullValueHandling = NullValueHandling.Ignore)]
	[JsonConverter(typeof(MyStringEnumConverter))]
	private PlayerGameActionType _currentRoundAction;
	public PlayerGameActionType CurrentRoundAction
	{
		get { return _currentRoundAction; }
		set
		{
			_currentRoundAction = value;
		}
	}

	//[JsonProperty("doubleAllIn", NullValueHandling = NullValueHandling.Ignore)]
	//public Boolean DoubleAllIn { get; set; }

	public UserAction(string tableUuid, string gameUuid) : base(tableUuid, gameUuid)
	{

    }

	public UserAction(PlayerGameActionType type, string tableUuid, string gameUuid) : base(tableUuid, gameUuid)
	{
		CurrentRoundAction = type;
    }

	public UserAction(PlayerGameActionType type, decimal amount, string tableUuid, string gameUuid) : base (tableUuid, gameUuid)
	{
		CurrentRoundAction = type;
		BetAmount = amount;
	}

}
