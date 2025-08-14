using Newtonsoft.Json;
using System;
using System.Collections.Generic;

[Serializable]
public class CardRank 
{
    public static readonly CardRank ace = new CardRank("a");
    public static readonly CardRank two = new CardRank("2");
    public static readonly CardRank three = new CardRank("3");
    public static readonly CardRank four = new CardRank("4");
    public static readonly CardRank five = new CardRank("5");
    public static readonly CardRank six = new CardRank("6");
    public static readonly CardRank seven = new CardRank("7");
    public static readonly CardRank eight = new CardRank("8");
    public static readonly CardRank nine = new CardRank("9");
    public static readonly CardRank ten = new CardRank("10");
    public static readonly CardRank jack = new CardRank("j");
    public static readonly CardRank queen = new CardRank("q");
    public static readonly CardRank king = new CardRank("k");

    [JsonProperty("symbol")]
    public string Symbol { get; private set; }

    private CardRank(string symbol)
    {
        this.Symbol = symbol;


    }

    public override String ToString()
    {
        return Symbol;
    }

    public static IEnumerable<CardRank> Values
    {
        get
        {
            yield return ace;
            yield return two;
            yield return three;
            yield return four;
            yield return five;
            yield return six;
            yield return seven;
            yield return eight;
            yield return nine;
            yield return ten;
            yield return jack;
            yield return queen;
            yield return king;

        }
    }

    public String toString()
    {
        return Symbol;
    }

    public static CardRank GetByName(string name)
    {
        switch (name)
        {
            case "ace": return ace;
            case "two": return two;
            case "three": return three;
            case "four": return four;
            case "five": return five;
            case "six": return six;
            case "seven": return seven;
            case "eight": return eight;
            case "nine": return nine;
            case "ten": return ten;
            case "jack": return jack;
            case "queen": return queen;
            case "king": return king;
        }

        return null;
    }

}
