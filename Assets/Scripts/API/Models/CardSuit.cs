using Newtonsoft.Json;
using System;
using System.Collections.Generic;

[Serializable]
public class CardSuit 
{
    public static readonly CardSuit spade = new CardSuit('♠');
    public static readonly CardSuit diamond = new CardSuit('♦');
    public static readonly CardSuit club = new CardSuit('♣');
    public static readonly CardSuit heart = new CardSuit('♥');

    [JsonProperty("symbol")]
    public char Symbol { get; private set; }

    private CardSuit(char symbol)
    {
        this.Symbol = symbol;
    }

    public static IEnumerable<CardSuit> Values
    {
        get
        {
            yield return spade;
            yield return diamond;
            yield return club;
            yield return heart;
           
        }
    }

    public String toString()
    {
        return Symbol.ToString();
    }


}
