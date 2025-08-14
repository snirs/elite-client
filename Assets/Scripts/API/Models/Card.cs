using Newtonsoft.Json;
using System;
using System.Collections.Generic;

/// <summary>
/// Za serijalizaciju i deserijalizaciju se koristi CardJsonConverter. U jsonu je samo id karte.
/// Koverter se podesava u anotaciji u TableGame objektu
/// </summary>
[Serializable]
public class Card
{
    public static readonly Card two_of_diamonds = new Card(0, CardRank.two, CardSuit.diamond);
    public static readonly Card two_of_hearts = new Card(1, CardRank.two, CardSuit.heart);
    public static readonly Card two_of_spades = new Card(2, CardRank.two, CardSuit.spade);
    public static readonly Card two_of_clubs = new Card(3, CardRank.two, CardSuit.club);

    public static readonly Card three_of_diamonds = new Card(4, CardRank.three, CardSuit.diamond);
    public static readonly Card three_of_hearts = new Card(5, CardRank.three, CardSuit.heart);
    public static readonly Card three_of_spades = new Card(6, CardRank.three, CardSuit.spade);
    public static readonly Card three_of_clubs = new Card(7, CardRank.three, CardSuit.club);

    public static readonly Card four_of_diamonds = new Card(8, CardRank.four, CardSuit.diamond);
    public static readonly Card four_of_hearts = new Card(9, CardRank.four, CardSuit.heart);
    public static readonly Card four_of_spades = new Card(10, CardRank.four, CardSuit.spade);
    public static readonly Card four_of_clubs = new Card(11, CardRank.four, CardSuit.club);

    public static readonly Card five_of_diamonds = new Card(12, CardRank.five, CardSuit.diamond);
    public static readonly Card five_of_hearts = new Card(13, CardRank.five, CardSuit.heart);
    public static readonly Card five_of_spades = new Card(14, CardRank.five, CardSuit.spade);
    public static readonly Card five_of_clubs = new Card(15, CardRank.five, CardSuit.club);

    public static readonly Card six_of_diamonds = new Card(16, CardRank.six, CardSuit.diamond);
    public static readonly Card six_of_hearts = new Card(17, CardRank.six, CardSuit.heart);
    public static readonly Card six_of_spades = new Card(18, CardRank.six, CardSuit.spade);
    public static readonly Card six_of_clubs = new Card(19, CardRank.six, CardSuit.club);

    public static readonly Card seven_of_diamonds = new Card(20, CardRank.seven, CardSuit.diamond);
    public static readonly Card seven_of_hearts = new Card(21, CardRank.seven, CardSuit.heart);
    public static readonly Card seven_of_spades = new Card(22, CardRank.seven, CardSuit.spade);
    public static readonly Card seven_of_clubs = new Card(23, CardRank.seven, CardSuit.club);

    public static readonly Card eight_of_diamonds = new Card(24, CardRank.eight, CardSuit.diamond);
    public static readonly Card eight_of_hearts = new Card(25, CardRank.eight, CardSuit.heart);
    public static readonly Card eight_of_spades = new Card(26, CardRank.eight, CardSuit.spade);
    public static readonly Card eight_of_clubs = new Card(27, CardRank.eight, CardSuit.club);

    public static readonly Card nine_of_diamonds = new Card(28, CardRank.nine, CardSuit.diamond);
    public static readonly Card nine_of_hearts = new Card(29, CardRank.nine, CardSuit.heart);
    public static readonly Card nine_of_spades = new Card(30, CardRank.nine, CardSuit.spade);
    public static readonly Card nine_of_clubs = new Card(31, CardRank.nine, CardSuit.club);

    public static readonly Card ten_of_diamonds = new Card(32, CardRank.ten, CardSuit.diamond);
    public static readonly Card ten_of_hearts = new Card(33, CardRank.ten, CardSuit.heart);
    public static readonly Card ten_of_spades = new Card(34, CardRank.ten, CardSuit.spade);
    public static readonly Card ten_of_clubs = new Card(35, CardRank.ten, CardSuit.club);

    public static readonly Card jack_of_diamonds = new Card(36, CardRank.jack, CardSuit.diamond);
    public static readonly Card jack_of_hearts = new Card(37, CardRank.jack, CardSuit.heart);
    public static readonly Card jack_of_spades = new Card(38, CardRank.jack, CardSuit.spade);
    public static readonly Card jack_of_clubs = new Card(39, CardRank.jack, CardSuit.club);

    public static readonly Card queen_of_diamonds = new Card(40, CardRank.queen, CardSuit.diamond);
    public static readonly Card queen_of_hearts = new Card(41, CardRank.queen, CardSuit.heart);
    public static readonly Card queen_of_spades = new Card(42, CardRank.queen, CardSuit.spade);
    public static readonly Card queen_of_clubs = new Card(43, CardRank.queen, CardSuit.club);

    public static readonly Card king_of_diamonds = new Card(44, CardRank.king, CardSuit.diamond);
    public static readonly Card king_of_hearts = new Card(45, CardRank.king, CardSuit.heart);
    public static readonly Card king_of_spades = new Card(46, CardRank.king, CardSuit.spade);
    public static readonly Card king_of_clubs = new Card(47, CardRank.king, CardSuit.club);

    public static readonly Card ace_of_diamonds = new Card(48, CardRank.ace, CardSuit.diamond);
    public static readonly Card ace_of_hearts = new Card(49, CardRank.ace, CardSuit.heart);
    public static readonly Card ace_of_spades = new Card(50, CardRank.ace, CardSuit.spade);
    public static readonly Card ace_of_clubs = new Card(51, CardRank.ace, CardSuit.club);

    [JsonProperty("id")]
    public int Id { get; private set; }

    [JsonProperty("rank")]
    public  CardRank Rank { get; private set; }

    [JsonProperty("suit")]
    public  CardSuit Suit { get; private set; }

    private Card( int id, CardRank rank, CardSuit suit)
    {
        this.Id = id;
        this.Rank = rank;
        this.Suit = suit;
    }

    public override String ToString()
    {
        return Rank.Symbol + Suit.Symbol;
    }

    public static IEnumerable<Card> Values
    {
        get
        {
            yield return two_of_diamonds;
            yield return two_of_hearts;
            yield return two_of_spades;
            yield return two_of_clubs;

            yield return three_of_diamonds;
            yield return three_of_hearts;
            yield return three_of_spades;
            yield return three_of_clubs;

            yield return four_of_diamonds;
            yield return four_of_hearts;
            yield return four_of_spades;
            yield return four_of_clubs;

            yield return five_of_diamonds;
            yield return five_of_hearts;
            yield return five_of_spades;
            yield return five_of_clubs;

            yield return six_of_diamonds;
            yield return six_of_hearts;
            yield return six_of_spades;
            yield return six_of_clubs  ;

            yield return seven_of_diamonds;
            yield return seven_of_hearts;
            yield return seven_of_spades;
            yield return seven_of_clubs;

            yield return eight_of_diamonds;
            yield return eight_of_hearts;
            yield return eight_of_spades;
            yield return eight_of_clubs;

            yield return nine_of_diamonds;
            yield return nine_of_hearts;
            yield return nine_of_spades;
            yield return nine_of_clubs;

            yield return ten_of_diamonds;
            yield return ten_of_hearts;
            yield return ten_of_spades;
            yield return ten_of_clubs;

            yield return jack_of_diamonds;
            yield return jack_of_hearts;
            yield return jack_of_spades;
            yield return jack_of_clubs;

            yield return queen_of_diamonds;
            yield return queen_of_hearts;
            yield return queen_of_spades;
            yield return queen_of_clubs;

            yield return king_of_diamonds;
            yield return king_of_hearts;
            yield return king_of_spades;
            yield return king_of_clubs;

            yield return ace_of_diamonds;
            yield return ace_of_hearts;
            yield return ace_of_spades;
            yield return ace_of_clubs;

  
        }
    }

    private static Dictionary<int, Card> dict = new Dictionary<int, Card>();
    
    public static Card getById(int id)
    {
        if (dict.Count == 0)
        {
            foreach (Card card in Card.Values)
            {
                dict.Add(card.Id, card);
            }
        }
        if (dict.ContainsKey(id))
        {
            return dict[id];
        }
        else
            return null;
    }

    //public override string ToString()  
    //{
    //    return Rank.Symbol + Suit.Symbol;
    //}
}
