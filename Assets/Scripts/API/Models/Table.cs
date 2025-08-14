using System;
using Newtonsoft.Json;

[Serializable]
public class Table
{

    [JsonProperty("name", NullValueHandling = NullValueHandling.Ignore)]
    public String Name { get; set; }

    [JsonProperty("id", NullValueHandling = NullValueHandling.Ignore)]
    public int Id { get; set; }

    [JsonProperty("active", NullValueHandling = NullValueHandling.Ignore)]
    public Boolean Active { get; set; }

    [JsonProperty("locked", NullValueHandling = NullValueHandling.Ignore)]
    public Boolean Locked { get; set; }

    [JsonProperty("lcUuid", NullValueHandling = NullValueHandling.Ignore)]
    public String LockedChangeUuid { get; set; }

    [JsonProperty("smallBlind", NullValueHandling = NullValueHandling.Ignore)]
    public int SmallBlind { get; set; }


    [JsonProperty("bigBlind", NullValueHandling = NullValueHandling.Ignore)]
    public int BigBlind { get; set; }

    [JsonProperty("minBuyIn", NullValueHandling = NullValueHandling.Ignore)]
    public int MinBuyIn { get; set; }


    [JsonProperty("maxBuyIn", NullValueHandling = NullValueHandling.Ignore)]
    public int MaxBuyIn { get; set; }

    [JsonProperty("uuid", NullValueHandling = NullValueHandling.Ignore)]
    public String Uuid { get; set; }

    [JsonProperty("game", NullValueHandling = NullValueHandling.Ignore)]
    public String Game { get; set; }

    [JsonProperty("gameId", NullValueHandling = NullValueHandling.Ignore)]
    public int GameId { get; set; }


    [JsonProperty("maxPlayers", NullValueHandling = NullValueHandling.Ignore)]
    public int MaxPlayers { get; set; }

    [JsonProperty("activePlayers", NullValueHandling = NullValueHandling.Ignore)]
    public int ActivePlayers { get; set; }




    public static Table PartialFromActionResult(TableGameActionResult actionResult)
    {
        Table table = new Table();

        table.Uuid = actionResult.TableUuid;
        table.SmallBlind = actionResult.SmallBlind;
        table.BigBlind = actionResult.BigBlind;
        table.MinBuyIn = actionResult.MinBuyIn;
        table.MaxBuyIn = actionResult.MaxBuyIn;
        table.MaxPlayers = actionResult.MaxPlayers;
        table.GameId = actionResult.GameID;
        table.Name = actionResult.TableName;

        return table;


    }
    
}
