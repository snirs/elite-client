using System;
using System.Collections.Generic;

public class MyCards
{
    public MyCardsOrigin origin;
    public String tableGameUuid;
    public String gameUuid;
   // public String userUuid;
    public DateTime dateTime;

    public List<Card> cards;

    public MyCards(String tableGameUuid, String gameUuid, MyCardsOrigin origin, List<Card> cards)
    {
        this.origin = origin;
        this.tableGameUuid = tableGameUuid;
        this.gameUuid = gameUuid;

        this.dateTime = DateTime.Now;

        // this.userUuid = userUuid;
        this.cards = cards;// new List<Card>();
    }
}
