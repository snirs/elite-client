using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class WinnerHandFinder : MonoBehaviour
{
    // Reusable lists to prevent memory allocation
    private List<CardWithGameObject> reusableResultList = new List<CardWithGameObject>();
    private List<CardWithGameObject> reusableClubCards = new List<CardWithGameObject>();
    private List<CardWithGameObject> reusableDiamondCards = new List<CardWithGameObject>();
    private List<CardWithGameObject> reusableHeartCards = new List<CardWithGameObject>();
    private List<CardWithGameObject> reusableSpadeCards = new List<CardWithGameObject>();
    
    // Reusable arrays to prevent memory allocation
    private CardWithGameObject[] reusableResultArray = new CardWithGameObject[5];
    private CardWithGameObject[] reusableAllCardsArray = new CardWithGameObject[9]; // Max size for Omaha

    private TableCommon tc;

    private TableObjects to;

    public void Awake()
    {
        tc = gameObject.GetComponent<TableCommon>();
        to = gameObject.GetComponent<TableObjects>();
    }
    
    //vraca sve karte, npr. 7 za Texas Holdem, 9 za Omahu itd. samo su neke osencene, neke nisu itd.
    public CardWithGameObject[] FindWinningCardsAll(TableGameActionResult actionResult, List<PlayerData> playersData, PlayerData playerData, PotWinners winners, UuidWithHand uuidWithHand, bool isMyPlayer, bool isSecondary)
    {
        //nadji sve karte
        CardWithGameObject[] allCards = GetAllCardsSorted(actionResult, playersData, playerData, isMyPlayer, isSecondary);

        //nadji pet - winning hand, one su oznaceno ili kao glow ili kao white
        List<CardWithGameObject> winningHand;
        if (isOmaha())
        {
            winningHand = SelectWinningHandForOmaha(allCards, winners, uuidWithHand);
        }
        else
        {
            winningHand = SelectWinningHandForTexasHoldem(allCards, winners, uuidWithHand);
        }

        //preostale dve da budu zamracene
        foreach (CardWithGameObject cwgo in allCards)
        {
            if (!cwgo.showGlow && !cwgo.showWhite)
            {
                cwgo.showGrey = true;
            }
        }

        //return winningHand;
        return allCards;
    }


    //vraca samo winning hand
    public CardWithGameObject[] FindWinningCards5(TableGameActionResult actionResult, List<PlayerData> playersData, PlayerData playerData, PotWinners winners, UuidWithHand uuidWithHand, bool isMyPlayer, bool isSecondary)
    {
        //nadji sve karte
        CardWithGameObject[] allCards = GetAllCardsSorted(actionResult, playersData, playerData, isMyPlayer, isSecondary);

        //nadji pet - winning hand, one su oznaceno ili kao glow ili kao white
        List<CardWithGameObject> winningHand;
        if (isOmaha())
        {
            winningHand = SelectWinningHandForOmaha(allCards, winners, uuidWithHand);
        }
        else
        {
            winningHand = SelectWinningHandForTexasHoldem(allCards, winners, uuidWithHand);
        }

        return winningHand.ToArray();

    }

    public List<CardWithGameObject> SelectWinningHandForOmaha(CardWithGameObject[] allCards, PotWinners winners, UuidWithHand uuidWithHand)
    {
        //imamo listu svih karata u objektu uudWithHand


        //prvo izaberti 5 karata, gde su dve sigurno u rici igraca
        CardWithGameObject[] result = reusableResultArray;

        for (int i = 0; i < 5; i++)
        {
            foreach (CardWithGameObject card in allCards)
            {
                if (card.card.Id == uuidWithHand.HandRanking.CardsEvaluated[i].Id)
                {
                    result[i] = card;
                    break;

                }
            }
        }

        //sad posalji holdemu da ih sredi
        return SelectWinningHandForTexasHoldem(result, winners, uuidWithHand);
    }

    //vraca 5 najboljih
    public List<CardWithGameObject> SelectWinningHandForTexasHoldem(CardWithGameObject[] allCards, PotWinners winners, UuidWithHand uuidWithHand)
    {


        switch (winners.Rank)
        {
            case Ranking.FLUSH: return SelectFlushHand(allCards, winners);
            case Ranking.FULL_HOUSE: return SelectFullHouse(allCards, winners);
            case Ranking.HIGH_CARD: return SelectHighCardHand(allCards, winners);
            case Ranking.PAIR: return SelectPairHand(allCards, winners);
            case Ranking.QUADS: return SelectQuadsHand(allCards, winners);
            case Ranking.STRAIGHT: return SelectStraightHand(allCards, winners);
            case Ranking.STRAIGHT_FLUSH: return SelectFlushHand(allCards, winners);// ovo treba automatski da radi kao flush  SelectStraightFlushHand(allCards, winners);
            case Ranking.TRIPS: return SelectTripsHand(allCards, winners);
            case Ranking.TWO_PAIRS: return SelectTwoPairsHand(allCards, winners);
            default: return null;

        }
    }

    public bool isOmaha()
    {
        return PlayerPreferences.GetCurrentTable().GameId == 2;
    }

    public bool isPineapple()
    {
        return PlayerPreferences.GetCurrentTable().GameId == 3;
    }

    private List<CardWithGameObject> SelectTwoPairsHand(CardWithGameObject[] allCards, PotWinners winner)
    {
        reusableResultList.Clear();
        List<CardWithGameObject> result = reusableResultList;
        CardRank searchRank = CardRank.GetByName(winner.HighCardsRanks[0]);//prvi rank
        foreach (CardWithGameObject card in allCards)
        {


            if (!card.selected && card.card.Rank == searchRank)
            {
                card.showGlow = true;
                card.isImportant = true;
                result.Add(card);
                if (result.Count == 2)
                {
                    break;

                }

            }
        }
        searchRank = CardRank.GetByName(winner.HighCardsRanks[1]);//drugi rank
        foreach (CardWithGameObject card in allCards)
        {


            if (!card.selected && card.card.Rank == searchRank)
            {
                card.showGlow = true;
                card.isImportant = true;
                result.Add(card);
                if (result.Count == 4)
                {
                    break;
                }
            }
        }

        searchRank = CardRank.GetByName(winner.HighCardsRanks[2]);//treci rank
        foreach (CardWithGameObject card in allCards)
        {


            if (!card.selected && card.card.Rank == searchRank)
            {
    
                card.showGlow = true;
                result.Add(card);
                if (result.Count == 5)
                {
                    break;
                }
            }
        }

        return result;
    }

    private List<CardWithGameObject> SelectTripsHand(CardWithGameObject[] allCards, PotWinners winner)
    {
        reusableResultList.Clear();
        List<CardWithGameObject> result = reusableResultList;

        foreach (CardWithGameObject card in allCards)
        {


            if (!card.selected && card.card.Rank == CardRank.GetByName(winner.HighCardsRanks[0]))
            {
                card.showGlow = true;
                card.isImportant = true;
                result.Add(card);
                if (result.Count == 3)
                    break;
            }
        }

        CardRank searchRank = CardRank.GetByName(winner.HighCardsRanks[1]);//drugi rank, jedna karta
        foreach (CardWithGameObject card in allCards)
        {


            if (!card.selected && card.card.Rank == searchRank)
            {

                card.showGlow = true;
                result.Add(card);
                if (result.Count == 4)
                {
                    break;
                }
            }
        }

        searchRank = CardRank.GetByName(winner.HighCardsRanks[2]);//treci rank, jedna karta
        foreach (CardWithGameObject card in allCards)
        {


            if (!card.selected && card.card.Rank == searchRank)
            {
               
                card.showGlow = true;
                result.Add(card);
                if (result.Count == 5)
                {
                    break;
                }
            }
        }

        return result;
    }
    

    //Five cards in a sequence, but not of the same suit.
    private List<CardWithGameObject> SelectStraightHand(CardWithGameObject[] allCards, PotWinners winner)
    {
        reusableResultList.Clear();
        List<CardWithGameObject> result = reusableResultList;
        int rankIndex = 0;
        for (int i = 0; i < 5; i++)
        {
            foreach (CardWithGameObject card in allCards)
            {


                if (!card.selected && card.card.Rank == CardRank.GetByName(winner.HighCardsRanks[rankIndex]))
                {
                    card.showGlow = true;
                    card.isImportant = true;
                    result.Add(card);
                    rankIndex++;
                    break;
                }
            }
        }

        return result;

    }

    private List<CardWithGameObject> SelectQuadsHand(CardWithGameObject[] allCards, PotWinners winner)
    {
        reusableResultList.Clear();
        List<CardWithGameObject> result = reusableResultList;

        foreach (CardWithGameObject card in allCards)
        {


            if (!card.selected && card.card.Rank == CardRank.GetByName(winner.HighCardsRanks[0]))
            {
                card.showGlow = true;
                card.isImportant = true;
                result.Add(card);
                if (result.Count == 4)
                {
                    break;
                }

            }
        }

        CardRank searchRank = CardRank.GetByName(winner.HighCardsRanks[1]);//drugi rank, jedna karta
        foreach (CardWithGameObject card in allCards)
        {


            if (!card.selected && card.card.Rank == searchRank)
            {
       
                card.showGlow = true;
                result.Add(card);
                if (result.Count == 5)
                {
                    break;
                }
            }
        }

        return result;
    }

    private List<CardWithGameObject> SelectPairHand(CardWithGameObject[] allCards, PotWinners winner)
    {
        reusableResultList.Clear();
        List<CardWithGameObject> result = reusableResultList;

        foreach (CardWithGameObject card in allCards)
        {


            if (!card.selected && card.card.Rank == CardRank.GetByName(winner.HighCardsRanks[0]))
            {
                card.showGlow = true;
                card.isImportant = true;
                result.Add(card);
                if (result.Count == 2)
                {
                    break;
                }

            }
        }
        CardRank searchRank = CardRank.GetByName(winner.HighCardsRanks[1]);//drugi rank, jedna karta
        foreach (CardWithGameObject card in allCards)
        {

            if (!card.selected && card.card.Rank == searchRank)
            {
          
                card.showGlow = true;
                result.Add(card);
                break;

            }
        }
        searchRank = CardRank.GetByName(winner.HighCardsRanks[2]);//treci rank, jedna karta
        foreach (CardWithGameObject card in allCards)
        {

            if (!card.selected && card.card.Rank == searchRank)
            {

                card.showGlow = true;
                result.Add(card);
                break;

            }
        }

        searchRank = CardRank.GetByName(winner.HighCardsRanks[3]);//cetvrti rank, jedna karta
        foreach (CardWithGameObject card in allCards)
        {

            if (!card.selected && card.card.Rank == searchRank)
            {
                // card.showWhite = true;
                card.showGlow = true;
                result.Add(card);
                break;

            }
        }

        return result;

    }

    private List<CardWithGameObject> SelectHighCardHand(CardWithGameObject[] allCards, PotWinners winner)
    {
        reusableResultList.Clear();
        List<CardWithGameObject> result = reusableResultList;
        foreach (CardWithGameObject card in allCards)
        {

            if (card.card.Rank == CardRank.GetByName(winner.HighCardsRanks[0]))
            {
                card.showGlow = true;
                card.isImportant = true;
                result.Add(card);
                break;
            }
        }
        CardRank searchRank = CardRank.GetByName(winner.HighCardsRanks[1]);//drugi rank, jedna karta
        foreach (CardWithGameObject card in allCards)
        {

            if (!card.selected && card.card.Rank == searchRank)
            {
   
                card.showGlow = true;
                result.Add(card);
                break;

            }
        }
        searchRank = CardRank.GetByName(winner.HighCardsRanks[2]);//treci rank, jedna karta
        foreach (CardWithGameObject card in allCards)
        {

            if (!card.selected && card.card.Rank == searchRank)
            {
   
                card.showGlow = true;
                result.Add(card);
                break;

            }
        }

        searchRank = CardRank.GetByName(winner.HighCardsRanks[3]);//cetvrti rank, jedna karta
        foreach (CardWithGameObject card in allCards)
        {

            if (!card.selected && card.card.Rank == searchRank)
            {
             
                card.showGlow = true;
                result.Add(card);
                break;

            }
        }
        searchRank = CardRank.GetByName(winner.HighCardsRanks[4]);//peti rank, jedna karta
        foreach (CardWithGameObject card in allCards)
        {

            if (!card.selected && card.card.Rank == searchRank)
            {
             
                card.showGlow = true;
                result.Add(card);
                break;

            }
        }


        return result;
    }

    private List<CardWithGameObject> SelectFullHouse(CardWithGameObject[] allCards, PotWinners winner)
    {
        reusableResultList.Clear();
        List<CardWithGameObject> result = reusableResultList;
        CardRank searchRank = CardRank.GetByName(winner.HighCardsRanks[0]);//prvi rank
        foreach (CardWithGameObject card in allCards)
        {

            if (!card.selected && card.card.Rank == searchRank)
            {
                card.showGlow = true;
                card.isImportant = true;
                result.Add(card);
                if (result.Count == 3)
                {
                    break;

                }

            }
        }
        searchRank = CardRank.GetByName(winner.HighCardsRanks[1]);//drugi rank
        foreach (CardWithGameObject card in allCards)
        {

            if (!card.selected && card.card.Rank == searchRank)
            {
                card.showGlow = true;
                card.isImportant = true;
                result.Add(card);
                if (result.Count == 5)
                {
                    break;
                }
            }
        }

        return result;
    }

    //Any five cards of the same suit, but not in a sequence.
    private List<CardWithGameObject> SelectFlushHand(CardWithGameObject[] allCards, PotWinners winner)
    {
        reusableResultList.Clear();
        List<CardWithGameObject> result = reusableResultList;

        CardSuit suit = GetFlushSuit(allCards, winner);

        for (int i = 0; i < 5; i++)
        {
            CardRank searchRank = CardRank.GetByName(winner.HighCardsRanks[i]);
            foreach (CardWithGameObject card in allCards)
            {

                if (!card.selected && card.card.Rank == searchRank && card.card.Suit == suit)
                {
                    card.showGlow = true;
                    card.isImportant = true;
                    result.Add(card);
                    if (result.Count == 5)
                    {
                        break;
                    }
                }
            }
        }


        return result;
    }

    public CardSuit GetFlushSuit(CardWithGameObject[] allCards, PotWinners winner)
    {
        reusableClubCards.Clear();
        reusableDiamondCards.Clear();
        reusableHeartCards.Clear();
        reusableSpadeCards.Clear();
        
        List<CardWithGameObject> clubCards = reusableClubCards;
        List<CardWithGameObject> diamondCards = reusableDiamondCards;
        List<CardWithGameObject> heartCards = reusableHeartCards;
        List<CardWithGameObject> spadeCards = reusableSpadeCards;

        //nadji kojih ima pet komada
        foreach (CardWithGameObject c in allCards)
        {
            if (c.card.Suit == CardSuit.club)
                clubCards.Add(c);
            else if (c.card.Suit == CardSuit.diamond)
                diamondCards.Add(c);
            else if (c.card.Suit == CardSuit.heart)
                heartCards.Add(c);
            else if (c.card.Suit == CardSuit.spade)
                spadeCards.Add(c);
        }

        CardSuit suit = null;
        if (clubCards.Count >= 5) suit = CardSuit.club;
        else if (diamondCards.Count >= 5) suit = CardSuit.diamond;
        else if (heartCards.Count >= 5) suit = CardSuit.heart;
        else if (spadeCards.Count >= 5) suit = CardSuit.spade;

        return suit;

    }


    //prve  su  OBAVEZNO karte playera, preostalih 5 su community cards
    //secondary su za all in twice
    public CardWithGameObject[] GetAllCardsSorted(TableGameActionResult actionResult, List<PlayerData> playersData, PlayerData playerData, bool isMyPlayer, bool isSecondary)
    {

     //   Debug.Log("GetAllCardsSorted 1");
        //7 sa Texas Holdem and Pineapple (after removing card)
        int totalCardsCount = 7;

        if (isOmaha()) totalCardsCount = 9;

        CardWithGameObject[] allCards = reusableAllCardsArray;
        for (int j = 0; j < totalCardsCount; j++)
        {
            if (allCards[j] == null)
                allCards[j] = new CardWithGameObject();
        }

        TableSeat tableSeat = tc.FindPlayerTableSeat(playerData, playersData);


        int nrPlayerCardsAtEnd = 2;
        if (isOmaha()) nrPlayerCardsAtEnd = 4;

        for (int i = 0; i < nrPlayerCardsAtEnd; i++)
        {
            if (isMyPlayer)
            {
                if (isPineapple())
                {
                    //ako je Pineapple jedna karta je zamagljena, pa nadji karte po id
                    Card card = Card.getById(playerData.Hand[i].Id);
                    Sprite spriteForCard = to.allCards[card.Id];
                    allCards[i].card = card;
                    

                    for (int j=0; j< tableSeat.myPlayerOpenCardsGos.Length; j++)
                    {
                        
                        GameObject go = tableSeat.myPlayerOpenCardsGos[j];
                        GameObject goglow = tableSeat.myPlayerOpenCardsGlowGos[j];
                        Image image = go.GetComponent<Image>();
                        
                        if (image.sprite.name == "Card" + card.Id)
                        {
                            allCards[i].gameObject = go;
                            allCards[i].gameObjectGlow = goglow;
                            break;
                        }

                    }
                }
                else
                {
                    allCards[i].card = Card.getById(playerData.Hand[i].Id);
                    allCards[i].gameObject = tableSeat.myPlayerOpenCardsGos[i];
                    allCards[i].gameObjectGlow = tableSeat.myPlayerOpenCardsGlowGos[i];
                }
            }
            else
            {
                allCards[i].card = Card.getById(playerData.Hand[i].Id);
                allCards[i].gameObject = tableSeat.openCardsGos[i];
                allCards[i].gameObjectGlow = tableSeat.openCardsGlowGos[i];
            }

            allCards[i].isUserCard = true;//za omahu uvek idu dve karte iz userove ruke i 3 community

        }

        int k = 0;

        if (isSecondary == false)
        {

            foreach (GameResult gameResult in actionResult.GameResults)
            {
                if (gameResult.Type == GameResultType.COMMUNITY_CARD)
                {
                    allCards[k + nrPlayerCardsAtEnd].card = Card.getById(int.Parse(gameResult.Value));
                    allCards[k + nrPlayerCardsAtEnd].gameObject = to.CommunityCardsImages[k].gameObject;
                    allCards[k + nrPlayerCardsAtEnd].gameObjectGlow = to.communityCardsGlowGameObjects[k];
                    k++;
                }
            }
        }
        else
        {
            //za secondary ako su npr prve tri karte iste (posle flopa) onda uzmi prve tri karte iz prvog reda a samo poslednje dve iz drugog
            Card[] firstRowCards = new Card[5];
            int i = 0;
            foreach (GameResult gameResult in actionResult.GameResults)
            {
                if (gameResult.Type == GameResultType.COMMUNITY_CARD)
                {
                    firstRowCards[i] = Card.getById(int.Parse(gameResult.Value));
                    i++;
                }
            }

            i = 0;
            foreach (GameResult gameResult in actionResult.GameResults)
            {
               

                if (gameResult.Type == GameResultType.SECOND_COMMUNITY_CARD)
                {
                    Card card = Card.getById(int.Parse(gameResult.Value));
                    allCards[k + nrPlayerCardsAtEnd].card = card;// Card.getById(int.Parse(gameResult.Value));

                    //proveri da li je ista kao i iz prvog reda, onda uzmi iz prevog reda
                    if (card == firstRowCards[i])
                    {
                        allCards[k + nrPlayerCardsAtEnd].gameObject = to.CommunityCardsImages[k].gameObject;
                        allCards[k + nrPlayerCardsAtEnd].gameObjectGlow = to.communityCardsGlowGameObjects[k];
                    }

                    else
                    {
                        allCards[k + nrPlayerCardsAtEnd].gameObject = to.SecondaryCommunityCardsImages[k].gameObject;
                        allCards[k + nrPlayerCardsAtEnd].gameObjectGlow = to.secondaryCommunityCardsGlowGameObjects[k];
                    }
                    i++;
                    k++;
                }
            }

        }

        return allCards;
    }

}
