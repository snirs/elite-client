using Newtonsoft.Json;
using System;

[Serializable]
/// <summary>
/// Api uvek vraca JSON, ovo je najjednostavniji JSON objekat kojeg mozemo da napravimo, umesto stringa
/// </summary>
public class StringResponse
{
	[JsonProperty("value", NullValueHandling = NullValueHandling.Ignore)]
	public string Value { get; private set; }

}
