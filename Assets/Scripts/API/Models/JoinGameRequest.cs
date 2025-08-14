using System;
using Newtonsoft.Json;

[Serializable]
public class JoinGameRequest : DefaultUserRequest
{

    [JsonProperty("seatNum", NullValueHandling = NullValueHandling.Ignore)]
    public int SeatNumber { get; set; }

    [JsonProperty("buyIn", NullValueHandling = NullValueHandling.Ignore)]
    public decimal BuyIn { get; set; }

    public JoinGameRequest(int seatNumber, decimal buyIn, string tableUuid, string gameUuid) :base (tableUuid, gameUuid)
    {
       
        this.SeatNumber = seatNumber;
        this.BuyIn = buyIn;
    }


}
