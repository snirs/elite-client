using System;

using Newtonsoft.Json;

public class ActivePlayers
{
    [JsonProperty("totalUsers", NullValueHandling = NullValueHandling.Ignore)]
    public Int32 TotalPlayersCount;

    [JsonProperty("activeUsers", NullValueHandling = NullValueHandling.Ignore)]
    public Int32 ActivePlayersCount;

    [JsonProperty("loggedInUsers", NullValueHandling = NullValueHandling.Ignore)]
    public Int32 LoggedInUsers;
}
