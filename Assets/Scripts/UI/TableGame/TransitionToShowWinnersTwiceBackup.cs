using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Newtonsoft.Json;
using System;


public class TransitionToShowWinnersTwiceBackup : MonoBehaviour
{
    private TableGameActionResult actionResult;

    private List<PlayerData> playersData;

    private PlayerData myPlayerData;

    private TableObjects to;

    private TableCommon tc;

    public Text textWinningHand1;

    public Text textWinningHand2;

    public GameObject particlesGo;

    public Image[] winningCardsOnMessage;

    public GameObject textWinningHandGo;

    private Pot pot;

    private WinnerHandFinder winnerHandFinder;

    public JackpotController jackpotController;

    public ClearTable clearTable;

    public void Awake()
    {

        to = gameObject.GetComponent<TableObjects>();
        tc = gameObject.GetComponent<TableCommon>();
        pot = gameObject.GetComponent<Pot>();
        clearTable = gameObject.GetComponent<ClearTable>();
        winnerHandFinder = gameObject.GetComponent<WinnerHandFinder>();
    }

    public void Perform(TableGameStatus state, TableGameActionResult actionResult, List<PlayerData> playersData, PlayerData myPlayerData)
    {
        this.actionResult = actionResult;
        this.playersData = playersData;
        this.myPlayerData = myPlayerData;
        GetComponent<BetButtonsController>().ResetSlider();

        StartCoroutine(PerformInternal());

    }



    //traje 2 sekunde fiksno i 5.4 za svakog vinera (interno svaki je 5.3), na kraju ponekad zove jackpot animaciju koja traje 5? sekundi
    IEnumerator PerformInternal()
    {

        bool uncollectedChipsOnTable = pot.UncollectedChipsOnTableExist();



        //server je oduzeo proviziju i vratio umanjenu vrednost pota
        //collect ce postaviti novu vrednost, sa ili bez animacija
        pot.Collect(actionResult, playersData, myPlayerData, true);


        //ako imamo jackpot vinera, jackpot je vec stigao sa vrednosu 0, onda uzmi vrednost iz nagrade
        GameResult jackpotWinnerGr = tc.GetGameResultByType(actionResult, GameResultType.JACKPOT_WINNER);
        if (jackpotWinnerGr != null)
        {
            JackpotWinner jackpotWinner = JsonConvert.DeserializeObject<JackpotWinner>(jackpotWinnerGr.Value);
            jackpotController.IncrementValue(jackpotWinner.JackpotAmount);
        }
        else
        {
            jackpotController.IncrementValue(actionResult.JackpotPrize);

        }

        //prvo sacekaj dve sekunde da se prikaze poslednja akcija (fold, check itd)
        yield return new WaitForSeconds(2);

        //ukupo vinera
        int i = 0;

        //ima samo jedan pot
        PotValue potValue = tc.GetPotValues(actionResult)[0];

        // treba da ima dva seta pobednika, za prvi red karata i za drugi
        List<PotWinners> allPotsWithWinners = tc.GetWinnersGameResults(actionResult);



        int nrGameWinners = 0;
        foreach (PotWinners potWinners in allPotsWithWinners)
        {
            nrGameWinners += potWinners.WinnersUuidWithHand.Count;
        }

        //oduzmi vrednost od pota
        decimal totalPotValueAfterCommision = potValue.Value - potValue.Commission;
        decimal remainingPotValue = totalPotValueAfterCommision;


        //prvi red karate
        decimal potValueForFirstRow = remainingPotValue / 2;
        decimal potValueForSecondRow = remainingPotValue / 2;

        int nrFirstRowWinners = allPotsWithWinners[0].WinnersUuidWithHand.Count;
        int nrSecondRowWinners = allPotsWithWinners[1].WinnersUuidWithHand.Count;

        decimal firstRowWinAmount = potValueForFirstRow / nrFirstRowWinners;
        decimal secondRowWinAmount = potValueForSecondRow / nrSecondRowWinners;


        //zatamni secondary cards
        foreach (Image secondaryCard in to.SecondaryCommunityCardsImages)
        {
            secondaryCard.color = (new Color(0.25f, 0.25f, 0.25f));
        }


        //prvi red
        foreach (UuidWithHand uuidWithHand in allPotsWithWinners[0].WinnersUuidWithHand)
        {
         


            bool clearAtEnd = true;
            remainingPotValue -= firstRowWinAmount;

            StartCoroutine(ShowSingleWinner(uuidWithHand, firstRowWinAmount, remainingPotValue, allPotsWithWinners[0], clearAtEnd, false, false));

            yield return new WaitForSeconds(5.4f);

        }

        //vrati svetlost drugor redu, potamni prvi
        //zatamni secondary cards
        foreach (Image secondaryCard in to.SecondaryCommunityCardsImages)
        {
            secondaryCard.color = (Color.white);
        }

        foreach (Image secondaryCard in to.CommunityCardsImages)
        {
            secondaryCard.color = (new Color(0.25f, 0.25f, 0.25f));
        }


        //drugi red
        for (int k = 0; k < allPotsWithWinners[1].WinnersUuidWithHand.Count; k++ )
        {
            UuidWithHand uuidWithHand = allPotsWithWinners[1].WinnersUuidWithHand[k];

      

            bool clearAtEnd = true;
            bool sendAll = false;
            if (k == allPotsWithWinners[1].WinnersUuidWithHand.Count - 1)
            {
                clearAtEnd = false;
                sendAll = true;
            }

            remainingPotValue -= firstRowWinAmount;

            StartCoroutine(ShowSingleWinner(uuidWithHand, firstRowWinAmount, remainingPotValue, allPotsWithWinners[1], clearAtEnd, true,sendAll));

            yield return new WaitForSeconds(4.6f);

        }

        ////vrati boju prvom redu
        //foreach (Image secondaryCard in to.CommunityCardsImages)
        //{
        //    secondaryCard.color = (Color.white);
        //}

        //proveri za jacpot winnere
        if (jackpotWinnerGr != null)
        {

            //sakri community karte
            clearTable.HideCommunityCards();

            JackpotWinner jackpotWinner = JsonConvert.DeserializeObject<JackpotWinner>(jackpotWinnerGr.Value);
            TableSeat tableSeat = tc.GetTableSeatByPlayerUuid(jackpotWinner.WinnerUuid);

            string winnerName = "";
            PlayerData winnerPlayerData = GetPlayerDataByUuid(jackpotWinner.WinnerUuid);
            if (winnerPlayerData!=null)
            {
                winnerName = winnerPlayerData.Nickname;
            }

            jackpotController.ShowWinner(tableSeat, winnerName, jackpotWinner.JackpotAmount);
        }

        yield return null;

    }



    //na kraju se svi sakrivaju u glavnoj metodi
    //traje 0 sekundi
    IEnumerator AnimateTextMessage( PlayerData playerData, PotWinners winners, CardWithGameObject[] winningHand)
    {
        foreach (Image card in winningCardsOnMessage)
        {
            card.gameObject.SetActive(false);
        }

        if (winners.Rank == Ranking.AUTO_WIN)
        {
            textWinningHand1.text = playerData.Nickname.ToUpper();
            textWinningHand2.text = "WINS";
            
        }
        else
        {
            int j = 0;
            for (int i = 0; i < winningHand.Length; i++)
            {
                if (winningHand[i].isImportant)
                {
                    winningCardsOnMessage[j].gameObject.SetActive(true);
                    winningCardsOnMessage[j].sprite = to.allCards[winningHand[i].card.Id];
                    j++;
                }
            }


            textWinningHand1.text = GetWinningHandText(winners, winningHand);
            textWinningHand2.text = playerData.Nickname.ToUpper() + " WINS";
        }

        particlesGo.SetActive(true);
        textWinningHandGo.SetActive(true);

        yield return null;
    }


    //traje 0 sekundi
    IEnumerator AnimateCards(PotWinners winners, TableSeat tableSeat, CardWithGameObject[] winningHand)
    {
        if (winners.Rank == Ranking.AUTO_WIN)
        {

        }
        else
        {
            //zatamni karte za sve ostale igrace
            foreach (TableSeat otherSeat in to.tableSeats)
            {
                if (otherSeat != tableSeat)
                {
                    otherSeat.SetOpenCardsColor(new Color(0.55f, 0.55f, 0.55f));
                }
            }

            foreach (CardWithGameObject result in winningHand)
            {
                if (result.showGlow)
                {
                    //za svaki slucaj, ako je karta sakrivaena iz bilo kog razloga prikaze je
                    result.gameObject.SetActive(true);
                    result.gameObjectGlow.SetActive(true);
                }
                else if (result.showGrey)
                {
                    result.gameObject.GetComponent<Image>().color = new Color(0.55f, 0.55f, 0.55f);
                }

            }

        }


        yield return null;
    }

    //traje 4.5 sekunde
    IEnumerator AnimatePlayer(TableSeat tableSeat, PlayerData playerData, decimal potValue)
    {
        yield return new WaitForSeconds(1.2f);//sacekaj da mu posalju cipove

        tableSeat.winnerAnimationGo.SetActive(true);
        tableSeat.imagePlayerGlowGo.SetActive(true);

        yield return new WaitForSeconds(0.2f);

        decimal newSum = playerData.Amount + potValue;

        //izmeni mu sumu
        tableSeat.textPlayerRemainingMoney.text = newSum.ToString("0.######");

        yield return new WaitForSeconds(3.1f);

  
        tableSeat.winnerAnimationGo.SetActive(false);
    }

    //traje dve sekunde i cipovi nastavljaju da se animiraju
    IEnumerator AnimatePot(TableSeat tableSeat, decimal potValue, decimal remainingPotValue, bool sendAll)
    {
        yield return new WaitForSeconds(1.0f);

        //sredi pot koliko ide svakome

        if (sendAll)
        {
            pot.SendAllToPlayer(tableSeat, 0);
        }
        else
        {
            pot.SendToPlayer(tableSeat, 0, potValue, remainingPotValue);
        }
    }

    //traje 4.6 sekunde, ali poziva druge korutine
    IEnumerator ShowSingleWinner(UuidWithHand uuidWithHand, decimal potValue, decimal remainingPotValue, PotWinners winners, bool clearAtEnd,  bool isSecondary, bool sendAll)
    {

        PlayerData playerData = GetPlayerDataByUuid(uuidWithHand.Uuid);
        TableSeat tableSeat = tc.FindPlayerTableSeat(playerData, playersData);

        bool isMyPlayer = false;
        if (myPlayerData != null && myPlayerData == playerData)
        {
            isMyPlayer = true;
        }

        CardWithGameObject[] winningHandAll = null;
        CardWithGameObject[] winningHand5 = null;
        if (winners.Rank != Ranking.AUTO_WIN)
        {
            winningHandAll = winnerHandFinder.FindWinningCardsAll(actionResult, playersData, playerData, winners, uuidWithHand, isMyPlayer, isSecondary);
            winningHand5 = winnerHandFinder.FindWinningCards5(actionResult, playersData, playerData, winners, uuidWithHand, isMyPlayer, isSecondary);

        }

        //traje 0 sekundi
        StartCoroutine(AnimateTextMessage( playerData, winners,  winningHand5));

        //traje 0 sekundi
        StartCoroutine(AnimateCards( winners,  tableSeat, winningHandAll));

        //traje 4.5 sekunde
        StartCoroutine(AnimatePlayer(tableSeat, playerData, potValue));

        //traje 2 sekunde
        StartCoroutine(AnimatePot(   tableSeat, potValue,  remainingPotValue, sendAll ));

        yield return new WaitForSeconds(4.6f);


        if (clearAtEnd)
        {

            tableSeat.imagePlayerGlowGo.SetActive(false);
            particlesGo.SetActive(false);

            textWinningHandGo.SetActive(false);

            if (winningHandAll != null && winningHandAll.Length > 0)
            {
                foreach (CardWithGameObject result in winningHandAll)
                {
                    result.gameObjectGlow.SetActive(false);
                    result.gameObject.GetComponent<Image>().color = new Color(1f, 1f, 1f);
                }

            }

            //odtamni sve karte
            foreach (TableSeat otherSeat in to.tableSeats)
            {
                if (otherSeat != tableSeat)
                {

                    otherSeat.SetOpenCardsColor(new Color(1f, 1f, 1f));

                }
            }
        }


    }



    private String GetWinningHandText(PotWinners winner, CardWithGameObject[] cards)
    {

        switch (winner.Rank)
        {
            case Ranking.AUTO_WIN: return "WINNER";
            case Ranking.FLUSH: return "FLUSH";
                
            case Ranking.FULL_HOUSE: return "FULL HOUSE ";
            case Ranking.HIGH_CARD: return"HIGH CARD ";
            case Ranking.PAIR: return "PAIR ";
            case Ranking.QUADS: return "FOUR OF A KIND ";
            case Ranking.STRAIGHT: return "STRAIGHT";

            case Ranking.STRAIGHT_FLUSH:
               
                String text = "STRAIGHT FLUSH ";
                String r1 = CardRank.GetByName(winner.HighCardsRanks[0]).Symbol.ToUpper();
                if (r1 == "A")
                    text = "ROYAL FLUSH ";
                return text;

            case Ranking.TRIPS: return "THREE OF A KIND ";
            case Ranking.TWO_PAIRS: return "TWO PAIRS ";
            default: return "WINNER";

        }
    }

    //private String getRankText(Winner winner, CardWithGameObject[] cards)
    //{

    //    Debug.Log("KARTE: " + winner.Rank);
    //    foreach(String ss in winner.HighCardsRanks)
    //    {
    //        Debug.Log(ss);
    //    }
    //    String r1, r2="", r3 = "", r4 = "", r5 = "";

    //    r1 = CardRank.GetByName(winner.HighCardsRanks[0]).Symbol.ToUpper();
    //    if (winner.HighCardsRanks.Count > 1) r2 = CardRank.GetByName(winner.HighCardsRanks[1]).Symbol.ToUpper();
    //    if (winner.HighCardsRanks.Count > 2) r3 = CardRank.GetByName(winner.HighCardsRanks[2]).Symbol.ToUpper();
    //    if (winner.HighCardsRanks.Count > 3) r4 = CardRank.GetByName(winner.HighCardsRanks[3]).Symbol.ToUpper();
    //    if (winner.HighCardsRanks.Count > 4) r5 = CardRank.GetByName(winner.HighCardsRanks[4]).Symbol.ToUpper();

    //    switch (winner.Rank)
    //    {
    //        case Ranking.AUTO_WIN: return "WINNER";
    //        case Ranking.FLUSH:
    //            CardSuit suit = winnerHandFinder.GetFlushSuit(cards, winner);
    //            String s = suit.Symbol.ToString();
    //            return tc.GetGreenText("FLUSH ") + s                       + r1 + "," + r2 + "," + r3 + "," + r4 + "," + r5;
    //        case Ranking.FULL_HOUSE: return tc.GetGreenText("FULL HOUSE ") + r1 + "," + r1 + "," + r1 + "," + r2 + "," + r2;
    //        case Ranking.HIGH_CARD: return tc.GetGreenText("HIGH CARD ")   + r1;
    //        case Ranking.PAIR: return tc.GetGreenText("PAIR ")            + r1 + "," + r1;
    //        case Ranking.QUADS: return tc.GetGreenText("FOUR OF A KIND ")  + r1 + "," + r1 + "," + r1 + "," + r1;
    //        case Ranking.STRAIGHT: return tc.GetGreenText("STRAIGHT ")     + r1 + "," + r2 + "," + r3 + "," + r4 + "," + r5;

    //        case Ranking.STRAIGHT_FLUSH:
    //            suit = winnerHandFinder.GetFlushSuit(cards, winner);
    //            s = suit.Symbol.ToString();
    //            String text = tc.GetGreenText("STRAIGHT FLUSH ");
    //            if (r1 == "A")
    //                text = tc.GetGreenText("ROYAL FLUSH "); 
    //            return text + s  + r1 + "," + r2 + "," + r3 + "," + r4 + "," + r5;

    //        case Ranking.TRIPS: return tc.GetGreenText("THREE OF A KIND ") + r1 + "," + r1 + "," + r1;
    //        case Ranking.TWO_PAIRS: return tc.GetGreenText("TWO PAIRS ")   + r1 + "," + r1 + "," + r2 + "," + r2;
    //        default: return "WINNER";

    //    }
    //}

    //za jednog pobednika prikazuje sta ima u ruci i obelezava te karte 
    //private void ShowWinningHand(PlayerData playerData, GameObject playerGo, Winner winners)
    //{
    //    List<CardWithGameObject> results = winnerHandFinder.FindWinningCards(actionResult, playersData, playerData, winners);
    //    foreach (CardWithGameObject result in results)
    //    {
    //        result.gameObjectGlow.SetActive(true);
    //    }
    //}

    private PlayerData GetPlayerDataByUuid(string uuid)
    {
        foreach (PlayerData playerData in playersData)
        {
            if (playerData.Uuid == uuid)
                return playerData;
        }

        return null;

    }


    
}
