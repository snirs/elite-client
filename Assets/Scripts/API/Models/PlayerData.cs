
using System;
using Newtonsoft.Json;


[Serializable]
public class PlayerData 
{
    [JsonProperty("uuid", NullValueHandling = NullValueHandling.Ignore)]
    public String Uuid { get; set; }

    [JsonProperty("login", NullValueHandling = NullValueHandling.Ignore)]
    public String Login { get; set; }

    [JsonProperty("nickname", NullValueHandling = NullValueHandling.Ignore)]
    public String Nickname { get; set; }

    [JsonProperty("country", NullValueHandling = NullValueHandling.Ignore)]
    public String Country { get; set; }

    [JsonProperty("avatarId", NullValueHandling = NullValueHandling.Ignore)]
    public Int32 AvatarId { get; set; }

    [JsonProperty("seatNumber", NullValueHandling = NullValueHandling.Ignore)]
    public int SeatNumber { get; set; }

    [JsonProperty("type", NullValueHandling = NullValueHandling.Ignore)]
    public PlayerType Type { get; set; }

    [JsonProperty("action", NullValueHandling = NullValueHandling.Ignore)]
    [JsonConverter(typeof(MyStringEnumConverter))]
    public PlayerGameActionType Action { get; set; }

    [JsonProperty("actionCount", NullValueHandling = NullValueHandling.Ignore)]
    public int ActionCount { get; set; }

    [JsonProperty("actionUuid", NullValueHandling = NullValueHandling.Ignore)]
    public String ActionUuid { get; set; }


    [JsonProperty("actionAmount", NullValueHandling = NullValueHandling.Ignore)]
    public decimal ActionAmount { get; set; }

    [JsonProperty("role", NullValueHandling = NullValueHandling.Ignore)]
    public PlayerGameRole Role { get; set; }

    [JsonProperty("roundBetAmount", NullValueHandling = NullValueHandling.Ignore)]
    public decimal RoundBetAmount { get; set; }

    [JsonProperty("gameBetAmount", NullValueHandling = NullValueHandling.Ignore)]
    public decimal GameBetAmount { get; set; }

    [JsonProperty("amount", NullValueHandling = NullValueHandling.Ignore)]
    public decimal Amount { get; set; }

    [JsonProperty("dealer", NullValueHandling = NullValueHandling.Ignore)]
    public bool IsDealer { get; set; }

    [JsonProperty("activePlayer", NullValueHandling = NullValueHandling.Ignore)]
    public bool IsActivePlayer { get; set; }

    [JsonProperty("hasDiscardedCard", NullValueHandling = NullValueHandling.Ignore)]
    public bool HasDiscardedCard { get; set; }

    [JsonProperty("hasSentAddChipsRequest", NullValueHandling = NullValueHandling.Ignore)]
    public bool HasSentAddChipsRequest { get; set; }
    

    [JsonProperty("prevActivePlayer", NullValueHandling = NullValueHandling.Ignore)]
    public bool PreviousActivePlayer { get; set; }


    [JsonProperty("winner", NullValueHandling = NullValueHandling.Ignore)]
    public bool IsWinner { get; set; }


    [JsonProperty("hand", NullValueHandling = NullValueHandling.Ignore, ItemConverterType = typeof(CardJsonConverter))]
    public Card[] Hand { get; set; }

    [JsonProperty("winingAmount", NullValueHandling = NullValueHandling.Ignore)]
    public int WiningAmount { get; set; }

    [JsonProperty("hasAskedForDouble", NullValueHandling = NullValueHandling.Ignore)]
    public bool HasAskedForDouble { get; set; }
    


}
