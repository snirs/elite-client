using System;
using Newtonsoft.Json;

[Serializable]
public class GameResult 
{
	[JsonProperty("type", NullValueHandling = NullValueHandling.Ignore)]
	private GameResultType _type;
	public GameResultType Type
	{
		get { return _type; }
		set
		{
			_type = value;
		}
	}

	[JsonProperty("value", NullValueHandling = NullValueHandling.Ignore)]
	private string _value;
	public string Value
	{
		get { return _value; }
		set
		{
			_value = value;
		}
	}
}
